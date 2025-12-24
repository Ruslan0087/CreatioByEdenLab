SET QUOTED_IDENTIFIER ON
GO
 
IF NOT OBJECT_ID('[dbo].[tsp_BtcDeleteSysProcessDataById]') IS NULL
BEGIN
	DROP PROCEDURE [dbo].[tsp_BtcDeleteSysProcessDataById]
END
GO
 
CREATE PROCEDURE [dbo].[tsp_BtcDeleteSysProcessDataById]
	@SysProcessDataId uniqueidentifier
AS
BEGIN
 
	SET NOCOUNT ON
 
	DECLARE @sysProcessDataRecordsToDelete TABLE (Id uniqueidentifier)
	DECLARE @sysProcessElementDataRecordsToDelete TABLE (Id uniqueidentifier )
 
	INSERT INTO @sysProcessDataRecordsToDelete ([Id])
		SELECT Id from SysProcessData
		WHERE ParentId = @SysProcessDataId
	OPTION (OPTIMIZE FOR (@SysProcessDataId UNKNOWN))
 
	DECLARE @COUNT bigint = (SELECT COUNT_BIG(*) FROM @sysProcessDataRecordsToDelete)
	WHILE (@COUNT) != 0
		BEGIN
			DECLARE @parentId uniqueidentifier = (SELECT TOP 1 Id from @sysProcessDataRecordsToDelete)
			DELETE FROM @sysProcessDataRecordsToDelete WHERE Id = @parentId;
			EXEC [dbo].[tsp_BtcDeleteSysProcessDataById] @parentId
			SET @COUNT = @COUNT - 1
		END
 
	INSERT INTO @sysProcessElementDataRecordsToDelete ([Id])
		SELECT Id FROM SysProcessElementData
		WHERE SysProcessId = @SysProcessDataId
	SET @COUNT = (SELECT COUNT_BIG(*) FROM @sysProcessElementDataRecordsToDelete)
	DELETE FROM SysActivityPrcEl WHERE ProcessElementId IN (SELECT Id FROM @sysProcessElementDataRecordsToDelete)
	DELETE FROM SysEntityCommonPrcEl WHERE ProcessElementId IN (SELECT Id FROM @sysProcessElementDataRecordsToDelete)
	DELETE FROM SysProcessIntermediateEvent WHERE SysProcessElementId IN (SELECT Id FROM @sysProcessElementDataRecordsToDelete)
	DELETE FROM SysProcessData WHERE Id = @SysProcessDataId
	OPTION (OPTIMIZE FOR (@SysProcessDataId UNKNOWN))
END
GO
 
SET QUOTED_IDENTIFIER ON
GO
 
IF NOT OBJECT_ID('[dbo].[tsp_BtcDeleteSysProcessDataByStartDate]') IS NULL
BEGIN
	DROP PROCEDURE [dbo].[tsp_BtcDeleteSysProcessDataByStartDate]
END
GO
 
CREATE PROCEDURE [dbo].[tsp_BtcDeleteSysProcessDataByStartDate]
	@EndDate datetime
AS
BEGIN
 
	SET NOCOUNT ON
 
	IF NOT OBJECT_ID('#SysProcessDataId') IS NULL
	BEGIN
		DROP TABLE #SysProcessDataId
	END
 
	CREATE TABLE #SysProcessDataId (Id uniqueidentifier)
 
	INSERT INTO #SysProcessDataId ([Id])
		SELECT DISTINCT SysProcessData.Id FROM SysProcessLog
		JOIN SysProcessData on SysProcessLog.SysSchemaId = SysProcessData.SysSchemaId
		WHERE SysProcessData.ParentId IS NULL
		AND CONVERT(date, SysProcessLog.StartDate) < CONVERT(date, @EndDate)
 
	DECLARE SysProcessDataIdCursor CURSOR STATIC LOCAL FOR
	SELECT
		Id
	FROM 
		#SysProcessDataId
 
	DECLARE @COUNT int = (SELECT COUNT_BIG(*) FROM #SysProcessDataId)
 
	DECLARE @processDataId uniqueidentifier
 
	OPEN SysProcessDataIdCursor
	WHILE (@COUNT > 0)
		BEGIN
			FETCH NEXT FROM SysProcessDataIdCursor INTO @processDataId
			IF @@FETCH_STATUS = -1 BREAK
			IF @@FETCH_STATUS = -2 CONTINUE
			EXEC [dbo].[tsp_BtcDeleteSysProcessDataById] @processDataId
			SET @COUNT = @COUNT - 1
		END
	CLOSE SysProcessDataIdCursor
	DEALLOCATE SysProcessDataIdCursor
 
	IF NOT OBJECT_ID('#SysProcessDataId') IS NULL
	BEGIN
		DROP TABLE #SysProcessDataId
	END
	
	DELETE SysProcessLog
		WHERE CONVERT(date, SysProcessLog.StartDate) <= CONVERT(date, @EndDate)
 
END
GO
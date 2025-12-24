DROP VIEW IF EXISTS "BtcVwPlannedActivities";
CREATE VIEW "BtcVwPlannedActivities"
AS
    SELECT
        UUID_GENERATE_V4() AS "Id",
        "Activity"."CreatedById" AS "CreatedById",
        "Activity"."CreatedOn" AS "CreatedOn",
        "Activity"."ModifiedById" AS "ModifiedById",
        "Activity"."ModifiedOn" AS "ModifiedOn",
        "Activity"."ProcessListeners" AS "ProcessListeners",
        "Activity"."BtcActivityKindId" AS "BtcActivityKindId",
        "Activity"."ContactId" AS "BtcContactId",
        "Activity"."StartDate" AS "BtcStartDate",
        "Activity"."OwnerId" AS "BtcOwnerId",
        "Activity"."BtcResultLastCallId" AS "BtcResultLastCallId",
        "Activity"."BtcTypeOfResultPreviousCallId" AS "BtcTypeOfResultPreviousCallId",
        "Activity"."BtcCampaniaText" AS "BtcCampaniaText",
        COALESCE (
            (
                SELECT
                    "DetailedResult"
                FROM
                    "Activity" AS "LA"
                WHERE
                    "LA"."LeadId" = "Activity"."LeadId"
                    AND "LA"."Id" <> "Activity"."Id"
                ORDER BY
                    "LA"."ModifiedOn" DESC
                LIMIT 1
            ),
            ''
        ) AS "BtcDetailedResult"
    FROM
        "Activity"
    WHERE
        "Activity"."ActivityCategoryId" = 'e52bd583-7825-e011-8165-00155d043204'--Call
        AND "Activity"."BtcActivityKindId" = '69fb6777-dd28-479a-a344-403683955bad' --Callback;

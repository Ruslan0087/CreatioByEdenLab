DELETE FROM "SysEntitySchemaOperationRight"
WHERE "SubjectSchemaUId" IN (
    SELECT ss."UId"
    FROM "SysEntitySchemaOperationRight" AS operationRight
    INNER JOIN "SysSchema" AS ss ON ss."UId" = operationRight."SubjectSchemaUId"
    WHERE ss."Name" = 'BtcPositionScoringConditionsDetail');

INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('d5cee78d-22b6-4fd2-beb7-6395349577ae', '83a43ebc-f36b-1410-298d-001e8c82bcad', true, true, true, true, 0, '22e7ac61-5808-4357-adc6-a7146ab279d3');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('d9f83e7e-e175-474f-a0ee-a36549bde6c0', '43d6256f-77cc-42e2-8f07-7c8cbea07d0b', true, true, true, false, 1, '22e7ac61-5808-4357-adc6-a7146ab279d3');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('9498d9c9-a64c-48db-9f8d-f52899645695', '74740805-8a28-454c-a9a1-18229289581f', true, true, false, false, 2, '22e7ac61-5808-4357-adc6-a7146ab279d3');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('16973931-372f-4c38-94fd-04b0213c945a', 'b7da87a9-71e0-4043-bc61-b406d71090b0', true, false, false, false, 3, '22e7ac61-5808-4357-adc6-a7146ab279d3');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('0444d9dd-2e40-4df6-964d-5802f0112a46', '937e0c03-156f-44b7-9af7-a66434fb24f7', true, false, false, false, 4, '22e7ac61-5808-4357-adc6-a7146ab279d3');

DELETE FROM "SysEntitySchemaOperationRight"
WHERE "SubjectSchemaUId" IN (
    SELECT ss."UId"
    FROM "SysEntitySchemaOperationRight" AS operationRight
    INNER JOIN "SysSchema" AS ss ON ss."UId" = operationRight."SubjectSchemaUId"
    WHERE ss."Name" = 'EdlEmailCampaignTemplate'
);

INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('31a3b07b-0b86-43a9-8a45-2d77f238f0bd', '83a43ebc-f36b-1410-298d-001e8c82bcad', true, true, true, true, 0, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('43d9b09f-7707-4f7d-9d10-b74d3c9bb3ca', 'b7da87a9-71e0-4043-bc61-b406d71090b0', true, true, true, false, 1, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('07b842d0-d96b-4827-878e-f84b85770078', '937e0c03-156f-44b7-9af7-a66434fb24f7', true, true, true, false, 2, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('a061790e-e0f6-4520-87ef-a79898ff12ab', '43d6256f-77cc-42e2-8f07-7c8cbea07d0b', true, true, true, false, 3, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('dd65d383-7634-49db-9176-cbf7f472a714', '74740805-8a28-454c-a9a1-18229289581f', true, false, false, false, 4, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('4f6b4d1a-c73f-417a-b9b6-358e8fa5e8c8', '186ec548-3736-407a-b72b-9e7ff28612a7', true, false, false, false, 5, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('9ccb3ba3-50cd-4192-8bcb-505b1fb2bc8a', '2bcf3c2d-89cc-44cb-9e05-06b73be159f7', true, false, false, false, 6, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('3a629555-bc1d-4505-8fae-69fbcf37287d', '41d4558a-068e-4e07-9b80-e1dbcc75c02d', true, false, false, false, 7, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('ffd3fb2c-8577-406f-bdb6-c7a2da1ae695', '3f14b2ff-54e6-4e08-88a7-bd9b584a5a53', true, false, false, false, 8, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('fa8d651e-0f54-4761-8c76-e75d7254ba49', '06b7e2e2-f8f3-44c1-bd9e-b229bdb53f9e', true, false, false, false, 9, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('90ab75a5-a93c-4f43-a89a-9b7ed29bed74', '63a3b41f-ff47-4404-8e43-981e381019f5', true, false, false, false, 10, '9a6777fe-c811-4b99-a178-631c73c62213');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('06579dd0-b84e-4848-99d6-d1edee4d169f', '31bdf1d2-a1a1-471f-926c-4ec996514ce3', true, false, false, false, 11, '9a6777fe-c811-4b99-a178-631c73c62213');


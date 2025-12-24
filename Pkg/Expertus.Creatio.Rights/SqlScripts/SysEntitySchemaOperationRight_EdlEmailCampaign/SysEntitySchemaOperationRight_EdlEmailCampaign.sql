DELETE FROM "SysEntitySchemaOperationRight"
WHERE "SubjectSchemaUId" IN (
    SELECT ss."UId"
    FROM "SysEntitySchemaOperationRight" AS operationRight
    INNER JOIN "SysSchema" AS ss ON ss."UId" = operationRight."SubjectSchemaUId"
    WHERE ss."Name" = 'EdlEmailCampaign'
);

INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('7fd51d5d-cfc2-4d75-b87e-345aaa3a0be0', '83a43ebc-f36b-1410-298d-001e8c82bcad', true, true, true, true, 0, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('2c2dd9cc-daeb-4ed1-bca9-00f9fd4e36f9', 'b7da87a9-71e0-4043-bc61-b406d71090b0', true, true, true, false, 1, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('dda8c3fe-46f9-41f0-ae9a-0eb1dd139143', '937e0c03-156f-44b7-9af7-a66434fb24f7', true, true, true, false, 2, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('4746b807-5022-4b4d-b5ff-1fb45da8ecfe', '43d6256f-77cc-42e2-8f07-7c8cbea07d0b', true, true, true, false, 3, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('01d498fd-096e-4044-855d-969e6e1b89b5', '74740805-8a28-454c-a9a1-18229289581f', true, false, false, false, 4, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('920388b4-58c6-4414-be64-1715c1e8451d', '186ec548-3736-407a-b72b-9e7ff28612a7', true, false, false, false, 5, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('d7fd8c40-4173-4525-b844-8c74eb1de77c', '2bcf3c2d-89cc-44cb-9e05-06b73be159f7', true, false, false, false, 6, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('da0819ef-fd09-4ad9-b52f-cc05fff86eb2', '41d4558a-068e-4e07-9b80-e1dbcc75c02d', true, false, false, false, 7, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('01fd08bc-3aa8-4b49-9b67-1bad5f0dcb06', '3f14b2ff-54e6-4e08-88a7-bd9b584a5a53', true, false, false, false, 8, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('f6482ed1-3974-41d2-b8a4-46c2c97268f1', '06b7e2e2-f8f3-44c1-bd9e-b229bdb53f9e', true, false, false, false, 9, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('1cfb8b5f-4429-4bd3-b8de-9ad737a16f00', '63a3b41f-ff47-4404-8e43-981e381019f5', true, false, false, false, 10, '8272f198-0d3b-42d8-93f3-8685aa644f45');
INSERT INTO "SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('ee99018f-2ab4-454e-b278-c669ec24b368', '31bdf1d2-a1a1-471f-926c-4ec996514ce3', true, false, false, false, 11, '8272f198-0d3b-42d8-93f3-8685aa644f45');

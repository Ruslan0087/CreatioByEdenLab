DELETE FROM "SysEntitySchemaOperationRight"
WHERE "SubjectSchemaUId" IN (
    SELECT ss."UId"
    FROM "SysEntitySchemaOperationRight" AS operationRight
    INNER JOIN "SysSchema" AS ss ON ss."UId" = operationRight."SubjectSchemaUId"
    WHERE ss."Name" = 'BtcLot'
);

INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('ebf8c2c4-722a-4458-97fc-c442adb3d2df', '83a43ebc-f36b-1410-298d-001e8c82bcad', true, true, true, true, 0, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('9d6e124b-f8e9-4913-b0fe-dba56f2d83c3', '186ec548-3736-407a-b72b-9e7ff28612a7', true, true, true, true, 1, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('80232dea-841f-4b8a-8503-5259092c4688', '74740805-8a28-454c-a9a1-18229289581f', true, true, true, false, 2, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('bfd79a40-17aa-46ae-b6e1-41c71e4a0bdc', '63a3b41f-ff47-4404-8e43-981e381019f5', true, true, false, false, 3, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('a23ee5e1-1368-4ec6-acf3-acb4c7589683', '3f14b2ff-54e6-4e08-88a7-bd9b584a5a53', true, false, false, false, 4, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('067657a8-ea0b-4af1-bee7-fcf19b9e5e66', '06b7e2e2-f8f3-44c1-bd9e-b229bdb53f9e', true, false, false, false, 5, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('ce8850a3-5eb7-49be-a658-5b05ce783407', '31bdf1d2-a1a1-471f-926c-4ec996514ce3', true, false, false, false, 6, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('760d5a03-6841-4abe-a4c0-d61df8937aa0', '41d4558a-068e-4e07-9b80-e1dbcc75c02d', true, false, false, false, 7, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
INSERT INTO public."SysEntitySchemaOperationRight" ("Id", "SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('f1395947-01a4-40e6-836c-c275653d16bc', '43d6256f-77cc-42e2-8f07-7c8cbea07d0b', true, false, false, false, 8, 'a0d123b2-20ca-4914-a3d7-8d23b375ebb1');
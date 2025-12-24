DELETE FROM "SysEntitySchemaOperationRight"
WHERE "SubjectSchemaUId" IN (
    SELECT ss."UId"
    FROM "SysEntitySchemaOperationRight" AS operationRight
    INNER JOIN "SysSchema" AS ss ON ss."UId" = operationRight."SubjectSchemaUId"
    WHERE ss."Name" = 'Product'
);

INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('83a43ebc-f36b-1410-298d-001e8c82bcad', true, true, true, true, 0, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('186ec548-3736-407a-b72b-9e7ff28612a7', true, true, true, true, 1, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('74740805-8a28-454c-a9a1-18229289581f', true, false, true, false, 2, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('63a3b41f-ff47-4404-8e43-981e381019f5', true, false, false, false, 3, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('3f14b2ff-54e6-4e08-88a7-bd9b584a5a53', true, false, false, false, 4, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('06b7e2e2-f8f3-44c1-bd9e-b229bdb53f9e', true, false, false, false, 5, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('31bdf1d2-a1a1-471f-926c-4ec996514ce3', true, false, false, false, 6, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('43d6256f-77cc-42e2-8f07-7c8cbea07d0b', true, false, false, false, 7, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('937e0c03-156f-44b7-9af7-a66434fb24f7', true, false, false, false, 8, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
INSERT INTO public."SysEntitySchemaOperationRight" ("SysAdminUnitId", "CanRead", "CanAppend", "CanEdit", "CanDelete", "Position", "SubjectSchemaUId") VALUES ('b7da87a9-71e0-4043-bc61-b406d71090b0', true, false, false, false, 9, '4c7a6ead-4eb8-4fc0-863e-98a664569fed');
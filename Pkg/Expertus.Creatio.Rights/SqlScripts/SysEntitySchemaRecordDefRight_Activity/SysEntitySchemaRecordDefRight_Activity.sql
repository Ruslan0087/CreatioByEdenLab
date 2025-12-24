DO $$
DECLARE
BEGIN
    IF NOT EXISTS (
        SELECT NULL
        FROM "SysEntitySchemaRecordDefRight"
        WHERE "AuthorSysAdminUnitId" = 'a29a3ba5-4b0d-de11-9a51-005056c00008'
        AND "GranteeSysAdminUnitId" = 'a29a3ba5-4b0d-de11-9a51-005056c00008'
        AND "SubjectSchemaUId" = 'c449d832-a4cc-4b01-b9d5-8a12c42a9f89'
    ) THEN
        INSERT INTO "SysEntitySchemaRecordDefRight" ("AuthorSysAdminUnitId", "GranteeSysAdminUnitId", "Position", "Operation", "RightLevel", "SubjectSchemaUId")
        VALUES ('a29a3ba5-4b0d-de11-9a51-005056c00008', 'a29a3ba5-4b0d-de11-9a51-005056c00008', 0, 0, 2, 'c449d832-a4cc-4b01-b9d5-8a12c42a9f89');
        INSERT INTO "SysEntitySchemaRecordDefRight" ("AuthorSysAdminUnitId", "GranteeSysAdminUnitId", "Position", "Operation", "RightLevel", "SubjectSchemaUId")
        VALUES ('a29a3ba5-4b0d-de11-9a51-005056c00008', 'a29a3ba5-4b0d-de11-9a51-005056c00008', 0, 1, 2, 'c449d832-a4cc-4b01-b9d5-8a12c42a9f89');
        INSERT INTO "SysEntitySchemaRecordDefRight" ("AuthorSysAdminUnitId", "GranteeSysAdminUnitId", "Position", "Operation", "RightLevel", "SubjectSchemaUId")
        VALUES ('a29a3ba5-4b0d-de11-9a51-005056c00008', 'a29a3ba5-4b0d-de11-9a51-005056c00008', 0, 2, 2, 'c449d832-a4cc-4b01-b9d5-8a12c42a9f89');
    END IF;
END

$$ LANGUAGE plpgsql;
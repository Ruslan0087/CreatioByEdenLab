DO $$
BEGIN
    ALTER TABLE "SysAdminUnit" DISABLE TRIGGER "TRSysAdminUnitRoot";

    INSERT INTO "SysAdminUnit" ("Id",  "Name", "Description", "ParentRoleId", "ContactId", "AccountId", "IsDirectoryEntry", "TimeZoneId", "UserPassword", "SysAdminUnitTypeValue", "Active", "SysCultureId", "ConnectionType", "PasswordExpireDate", "ForceChangePassword", "DateTimeFormatId", "SynchronizeWithLDAP", "Email")
    VALUES ('5dabd51f-cc83-45bb-9ed2-ea9eb76d4df4', 'Клієнтський сервіс', '', 'a29a3ba5-4b0d-de11-9a51-005056c00008', NULL, NULL, FALSE, '', '', 1, TRUE, NULL, 0, NULL, FALSE, NULL, FALSE, '')
    ON CONFLICT ("Id") DO UPDATE
    SET ("Name", "Description", "ParentRoleId", "ContactId", "AccountId", "IsDirectoryEntry", "TimeZoneId", "UserPassword", "SysAdminUnitTypeValue", "Active", "SysCultureId", "ConnectionType", "PasswordExpireDate", "ForceChangePassword", "DateTimeFormatId", "SynchronizeWithLDAP", "Email") =
    (EXCLUDED."Name", "SysAdminUnit"."Description", "SysAdminUnit"."ParentRoleId", "SysAdminUnit"."ContactId", "SysAdminUnit"."AccountId", "SysAdminUnit"."IsDirectoryEntry", "SysAdminUnit"."TimeZoneId", "SysAdminUnit"."UserPassword", "SysAdminUnit"."SysAdminUnitTypeValue", "SysAdminUnit"."Active", "SysAdminUnit"."SysCultureId", "SysAdminUnit"."ConnectionType", "SysAdminUnit"."PasswordExpireDate", "SysAdminUnit"."ForceChangePassword", "SysAdminUnit"."DateTimeFormatId", "SysAdminUnit"."SynchronizeWithLDAP", "SysAdminUnit"."Email");

    INSERT INTO "SysAdminUnit" ("Id", "Name", "Description", "ParentRoleId", "ContactId", "AccountId", "IsDirectoryEntry", "TimeZoneId", "UserPassword", "SysAdminUnitTypeValue", "Active", "SysCultureId", "ConnectionType", "PasswordExpireDate", "ForceChangePassword", "DateTimeFormatId", "SynchronizeWithLDAP", "Email")
    VALUES ('068bfab2-fd44-42bf-8f12-1f79b698a744', 'Клієнтський сервіс. Бух. група', '', '5dabd51f-cc83-45bb-9ed2-ea9eb76d4df4', NULL, NULL, FALSE, '', '', 1, TRUE, NULL, 0, NULL, FALSE, NULL, FALSE, '')
    ON CONFLICT ("Id") DO UPDATE
    SET ("Name", "Description", "ParentRoleId", "ContactId", "AccountId", "IsDirectoryEntry", "TimeZoneId", "UserPassword", "SysAdminUnitTypeValue", "Active", "SysCultureId", "ConnectionType", "PasswordExpireDate", "ForceChangePassword", "DateTimeFormatId", "SynchronizeWithLDAP", "Email") =
    (EXCLUDED."Name", "SysAdminUnit"."Description", "SysAdminUnit"."ParentRoleId", "SysAdminUnit"."ContactId", "SysAdminUnit"."AccountId", "SysAdminUnit"."IsDirectoryEntry", "SysAdminUnit"."TimeZoneId", "SysAdminUnit"."UserPassword", "SysAdminUnit"."SysAdminUnitTypeValue", "SysAdminUnit"."Active", "SysAdminUnit"."SysCultureId", "SysAdminUnit"."ConnectionType", "SysAdminUnit"."PasswordExpireDate", "SysAdminUnit"."ForceChangePassword", "SysAdminUnit"."DateTimeFormatId", "SysAdminUnit"."SynchronizeWithLDAP", "SysAdminUnit"."Email");

    INSERT INTO "SysAdminUnit" ("Id", "Name", "Description", "ParentRoleId", "ContactId", "AccountId", "IsDirectoryEntry", "TimeZoneId", "UserPassword", "SysAdminUnitTypeValue", "Active", "SysCultureId", "ConnectionType", "PasswordExpireDate", "ForceChangePassword", "DateTimeFormatId", "SynchronizeWithLDAP", "Email")
    VALUES ('9a4cf796-ac3f-4b2a-869d-c89d81b48233', 'Клієнтський сервіс. Тех. підтримка', '', '5dabd51f-cc83-45bb-9ed2-ea9eb76d4df4', NULL, NULL, FALSE, '', '', 1, TRUE, NULL, 0, NULL, FALSE, NULL, FALSE, '')
    ON CONFLICT ("Id") DO UPDATE
    SET ("Name", "Description", "ParentRoleId", "ContactId", "AccountId", "IsDirectoryEntry", "TimeZoneId", "UserPassword", "SysAdminUnitTypeValue", "Active", "SysCultureId", "ConnectionType", "PasswordExpireDate", "ForceChangePassword", "DateTimeFormatId", "SynchronizeWithLDAP", "Email") =
    (EXCLUDED."Name", "SysAdminUnit"."Description", "SysAdminUnit"."ParentRoleId", "SysAdminUnit"."ContactId", "SysAdminUnit"."AccountId", "SysAdminUnit"."IsDirectoryEntry", "SysAdminUnit"."TimeZoneId", "SysAdminUnit"."UserPassword", "SysAdminUnit"."SysAdminUnitTypeValue", "SysAdminUnit"."Active", "SysAdminUnit"."SysCultureId", "SysAdminUnit"."ConnectionType", "SysAdminUnit"."PasswordExpireDate", "SysAdminUnit"."ForceChangePassword", "SysAdminUnit"."DateTimeFormatId", "SysAdminUnit"."SynchronizeWithLDAP", "SysAdminUnit"."Email");

    ALTER TABLE "SysAdminUnit" ENABLE TRIGGER "TRSysAdminUnitRoot";
END $$;
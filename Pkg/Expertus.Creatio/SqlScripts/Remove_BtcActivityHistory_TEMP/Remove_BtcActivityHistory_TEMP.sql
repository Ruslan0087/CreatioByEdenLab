DELETE FROM "SysDetail" WHERE "Id" = '73ba3f82-a995-4cf0-8536-13caa12ed69c';
DELETE FROM "SysModuleEdit" WHERE "Id" = '141179e3-bac6-4ce4-8fc7-ebef0e70e6a5';
DELETE FROM "SysModuleEntity" WHERE "Id" = '4256e8f6-8099-497b-877d-1f562651d1b4';
DELETE FROM "SysSettingsValue"
WHERE EXISTS(
    SELECT
        NULL
    FROM
        "SysSettings"
    WHERE
        "SysSettings"."Id" = "SysSettingsValue"."SysSettingsId"
        AND "SysSettings"."Code" = 'BtcNewLogicInActivity'
);
DELETE FROM "SysSettings" WHERE "Code" = 'BtcNewLogicInActivity';
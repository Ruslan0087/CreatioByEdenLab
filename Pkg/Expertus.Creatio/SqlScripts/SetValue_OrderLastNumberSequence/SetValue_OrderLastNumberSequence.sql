DO $$
BEGIN
  EXECUTE 'CREATE SEQUENCE IF NOT EXISTS "OrderLastNumber"
             START WITH ' || 
             COALESCE(
               (SELECT "IntegerValue" 
                FROM "SysSettingsValue" 
                WHERE "SysSettingsId" = 'ebfa56dc-475d-400d-b02b-fb4de9ec9063'), 1) ||' INCREMENT BY 1';
END $$;
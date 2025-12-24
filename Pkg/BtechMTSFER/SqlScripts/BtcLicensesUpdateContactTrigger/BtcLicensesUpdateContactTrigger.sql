DROP TRIGGER IF EXISTS "BtcContactUpdateInLicensesTR" On "BtcLicenses";

CREATE OR REPLACE FUNCTION "BtcContactUpdateInLicensesFun"()
RETURNS TRIGGER AS
$BODY$
DECLARE
  pin text;
  email text;
BEGIN
	IF NEW."BtcUcdContactId" <> OLD."BtcUcdContactId"
	THEN
		pin = (select "BtcPINCode" from "Contact" where "Id" = NEW."BtcUcdContactId");
		email = (select "Email" from "Contact" where "Id" = NEW."BtcUcdContactId");
		IF pin IS NOT NULL THEN
			NEW."BtcUcdContactPIN" = pin;
		ELSE 
			NEW."BtcUcdContactPIN" = '';
		END IF;
		IF email IS NOT NULL THEN
			NEW."BtcUcdEmail" = email;
		ELSE
			NEW."BtcUcdEmail" = '';
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcContactUpdateInLicensesTR"
  BEFORE UPDATE
  ON "BtcLicenses"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcContactUpdateInLicensesFun"();
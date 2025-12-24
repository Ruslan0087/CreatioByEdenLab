DROP TRIGGER IF EXISTS "BtcLookup1UpdateInLicensesTR" On "BtcLicenses";

CREATE OR REPLACE FUNCTION "BtcLookup1UpdateInLicensesFun"()
RETURNS TRIGGER AS
$BODY$
DECLARE
  pin text;
  email text;
BEGIN
	IF NEW."BtcLookup1Id" <> OLD."BtcLookup1Id" THEN
		pin = (select "BtcPINCode" from "Contact" where "Id" = NEW."BtcLookup1Id");
		email = (select "Email" from "Contact" where "Id" = NEW."BtcLookup1Id");
		IF pin IS NOT NULL THEN
			NEW."BtcPINactive" = pin;
		ELSE
			NEW."BtcPINactive" = '';
		END IF;
		IF email IS NOT NULL THEN
			NEW."BtcEmailActive" = email;
		ELSE
			NEW."BtcEmailActive" = '';
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcLookup1UpdateInLicensesTR"
  BEFORE UPDATE
  ON "BtcLicenses"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcLookup1UpdateInLicensesFun"();
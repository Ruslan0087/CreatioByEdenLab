DROP TRIGGER IF EXISTS "BtcContactUpdateInLeadTR" On "Lead";

CREATE OR REPLACE FUNCTION "BtcContactUpdateInLeadFun"()
RETURNS TRIGGER AS
$BODY$
DECLARE
  pin text;
  accountPin text;
  bitrixId int;
  email text;
  mobilePhone text;
  name text;
BEGIN
	IF NEW."QualifiedContactId" <> OLD."QualifiedContactId" THEN
		pin = (select "BtcPINCode" from "Contact" where "Id" = NEW."QualifiedContactId");
		bitrixId = (SELECT cast((select "BtcBitrixId" from "Contact" where "Id" = NEW."QualifiedContactId") as int));
		email = (select "Email" from "Contact" where "Id" = NEW."QualifiedContactId");
		name = (select "Name" from "Contact" where "Id" = NEW."QualifiedContactId");
		mobilePhone = (select "MobilePhone" from "Contact" where "Id" = NEW."QualifiedContactId");
		IF pin IS NOT NULL THEN
			NEW."BtcString1" = pin;
		ELSE
			NEW."BtcString1" = '';
		END IF;
		IF email IS NOT NULL THEN
			NEW."Email" = email;
		ELSE
			NEW."Email" = '';
		END IF;
		IF name IS NOT NULL THEN
			NEW."Contact" = name;
		ELSE
			NEW."Contact" = '';
		END IF;
		IF bitrixId <> 0 THEN
			NEW."BtcBitrixId" = bitrixId;
		END IF;
		IF mobilePhone IS NOT NULL THEN
			NEW."MobilePhone" = mobilePhone;
		ELSE
			NEW."MobilePhone" = '';
		END IF;
		IF (select count(*) from "Account" where "PrimaryContactId" = NEW."QualifiedContactId") > 0 THEN
			accountPin = (select "BtcPIN" from "Account" where "PrimaryContactId" = NEW."QualifiedContactId" order by "PrimaryContactId");
			IF accountPin IS NOT NULL THEN
				NEW."BtcContragentPin" = accountPin;
			ELSE
				NEW."BtcContragentPin" = '';
			END IF;
			NEW."QualifiedAccountId" = (select "Id" from "Account" where "PrimaryContactId" = NEW."QualifiedContactId" order by "PrimaryContactId");
		ELSE
			NEW."BtcContragentPin" = '';
			NEW."QualifiedAccountId" = NULL;
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcContactUpdateInLeadTR"
  BEFORE UPDATE
  ON "Lead"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcContactUpdateInLeadFun"();
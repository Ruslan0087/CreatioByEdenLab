DROP TRIGGER IF EXISTS "BtcChangeContactEmailTR" On "Contact";

CREATE OR REPLACE FUNCTION "BtcChangeContactEmailFun"()
RETURNS TRIGGER AS
$BODY$
DECLARE
  email text;
BEGIN
	IF NEW."Email" <> OLD."Email"
	THEN
		email = NEW."Email";
		IF email IS NOT NULL
		THEN
			UPDATE "BtcLicenses" SET "BtcUcdEmail" = email WHERE "BtcUcdContactId" = NEW."Id";
			UPDATE "BtcLicenses" SET "BtcEmailActive" = email WHERE "BtcLookup1Id" = NEW."Id";
			UPDATE "Lead" SET "Email" = email WHERE "QualifiedContactId" = NEW."Id";
			UPDATE "OrderProduct" SET "BtcContactEmail" = email WHERE "BtcContactId" = NEW."Id";
			UPDATE "Order" SET "BtcContactEmail" = email WHERE "ContactId" = NEW."Id";
		ELSE 
			UPDATE "BtcLicenses" SET "BtcUcdEmail" = '' WHERE "BtcUcdContactId" = NEW."Id";
			UPDATE "BtcLicenses" SET "BtcEmailActive" = '' WHERE "BtcLookup1Id" = NEW."Id";
			UPDATE "Lead" SET "Email" = '' WHERE "QualifiedContactId" = NEW."Id";
			UPDATE "OrderProduct" SET "BtcContactEmail" = '' WHERE "BtcContactId" = NEW."Id";
			UPDATE "Order" SET "BtcContactEmail" = '' WHERE "ContactId" = NEW."Id";
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcChangeContactEmailTR"
  BEFORE UPDATE
  ON "Contact"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcChangeContactEmailFun"();
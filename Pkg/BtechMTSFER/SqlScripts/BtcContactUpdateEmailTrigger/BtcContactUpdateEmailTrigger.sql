DROP TRIGGER IF EXISTS "BtcContactUpdateEmailTR" On "Contact";

CREATE OR REPLACE FUNCTION "BtcContactUpdateEmailFun"()
RETURNS TRIGGER AS
$BODY$
DECLARE
    contactComunicationId uuid;
BEGIN
	IF NEW."Email" <> OLD."Email" THEN
		IF (select count(*) from "ContactCommunication"
			where "ContactId" = NEW."Id"
			AND "CommunicationTypeId" = '3f2d0f43-eab9-4025-8a87-6936abe598fd'
			AND "Number" = NEW."Email") > 0 THEN
			contactComunicationId = (select "Id" from "ContactCommunication"
										   where "ContactId" = NEW."Id"
										   AND "CommunicationTypeId" = '3f2d0f43-eab9-4025-8a87-6936abe598fd'
										   AND "Number" = NEW."Email"
										   order by "Number");
			update "Order" set "BtcContactEmailLookId" = contactComunicationId where "ContactId" = NEW."Id";
			update "OrderProduct" set "BtcContactEmailLookId" = contactComunicationId where "BtcContactId" = NEW."Id";
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcContactUpdateEmailTR"
  BEFORE UPDATE
  ON "Contact"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcContactUpdateEmailFun"();
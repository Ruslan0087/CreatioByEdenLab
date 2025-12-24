DROP TRIGGER IF EXISTS "BtcOrderProductUpdateBtcContactEmailLookTR" On "OrderProduct";

CREATE OR REPLACE FUNCTION "BtcOrderProductUpdateBtcContactEmailLookFun"()
RETURNS TRIGGER AS
$BODY$
BEGIN
	IF NEW."BtcContactId" <> OLD."BtcContactId" THEN
		IF (select count(*) from "ContactCommunication"
			LEFT JOIN "Contact" on "Contact"."Id" = "ContactCommunication"."ContactId"
			where "ContactId" = NEW."BtcContactId"
			AND "CommunicationTypeId" = '3f2d0f43-eab9-4025-8a87-6936abe598fd'
			AND "Number" = "Contact"."Email") > 0 THEN
	   		NEW."BtcContactEmailLookId" = (select "cc"."Id" from "ContactCommunication" as "cc"
										   LEFT JOIN "Contact" as "con" on "con"."Id" = "cc"."ContactId"
										   where "ContactId" = NEW."BtcContactId"
										   AND "CommunicationTypeId" = '3f2d0f43-eab9-4025-8a87-6936abe598fd'
										   AND "Number" = "con"."Email"
										   order by "Number");
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcOrderProductUpdateBtcContactEmailLookTR"
  BEFORE UPDATE
  ON "OrderProduct"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcOrderProductUpdateBtcContactEmailLookFun"();
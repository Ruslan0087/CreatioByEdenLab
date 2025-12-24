DROP TRIGGER IF EXISTS "BtcContactEmailLookUpdateInOrderTR" On "Order";

CREATE OR REPLACE FUNCTION "BtcContactEmailLookUpdateInOrderFun"()
RETURNS TRIGGER AS
$BODY$
BEGIN
	IF NEW."ContactId" <> OLD."ContactId" THEN
		IF (select count(*) from "ContactCommunication"
			LEFT JOIN "Contact" on "Contact"."Id" = "ContactCommunication"."ContactId"
			where "ContactId" = NEW."ContactId"
			AND "CommunicationTypeId" = '3f2d0f43-eab9-4025-8a87-6936abe598fd'
			AND "Number" = "Contact"."Email") > 0 THEN
	   		NEW."BtcContactEmailLookId" = (select "cc"."Id" from "ContactCommunication" as "cc"
										   LEFT JOIN "Contact" as "con" on "con"."Id" = "cc"."ContactId"
										   where "ContactId" = NEW."ContactId"
										   AND "CommunicationTypeId" = '3f2d0f43-eab9-4025-8a87-6936abe598fd'
										   AND "Number" = "con"."Email"
										   order by "Number");
		END IF;
	END IF;
	RETURN NEW;
END;
$BODY$ LANGUAGE plpgsql VOLATILE;

CREATE TRIGGER "BtcContactEmailLookUpdateInOrderTR"
  BEFORE UPDATE
  ON "Order"
  FOR EACH ROW
  EXECUTE PROCEDURE "BtcContactEmailLookUpdateInOrderFun"();
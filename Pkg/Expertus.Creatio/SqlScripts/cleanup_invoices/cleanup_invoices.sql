-- Deleting not used columns for InvoiceProduct
alter table "InvoiceProduct" drop column if exists "BtcNumber";
alter table "InvoiceProduct" drop column if exists "BtcFullName";
alter table "InvoiceProduct" drop column if exists "BtcAmountWithoutDiscount";
alter table "InvoiceProduct" drop column if exists "BtcManualDiscount";
alter table "InvoiceProduct" drop column if exists "BtcVATId";
alter table "InvoiceProduct" drop column if exists "BtcAction";
alter table "InvoiceProduct" drop column if exists "BtcLotId";
alter table "InvoiceProduct" drop column if exists "BtcSpecialIssue";
alter table "InvoiceProduct" drop column if exists "BtcAccessCode";
alter table "InvoiceProduct" drop column if exists "BtcRowKey";
alter table "InvoiceProduct" drop column if exists "BtcRowId";
alter table "InvoiceProduct" drop column if exists "BtcUKD";

-- Deleting not used columns for Invoice
alter table "Invoice" drop column if exists "BtcInvoiceKindId";
alter table "Invoice" drop column if exists "BtcInvoiceTypeId";
alter table "Invoice" drop column if exists "BtcWarranty";
alter table "Invoice" drop column if exists "BtcVATSum";
alter table "Invoice" drop column if exists "BtcShipped";
alter table "Invoice" drop column if exists "BtcBalanceFromShipment";
alter table "Invoice" drop column if exists "BtcWarrantyPayment";
alter table "Invoice" drop column if exists "BtcDateOfPayment";
alter table "Invoice" drop column if exists "BtcBadDebts";
alter table "Invoice" drop column if exists "BtcReasonsDebtId";
alter table "Invoice" drop column if exists "BtcContractInParts";
alter table "Invoice" drop column if exists "BtcQuarterly";
alter table "Invoice" drop column if exists "BtcAccountPackageId";
alter table "Invoice" drop column if exists "BtcAccountContractTypeDelId";
alter table "Invoice" drop column if exists "BtcAccountContractTypeId";
alter table "Invoice" drop column if exists "BtcInvoiceOriginal";


drop table if exists "SysBtcInvoiceKindLcz";
drop table if exists "BtcInvoiceKind";

drop table if exists "SysBtcInvoiceTypeLcz";
drop table if exists "BtcInvoiceType";

drop table if exists "SysBtcInvoicRealizationLcz";
drop table if exists "SysBtcInvoicRealizationRight";
drop table if exists "BtcInvoicRealization";

-- Deleting not used entity BtcReceiptInvoice
delete from "SysModuleEdit" where "Id" = '3009e6d7-1482-4d8a-a29a-f94ba28df01b';
delete from "SysModuleEntity" where "Id" = '72ff91f1-12e4-45d6-bc32-0ff285ae5829';

delete from "SysModuleEdit" where "Id" = '56efaa2a-2639-4435-bffa-df7f9c989957';
delete from "SysModuleEntity" where "Id" = 'ebd65ddc-0c61-48eb-80a4-684c6da6431e';

drop table if exists "BtcReceiptInvoice";

alter table "Invoice" drop column if exists "BtcDebtPayment";
alter table "Invoice" drop column if exists "BtcBuyerSupplierDocumentId";
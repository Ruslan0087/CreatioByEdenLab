-- Product
alter table "Product" drop column if exists "BtcPresentPrice";
alter table "Product" drop column if exists "BtcVolume";
alter table "Product" drop column if exists "BtcLength";
alter table "Product" drop column if exists "BtcWeight";
alter table "Product" drop column if exists "BtcWidth";
alter table "Product" drop column if exists "BtcHeight";

-- ProductPrice
alter table "ProductPrice" drop column if exists "BtcPriceDate1";
alter table "ProductPrice" drop column if exists "BtcPriceDate2";
alter table "ProductPrice" drop column if exists "BtcPriceDiscount";
alter table "ProductPrice" drop column if exists "BtcPriceDiscountPercent";
alter table "ProductPrice" drop column if exists "BtcPriceIntervalId";
alter table "ProductPrice" drop column if exists "BtcPriceMagrin";
alter table "ProductPrice" drop column if exists "BtcPriceMagrinPercent";
alter table "ProductPrice" drop column if exists "BtcPricePDVId";
alter table "ProductPrice" drop column if exists "BtcPricePDVSumma";
alter table "ProductPrice" drop column if exists "BtcPriceWithPDV";

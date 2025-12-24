-- Deleting unused BtcSubscription section
delete from "SysModuleInWorkplace" where "SysModuleId" = 'b5e51e97-c37c-44bf-810d-3ca5c44a047d';
delete from "SysModuleEdit" where "Id" = '3478efdb-07a0-455e-88bb-6004f8e5dfe7';
delete from "SysModule" where "Id" = 'b5e51e97-c37c-44bf-810d-3ca5c44a047d';
delete from "SysModuleEntity" where "Id" = 'dd646268-bf49-407c-a241-b6aa3be38842';

drop table if exists "BtcSubscriptionFile";

drop table if exists "SysBtcSubscriptionInFolderRight";
drop table if exists "BtcSubscriptionInFolder";

drop table if exists "SysBtcSubscriptionFolderLcz";
drop table if exists "SysBtcSubscriptionFolderRight";
drop table if exists "BtcSubscriptionFolder";

drop table if exists "SysBtcSubscriptionInTagRight";
drop table if exists "BtcSubscriptionInTag";

drop table if exists "SysBtcSubscriptionTagRight";
drop table if exists "BtcSubscriptionTag";

drop table if exists "BtcSubscription";

drop table if exists "SysBtcActivationStatusLookLcz";
drop table if exists "BtcActivationStatusLook";

drop table if exists "SysBtcPresentsLookupLcz";
drop table if exists "BtcPresentsLookup";

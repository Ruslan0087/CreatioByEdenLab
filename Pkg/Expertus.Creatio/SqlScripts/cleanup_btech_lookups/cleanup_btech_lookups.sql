alter table "Product" drop column if exists "BtcPublishGroupId";
drop table if exists "SysBtcPublishGroupLookLcz";
drop table if exists "BtcPublishGroupLook";

alter table "Product" drop column if exists "BtcProductVersionId";
drop table if exists "SysBtcProductVersionLookLcz";
drop table if exists "BtcProductVersionLook";

drop table if exists "SysBtcProductActionTermLookupLcz";
drop table if exists "BtcProductActionTermLookup";

drop table if exists "SysBtcNomenclatureDirectionLcz";
drop table if exists "BtcNomenclatureDirection";

alter table "Account" drop column if exists "BtcContragentTypeId";
drop table if exists "SysBtcBtcContragentTypeLookupLcz";
drop table if exists "BtcBtcContragentTypeLookup";

drop table if exists "SysBtcLeadCampaignLookupLcz";
drop table if exists "BtcLeadCampaignLookup";

alter table "Contact" drop column if exists "BtcContactGroupUserId";
delete from "SysDetail" where "Id" = 'a4e82167-8845-45b9-94e8-3cb368fb7f5e';
delete from "SysModuleEdit" where "Id" = 'cb8e9e10-10fc-4a79-8929-712844dc5ec2';
delete from "SysModuleEntity" where "Id" = 'c69fb28e-7477-4d25-9a0a-5548cadd227b';
drop table if exists "SysBtcLotUserGroupsRight";
drop table if exists "BtcLotUserGroups";

-- BtcScoringEventPage
delete from "SysModuleEdit" where "Id" = '4e15da1e-7b3f-4ef2-8184-7510828ded37';
delete from "SysModuleEntity" where "Id" = '000af3a5-279d-4add-a407-889170c6480c';

-- BtcProductScoringConditionsDetailPage
delete from "SysModuleEdit" where "Id" = '2d7e8bea-f82c-4a08-8b06-b8b248d5d382';
delete from "SysModuleEntity" where "Id" = '8c3ce931-911b-4e48-8274-608c168bb07f';

-- BtcPositionScoringConditionsDetailPage
delete from "SysModuleEdit" where "Id" = '989ff3a8-3adf-4aae-8462-802062521309';
delete from "SysModuleEntity" where "Id" = '61ab6e7e-fe8e-43d4-965b-d341f0c22afb';

-- BtcVwPlannedActivitiesPage
delete from "SysModuleEdit" where "Id" = '2d47b58d-a232-4c3f-8c43-7c3c97a66c20';
delete from "SysDetail" where "Id" = 'f125806a-77c5-4190-beb3-c48f00e99afa';

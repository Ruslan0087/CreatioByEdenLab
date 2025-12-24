delete from "SysModuleInWorkplace" where "SysModuleId" = '525afcea-4bdc-4fce-bd92-3a4a6c498ae6';
delete from "SysModule" where "Id" = '525afcea-4bdc-4fce-bd92-3a4a6c498ae6';
delete from "SysModuleEdit" where "SysModuleEntityId" = '74c2accf-4fa3-4613-a336-e2f2c75c26d0';
delete from "SysModuleEntity" where "Id" = '74c2accf-4fa3-4613-a336-e2f2c75c26d0';

drop table if exists "SysBtcprioritiesInFolderRight";
drop table if exists "BtcprioritiesInFolder";

drop table if exists "SysBtcprioritiesInTagRight";
drop table if exists "BtcprioritiesInTag";

drop table if exists "SysBtcprioritiesFolderLcz";
drop table if exists "SysBtcprioritiesFolderRight";
drop table if exists "BtcprioritiesFolder";

drop table if exists "SysBtcprioritiesTagRight";
drop table if exists "BtcprioritiesTag";

drop table if exists "BtcprioritiesFile";

delete from "SysDetail" where "Id" = 'd3c04035-cd1b-4a63-84d7-21507299d038';
delete from "SysDetail" where "Id" = 'e056191b-91df-42c2-89c6-cac3cee24f39';
delete from "SysDetail" where "Id" = '09b9a9fb-628e-4d82-b016-af2c6364e7c6';

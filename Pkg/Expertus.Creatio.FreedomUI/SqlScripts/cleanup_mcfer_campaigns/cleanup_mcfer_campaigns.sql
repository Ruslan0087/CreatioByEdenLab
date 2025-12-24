update "SysModuleInWorkplace" set "SysModuleId" = '0bcb66aa-2a6c-4e4d-a49a-caf7c3fde9f4' where "SysModuleId" = '8c0c21bd-941f-497a-89e9-1ee71b98811d';

delete from "SysModuleEdit" where "Id" = 'b83a315b-a668-4b89-907e-7fd5ca8fa800';
delete from "SysDashboard" where "SectionId" = '8c0c21bd-941f-497a-89e9-1ee71b98811d';
delete from "SysModule" where "Id" = '8c0c21bd-941f-497a-89e9-1ee71b98811d';
delete from "SysModuleEntity" where "Id" = '9649567d-b8e5-43af-ae63-5c4f5bba9246';

-- BtcProductsInCampania
delete from "SysDetail" where "Id" = '9091632e-3127-4c59-aa96-9b7ee8574dda';
delete from "SysModuleEdit" where "Id" = '7eb4d1a1-6484-4c1d-864e-fbbc8f4b29e8';
delete from "SysModuleEntity" where "Id" = '488d0e55-d3a4-4304-98f6-8bcc0a6740ad';

-- BtcCampaniaEventsDetail
delete from "SysDetail" where "Id" = '004d35e3-614e-41d3-b2bf-d558fcddb20f';
delete from "SysModuleEdit" where "Id" = '866c353c-8521-46db-a3cf-d3b0b857efb2';
delete from "SysModuleEntity" where "Id" = '6f916638-63f2-4722-91de-082cbfb113c9';

-- BtcPrescriptInCampania
delete from "SysDetail" where "Id" = 'e3bd4313-f1a3-4ff7-bd20-3436e7b3212c';
delete from "SysModuleEdit" where "Id" = '6ac725d6-b8ff-4293-a025-81a825c591da';
delete from "SysModuleEntity" where "Id" = '4efc5ee0-c0f5-4a40-9d4d-cbfad68c8ab1';

-- BtcManagerGroupsInCampaniaDetail
delete from "SysDetail" where "Id" = '95d5c41b-7533-477a-bce2-d9bf8261596a';
delete from "SysModuleEdit" where "Id" = '50518d53-24fa-45e7-a1b4-b69e69174e0e';
delete from "SysModuleEntity" where "Id" = '750fda42-962b-4ac5-abea-4215d044a00b';

-- BtcManagersInCampania
delete from "SysDetail" where "Id" = '9a75cd67-43b7-4d03-8c18-4ac17ca00008';
delete from "SysModuleEdit" where "Id" = 'c8e5745c-a2a6-4a2f-bea8-13f3fc7f862b';
delete from "SysModuleEntity" where "Id" = '86a51746-191d-482e-bd77-e0cf8e4d8814';

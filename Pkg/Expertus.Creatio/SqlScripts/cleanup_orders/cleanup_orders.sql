drop table if exists "SysBtcContactPersonsAccountRight";
drop table if exists "BtcContactPersonsAccount";

delete from "SysDetail" where "Id" = 'ec10141e-0593-4940-b14d-e641050d8180';
delete from "SysModuleEdit" where "Id" = '528fafd6-a950-4842-8a52-52e0eb7057a3';
delete from "SysModuleEntity" where "Id" = '2b36903e-8662-48ed-8292-b021843e15be';

alter table "Order" drop column if exists "BtcConsigneeId";

-- OrderVisa
delete from "SysModuleEdit" where "Id" = '4ee72b03-4ddd-4214-9f4b-82be4dae8c9c';
delete from "SysModuleEntity" where "Id" = '74e329cd-c919-4266-8d01-99f20bbeb16f';

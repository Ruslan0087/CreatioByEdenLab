-- BtcLotOrganization
delete from "SysDetail" where "Id" = '0669ba1e-c16d-44af-9351-21ef28b36115';
delete from "SysModuleEdit" where "Id" = 'f2095afb-9bb8-4385-a389-0eab811fb2da';
delete from "SysModuleEntity" where "Id" = 'b5c6ebe4-6063-4f3a-a426-59101ec850e9';

update "SysModuleInWorkplace" set "SysModuleId" = '8c2366a3-5963-4ba3-bb03-0028ca1cbfd9' where "SysModuleId" = '42680174-2515-4904-8956-b913e4bab320';

-- BtcLot
delete from "SysModuleEdit" where "Id" = '8e7ce741-8a90-4850-9b64-5b347243fd51';
update "SysModule" set "Image32Id" = null where "Id" = '42680174-2515-4904-8956-b913e4bab320';
delete from "SysModule" where "Id" = '42680174-2515-4904-8956-b913e4bab320';
delete from "SysModuleEntity" where "Id" = '2524ba71-84e1-45ac-9afd-5aced7aba646';

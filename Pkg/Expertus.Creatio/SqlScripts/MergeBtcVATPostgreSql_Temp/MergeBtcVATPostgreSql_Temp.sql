--20%
update "Product"
set "BtcVATId" = '4dd19abd-885f-4f3d-96bd-41fa5299d727' -- 20%
where "BtcVATId" in ('204deef3-9a61-4049-8afd-5389880b7c74', '70ecba68-b8b4-425e-81f5-bf7d3fadf8b9');

update "OrderProduct"
set "BtcVATId" = '4dd19abd-885f-4f3d-96bd-41fa5299d727' -- 20%
where "BtcVATId" in ('204deef3-9a61-4049-8afd-5389880b7c74', '70ecba68-b8b4-425e-81f5-bf7d3fadf8b9');

update "BtcNomenclatureGroup"
set "BtcVATRateId" = '4dd19abd-885f-4f3d-96bd-41fa5299d727' -- 20%
where "BtcVATRateId" in ('204deef3-9a61-4049-8afd-5389880b7c74', '70ecba68-b8b4-425e-81f5-bf7d3fadf8b9');

update "BtcMainDial"
set "BtcPDVId" = '4dd19abd-885f-4f3d-96bd-41fa5299d727' -- 20%
where "BtcPDVId" in ('204deef3-9a61-4049-8afd-5389880b7c74', '70ecba68-b8b4-425e-81f5-bf7d3fadf8b9');

--Не ПДВ
update "Product"
set "BtcVATId" = '2d8e2b83-edf2-4f4b-b130-4851a42b483a' --Не ПДВ
where "BtcVATId" = '82e5065c-715b-4f22-80ea-aabb065821c0';

update "OrderProduct"
set "BtcVATId" = '2d8e2b83-edf2-4f4b-b130-4851a42b483a' --Не ПДВ
where "BtcVATId" = '82e5065c-715b-4f22-80ea-aabb065821c0';

update "BtcNomenclatureGroup"
set "BtcVATRateId" = '2d8e2b83-edf2-4f4b-b130-4851a42b483a' --Не ПДВ
where "BtcVATRateId" = '82e5065c-715b-4f22-80ea-aabb065821c0';

update "BtcMainDial"
set "BtcPDVId" = '2d8e2b83-edf2-4f4b-b130-4851a42b483a' --Не ПДВ
where "BtcPDVId" = '82e5065c-715b-4f22-80ea-aabb065821c0';

--0%
update "Product"
set "BtcVATId" = 'b598a8a1-0010-4874-b20f-b077550c9d00' --0%
where "BtcVATId" = '7b3cb807-5ac0-425f-a71d-583520c11c20';

update "OrderProduct"
set "BtcVATId" = 'b598a8a1-0010-4874-b20f-b077550c9d00' --0%
where "BtcVATId" = '7b3cb807-5ac0-425f-a71d-583520c11c20';

update "BtcNomenclatureGroup"
set "BtcVATRateId" = 'b598a8a1-0010-4874-b20f-b077550c9d00' --0%
where "BtcVATRateId" = '7b3cb807-5ac0-425f-a71d-583520c11c20';

update "BtcMainDial"
set "BtcPDVId" = 'b598a8a1-0010-4874-b20f-b077550c9d00' --0%
where "BtcPDVId" = '7b3cb807-5ac0-425f-a71d-583520c11c20';

delete from "BtcVAT" where "Id" in (
	'204deef3-9a61-4049-8afd-5389880b7c74', --0.2 (Було прив"язано до пакету)
	'70ecba68-b8b4-425e-81f5-bf7d3fadf8b9', -- 20 (Було прив"язано до пакету)
	'7b3cb807-5ac0-425f-a71d-583520c11c20',  --0% (Створено на препроді),
	'82e5065c-715b-4f22-80ea-aabb065821c0' --Не ПДВ (Створено на препроді)
);

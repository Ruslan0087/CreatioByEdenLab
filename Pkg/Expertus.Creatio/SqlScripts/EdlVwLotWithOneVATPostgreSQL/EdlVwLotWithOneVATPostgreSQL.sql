DROP VIEW IF EXISTS "EdlVwLotWithOneVAT";
CREATE VIEW "EdlVwLotWithOneVAT"
AS
SELECT DISTINCT LOT."Id" AS "Id",
    LOT."Id" AS "LotId"
FROM "BtcLot" AS LOT
JOIN "BtcMainDial" AS PRODINLOT ON PRODINLOT."BtcLotVNaboreId" = LOT."Id"
WHERE NOT EXISTS (
    SELECT 1
    FROM "BtcMainDial" AS PRODINLOT2
    WHERE PRODINLOT2."BtcLotVNaboreId" = LOT."Id"
    GROUP BY PRODINLOT2."BtcLotVNaboreId"
    HAVING COUNT(DISTINCT CASE 
                            WHEN EXISTS (
                                SELECT NULL
                                FROM "Product" AS PRODUCT
                                WHERE PRODUCT."Id" = PRODINLOT2."BtcNomenclatureId"
                                AND PRODUCT."BtcProductTypeId" = '2ab8536b-775f-4729-9757-233bc77a5fe3' -- Подарунок
                            )
                            THEN NULL
                            ELSE PRODINLOT2."BtcPDVId"
                        END) > 1
);
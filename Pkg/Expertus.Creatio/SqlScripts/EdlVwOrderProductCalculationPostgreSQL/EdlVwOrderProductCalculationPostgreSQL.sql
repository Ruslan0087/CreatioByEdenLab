DROP VIEW IF EXISTS "EdlVwOrderProductCalculation";
CREATE VIEW "EdlVwOrderProductCalculation"
AS
WITH Calculations AS (
    SELECT
        op."ProductId" AS "Id",
        op."ProductId" AS "ProductId",
        COUNT(op."OrderId") AS "ProductsCountInOrder",
        op."OrderId" AS "OrderId",
        ROUND(SUM(op."Amount") / 1.2 / 1.19, 2) AS "Amount",
        ROUND(SUM(op."Amount") / 1.2 / 1.19 * 0.19, 2) AS "RentabilityAmount",
        ROUND(SUM(op."TaxAmount"), 2) AS "TotalTaxAmount"
    FROM "OrderProduct" AS op
    INNER JOIN "Product" AS pr
    ON pr."Id" = op."ProductId"
    GROUP BY op."ProductId", pr."Name", op."OrderId"
)
SELECT
    "Id",
    "ProductId",
    "ProductsCountInOrder",
    "OrderId",
    "Amount",
    "RentabilityAmount",
    "TotalTaxAmount",
    ROUND("Amount" + "RentabilityAmount" + "TotalTaxAmount", 2) AS "TotalAmount"
FROM Calculations;

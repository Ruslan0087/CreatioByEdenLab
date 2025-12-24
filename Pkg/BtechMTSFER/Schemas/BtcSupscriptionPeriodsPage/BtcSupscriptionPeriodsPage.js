define("BtcSupscriptionPeriodsPage", [], function() {
  return {
    entitySchemaName: "BtcSupscriptionPeriods",

    details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcSubscriptionPeriod",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      }
    ]/**SCHEMA_DIFF*/
  };
});

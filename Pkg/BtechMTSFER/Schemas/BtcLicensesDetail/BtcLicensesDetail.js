define("BtcLicensesDetail", [], function() {
  return {
    entitySchemaName: "BtcLicenses",

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "remove",
        name: "AddRecordButton"
      }
    ]/**SCHEMA_DIFF*/
  };
});

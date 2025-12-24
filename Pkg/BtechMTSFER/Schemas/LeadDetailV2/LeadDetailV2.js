define("LeadDetailV2", [], function() {
  return {
    entitySchemaName: "Lead",

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "remove",
        name: "AddRecordButton"
      }
    ]/**SCHEMA_DIFF*/
  };
});

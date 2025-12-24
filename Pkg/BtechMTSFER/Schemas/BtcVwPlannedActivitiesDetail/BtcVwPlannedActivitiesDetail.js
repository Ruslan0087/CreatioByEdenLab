define("BtcVwPlannedActivitiesDetail", [], function() {
  return {
    entitySchemaName: "BtcVwPlannedActivities",

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "remove",
        name: "AddRecordButton"
      }
    ]/**SCHEMA_DIFF*/,

    methods: {
      editRecord: Terrasoft.emptyFn
    }
  };
});

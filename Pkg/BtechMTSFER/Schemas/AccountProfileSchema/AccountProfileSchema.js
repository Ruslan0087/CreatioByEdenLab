define("AccountProfileSchema", ["CommunicationOptionsMixin"],
  function() {
    return {
      entitySchemaName: "Account",

      diff: /**SCHEMA_DIFF*/[
        {
          operation: "remove",
          name: "Owner"
        }
      ]/**SCHEMA_DIFF*/
    };
  }
);

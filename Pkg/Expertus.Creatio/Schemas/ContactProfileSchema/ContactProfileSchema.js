define("ContactProfileSchema", [],
  function() {
    return {
      entitySchemaName: "Contact",
      methods: {},
      diff: /**SCHEMA_DIFF*/[
        {
          operation: "insert",
          name: "EdlIsMobilePhoneVerified",
          parentName: "ProfileContentContainer",
          propertyName: "items",
          values: {
            bindTo: "EdlIsMobilePhoneVerified",
            enabled: false,
            layout: {
              column: 4,
              row: 5,
              colSpan: 20
            }
          }
        }
      ]/**SCHEMA_DIFF*/
    };
  }
);

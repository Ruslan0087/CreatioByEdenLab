define("EmailPageV2", [], function() {
  return {
    entitySchemaName: "Activity",

    details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcLicenses: {
        "59d21a62-bf4d-4a84-b074-515b2721c95a": {
          uId: "59d21a62-bf4d-4a84-b074-515b2721c95a",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "Type"
              },
              rightExpression: {
                type: 0,
                value: "e2831dec-cfc0-df11-b00f-001d60e938c6",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Owner: {
        "4a5519ab-61d7-4620-9f2e-93de0c127826": {
          uId: "4a5519ab-61d7-4620-9f2e-93de0c127826",
          enabled: true,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "Author"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "Type"
              },
              rightExpression: {
                type: 0,
                value: "e2831dec-cfc0-df11-b00f-001d60e938c6",
                dataValueType: 10
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcIsArchival",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      }
    ]/**SCHEMA_DIFF*/
  };
});

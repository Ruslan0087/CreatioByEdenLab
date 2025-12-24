define("BtcManagersSupportGroupsPage", [], function() {
  return {
    entitySchemaName: "BtcManagersSupportGroups",

    details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcBtcSupportGroupsContact: {
        "99f1be8e-8bb6-430a-9bee-6fdc34205d05": {
          uId: "99f1be8e-8bb6-430a-9bee-6fdc34205d05",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 1,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcBtcSupportGroupsContact",
                attributePath: "BtcName"
              }
            }
          ]
        }
      },
      BtcContact: {
        "d862ef52-29bd-4e72-a6d8-5e04054238ff": {
          uId: "d862ef52-29bd-4e72-a6d8-5e04054238ff",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Type",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "60733efc-f36b-1410-a883-16d83cab0980",
          dataValueType: 10
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcContact",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcBtcSupportGroupsContact",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          },
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      }
    ]/**SCHEMA_DIFF*/
  };
});

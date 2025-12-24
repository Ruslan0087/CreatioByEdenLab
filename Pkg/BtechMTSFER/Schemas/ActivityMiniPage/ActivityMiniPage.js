define("ActivityMiniPage", [], function() {
  return {
    entitySchemaName: "Activity",

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "HeaderContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 0
          }
        }
      },
      {
        operation: "merge",
        name: "TitleInAddMode",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 1
          }
        }
      },
      {
        operation: "merge",
        name: "ActivityGeneralInfoContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 2
          }
        }
      },
      {
        operation: "merge",
        name: "EditGeneralInfoContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 3
          }
        }
      },
      {
        operation: "merge",
        name: "ResultInfoContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 4
          }
        }
      },
      {
        operation: "merge",
        name: "ResultsContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 5
          }
        }
      },
      {
        operation: "merge",
        name: "OwnerRole",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 10
          }
        }
      },
      {
        operation: "merge",
        name: "Owner",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 11
          }
        }
      },
      {
        operation: "merge",
        name: "CommunicationsContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 12
          }
        }
      },
      {
        operation: "merge",
        name: "StatusButtonContainer",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 13
          }
        }
      }
    ]/**SCHEMA_DIFF*/
  };
});

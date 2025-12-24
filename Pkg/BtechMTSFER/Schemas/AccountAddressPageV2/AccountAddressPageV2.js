define("AccountAddressPageV2", [], function() {
  return {
    entitySchemaName: "AccountAddress",

    details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "AddressType",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          enabled: true
        }
      },
      {
        operation: "move",
        name: "AddressType",
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "Primary",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          }
        }
      },
      {
        operation: "move",
        name: "Primary",
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "Country",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1
          }
        }
      },
      {
        operation: "insert",
        name: "BtcCountryToStr",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "Region",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2
          }
        }
      },
      {
        operation: "remove",
        name: "Region",
        properties: ["tip"]
      },
      {
        operation: "insert",
        name: "BtcRegionToStr",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "City",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3
          }
        }
      },
      {
        operation: "remove",
        name: "City",
        properties: ["tip"]
      },
      {
        operation: "insert",
        name: "BtcCityToStr",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcStreet",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcHouse",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4,
            layoutName: "Header"
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "merge",
        name: "Address",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5
          }
        }
      },
      {
        operation: "merge",
        name: "Zip",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 5
          }
        }
      },
      {
        operation: "move",
        name: "Zip",
        parentName: "Header",
        propertyName: "items",
        index: 11
      }
    ]/**SCHEMA_DIFF*/
  };
});

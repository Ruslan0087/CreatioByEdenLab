define("BtcPrescriptInCampaniaPage", [], function() {
  return {
    entitySchemaName: "BtcPrescriptInCampania",
    attributes: {
      BtcPrescript: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        lookupListConfig: {
          filter: function() {
            let filterMain = this.Terrasoft.createFilterGroup();
            filterMain.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;

            let filterGroup = this.Terrasoft.createFilterGroup();
            filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.OR;
            let filter1 = this.Terrasoft.createColumnFilterWithParameter(
              this.Terrasoft.ComparisonType.EQUAL, "BtcPriceType", "656a1c6b-1bb4-48c0-b3ae-487f18a9e74f");
            let filter2 = this.Terrasoft.createColumnFilterWithParameter(
              this.Terrasoft.ComparisonType.EQUAL, "BtcPriceType", "3acf670e-99bc-465a-bd18-0e5472160ebe");
            filterGroup.addItem(filter1);
            filterGroup.addItem(filter2);

            let filter3 = this.Terrasoft.createColumnFilterWithParameter(
              this.Terrasoft.ComparisonType.EQUAL, "BtcOrderStage", "095b5063-1ffd-4118-a860-a2c35739fb79");

            filterMain.addItem(filterGroup);
            filterMain.addItem(filter3);
            return filterMain;
          }
        }
      }

    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcBtcMcferCampaign",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 0
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcPrescript",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 7,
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

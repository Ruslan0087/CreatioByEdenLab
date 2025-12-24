define("BtcMainDialPage", [], function() {
  return {
    entitySchemaName: "BtcMainDial",

    attributes: {
      BtcNomenclature: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        dependencies: [
          {
            columns: ["BtcNomenclature"],
            methodName: "btcOnNomenclatureChanged"
          }
        ],
        lookupListConfig: {
          columns: ["BtcVAT", "Category", "BtcVAT.BtcVATValue", "BtcLeadProduct.Code"],
          filter: function() {
            let filterGroup = this.Terrasoft.createFilterGroup();
            let filter = this.Terrasoft.createColumnFilterWithParameter(
              this.Terrasoft.ComparisonType.EQUAL, "Category", "ad0fecfd-3b90-45c4-a9ac-4af5e6bbd3f2");
            filterGroup.addItem(filter);
            filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;
            return filterGroup;
          }
        }
      },
      BtcLotVNabore: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        dependencies: [
          {
            columns: ["BtcLotVNabore"],
            methodName: "btcBtcLotVNaboreChanged"
          }
        ],
        lookupListConfig: {
          columns: ["BtcPriceList", "BtcLotNakaz.BtcOrderStage"]
        }
      },
      BtcPDV: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        dependencies: [
          {
            columns: ["BtcPDV"],
            methodName: "btcOnPDVChanged"
          }
        ],
        lookupListConfig: {
          columns: ["BtcVATValue"]
        }
      },
      BtcOldPrice: {
        dependencies: [
          {
            columns: ["BtcOldPrice"],
            methodName: "btcOnOldPriceChanged"
          }
        ]
      },
      BtcPriceWithPDV: {
        dependencies: [
          {
            columns: ["BtcPriceWithPDV"],
            methodName: "btcPriceWithPDVChanged"
          }
        ]
      },
      BtcDiscountPercentage: {
        dependencies: [
          {
            columns: ["BtcDiscountPercentage"],
            methodName: "btcOnDiscountPercentageChanged"
          }
        ]
      },
      BtcDiscountSum: {
        dependencies: [
          {
            columns: ["BtcDiscountSum"],
            methodName: "btcOnDiscountSumChanged"
          }
        ]
      },
      BtcNacinca1: {
        dependencies: [
          {
            columns: ["BtcNacinca1"],
            methodName: "btcOnNacinca1Changed"
          }
        ]
      },
      BtcNacinca2: {
        dependencies: [
          {
            columns: ["BtcNacinca2"],
            methodName: "btcOnNacinca2Changed"
          }
        ]
      },
      BtcPeriod: {
        dependencies: [
          {
            columns: ["BtcPeriod"],
            methodName: "btcOnPeriodChanged"
          }
        ]
      },
      BtcPeriodPlus: {
        dependencies: [
          {
            columns: ["BtcPeriodPlus"],
            methodName: "btcOnPeriodChanged"
          }
        ]
      }
    },

    messages: {
      BtcMTSFERLotReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcLotUnit: {
        "e08108fc-1979-4f03-abad-de5840fae340": {
          uId: "e08108fc-1979-4f03-abad-de5840fae340",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcNomenclature",
              attributePath: "Unit"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcNomenclature"
              }
            }
          ]
        }
      },
      BtcPrescript: {
        "d19a97b3-55b0-44ea-9286-1a8712e607ef": {
          uId: "d19a97b3-55b0-44ea-9286-1a8712e607ef",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLotVNabore",
              attributePath: "BtcLotNakaz"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "CreatedOn"
              }
            }
          ]
        }
      },
      BtcLotSum: {
        "80fda771-bd7b-4366-a2ac-68e650ffbd77": {
          uId: "80fda771-bd7b-4366-a2ac-68e650ffbd77",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLotVNabore",
              attributePath: "BtcLotSum"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcNomenclature"
              }
            }
          ]
        }
      },
      BtcCoolShop: {
        "cbf7c8c0-af21-445a-8f8a-840f2fa25e47": {
          uId: "cbf7c8c0-af21-445a-8f8a-840f2fa25e47",
          enabled: true,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLotVNabore",
              attributePath: "BtcCoolShop"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcCoolShop"
              }
            }
          ]
        }
      },
      BtcComplectType: {
        "fa52b635-5cb1-442c-af0f-3713d7ca3b69": {
          uId: "fa52b635-5cb1-442c-af0f-3713d7ca3b69",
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
                attribute: "BtcLotVNabore",
                attributePath: "BtcSet"
              },
              rightExpression: {
                type: 0,
                value: true,
                dataValueType: 12
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,
    methods: {
      onEntityInitialized: function() {
        this.callParent(arguments);
        if (this.get("BtcLotVNabore")?.BtcLotNakaz?.BtcOrderStage?.value === "d1f5c2b3-31a0-4c51-8eb4-6a9d056f18f7") {
          this.set("IsModelItemsEnabled", false);
        } else {
          this.set("IsModelItemsEnabled", true);
        }
      },

      onSaved: function() {
        this.callParent(arguments);
        this.sandbox.publish("BtcMTSFERLotReload", { userId: Terrasoft.SysValue.CURRENT_USER.value });
      },

      btcPriceWithPDVChanged: function() {
        let BtcPriceWithPDV = this.get("BtcPriceWithPDV");
        if (BtcPriceWithPDV < 0) {
          this.set("BtcPriceWithPDV", 0);
        }
      },

      btcOnNomenclatureChanged: function() {
        let BtcNomenclature = this.get("BtcNomenclature");
        this.set("BtcOldPrice", 0);
        this.set("BtcNacinca1", 0);
        this.set("BtcDiscountPercentage", 0);
        if (BtcNomenclature) {
          let btcOldPrice = this.get("BtcOldPrice");
          let btcVAT = BtcNomenclature.BtcVAT;
          let VATValue = BtcNomenclature["BtcVAT.BtcVATValue"];
          this.set("BtcPDV", btcVAT);
          let btcDiscountSum = this.get("BtcDiscountSum");
          let btcNacinca2 = this.get("BtcNacinca2");
          if (btcDiscountSum && btcNacinca2 || btcDiscountSum >= 0 && btcNacinca2 >= 0) {
            if (VATValue) {
              let btcPriceWithPDV = btcOldPrice - btcDiscountSum + btcNacinca2;
              let btcSumPDV = (btcPriceWithPDV * VATValue) / (100 + VATValue);
              this.set("BtcSumPDV", btcSumPDV);
              if (btcPriceWithPDV >= 0) {
                this.set("BtcPriceWithPDV", Math.round(btcPriceWithPDV));
              } else {
                this.set("BtcPriceWithPDV", 0);
              }
            }
            let btcCode = BtcNomenclature["BtcLeadProduct.Code"];
            let btcPriceList = this.get("BtcLotVNabore").BtcPriceList;
            this.set("BtcComponentAccessCode", `${btcCode};${btcPriceList}`);
          }
        } else {
          this.set("BtcPDV", null);
          this.set("BtcSumPDV", 0);
          this.set("BtcPriceWithPDV", 0);
        }
      },

      btcBtcLotVNaboreChanged: function() {
        let BtcNomenclature = this.get("BtcNomenclature");
        let btcCode = BtcNomenclature["BtcLeadProduct.Code"];
        let btcPriceList = this.get("BtcLotVNabore").BtcPriceList;
        this.set("BtcComponentAccessCode", `${btcCode};${btcPriceList}`);
      },

      btcOnOldPriceChanged: function() {
        let BtcOldPrice = this.get("BtcOldPrice");
        if (BtcOldPrice >= 0) {
          let btcDiscountPercentage = this.get("BtcDiscountPercentage");
          if (btcDiscountPercentage >= 0) {
            let btcDiscountSum = (BtcOldPrice / 100) * btcDiscountPercentage;
            this.set("BtcDiscountSum", Math.round(btcDiscountSum));
            let btcNacinca1 = this.get("BtcNacinca1");
            if (btcNacinca1 || btcNacinca1 >= 0) {
              let btcNacinca2 = (BtcOldPrice / 100) * btcNacinca1;
              this.set("BtcNacinca2", btcNacinca2);
              let btcPriceWithPDV = BtcOldPrice - btcDiscountSum + btcNacinca2;
              let BtcNomenclature = this.get("BtcNomenclature");
              let VATValue = BtcNomenclature["BtcVAT.BtcVATValue"];
              let btcSumPDV = (btcPriceWithPDV * VATValue) / (100 + VATValue);
              this.set("BtcSumPDV", btcSumPDV);
              if (btcPriceWithPDV >= 0) {
                this.set("BtcPriceWithPDV", Math.round(btcPriceWithPDV));
              } else {
                this.set("BtcPriceWithPDV", 0);
              }
            }
          }
        } else {
          this.set("BtcOldPrice", 0);
        }
      },

      btcOnDiscountPercentageChanged: function() {
        let BtcDiscountPercentage = this.get("BtcDiscountPercentage");
        if (BtcDiscountPercentage >= 0) {
          let BtcOldPrice = this.get("BtcOldPrice");
          if (BtcOldPrice >= 0) {
            let btcDiscountSum = (BtcOldPrice / 100) * BtcDiscountPercentage;
            this.set("BtcDiscountSum", Math.round(btcDiscountSum));
            let btcNacinca2 = this.get("BtcNacinca2");
            if (btcNacinca2 >= 0) {
              let btcPriceWithPDV = BtcOldPrice - btcDiscountSum + btcNacinca2;
              let BtcNomenclature = this.get("BtcNomenclature");
              let VATValue = BtcNomenclature["BtcVAT.BtcVATValue"];
              let btcSumPDV = (btcPriceWithPDV * VATValue) / (100 + VATValue);
              this.set("BtcSumPDV", btcSumPDV);
              if (btcPriceWithPDV >= 0) {
                this.set("BtcPriceWithPDV", Math.round(btcPriceWithPDV));
              } else {
                this.set("BtcPriceWithPDV", 0);
              }
            }
          }
        } else {
          this.set("BtcDiscountPercentage", NaN);
        }
      },

      btcOnDiscountSumChanged: function() {
        let BtcDiscountSum = this.get("BtcDiscountSum");
        let BtcOldPrice = this.get("BtcOldPrice");
        if (BtcDiscountSum >= 0 && BtcDiscountSum < BtcOldPrice) {
          let btcNacinca2 = this.get("BtcNacinca2");
          if (BtcOldPrice && btcNacinca2 || BtcOldPrice >= 0 && btcNacinca2 >= 0) {
            this.set("BtcDiscountPercentage", ((BtcDiscountSum / BtcOldPrice) * 100));
            let btcPriceWithPDV = BtcOldPrice - BtcDiscountSum + btcNacinca2;
            let BtcNomenclature = this.get("BtcNomenclature");
            let VATValue = BtcNomenclature["BtcVAT.BtcVATValue"];
            let btcSumPDV = (btcPriceWithPDV * VATValue) / (100 + VATValue);
            this.set("BtcSumPDV", btcSumPDV);
            if (btcPriceWithPDV >= 0) {
              this.set("BtcPriceWithPDV", Math.round(btcPriceWithPDV));
            } else {
              this.set("BtcPriceWithPDV", 0);
            }
          }
        } else {
          this.set("BtcDiscountSum", 0);
        }
      },

      btcOnNacinca1Changed: function() {
        let BtcNacinca1 = this.get("BtcNacinca1");
        if (BtcNacinca1 >= 0) {
          let BtcOldPrice = this.get("BtcOldPrice");
          if (BtcOldPrice >= 0) {
            let btcNacinca2 = (BtcOldPrice / 100) * BtcNacinca1;
            this.set("BtcNacinca2", btcNacinca2);
            let btcDiscountSum = this.get("BtcDiscountSum");
            if (btcDiscountSum && btcNacinca2 || BtcOldPrice >= 0 && btcNacinca2 >= 0) {
              let btcPriceWithPDV = BtcOldPrice - btcDiscountSum + btcNacinca2;
              let BtcNomenclature = this.get("BtcNomenclature");
              let VATValue = BtcNomenclature["BtcVAT.BtcVATValue"];
              let btcSumPDV = (btcPriceWithPDV * VATValue) / (100 + VATValue);
              this.set("BtcSumPDV", btcSumPDV);
              if (btcPriceWithPDV >= 0) {
                this.set("BtcPriceWithPDV", Math.round(btcPriceWithPDV));
              } else {
                this.set("BtcPriceWithPDV", 0);
              }
            }
          }
        } else {
          this.set("BtcNacinca1", 0);
        }
      },

      btcOnNacinca2Changed: function() {
        let BtcNacinca2 = this.get("BtcNacinca2");
        if (BtcNacinca2 >= 0) {
          let BtcOldPrice = this.get("BtcOldPrice");
          let btcDiscountSum = this.get("BtcDiscountSum");
          if (BtcOldPrice && btcDiscountSum || BtcOldPrice >= 0 && BtcNacinca2 >= 0) {
            this.set("BtcNacinca1", ((BtcNacinca2 / BtcOldPrice) * 100));
            let btcPriceWithPDV = BtcOldPrice - btcDiscountSum + BtcNacinca2;
            let BtcNomenclature = this.get("BtcNomenclature");
            let VATValue = BtcNomenclature["BtcVAT.BtcVATValue"];
            let btcSumPDV = (btcPriceWithPDV * VATValue) / (100 + VATValue);
            this.set("BtcSumPDV", btcSumPDV);
            if (btcPriceWithPDV >= 0) {
              this.set("BtcPriceWithPDV", Math.round(btcPriceWithPDV));
            } else {
              this.set("BtcPriceWithPDV", 0);
            }
          }
        } else {
          this.set("BtcNacinca2", 0);
        }
      },

      btcOnPeriodChanged: function() {
        let BtcPeriod = this.get("BtcPeriod");
        let BtcPeriodPlus = this.get("BtcPeriodPlus");
        if (BtcPeriod >= 0 && BtcPeriodPlus >= 0) {
          let btcInterval = BtcPeriod + BtcPeriodPlus;
          this.set("BtcInterval", btcInterval);
        } else if (BtcPeriod >= 0) {
          this.set("BtcInterval", BtcPeriod);
        } else if (BtcPeriodPlus >= 0) {
          this.set("BtcInterval", BtcPeriodPlus);
        }
      },

      btcOnPDVChanged: function() {
        let BtcPDV = this.get("BtcPDV");
        if (BtcPDV) {
          let btcPriceWithPDV = this.get("BtcPriceWithPDV");
          if (btcPriceWithPDV >= 0) {
            let btcSumPDV = (btcPriceWithPDV * BtcPDV.BtcVATValue) / (100 + BtcPDV.BtcVATValue);
            if (btcSumPDV >= 0) {
              this.set("BtcSumPDV", btcSumPDV);
            }
          }
        } else {
          this.set("BtcSumPDV", 0);
        }
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "CardContentWrapper",
        values: {
          generator: "DisableControlsGenerator.generatePartial"
        }
      },
      {
        operation: "insert",
        name: "BtcNomenclature311acd51-defb-47c4-b1ee-9f8419f28b28",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcNomenclature"
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcNumber7cb4e21d-a787-4921-a58b-0d6e6da9203d",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcNumber",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcOldPrice2f665a6a-b2a5-400a-b2b5-6c229bae20c2",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcOldPrice",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "LOOKUPa0d51032-6d8e-4df9-b1c5-3ebedc614a7f",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcLotUnit",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "INTEGERda6510e2-63fa-4bc9-95cd-127109562d9b",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcDiscountPercentage",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "FLOAT45428d59-3101-4746-972f-d7f392d65e01",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcDiscountSum",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "INTEGER6ce2d18b-7586-4a8f-a16e-35be45eb070c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcNacinca1",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "FLOAT235d5e50-40c9-49b7-a654-9961c5665726",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcNacinca2",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "LOOKUP159c2a39-87a0-4329-bdd0-1cea8e18910e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcPDV",
          enabled: false,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "FLOATcebb3fa2-e3f4-4746-a7cb-2b8027bdb1a5",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcSumPDV",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "FLOAT3c92f1ee-2d4e-444a-abe1-bb8ea6ed30b5",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcPriceWithPDV",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "BtcPeriod683c7778-19e6-461a-b96c-ac798f135e6b",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 6,
            layoutName: "Header"
          },
          bindTo: "BtcPeriod"
        },
        parentName: "Header",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "BtcPeriodPlusdf9638db-dce6-4806-8ba8-6743ef1f168a",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 6,
            layoutName: "Header"
          },
          bindTo: "BtcPeriodPlus"
        },
        parentName: "Header",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "INTEGERed108dff-1fcf-4d95-b685-e8f78b70b09c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 7,
            layoutName: "Header"
          },
          bindTo: "BtcInterval",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "BtcComponentAccessCoded3cdf63c-2bdd-4d29-a6f0-0927557d15be",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 7,
            layoutName: "Header"
          },
          bindTo: "BtcComponentAccessCode",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "LOOKUPac01d334-25c2-4809-8a4b-2db93774b94d",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 8,
            layoutName: "Header"
          },
          bindTo: "BtcLotVNabore",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "LOOKUPccc8c65f-77ca-47e6-a83f-e3ff00e613f6",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 8,
            layoutName: "Header"
          },
          bindTo: "BtcPrescript",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "FLOAT1fe814e3-4852-4547-aa30-d91cb77b8a70",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 9,
            layoutName: "Header"
          },
          bindTo: "BtcLotSum",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 17
      },
      {
        operation: "insert",
        name: "BOOLEAN70d32268-0b67-4c13-95af-8bcacf77da33",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 9,
            layoutName: "Header"
          },
          bindTo: "BtcLotShop",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 18
      },
      {
        operation: "insert",
        name: "BtcCoolShopText7f1f18f8-7c24-4c4a-a5f4-9fbf9cd48b1c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 10,
            layoutName: "Header"
          },
          bindTo: "BtcCoolShopText",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 19
      },
      {
        operation: "insert",
        name: "STRINGdf962774-1506-411a-a860-ff3e9ae55410",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 10,
            layoutName: "Header"
          },
          bindTo: "BtcSubscribeShopText",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 20
      },
      {
        operation: "insert",
        name: "LOOKUP97fb302c-2737-47b8-a4ed-56b9d72360b2",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 11,
            layoutName: "Header"
          },
          bindTo: "BtcComplectType",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 21
      },
      {
        operation: "insert",
        name: "DATETIMEcd095a64-833c-40a7-b909-2505da21b91a",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 12,
            layoutName: "Header"
          },
          bindTo: "BtcLotTerm1",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 22
      },
      {
        operation: "insert",
        name: "DATETIME9a441f05-f740-428b-9008-b564ada15b27",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 12,
            layoutName: "Header"
          },
          bindTo: "BtcLotTerm2",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 23
      }
    ]/**SCHEMA_DIFF*/
  };
});

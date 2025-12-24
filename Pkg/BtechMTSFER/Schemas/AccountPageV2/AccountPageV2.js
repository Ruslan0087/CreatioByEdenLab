define("AccountPageV2", [
  "AccountPageV2Resources",
  "ServiceHelper"
], function(
  resources,
  ServiceHelper
) {
  return {
    entitySchemaName: "Account",

    messages: {
      BtcUniversalNotifications: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    details: /**SCHEMA_DETAILS*/{
      LeadDetailV23136cc1a: {
        schemaName: "LeadDetailV2",
        entitySchemaName: "Lead",
        filter: {
          detailColumn: "QualifiedAccount",
          masterColumn: "Id"
        }
      },
      BtcLicensesDetail: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        filter: {
          detailColumn: "BtcUcdContragentLook",
          masterColumn: "Id"
        }
      },
      OrderDetailV2e0c311ac: {
        schemaName: "OrderDetailV2",
        entitySchemaName: "Order",
        filter: {
          detailColumn: "Account",
          masterColumn: "Id"
        }
      },
      ContractDetailV25de95f37: {
        schemaName: "ContractDetailV2",
        entitySchemaName: "Contract",
        filter: {
          detailColumn: "Account",
          masterColumn: "Id"
        }
      },
      AccountContactsDetailV282f7e955: {
        schemaName: "AccountContactsDetailV2",
        entitySchemaName: "Contact",
        filter: {
          detailColumn: "Account",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcEnterpriseType: {
        "3844b8ac-3672-4360-bbc4-827d307c2032": {
          uId: "3844b8ac-3672-4360-bbc4-827d307c2032",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      CommonControlGroup: {
        "3676a30c-3111-4a6b-a5ff-64307b016fdf": {
          uId: "3676a30c-3111-4a6b-a5ff-64307b016fdf",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Parent: {
        "ea32c485-267f-4db0-ba67-4183488c241b": {
          uId: "ea32c485-267f-4db0-ba67-4183488c241b",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        },
        "37dc3231-0927-4b9f-b4ac-03aa9f8de85a": {
          uId: "37dc3231-0927-4b9f-b4ac-03aa9f8de85a",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        },
        "a18ad6e8-5867-44cf-bff0-2a4487f1a217": {
          uId: "a18ad6e8-5867-44cf-bff0-2a4487f1a217",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcParentCheckbox"
              },
              rightExpression: {
                type: 0,
                value: true,
                dataValueType: 12
              }
            }
          ]
        }
      },
      Ownership: {
        "698f1249-6f7a-4aec-a256-82aac21ea0ae": {
          uId: "698f1249-6f7a-4aec-a256-82aac21ea0ae",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Industry: {
        "00433273-d24b-4e07-88ec-bcb0fdd5a07f": {
          uId: "00433273-d24b-4e07-88ec-bcb0fdd5a07f",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      EmployeesNumber: {
        "f4f3aa65-1000-4e4c-bdd7-3d3ab0be7731": {
          uId: "f4f3aa65-1000-4e4c-bdd7-3d3ab0be7731",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      ContactsAndStructureTabContainer: {
        "456a6d48-e122-4bdc-8c74-fc2c0b565ca6": {
          uId: "456a6d48-e122-4bdc-8c74-fc2c0b565ca6",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "d2f76b56-a80e-40bf-a2e9-1c01e8299b3f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Owner: {
        "0f6dd2f4-5708-4fd7-a955-e8e9d1ec4a04": {
          uId: "0f6dd2f4-5708-4fd7-a955-e8e9d1ec4a04",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Account.Type",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "57412fad-53e6-df11-971b-001d60e938c6",
          dataValueType: 10
        }
      },
      BtcManager: {
        "b8d63418-4ff2-4c4e-9542-9f93775c2c67": {
          uId: "b8d63418-4ff2-4c4e-9542-9f93775c2c67",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Account.Type",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "57412fad-53e6-df11-971b-001d60e938c6",
          dataValueType: 10
        }
      },
      AccountPersonalInfoContainerGroup: {
        "9bae9f91-0490-42b1-aba8-c74e2e2c6bff": {
          uId: "9bae9f91-0490-42b1-aba8-c74e2e2c6bff",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcContragentType"
              },
              rightExpression: {
                type: 0,
                value: "9403411a-c256-4d6d-8926-5d1738f7c51a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPIN: {
        "ad15e5d5-5311-4714-955b-5766108db166": {
          uId: "ad15e5d5-5311-4714-955b-5766108db166",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: "А",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "Б",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcEDRPOUCode: {
        "41e195dd-a65d-4418-9b14-ebba24eee8fa": {
          uId: "41e195dd-a65d-4418-9b14-ebba24eee8fa",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcEDRPOU1"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcEDRPOU1"
              }
            }
          ]
        }
      },
      YouControlLabel: {
        "ffbee35a-abbe-4f9e-9ca4-056df1b50418": {
          uId: "ffbee35a-abbe-4f9e-9ca4-056df1b50418",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "Name"
              }
            }
          ]
        }
      },
      BtcPayerPDV: {
        "a1fec9b4-1e9b-48b5-b52c-054be1ad16ff": {
          uId: "a1fec9b4-1e9b-48b5-b52c-054be1ad16ff",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcCodePDV"
              }
            }
          ]
        }
      },
      BtcIPN: {
        "e2593902-c3f8-419a-9ae3-5498f37898f8": {
          uId: "e2593902-c3f8-419a-9ae3-5498f37898f8",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcEDRPOU1"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcTypesPersonLookup"
              },
              rightExpression: {
                type: 0,
                value: "e7b19061-a8f0-48a4-b93d-e83f3f2b204d",
                dataValueType: 10
              }
            },
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcEDRPOU1"
              }
            },
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcIPN"
              }
            }
          ]
        }
      },
      Tab320ad13cTabLabelGroup91c4ba36: {
        "6f884806-4f52-4269-83a5-710bd8437a67": {
          uId: "6f884806-4f52-4269-83a5-710bd8437a67",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "410006e1-ca4e-4502-a9ec-e54d922d2c00",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcTypesPersonLookup: {
        "b48dac32-7c06-4013-834c-86b72b32f3f1": {
          uId: "b48dac32-7c06-4013-834c-86b72b32f3f1",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "7f3b869f-34f3-4f20-ab4d-7480a5fdf647",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCodePDV: {
        "b1a97bcb-3371-4edf-9ef7-d4d480deb42e": {
          uId: "b1a97bcb-3371-4edf-9ef7-d4d480deb42e",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "7f3b869f-34f3-4f20-ab4d-7480a5fdf647",
                dataValueType: 10
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      init: function() {
        this.callParent(arguments);
        this.on("change:BtcUpdateInformationDate", function(model, value) {
          this.publishPropertyValueToSection("BtcIsEDRPOUFilled", this.btcIsEDRPOUFilled());
        }, this);
      },

      btcIsEDRPOUFilled: function() {
        return true;
      },

      getActions: function() {
        let actionMenuItems = this.callParent(arguments);
        actionMenuItems.removeByKey("ExpressAnalysis");
        actionMenuItems.removeByKey("ExpressAnalysisAggressor");
        return actionMenuItems;
      },

      btcOnBtcYouscoreButtonClick: function() {
        let accountId = this.get("Id");
        let serviceData = {
          accountId: accountId
        };
        ServiceHelper.callService("BtcYouScoreServiceMTSFER", "MTSFERCheckAccountByEDRPOU",
          function(response) {
            let result = response.MTSFERCheckAccountByEDRPOUResult;
            this.showInformationDialog(result);
            this.btcReloadEntity();
          }, serviceData, this);
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "AccountName",
        values: {
          enabled: true
        }
      },
      {
        operation: "insert",
        name: "BtcParentCheckbox",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 4
          }
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "Parent",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 5
          }
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "YouControlLabel",
        values: {
          order: 2
        }
      },
      {
        operation: "merge",
        name: "Addressb1ec754f-a52b-4361-81b7-d94ccf481e17",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "BtcNameContactPerson88461736-63a3-4adf-aa64-3da72e803cb0",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "STRING6470a63b-0493-4ad5-b265-51fc287397a9",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "DATETIME377c285b-01a2-4651-b659-45135fd53fcc",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "BtcExpressAnalysisActualDate1963a471-525f-425f-881b-c080e1375dbf",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "STRING1411a0bd-20b4-46d1-a0ef-df1f95ee23b4",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "STRING9760b682-a803-4c45-af56-1c29abd4ed75",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "INTEGER2fdb109c-fd64-40ab-98e9-7fcb1e26a904",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "INTEGERebec853c-ba5d-43b6-84af-3f704aa086d8",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "DATETIME876c0150-62e8-4428-a6f4-8720a82aef4d",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "STRING28eb9e40-8d8e-43e3-b4fb-677f6ffa6e07",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "INTEGER562b7fa2-abd3-4927-ac95-5f17d84e7578",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "INTEGER32bbf1c9-0616-4fa5-8497-7d09ab787755",
        values: {
          enabled: false
        }
      },
      {
        operation: "insert",
        name: "Tab361fe2c9TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab361fe2c9TabLabelTabCaption"
          },
          items: [],
          order: 3
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 2
      },
      {
        operation: "insert",
        name: "LeadDetailV23136cc1a",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab361fe2c9TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab320ad13cTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab320ad13cTabLabelTabCaption"
          },
          items: [],
          order: 4
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcLicensesDetail",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab320ad13cTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab320ad13cTabLabelGroup91c4ba36",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab320ad13cTabLabelGroup91c4ba36GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab320ad13cTabLabel",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Tab320ad13cTabLabelGridLayoutec632b26",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "Tab320ad13cTabLabelGroup91c4ba36",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcClassicUcd",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          tip: {
            content: {
              bindTo: "Resources.Strings.INTEGERd186a63f09a8446e949b7a1958c7fe9dTip"
            }
          },
          enabled: false
        },
        parentName: "Tab320ad13cTabLabelGridLayoutec632b26",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab1878e380TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab1878e380TabLabelTabCaption"
          },
          items: [],
          order: 5
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 4
      },
      {
        operation: "insert",
        name: "OrderDetailV2e0c311ac",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab1878e380TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tabf8df04f5TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tabf8df04f5TabLabelTabCaption"
          },
          items: [],
          order: 6
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 5
      },
      {
        operation: "insert",
        name: "ContractDetailV25de95f37",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tabf8df04f5TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "HistoryTabContainer",
        values: {
          order: 7
        }
      },
      {
        operation: "move",
        name: "HistoryTabContainer",
        parentName: "Tabs",
        propertyName: "tabs",
        index: 6
      },
      {
        operation: "insert",
        name: "AccountPageGeneralTabContainerGroup0397e2b1",
        values: {
          caption: {
            bindTo: "Resources.Strings.AccountPageGeneralTabContainerGroup0397e2b1GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "AccountPageGeneralTabContainer",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "AccountPageGeneralTabContainerGroup0397e2b1",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcFullName",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          enabled: true
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Address",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 1
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcEDRPOU1",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2
          },
          enabled: true
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcStatus",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcNameContactPerson",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "BtcActualDate",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcLegalFormLookup",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4
          },
          enabled: false,
          contentType: 5
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "BtcTypesPersonLookup",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4
          },
          enabled: false,
          contentType: 3
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcCodePDV",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5
          }
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcPayerPDV",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 5
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "BtcUpdateInformationDate",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 6
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "BtcBudget",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 7
          },
          enabled: false
        },
        parentName: "AccountPageGeneralTabContainerGridLayoute3d3db64",
        propertyName: "items",
        index: 11
      },
      {
        operation: "merge",
        name: "CommonControlGroup",
        values: {
          caption: {
            bindTo: "Resources.Strings.CommonControlGroupGroupCaption"
          }
        }
      },
      {
        operation: "insert",
        name: "BtcCorporateClient",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          }
        },
        parentName: "AccountPageGeneralInfoBlock",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcIPN",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          },
          bindTo: "BtcIPN"
        },
        parentName: "AccountPageGeneralInfoBlock",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcPIN",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1
          },
          enabled: false
        },
        parentName: "AccountPageGeneralInfoBlock",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcDRFO1",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1
          }
        },
        parentName: "AccountPageGeneralInfoBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "AlternativeName",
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
        operation: "insert",
        name: "EmployeesNumber",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2
          }
        },
        parentName: "AccountPageGeneralInfoBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "Industry",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3
          },
          contentType: 5
        },
        parentName: "AccountPageGeneralInfoBlock",
        propertyName: "items",
        index: 6
      },
      {
        operation: "merge",
        name: "ContactsAndStructureTabContainer",
        values: {
          order: 8
        }
      },
      {
        operation: "insert",
        name: "AccountContactsDetailV282f7e955",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "ContactsAndStructureTabContainer",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "RelationshipTabContainer",
        values: {
          order: 9
        }
      },
      {
        operation: "merge",
        name: "NotesTabContainer",
        values: {
          order: 11
        }
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 12
        }
      },
      {
        operation: "merge",
        name: "TimelineTab",
        values: {
          order: 10
        }
      },
      {
        operation: "remove",
        name: "AccountOwner"
      },
      {
        operation: "remove",
        name: "AccountWeb"
      },
      {
        operation: "remove",
        name: "AccountPhone"
      },
      {
        operation: "remove",
        name: "NewAccountCategory"
      },
      {
        operation: "remove",
        name: "AccountIndustry"
      },
      {
        operation: "remove",
        name: "BtcEDRPOUCode18d0f7f0-8c05-4c34-9143-f3e5134f6b03"
      },
      {
        operation: "remove",
        name: "Code"
      },
      {
        operation: "remove",
        name: "CategoriesControlGroup"
      },
      {
        operation: "remove",
        name: "CategoriesControlGroupContainer"
      },
      {
        operation: "remove",
        name: "EmployeesNumber"
      },
      {
        operation: "remove",
        name: "Ownership"
      },
      {
        operation: "remove",
        name: "AnnualRevenue"
      },
      {
        operation: "remove",
        name: "BtcNpUId20a53df4-46a7-4751-8feb-92c08f144693"
      },
      {
        operation: "remove",
        name: "AccountContacts"
      },
      {
        operation: "remove",
        name: "Contract"
      },
      {
        operation: "remove",
        name: "Leads"
      },
      {
        operation: "remove",
        name: "Invoice"
      },
      {
        operation: "remove",
        name: "Order"
      },
      {
        operation: "remove",
        name: "Documents"
      },
      {
        operation: "remove",
        name: "BtcEDRPOUCodeb6f243ff-d7b1-4a3a-aa97-9b6ed24cab3b"
      },
      {
        operation: "remove",
        name: "Address43ffe4f9-66e5-49ac-a33c-f5ddcace8f66"
      },
      {
        operation: "remove",
        name: "STRING61998b9a-4cf1-428b-9db1-c1f06d260b98"
      },
      {
        operation: "move",
        name: "BtcEnglishFullName4a8012f7-01af-4686-b29c-5cd36db81f4a",
        parentName: "YouControlLabelGridLayout9c3e8559",
        propertyName: "items",
        index: 9
      },
      {
        operation: "move",
        name: "BtcEnglishShortNamee496ed38-0ebf-4555-9788-4a2832ce12e7",
        parentName: "YouControlLabelGridLayout9c3e8559",
        propertyName: "items",
        index: 10
      }
    ]/**SCHEMA_DIFF*/
  };
});

define("LeadPageV2", [
  "ServiceHelper",
  "ProcessModuleUtilities",
  "@expertus"
], function(
  ServiceHelper,
  ProcessModuleUtilities,
  expertus
) {
  return {
    entitySchemaName: "Lead",

    attributes: {
      BtcAttributeCompanyVisibility: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: true
      },
      ServiceCode: {
        dependencies: [
          {
            columns: ["BtcProductService"],
            methodName: "editProductCode"
          }
        ]
      },
      Job: {
        lookupListConfig: {
          columns: ["BtcJobId3"]
        },
        dependencies: [
          {
            columns: ["Job"],
            methodName: "onJobChanged"
          }
        ]
      }
    },

    messages: {
      BtcOperatorDemoAccess: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    details: /**SCHEMA_DETAILS*/{
      BtcSchema64081bbeDetail55668d01: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        filter: {
          detailColumn: "BtcLead",
          masterColumn: "Id"
        }
      },
      BtcSchema64081bbeDetail5a21ac0b: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        filter: {
          detailColumn: "BtcUcdContact",
          masterColumn: "QualifiedContact"
        }
      },
      OrderDetailV2786ed8f0: {
        schemaName: "OrderDetailV2",
        entitySchemaName: "Order",
        filter: {
          detailColumn: "BtcLead",
          masterColumn: "Id"
        }
      },
      CallDetail96f6b4c9: {
        schemaName: "CallDetail",
        entitySchemaName: "Call",
        filter: {
          detailColumn: "Lead",
          masterColumn: "Id"
        }
      },
      EmailDetailV2ee449295: {
        schemaName: "EmailDetailV2",
        entitySchemaName: "Activity",
        filter: {
          detailColumn: "Contact",
          masterColumn: "Id"
        }
      },
      LeadDetailV26c46ba7c: {
        schemaName: "LeadDetailV2",
        entitySchemaName: "Lead",
        filter: {
          detailColumn: "QualifiedContact",
          masterColumn: "Id"
        }
      },
      CaseDetaile897a501: {
        schemaName: "CaseDetail",
        entitySchemaName: "Case",
        filter: {
          detailColumn: "BtcOrder",
          masterColumn: "BtcDebitOrder"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcMarketingLeadEvent: {
        "0aa03a99-79ef-4bf6-8353-51acd70cd427": {
          uId: "0aa03a99-79ef-4bf6-8353-51acd70cd427",
          enabled: true,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcEventNumber",
              attributePath: "BtcMarketingEventLead"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcEventNumber"
              }
            }
          ]
        }
      },
      NeedInfoTab: {
        "e40c0f34-9eb5-442f-948f-c885f6b8641b": {
          uId: "e40c0f34-9eb5-442f-948f-c885f6b8641b",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "LeadName"
              }
            }
          ]
        },
        "1672646c-d37a-412c-9b33-6f6aac91b915": {
          uId: "1672646c-d37a-412c-9b33-6f6aac91b915",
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
                attribute: "LeadType"
              }
            }
          ]
        },
        ShowElementOnThePage_NeedInfoTab: {
          uId: "3415d680-75a0-4647-9a65-557d215fb60e",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 2,
                value: "UseTheSalesReadyLeadLifecycle",
                dataValueType: 12
              },
              rightExpression: {
                type: 0,
                value: false,
                dataValueType: 12
              }
            }
          ]
        }
      },
      DealSpecificsTab: {
        "655de447-325b-47fc-b6a5-adeff091d8f1": {
          uId: "655de447-325b-47fc-b6a5-adeff091d8f1",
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
                attribute: "LeadName"
              }
            }
          ]
        }
      },
      LeadEngagementTab: {
        "14be7ad8-f9b7-43bd-ad0d-0189efba4e01": {
          uId: "14be7ad8-f9b7-43bd-ad0d-0189efba4e01",
          enabled: false,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "LeadName"
              }
            }
          ]
        },
        ShowElementOnThePage_LeadEngagementTab: {
          uId: "abac5fb6-cc85-41f3-af63-98dee875f72e",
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
      BtcSchema64081bbeDetail55668d01: {
        "92891312-8cb8-4d99-ba37-f672daad64f4": {
          uId: "92891312-8cb8-4d99-ba37-f672daad64f4",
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
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "79077f7f-dca2-4862-a869-171d66ba7751",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcMarketingEvent: {
        "6b97c25b-2904-4310-8e55-09e46e147060": {
          uId: "6b97c25b-2904-4310-8e55-09e46e147060",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "3f9dca07-fcb9-41be-9e2d-ab365e4d1e68",
                dataValueType: 10
              }
            }
          ]
        },
        "226cc41a-c6a9-4dae-849c-72d3bbdef967": {
          uId: "226cc41a-c6a9-4dae-849c-72d3bbdef967",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "BtcCampaniaEventId",
          comparisonType: 3,
          autoClean: true,
          autocomplete: true,
          type: 1,
          attribute: "BtcCampaniaEventId"
        }
      },
      BtcEventDate: {
        "a1e73a34-217d-4569-ac4b-90743ab0dd64": {
          uId: "a1e73a34-217d-4569-ac4b-90743ab0dd64",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "3f9dca07-fcb9-41be-9e2d-ab365e4d1e68",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcLeadMainProduct: {
        "6cc57340-d95d-4ba5-aff1-b8ad80c1c077": {
          uId: "6cc57340-d95d-4ba5-aff1-b8ad80c1c077",
          enabled: false,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Owner: {
        "fa525450-096d-4a0c-a3b8-dd5515768de9": {
          uId: "fa525450-096d-4a0c-a3b8-dd5515768de9",
          enabled: false,
          removed: true,
          ruleType: 0,
          property: 0,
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
                type: 1,
                attribute: "Owner"
              }
            }
          ]
        }
      },
      RegisterMethod: {
        "04a144d0-e26c-4a43-aaab-572cf61a3158": {
          uId: "04a144d0-e26c-4a43-aaab-572cf61a3158",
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
                attribute: "Owner"
              },
              rightExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              }
            },
            {
              comparisonType: 4,
              leftExpression: {
                type: 1,
                attribute: "Owner",
                attributePath: "Job"
              },
              rightExpression: {
                type: 0,
                value: "96da5e2c-ab90-4c5b-ab75-04acae116180",
                dataValueType: 10
              }
            }
          ]
        }
      },
      CreatedOn: {
        "9498ab1c-c378-4a52-89ee-7acbc44fc032": {
          uId: "9498ab1c-c378-4a52-89ee-7acbc44fc032",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 1,
                attribute: "Owner",
                attributePath: "Job"
              },
              rightExpression: {
                type: 0,
                value: "96da5e2c-ab90-4c5b-ab75-04acae116180",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "Owner"
              },
              rightExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              }
            }
          ]
        }
      },
      GeneralInfoTabGroup6079c3a2: {
        "abd073d8-e507-48ab-a774-e63da8aac11c": {
          uId: "abd073d8-e507-48ab-a774-e63da8aac11c",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 1,
                attribute: "Owner",
                attributePath: "Job"
              },
              rightExpression: {
                type: 0,
                value: "96da5e2c-ab90-4c5b-ab75-04acae116180",
                dataValueType: 10
              }
            },
            {
              comparisonType: 4,
              leftExpression: {
                type: 1,
                attribute: "Owner"
              },
              rightExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              }
            }
          ]
        }
      },
      QualifyStatusInLead: {
        "4dae6d6f-7ec2-4d7f-a4f8-5b33e6ae33ce": {
          uId: "4dae6d6f-7ec2-4d7f-a4f8-5b33e6ae33ce",
          enabled: false,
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
      LeadDisqualifyReason: {
        "c2fda938-6b5e-45f2-957c-04b6d956b735": {
          uId: "c2fda938-6b5e-45f2-957c-04b6d956b735",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "QualifyStatus"
              },
              rightExpression: {
                type: 0,
                value: "802f8fa9-259f-42a3-b886-82119d9ffabb",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "QualifyStatus"
              },
              rightExpression: {
                type: 0,
                value: "198a143b-354a-48d1-9347-d8a65cd05b43",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcProduct: {
        "ff5770c0-496c-42f2-9e85-533bc34d51eb": {
          uId: "ff5770c0-496c-42f2-9e85-533bc34d51eb",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "BtcOperatorDemo",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: true,
          dataValueType: 12
        },
        "db688013-9eb4-4c79-92e2-7549aaf465ed": {
          uId: "db688013-9eb4-4c79-92e2-7549aaf465ed",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Category",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "7229bf8d-54c3-4a72-b42f-603da45f05e3",
          dataValueType: 10
        },
        "29985a8c-fadd-41fa-a25f-ed96aae625f5": {
          uId: "29985a8c-fadd-41fa-a25f-ed96aae625f5",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "BtcOperatorDemo",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: true,
          dataValueType: 12
        }
      },
      BtcCorporateClient: {
        "7e15a7f0-949e-47bf-9adb-6b0b31a73186": {
          uId: "7e15a7f0-949e-47bf-9adb-6b0b31a73186",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "QualifiedContact",
              attributePath: "BtcCorporateClient"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "QualifiedContact"
              }
            }
          ]
        },
        "501cd8ab-be61-49ee-b248-b087830eb33b": {
          uId: "501cd8ab-be61-49ee-b248-b087830eb33b",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "QualifiedAccount",
              attributePath: "BtcCorporateClient"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "QualifiedAccount"
              }
            }
          ]
        }
      },
      BtcJobTitle: {
        "02ece74e-cec4-40e3-b9fb-7692fa686913": {
          uId: "02ece74e-cec4-40e3-b9fb-7692fa686913",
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
      BtcPriority: {
        "21a44f93-7784-443a-b42e-0b6d9be4095f": {
          uId: "21a44f93-7784-443a-b42e-0b6d9be4095f",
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
      Job: {
        "81ab0bb7-8897-49b0-b101-a7f7fdeb9b6f": {
          uId: "81ab0bb7-8897-49b0-b101-a7f7fdeb9b6f",
          enabled: true,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "QualifiedContact",
              attributePath: "Job"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "QualifiedContact"
              }
            }
          ]
        }
      },
      BtcCampaniyaType: {
        "9a5b6472-c30c-4c4b-bbf0-5aca4d062d2a": {
          uId: "9a5b6472-c30c-4c4b-bbf0-5aca4d062d2a",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLeadCampaign",
              attributePath: "BtcCampaniaType"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcLeadCampaign"
              }
            }
          ]
        }
      },
      BtcCampaniyaSubtype: {
        "768c344b-dd66-4d39-ab78-6d0925538263": {
          uId: "768c344b-dd66-4d39-ab78-6d0925538263",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLeadCampaign",
              attributePath: "BtcCampaniaType2"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcLeadCampaign"
              }
            }
          ]
        }
      },
      BtcLeadCampaign: {
        "3cf5e6fa-5a91-43b3-be99-7dba0e6b9258": {
          uId: "3cf5e6fa-5a91-43b3-be99-7dba0e6b9258",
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
      BtcMainProductCode: {
        "0ba1183b-f5ee-4948-b902-a7f0007cf839": {
          uId: "0ba1183b-f5ee-4948-b902-a7f0007cf839",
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
      BtcDebitOrder: {
        "7f6197f6-5a97-4c49-8405-d63fffaf974c": {
          uId: "7f6197f6-5a97-4c49-8405-d63fffaf974c",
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
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "3f9dca07-fcb9-41be-9e2d-ab365e4d1e68",
                dataValueType: 10
              }
            }
          ]
        }
      },
      CaseDetaile897a501: {
        "453cc41b-49e1-43c6-91cf-38659b0ebbca": {
          uId: "453cc41b-49e1-43c6-91cf-38659b0ebbca",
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
                attribute: "LeadType"
              },
              rightExpression: {
                type: 0,
                value: "3f9dca07-fcb9-41be-9e2d-ab365e4d1e68",
                dataValueType: 10
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      editProductCode: function() {
        let productCode = this.get("BtcProductService");

        let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "BtcProductServiceLookup" });
        esq.addColumn("Id");
        esq.addColumn("Name");
        esq.addColumn("Description");
        let filter = this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUAL, "BtcServiceCode", productCode);
        esq.filters.add("filter", filter);
        esq.getEntityCollection(function(result) {
          if (result && result.success && result.collection.collection.items.length > 0) {
            let resultCode = result.collection.collection.items[0].values;
            this.set("BtcProductServicePresentation", resultCode.Description);
            this.set("BtcProductServiceLook", { value: resultCode.Id,
              displayValue: resultCode.Name });
          }
        }, this);
      },

      onJobChanged: function() {
        this.$BtcJobId3 = this.$Job?.BtcJobId3;
      },

      salesManagerValidation: function() {
        this.$BtcAttributeCompanyVisibility = !Terrasoft.SysValue.CURRENT_USER.roles.includes(
          expertus.db.const.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER);
      },

      onEntityInitialized: function() {
        this.callParent(arguments);
        this.salesManagerValidation();
      },

      init: function() {
        this.callParent(arguments);
        this.sandbox.subscribe("BtcOperatorDemoAccess", this.btcOperatorDemoAccess, this);
        this.onSubscribeService();
      },

      destroy: function() {
        this.callParent(arguments);
        this.unSubscribeService();
      },

      onSubscribeService: function() {
        this.Terrasoft.ServerChannel.on(this.Terrasoft.EventName.ON_MESSAGE, this.onWebSocketMessage, this);
      },

      unSubscribeService: function() {
        this.Terrasoft.ServerChannel.un(this.Terrasoft.EventName.ON_MESSAGE, this.onWebSocketMessage, this);
      },

      onWebSocketMessage: function(scope, message) {
        if (!message) {
          return;
        }
        if (message.Header && message.Header.Sender !== "BtcContactEventsNoteChange") {
          return;
        }
        if (message.Header.Sender === "BtcContactEventsNoteChange" && message.Body) {
          this.reloadEntity();
        }
      },

      btcOperatorDemoAccess: function() {
        let leadId = this.get("Id");
        if (leadId) {
          let args =
          {
            sysProcessName: "EdlLicensesOperatorsDemoProcess",
            parameters:
            {
              LeadId: leadId
            }
          };
          ProcessModuleUtilities.executeProcess(args);
        }
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "QualificationProcessButton",
        values: {
          visible: false
        }
      },
      {
        operation: "insert",
        name: "BtcOperatorDemoAccessButton",
        values: {
          itemType: 5,
          caption: "Операторський демо-доступ",
          style: "green",
          click: {
            bindTo: "btcOperatorDemoAccess"
          }
        },
        parentName: "LeftContainer",
        propertyName: "items",
        index: 9
      },
      {
        operation: "merge",
        name: "LeadOwner",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 1
          },
          enabled: true,
          contentType: 5
        }
      },
      {
        operation: "merge",
        name: "LeadPredictiveScoreContainer",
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
        operation: "insert",
        name: "LeadDisqualifyReason263f9554-a8cd-434c-adc6-b70cc17b4374",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "ProfileContainer"
          },
          bindTo: "LeadDisqualifyReason",
          enabled: false,
          contentType: 5
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "LeadPageSQLTab",
        values: {
          order: 3
        }
      },
      {
        operation: "insert",
        name: "Tabc9fb2b62TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tabc9fb2b62TabLabelTabCaption"
          },
          items: [],
          order: 2
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcSchema64081bbeDetail5a21ac0b",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tabc9fb2b62TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "GeneralInfoTab",
        values: {
          order: 1
        }
      },
      {
        operation: "merge",
        name: "SearchInSocialNetworksButton",
        values: {
          layout: {
            colSpan: 1,
            rowSpan: 1,
            column: 9,
            row: 0
          }
        }
      },
      {
        operation: "merge",
        name: "SearchInGoogleButton",
        values: {
          layout: {
            colSpan: 1,
            rowSpan: 1,
            column: 23,
            row: 0
          }
        }
      },
      {
        operation: "insert",
        name: "BtcCorporateClient",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 2
      },
      {
        operation: "merge",
        name: "Account",
        values: {
          enabled: false,
          layout: {
            colSpan: 13,
            rowSpan: 1,
            column: 10,
            row: 0
          }
        }
      },
      {
        operation: "move",
        name: "Account",
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "Contact",
        values: {
          enabled: false,
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 1
          }
        }
      },
      {
        operation: "remove",
        name: "Contact",
        properties: ["isRequired"]
      },
      {
        operation: "insert",
        name: "STRING826f2207-e8f9-4893-b426-3dad1e1d1433",
        values: {
          layout: {
            colSpan: 14,
            rowSpan: 1,
            column: 10,
            row: 1,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcContragentPin",
          tip: {
            content: {
              bindTo: "Resources.Strings.STRING826f2207e8f94893b4263dad1e1d1433Tip"
            }
          },
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "STRING1c64484a-ded6-4166-a262-b02719cc5af2",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcString1",
          tip: {
            content: {
              bindTo: "Resources.Strings.STRING1c64484aded64166a262b02719cc5af2Tip"
            }
          },
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "STRINGc1e5bdad-c1a3-478b-bdc2-a642b137993b",
        values: {
          layout: {
            colSpan: 14,
            rowSpan: 5,
            column: 10,
            row: 2,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcContactNote",
          enabled: true,
          contentType: 0
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcBitrixId2a997852-0183-4927-abe5-4f9226f56dfc",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcBitrixId",
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "Email75a9fd73-5ed3-4efd-8e35-515735313c4c",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "Email",
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 9
      },
      {
        operation: "merge",
        name: "MobilePhone",
        values: {
          enabled: false,
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 5
          }
        }
      },
      {
        operation: "move",
        name: "MobilePhone",
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 10
      },
      {
        operation: "merge",
        name: "Job",
        values: {
          enabled: true,
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 6
          }
        }
      },
      {
        operation: "insert",
        name: "BtcJobTitleadc45dad-aa27-4654-8bca-f0738b39324e",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 7,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcJobTitle",
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "LOOKUP6895fd71-a071-4482-832a-71510a5c45f7",
        values: {
          layout: {
            colSpan: 14,
            rowSpan: 1,
            column: 10,
            row: 7,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcDebitOrder",
          enabled: false,
          contentType: 5
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "BtcJobId3",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 8
          },
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "BtcIsArchival005b810b-c1f5-4c6a-b487-6fbcea5337ef",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 0,
            row: 9,
            layoutName: "LeadPageRegisterInfoBlock"
          },
          bindTo: "BtcIsArchival",
          enabled: false
        },
        parentName: "LeadPageRegisterInfoBlock",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGroup9ae60675",
        values: {
          caption: {
            bindTo: "Resources.Strings.GeneralInfoTabGroup9ae60675GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGridLayout38105a68",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "GeneralInfoTabGroup9ae60675",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUP476b1639-81db-46a2-9530-31e25682076b",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "GeneralInfoTabGridLayout38105a68"
          },
          bindTo: "BtcProduct",
          enabled: true,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayout38105a68",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcSchema64081bbeDetail55668d01",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGroup6079c3a2",
        values: {
          caption: {
            bindTo: "Resources.Strings.GeneralInfoTabGroup6079c3a2GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: [],
          visible: {
            bindTo: "BtcAttributeCompanyVisibility"
          }
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGridLayoutd604048a",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "GeneralInfoTabGroup6079c3a2",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "STRING3123d4c7-b9b9-4385-91ac-60024da8bc41",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcCampaniaEventId",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcLeadCampaigne8219a17-ee2a-43b3-9132-2942890ae736",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcLeadCampaign",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcMarketingEventb5b98f12-8e24-49e9-8c1e-11a1a4113e6e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcMarketingEvent",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcCampaniyaTypeeb48ec77-8433-4aff-b8d5-72ac4159e675",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcCampaniyaType",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcEventDate822f09ab-75ac-4dee-a9a5-5ea6be07a6c0",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcEventDate",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "BtcCampaniyaSubtypedcd9aeef-2b9f-42e8-a3ec-07b2aa332701",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcCampaniyaSubtype",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "STRINGb4fd88c5-777c-4fee-b87d-7e60c754e003",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcSiteId",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "STRING6985e1fd-88fd-405d-a697-68354592410f",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcMainProductCode",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BpmRef5351be37-ee54-4301-b44a-8a1e00120091",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BpmRef",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcLeadMainProductf7f967c7-11d0-4404-8e24-9aed36a458e7",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcLeadMainProduct",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "BtcPriority8da15ded-8132-4e88-9c9e-d7633a7bfae2",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcPriority",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "BtcLeadMainProductType82d4a1bb-37ed-4dff-afc0-34636b758f6a",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 5,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcLeadMainProductType",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "BtcActivityPriority4ac22ed5-ff7d-429c-b44b-88cfa8b2d34d",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 6,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcActivityPriority",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "STRING278c6e21-c56b-4447-a2b1-3f82f4c79443",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 6,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcProductVersionCode",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "LOOKUPb8ccac6b-0f00-4557-a04b-cde65413027b",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 7,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcProductServiceLook",
          enabled: true,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "LOOKUPbe6cf764-e629-4ca2-8ecb-680e484772c4",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 7,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcProductVersion",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "STRING5d7787a7-0118-40fb-a437-78a0c6f60946",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 8,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcProductService",
          enabled: true
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "BtcLicenseInLead2f94b134-f7a9-4d20-971e-b2b70700d388",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 8,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcLicenseInLead",
          enabled: false,
          contentType: 5
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 17
      },
      {
        operation: "insert",
        name: "STRING8088c593-a866-4278-992f-f2efdbc9e551",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 9,
            layoutName: "GeneralInfoTabGridLayoutd604048a"
          },
          bindTo: "BtcProductServicePresentation",
          tip: {
            content: {
              bindTo: "Resources.Strings.STRING8088c593a8664278992ff2efdbc9e551Tip"
            }
          },
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayoutd604048a",
        propertyName: "items",
        index: 18
      },
      {
        operation: "merge",
        name: "CountryStr",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          }
        }
      },
      {
        operation: "merge",
        name: "RegionStr",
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
        operation: "merge",
        name: "CityStr",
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
        operation: "merge",
        name: "NeedInfoTab",
        values: {
          order: 4
        }
      },
      {
        operation: "merge",
        name: "LeadEngagementTab",
        values: {
          order: 5
        }
      },
      {
        operation: "insert",
        name: "UtmCampaignStr05ef9720-32e6-47da-af4c-1cf5700fdf2d",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "LeadPageSourceInfoBlock"
          },
          bindTo: "UtmCampaignStr"
        },
        parentName: "LeadPageSourceInfoBlock",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "LeadMedium",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          },
          tip: {
            content: {
              bindTo: "Resources.Strings.LeadMediumTip"
            }
          },
          enabled: true,
          contentType: 5
        }
      },
      {
        operation: "insert",
        name: "UtmMediumStr9f2c51f8-8c00-4dbc-ab1b-d7fcf62f156a",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "LeadPageSourceInfoBlock"
          },
          bindTo: "UtmMediumStr"
        },
        parentName: "LeadPageSourceInfoBlock",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "UtmContentStr74767736-ddb0-49d9-ad99-aa44e62738e6",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "LeadPageSourceInfoBlock"
          },
          bindTo: "UtmContentStr"
        },
        parentName: "LeadPageSourceInfoBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "LeadSource",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2
          },
          tip: {
            content: {
              bindTo: "Resources.Strings.LeadSourceTip"
            }
          },
          enabled: true,
          contentType: 5
        }
      },
      {
        operation: "insert",
        name: "STRING6f8491b8-362b-4e41-a6c6-fffdf9cf1b27",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "LeadPageSourceInfoBlock"
          },
          bindTo: "BtcLeadUtmTerm",
          enabled: true
        },
        parentName: "LeadPageSourceInfoBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "BpmRef",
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
        name: "Order",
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
        operation: "merge",
        name: "SalesOwner",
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
        operation: "move",
        name: "SalesOwner",
        parentName: "LeadPageDealInformationBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "OpportunityDepartment",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4
          }
        }
      },
      {
        operation: "insert",
        name: "OrderDetailV2786ed8f0",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "HistoryTab",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "CallDetail96f6b4c9",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "HistoryTab",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "EmailDetailV2ee449295",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "HistoryTab",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "LeadDetailV26c46ba7c",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "HistoryTab",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "CaseDetaile897a501",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "HistoryTab",
        propertyName: "items",
        index: 6
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 10
        }
      },
      {
        operation: "merge",
        name: "NotesTab",
        values: {
          order: 9
        }
      },
      {
        operation: "merge",
        name: "TimelineTab",
        values: {
          order: 8
        }
      },
      {
        operation: "remove",
        name: "NewLeadDisqualifyReason"
      },
      {
        operation: "remove",
        name: "LeadRegisterMethodInProfile"
      },
      {
        operation: "remove",
        name: "LeadBudget"
      },
      {
        operation: "remove",
        name: "LeadCreatedOn"
      },
      {
        operation: "remove",
        name: "LeadWebFormInProfile"
      },
      {
        operation: "remove",
        name: "EmployeesNumber"
      },
      {
        operation: "remove",
        name: "Country"
      },
      {
        operation: "remove",
        name: "Email"
      },
      {
        operation: "remove",
        name: "Website"
      },
      {
        operation: "remove",
        name: "LeadsSimilarSearchResult"
      },
      {
        operation: "remove",
        name: "RegisterMethod"
      },
      {
        operation: "remove",
        name: "WebForm"
      },
      {
        operation: "remove",
        name: "Campaign"
      },
      {
        operation: "remove",
        name: "BulkEmail"
      },
      {
        operation: "remove",
        name: "Calls"
      },
      {
        operation: "remove",
        name: "Activities"
      },
      {
        operation: "remove",
        name: "LeadEmail"
      },
      {
        operation: "move",
        name: "LeadProduct",
        parentName: "NeedInfoTab",
        propertyName: "items",
        index: 1
      }
    ]/**SCHEMA_DIFF*/
  };
});

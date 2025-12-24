define("OrderPageV2", [
  "OrderPageV2Resources",
  "ProcessModuleUtilities",
  "ServiceHelper",
  "BusinessRuleModule",
  "@expertus"
], function(
  resources,
  ProcessModuleUtilities,
  ServiceHelper,
  BusinessRuleModule,
  expertus
) {
  return {
    entitySchemaName: "Order",

    attributes: {
      BtcNeedBlockOrganization: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      IsUserInRoleAccountantGroup: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        type: Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
        value: false
      },
      BtcIsVisibleAttribute: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      IsOrderProductFilled: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcLead: {
        lookupListConfig: {
          columns: ["BtcLeadCampaign.BtcAllowGP"]
        }
      },
      BtcContactChenge: {
        dependencies: [
          {
            columns: ["Contact"],
            methodName: "btcSetContactEmail"
          }
        ]
      },
      BtcContactEmailLook: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        lookupListConfig: {
          columns: ["Contact", "CommunicationType"]
        }
      },
      BtcPaymentMethod: {
        dependencies: [
          {
            columns: ["BtcPaymentMethod"],
            methodName: "btcPaymentMethodChanged"
          }
        ]
      },
      Client: {
        isRequired: false
      }

    },

    messages: {
      BtcMTSFEROrderReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      },
      BtcPreparePaidDocuments: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    details: /**SCHEMA_DETAILS*/{
      BtcSchemafb12e9f0Detail9e96d709: {
        schemaName: "BtcReceiptDetail",
        entitySchemaName: "BtcReceipt",
        filter: {
          detailColumn: "BtcOrder",
          masterColumn: "Id"
        }
      },
      BtcSchema64081bbeDetail2c279a60: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        filter: {
          detailColumn: "BtcOrder",
          masterColumn: "Id"
        }
      },
      BtcSchema64081bbeDetailaab91239: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        detailElementsPrefix: "History",
        filter: {
          detailColumn: "BtcOrder",
          masterColumn: "Id"
        }
      },
      CaseDetail7555b62f: {
        schemaName: "CaseDetail",
        entitySchemaName: "Case",
        filter: {
          detailColumn: "BtcOrder",
          masterColumn: "Id"
        }
      },
      LeadDetailV264a1bc2d: {
        schemaName: "LeadDetailV2",
        entitySchemaName: "Lead",
        filter: {
          detailColumn: "Order",
          masterColumn: "Id"
        }
      },
      CaseDetail59d51497: {
        schemaName: "CaseDetail",
        entitySchemaName: "Case",
        filter: {
          detailColumn: "BtcOrder",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcOrganization: {
        "eed6dc44-b089-4040-bb34-a5d869791ac5": {
          uId: "eed6dc44-b089-4040-bb34-a5d869791ac5",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Type",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "57412fad-53e6-df11-971b-001d60e938c6",
          dataValueType: 10
        },
        BtcOrganizationEnabled: {
          ruleType: BusinessRuleModule.enums.RuleType.BINDPARAMETER,
          property: BusinessRuleModule.enums.Property.ENABLED,
          conditions: [
            {
              leftExpression: {
                type: BusinessRuleModule.enums.ValueType.ATTRIBUTE,
                attribute: "IsOrderProductFilled"
              },
              comparisonType: Terrasoft.ComparisonType.EQUAL,
              rightExpression: {
                type: BusinessRuleModule.enums.ValueType.CONSTANT,
                value: false
              }
            }
          ]
        }
      },
      Owner: {
        "5e9757cd-79c5-4d32-88ef-a6ed1ea67e38": {
          uId: "5e9757cd-79c5-4d32-88ef-a6ed1ea67e38",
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
      },
      OrderDeliveryTab: {
        "973a5c93-6d66-49e4-8685-13f6518d2649": {
          uId: "973a5c93-6d66-49e4-8685-13f6518d2649",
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
                attribute: "Number"
              }
            }
          ]
        }
      },
      OrderResultsTab: {
        "97717d7b-f7b1-4bfb-b9ff-45844783f4cb": {
          uId: "97717d7b-f7b1-4bfb-b9ff-45844783f4cb",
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
                attribute: "Number"
              }
            }
          ]
        }
      },
      OrderGeneralInformationTab: {
        "ae2c99fa-04c8-41b5-8886-aec495cdfd4f": {
          uId: "ae2c99fa-04c8-41b5-8886-aec495cdfd4f",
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
                attribute: "Number"
              }
            }
          ]
        }
      },
      OrderVisaTab: {
        "3e8c0d2c-10c8-4059-84e7-92a61cb22871": {
          uId: "3e8c0d2c-10c8-4059-84e7-92a61cb22871",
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
                attribute: "Number"
              }
            }
          ]
        }
      },
      BtcDateGaranty: {
        "2069b966-4b3b-430f-9c74-935d7e55d614": {
          uId: "2069b966-4b3b-430f-9c74-935d7e55d614",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "471e65d3-b9fe-4b5d-8d33-dd46a770f21f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Contact: {
        "9324fafd-9e4b-4b01-9daf-78a59542a18a": {
          uId: "9324fafd-9e4b-4b01-9daf-78a59542a18a",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Account",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "Account"
        }
      },
      BtcContactEmailLook: {
        "5a3ddee2-bc5b-4f6e-a7d5-75a25ec9fcc4": {
          uId: "5a3ddee2-bc5b-4f6e-a7d5-75a25ec9fcc4",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Contact",
          comparisonType: 3,
          autoClean: true,
          autocomplete: false,
          type: 1,
          attribute: "Contact"
        },
        "6146365f-9e53-4066-b300-fdadb3077489": {
          uId: "6146365f-9e53-4066-b300-fdadb3077489",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "CommunicationType",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "3f2d0f43-eab9-4025-8a87-6936abe598fd",
          dataValueType: 10
        },
        "2f3f2236-56d6-4639-aabf-fed6ca8efdda": {
          uId: "2f3f2236-56d6-4639-aabf-fed6ca8efdda",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "CommunicationType",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 0,
          value: "d14eea4f-1559-4b2c-a133-a697ddfe67ee",
          dataValueType: 10
        },
        "5392df66-ee85-4e03-9e49-9ac77a775f7a": {
          uId: "5392df66-ee85-4e03-9e49-9ac77a775f7a",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Contact",
          comparisonType: 3,
          autoClean: true,
          autocomplete: false,
          type: 1,
          attribute: "Contact"
        }
      },
      BtcOurDetails: {
        "58f33a40-a3cc-495f-b300-a815d0c3cb41": {
          uId: "58f33a40-a3cc-495f-b300-a815d0c3cb41",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Account",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcOrganization"
        }
      },
      BtcClientDetails: {
        "d9340be4-8ff3-42c6-a53c-6a2e4173a917": {
          uId: "d9340be4-8ff3-42c6-a53c-6a2e4173a917",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Account",
          comparisonType: 3,
          autoClean: true,
          autocomplete: false,
          type: 1,
          attribute: "Account"
        }
      },
      BtcDatePaymentOfParts1: {
        "fbb18735-96fd-4965-b6e3-bd38d3b6d1e1": {
          uId: "fbb18735-96fd-4965-b6e3-bd38d3b6d1e1",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDatePaymentOfParts2: {
        "18b732ac-5059-4a5e-8f29-473c4548eff4": {
          uId: "18b732ac-5059-4a5e-8f29-473c4548eff4",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDatePaymentOfParts3: {
        "9a004ee9-25cc-4ac6-8dd2-136d4c91b2ee": {
          uId: "9a004ee9-25cc-4ac6-8dd2-136d4c91b2ee",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPlanDate: {
        "bdce6c38-73ea-4bb0-be74-a105b5cfbd5c": {
          uId: "bdce6c38-73ea-4bb0-be74-a105b5cfbd5c",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "7b4cea82-ff18-4a16-9ac2-c2649748f55f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcStatusAgreement: {
        "7dfe5fc0-b89f-45da-b369-f1b0c76da197": {
          uId: "7dfe5fc0-b89f-45da-b369-f1b0c76da197",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcLead: {
        "c94e598b-2b98-4ed5-8b84-e1a562e9f5cc": {
          uId: "c94e598b-2b98-4ed5-8b84-e1a562e9f5cc",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "QualifiedContact",
          comparisonType: 3,
          autoClean: true,
          autocomplete: false,
          type: 1,
          attribute: "Contact",
          attributePath: "QualifiedContact"
        },
        "40856936-1fcb-4e40-b06e-f8da23261961": {
          uId: "40856936-1fcb-4e40-b06e-f8da23261961",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "QualifiedContact",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "Contact"
        }
      },
      BtcPayment1: {
        "f5d17639-a4a0-4c5a-ac3b-3657df2b4c11": {
          uId: "f5d17639-a4a0-4c5a-ac3b-3657df2b4c11",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPayment2: {
        "11f03cbd-ad58-4af3-bc3a-7cf333b5926f": {
          uId: "11f03cbd-ad58-4af3-bc3a-7cf333b5926f",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPayment3: {
        "6fd2149a-8680-428d-8556-415763caa6d7": {
          uId: "6fd2149a-8680-428d-8556-415763caa6d7",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDateOfApproval: {
        "9063d4b7-058e-4762-977c-e2f111fb807b": {
          uId: "9063d4b7-058e-4762-977c-e2f111fb807b",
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
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "471e65d3-b9fe-4b5d-8d33-dd46a770f21f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDateFrom: {
        "4ab3cb05-d955-49f9-90d6-441178d55efd": {
          uId: "4ab3cb05-d955-49f9-90d6-441178d55efd",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "Date"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "Number"
              }
            }
          ]
        }
      },
      LeadDetailV264a1bc2d: {
        "7ec13066-89a2-47f9-b7bb-8016e61b7433": {
          uId: "7ec13066-89a2-47f9-b7bb-8016e61b7433",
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
                attribute: "PaymentStatus"
              },
              rightExpression: {
                type: 0,
                value: "4721338e-a5f1-4529-96be-d3f311518812",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentMethod"
              },
              rightExpression: {
                type: 0,
                value: "471e65d3-b9fe-4b5d-8d33-dd46a770f21f",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcServiceItem: {
        "29aa2cc8-ea95-4718-85e4-f4c1b90cb4db": {
          uId: "29aa2cc8-ea95-4718-85e4-f4c1b90cb4db",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "CaseCategory",
          comparisonType: 3,
          autoClean: true,
          autocomplete: true,
          type: 1,
          attribute: "BtcCaseCategory"
        }
      },
      BtcPaymentMethodChange: {
        "119e7301-8da1-4429-8fed-5b73ca22ec73": {
          uId: "119e7301-8da1-4429-8fed-5b73ca22ec73",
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
      BtcPaymentMethodChangeDate: {
        "89b67dc5-0490-4dc1-ac81-d200b943d0dd": {
          uId: "89b67dc5-0490-4dc1-ac81-d200b943d0dd",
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
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      init: function() {
        this.getStatusEnabled();
        this.setEnabledOrderProductColumns();
        this.callParent(arguments);
        this.subcribeBtechMessages();
        this.sandbox.subscribe("BtcMTSFEROrderReload", this.btcReload, this);
        this.sandbox.subscribe("BtcPreparePaidDocuments", this.preparePaidDocuments, this);
      },

      onEntityInitialized: function() {
        this.setNeedBlockOrganization();
        this.callParent(arguments);
        this.setIsOrderProductFilled();
      },

      setIsOrderProductFilled: async function() {
        this.$IsOrderProductFilled = !!(await this.fetchOrderProductCount());
      },

      fetchOrderProductCount: function() {
        return new Promise(resolve => {
          const esq = this.Ext.create("Terrasoft.EntitySchemaQuery", {
            rootSchemaName: "OrderProduct"
          });
          esq.addAggregationSchemaColumn("Id", Terrasoft.AggregationType.COUNT, "CountRecord");
          esq.filters.add(esq.createColumnFilterWithParameter(
            Terrasoft.ComparisonType.EQUAL, "Order", this.$Id
          ));
          esq.getEntityCollection(result => {
            const count = result.collection.getItems()[0].get("CountRecord");
            resolve(count);
          }, this);
        });
      },

      setNeedBlockOrganization: function() {
        let orderId = this.get("Id");
        let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "OrderProduct" });
        esq.addColumn("Id");
        esq.filters.add("MainFilter", esq.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.EQUAL, "Order", orderId));
        esq.getEntityCollection(function(result) {
          if (result.success) {
            let length = result.collection.collection.length;
            if (length > 0) {
              this.set("BtcNeedBlockOrganization", false);
            } else {
              this.set("BtcNeedBlockOrganization", true);
            }
          }
        }, this);
      },

      destroy: function() {
        this.unSubcribeBtechMessages();
        this.callParent(arguments);
      },

      subcribeBtechMessages: function() {
        Terrasoft.ServerChannel.on(Terrasoft.EventName.ON_MESSAGE, this.onBtcNewSMS, this);
      },

      unSubcribeBtechMessages: function() {
        Terrasoft.ServerChannel.un(Terrasoft.EventName.ON_MESSAGE, this.onBtcNewSMS, this);
      },

      onBtcNewSMS: function(scope, message) {
        if (this.destroyed || !message || message.Header.Sender !== "BtcDeletingOrderProduct") {
          return;
        }
        this.showInformationDialog(message.Body);
      },

      setEnabledOrderProductColumns: function() {
        this.$IsUserInRoleAccountantGroup = Terrasoft.SysValue.CURRENT_USER.roles.includes(
          expertus.db.const.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT);
      },

      getStatusEnabled: function() {
        this.$BtcIsVisibleAttribute = Terrasoft.SysValue.CURRENT_USER.roles.some(x => [
          expertus.db.const.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
          expertus.db.const.SYS_ADMIN_UNIT.ANALYST
        ].includes(x));
      },

      getEntityQuery: function(schemaName, columns, filters, sortColumn) {
        let select = this.Ext.create("Terrasoft.EntitySchemaQuery", {
          rootSchemaName: schemaName
        });
        for (let i = 0; i < columns.length; i++) {
          let currColumn = select.addColumn(columns[i]);
          if (!Ext.isEmpty(sortColumn) && columns[i] === sortColumn) {
            currColumn.orderDirection = Terrasoft.OrderDirection.ASC;
            currColumn.orderPosition = 1;
          }
        }
        if (filters) {
          for (let w = 0; w < filters.length; w++) {
            select.filters.addItem(filters[w]);
          }
        }
        return select;
      },

      btcSetContactEmail: function() {
        let contact = this.get("Contact");
        if (contact) {
          let filters = [];
          filters.push(this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.EQUAL, "CommunicationType.Id", "3f2d0f43-eab9-4025-8a87-6936abe598fd"));
          filters.push(this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.EQUAL, "Contact.Id", contact.value));
          let communicationTypeESQ = this.getEntityQuery("ContactCommunication",
            ["Id", "Contact"], filters);
          communicationTypeESQ.getEntityCollection(function(result) {
            let entities = result.collection;
            if (result.success && entities.getCount() === 0) {
              this.showInformationDialog("Основна пошта не знайдена.");
              this.set("BtcContactEmailLook", null);
              return;
            } else if (result.success && entities.getCount() > 0) {
              this.loadLookupDisplayValue("BtcContactEmailLook", entities.getByIndex(0).values.Id);
            }
          }, this);
        } else {
          this.set("BtcContactEmailLook", null);
        }
      },

      btcPaymentMethodChanged: function() {
        let paymentMethod = this.get("BtcPaymentMethod");
        if (paymentMethod && paymentMethod != null && paymentMethod.value == "471e65d3-b9fe-4b5d-8d33-dd46a770f21f") {
          let checkCamp = this.get("BtcLead")["BtcLeadCampaign.BtcAllowGP"];
          if (checkCamp === false) {
            this.showInformationDialog("Заборонено використовувати сценарій оплати “Післяплата”.");
            this.loadLookupDisplayValue("BtcPaymentMethod", "7b4cea82-ff18-4a16-9ac2-c2649748f55f");
            return;
          }
        } else {
          return;
        }
      },

      getActions: function() {
        let actionMenuItems = this.callParent(arguments);
        actionMenuItems.removeByKey("SendToVisa");
        actionMenuItems.removeByKey("CreateInvoice");
        return actionMenuItems;
      },

      btcApprovalOrderIndividualPrices: function() {
        let orderId = this.get("Id");
        if (orderId) {
          let args = {
            sysProcessName: "BtcApprovalOrderIndividualPrices",
            parameters: {
              OrderId: orderId
            }
          };
          ProcessModuleUtilities.executeProcess(args);
        }
      },

      preparePaidDocuments: function() {
        let orderId = this.get("Id");
        if (orderId) {
          let args = {
            sysProcessName: "EdlPreparePaidDocumentsProcess",
            parameters: {
              OrderId: orderId
            }
          };
          ProcessModuleUtilities.executeProcess(args);
        } else {
          this.showInformationDialog(this.get("Resources.Strings.BtcExceptionOrderId"));
        }
      },

      initMultiLookup: function() {},

      btcReload: function(messageJson) {
        let userId = messageJson.userId;
        let currentUserId = Terrasoft.SysValue.CURRENT_USER.value;
        if (userId == currentUserId) {
          this.reloadEntity();
        }
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "PreparePaidDocumentsButton",
        values: {
          itemType: 5,
          caption: "Сформувати платіжні документи",
          style: "green",
          click: {
            bindTo: "preparePaidDocuments"
          }
        },
        parentName: "LeftContainer",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "Numbere3cd23a8-23d5-47b6-a37b-9c8e11676675",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "Number",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcDateFrom",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 5,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcDateFrom",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "PaymentStatus",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 18,
            row: 0,
            layoutName: "Header"
          },
          enabled: true,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "Owner",
        values: {
          layout: {
            colSpan: 8,
            column: 10,
            row: 0,
            layoutName: "Header"
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcOurDetails",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 10,
            row: 1,
            layoutName: "Header"
          },
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcOrganization",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Header"
          },
          enabled: { bindTo: "BtcNeedBlockOrganization" },
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "PaymentAmount",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 18,
            row: 2,
            layoutName: "Header"
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcClientDetails",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 10,
            row: 2,
            layoutName: "Header"
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "Account",
        values: {
          layout: {
            colSpan: 10,
            column: 0,
            row: 2,
            layoutName: "Header"
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "BtcPaymentPercent",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 18,
            row: 3,
            layoutName: "Header"
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "BtcContactEmailLook",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 10,
            row: 3,
            layoutName: "Header"
          },
          enabled: false,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "Contact",
        values: {
          layout: {
            colSpan: 10,
            column: 0,
            row: 3,
            layoutName: "Header"
          },
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 12
      },
      {
        operation: "merge",
        name: "Amount",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 18,
            row: 4
          }
        }
      },
      {
        operation: "insert",
        name: "BtcPlanDate",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 10,
            row: 4,
            layoutName: "Header"
          },
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "BtcPaymentMethod",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "Header"
          },
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "BtcContractDate",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 18,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcContractDate",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "BtcDateGaranty",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 10,
            row: 5,
            layoutName: "Header"
          },
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 17
      },
      {
        operation: "insert",
        name: "BtcDateOfApproval",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 18,
            row: 6,
            layoutName: "Header"
          },
          enabled: false,
          tip: {
            content: {
              bindTo: "Resources.Strings.DATETIME1c5f5ca31c9a4359b258fb0db6ff48e6Tip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 19
      },
      {
        operation: "insert",
        name: "FLOATee426098-1cd5-4519-a7ac-169bb4851c65",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 5,
            row: 7,
            layoutName: "Header"
          },
          bindTo: "BtcPayment1",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 22
      },
      {
        operation: "insert",
        name: "BtcLead",
        values: {
          layout: {
            colSpan: 14,
            rowSpan: 1,
            column: 10,
            row: 7,
            layoutName: "Header"
          },
          enabled: true,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 23
      },
      {
        operation: "insert",
        name: "FLOAT6cb8c378-5d7a-4a6c-97fe-1f4fcf91ad51",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 5,
            row: 8,
            layoutName: "Header"
          },
          bindTo: "BtcPayment2",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 25
      },
      {
        operation: "insert",
        name: "BtcPrescript",
        values: {
          layout: {
            colSpan: 14,
            rowSpan: 1,
            column: 10,
            row: 8,
            layoutName: "Header"
          },
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 26
      },
      {
        operation: "insert",
        name: "FLOATc2abe019-4c41-49f7-a880-53e49d8002cc",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 5,
            row: 9,
            layoutName: "Header"
          },
          bindTo: "BtcPayment3",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 28
      },
      {
        operation: "insert",
        name: "BtcPaymentMethodChange",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 10,
            row: 9,
            layoutName: "Header"
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 29
      },
      {
        operation: "insert",
        name: "BtcPaymentMethodChangeDate",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 10,
            row: 10,
            layoutName: "Header"
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 30
      },
      {
        operation: "merge",
        name: "OrderProductTab",
        values: {
          order: 0
        }
      },
      {
        operation: "insert",
        name: "Tab0dbd005cTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab0dbd005cTabLabelTabCaption"
          },
          items: [],
          order: 1
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcSchema64081bbeDetailaab91239",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab0dbd005cTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "OrderPassportTab",
        values: {
          order: 9
        }
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 8
        }
      },
      {
        operation: "merge",
        name: "OrderDeliveryTab",
        values: {
          order: 2
        }
      },
      {
        operation: "merge",
        name: "OrderResultsTab",
        values: {
          order: 3
        }
      },
      {
        operation: "merge",
        name: "OrderHistoryTab",
        values: {
          order: 4
        }
      },
      {
        operation: "insert",
        name: "BtcSchemafb12e9f0Detail9e96d709",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "OrderHistoryTab",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcSchema64081bbeDetail2c279a60",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "OrderHistoryTab",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "CaseDetail7555b62f",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "OrderHistoryTab",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "LeadDetailV264a1bc2d",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "OrderHistoryTab",
        propertyName: "items",
        index: 7
      },
      {
        operation: "merge",
        name: "OrderVisaTab",
        values: {
          order: 6
        }
      },
      {
        operation: "merge",
        name: "OrderGeneralInformationTab",
        values: {
          order: 5
        }
      },
      {
        operation: "merge",
        name: "FileNotesTab",
        values: {
          order: 7
        }
      },
      {
        operation: "remove",
        name: "Client"
      },
      {
        operation: "remove",
        name: "PaymentAmountInfoButton"
      },
      {
        operation: "remove",
        name: "PaymentAmount"
      },
      {
        operation: "remove",
        name: "Status"
      },
      {
        operation: "remove",
        name: "Lead"
      },
      {
        operation: "remove",
        name: "Document"
      },
      {
        operation: "remove",
        name: "Invoice"
      }
    ]/**SCHEMA_DIFF*/
  };
});

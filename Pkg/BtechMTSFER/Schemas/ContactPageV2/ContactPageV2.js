define("ContactPageV2", [], function() {
  return {
    entitySchemaName: "Contact",

    attributes: {
      BtcOrder: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        lookupListConfig: {
          filter: function() {
            let filterGroup = this.Terrasoft.createFilterGroup();
            let contactId = this.get("Id");
            let accountId = this.get("Account").value;
            let filter = this.Terrasoft.createColumnFilterWithParameter(
              this.Terrasoft.ComparisonType.EQUAL, "Contact", contactId);
            let filter2 = this.Terrasoft.createColumnFilterWithParameter(
              this.Terrasoft.ComparisonType.EQUAL, "Account", accountId);
            filterGroup.addItem(filter);
            filterGroup.addItem(filter2);
            filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.OR;
            return filterGroup;
          }
        }
      }
    },

    messages: {
      BtcMTSFERContactReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    details: /**SCHEMA_DETAILS*/{
      OrderDetailV224c75864: {
        schemaName: "OrderDetailV2",
        entitySchemaName: "Order",
        filter: {
          detailColumn: "Contact",
          masterColumn: "Id"
        }
      },
      ContactCareerDetailV2e5cb76b3: {
        schemaName: "ContactCareerDetailV2",
        entitySchemaName: "ContactCareer",
        filter: {
          detailColumn: "Contact",
          masterColumn: "Id"
        }
      },
      ContractDetailV2a9927097: {
        schemaName: "ContractDetailV2",
        entitySchemaName: "Contract",
        filter: {
          detailColumn: "Contact",
          masterColumn: "Id"
        }
      },
      LeadDetailV2a39952a7: {
        schemaName: "LeadDetailV2",
        entitySchemaName: "Lead",
        filter: {
          detailColumn: "QualifiedContact",
          masterColumn: "Id"
        }
      },
      BtcOrderProductInContactDetail: {
        schemaName: "BtcOrderProductDetail",
        entitySchemaName: "OrderProduct",
        filter: {
          detailColumn: "BtcContact",
          masterColumn: "Id"
        },
        filterMethod: "myOrderProductDetailFilter"
      },
      CaseDetailc5b37910: {
        schemaName: "CaseDetail",
        entitySchemaName: "Case",
        filter: {
          detailColumn: "Contact",
          masterColumn: "Id"
        }
      },
      BtcLicensesDetailPurchased: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        detailElementsPrefix: "purchased",
        filter: {
          detailColumn: "BtcUcdContact",
          masterColumn: "Id"
        }
      },
      BtcLicensesDetailActive: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        detailElementsPrefix: "active",
        filter: {
          detailColumn: "BtcLookup1",
          masterColumn: "Id"
        }
      },
      BtcLicensesDetailConsignee: {
        schemaName: "BtcLicensesDetail",
        entitySchemaName: "BtcLicenses",
        detailElementsPrefix: "consignee",
        filter: {
          detailColumn: "BtcReceiver",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      GeneralInfoTabGroupClientDiscount: {
        "7c098a82-0e00-44e8-9c29-e07b553f6d9f": {
          uId: "7c098a82-0e00-44e8-9c29-e07b553f6d9f",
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
                attribute: "Type"
              },
              rightExpression: {
                type: 0,
                value: "60733efc-f36b-1410-a883-16d83cab0980",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcLPR: {
        "401a16fc-9afc-4403-a21b-3d5be4211836": {
          uId: "401a16fc-9afc-4403-a21b-3d5be4211836",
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
                attribute: "Type"
              },
              rightExpression: {
                type: 0,
                value: "60733efc-f36b-1410-a883-16d83cab0980",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcFiredManagerLeads: {
        "4ae8d002-e414-49da-b433-0067e08011af": {
          uId: "4ae8d002-e414-49da-b433-0067e08011af",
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
                value: "60733efc-f36b-1410-a883-16d83cab0980",
                dataValueType: 10
              }
            }
          ]
        },
        "f80939cb-98e8-48b4-81ff-dc01511eeab9": {
          uId: "f80939cb-98e8-48b4-81ff-dc01511eeab9",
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
      Tabc2340926TabLabelGroupfa979cab: {
        "f46c4ffe-ef20-4159-98d3-7a165140308a": {
          uId: "f46c4ffe-ef20-4159-98d3-7a165140308a",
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
      BtcServiceItem: {
        "93e09442-6f63-4fd7-9ba0-7456c6e720b0": {
          uId: "93e09442-6f63-4fd7-9ba0-7456c6e720b0",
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
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      btcReload: function(messageJson) {
        let userId = messageJson.userId;
        let currentUserId = Terrasoft.SysValue.CURRENT_USER.value;
        if (userId == currentUserId) {
          this.reloadEntity();
        }
      },

      phoneValidator: function(value) {
        let invalidMessage = "";
        let regExpString = "^380[0-9]{9}$";
        let isValid = true;
        let number = value || this.get("MobilePhone");
        isValid = (Ext.isEmpty(number) || new RegExp(regExpString).test(number));
        if (!isValid) {
          invalidMessage = "380XXXXXXXXX";
        }
        return { invalidMessage: invalidMessage };
      },

      setValidationConfig: function() {
        this.callParent(arguments);
        this.addColumnValidator("BtcEmailVerification", this.emailValidator); //Validation of field: "Email"
      },

      emailValidator: function() {
        let code = this.get("BtcEmailVerification");
        let message = "";
        const re = /[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?/;
        if (code && !re.test(code)) {
          message = "Некоректний формат";
        }
        return {
          invalidMessage: message
        };
      },

      init: function() {
        this.callParent(arguments);
        this.onSubscribeService();
        this.sandbox.subscribe("BtcMTSFERContactReload", this.btcReload, this);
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
        if (message.Header && message.Header.Sender !== "BtcLeadEventsNoteChange") {
          return;
        }
        if (message.Header.Sender == "BtcLeadEventsNoteChange" && message.Body) {
          this.reloadEntity();
        }
      },

      myOrderProductDetailFilter: function() {
        let mainFilterGroup = new this.Terrasoft.createFilterGroup();
        mainFilterGroup.add("BtcContact", this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUALS, "BtcContact", this.get("Id")));
        let filterGroup = new this.Terrasoft.createFilterGroup();
        filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.OR;
        filterGroup.add("Seminars", this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUALS,
          "Product.BtcLeadProduct.BtcMainProduct2.BtcMainProductType",
          "99992a76-e28b-49af-b796-1aa068842ed6"));
        filterGroup.add("School", this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUALS,
          "Product.BtcLeadProduct.BtcMainProduct2.BtcMainProductType",
          "5e33103c-8abb-476e-9a00-f54db5597ab1"));
        mainFilterGroup.add(filterGroup);
        return mainFilterGroup;
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "move",
        name: "Type",
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "Type",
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
        operation: "insert",
        name: "Surname58a3d36b-e566-4f35-95e2-7413e55268ac",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "ProfileContainer"
          },
          bindTo: "Surname",
          enabled: true
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "GivenNamebc22a2c6-1901-4ff5-8ba7-50f6db5405b3",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "ProfileContainer"
          },
          bindTo: "GivenName",
          enabled: true
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "MiddleName73215d22-21d5-4ed4-a648-bb839846ada1",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "ProfileContainer"
          },
          bindTo: "MiddleName",
          enabled: true
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "Job596dbb8a-bb26-42e8-9565-b0887da5e8f0",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "ProfileContainer"
          },
          bindTo: "Job",
          enabled: true,
          contentType: 5
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "JobTitleProfile",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 6
          },
          enabled: true
        }
      },
      {
        operation: "merge",
        name: "AccountMobilePhone",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 7
          }
        }
      },
      {
        operation: "merge",
        name: "AccountEmail",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 9
          }
        }
      },
      {
        operation: "insert",
        name: "BtcUkdDovidkoviSyst",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 10,
            layoutName: "ProfileContainer"
          },
          bindTo: "BtcUkdDovidkoviSyst",
          enabled: false
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "BtcUkdPeriodycaNeOsvita",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 11,
            layoutName: "ProfileContainer"
          },
          bindTo: "BtcUkdPeriodycaNeOsvita",
          enabled: false
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "BtcUkdPeriodycaOsvita",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 12,
            layoutName: "ProfileContainer"
          },
          bindTo: "BtcUkdPeriodycaOsvita",
          enabled: false
        },
        parentName: "ProfileContainer",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "Namec8109785-b8c3-49b4-9194-50493298f4e4",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "Name",
          enabled: false
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BOOLEAN3deb179f-9aaa-4107-b724-d89972efb0ac",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcCorporateClient",
          enabled: true
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "STRING414ca16c-8cd8-497e-b362-e12e2133c0fc",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 1,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcBitrixId"
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcLPRe00a0d9b-3121-459f-a6f5-b465a26c5862",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcLPR",
          enabled: true
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcPINCode2f8b5047-bde8-4db5-b8b6-b3a9bfd2964b",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 2,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcPINCode"
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "BOOLEANa8abbf25-96d0-496b-a5ed-6b2a258a32c1",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcEmailVerified"
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "STRINGfdd4506f-38aa-484e-b08f-ebc6648c556a",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 3,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcIPN",
          enabled: true
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "STRING77204647-130b-4e80-98ba-61d28792c535",
        values: {
          layout: {
            colSpan: 16,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcEmailVerification",
          enabled: true
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "STRING2a40184d-6db1-4daf-9800-791875b51678",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 4,
            column: 0,
            row: 5,
            layoutName: "ContactGeneralInfoBlock"
          },
          bindTo: "BtcContactNote",
          enabled: true,
          contentType: 0
        },
        parentName: "ContactGeneralInfoBlock",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGroup511ad546",
        values: {
          caption: {
            bindTo: "Resources.Strings.GeneralInfoTabGroup511ad546GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGridLayout2e6cd2d3",
        values: {
          itemType: 0,
          items: [],
          collapseEmptyRow: true
        },
        parentName: "GeneralInfoTabGroup511ad546",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcJobId3",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          bindTo: "BtcJobId3"
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcJobText",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          }
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Job",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1
          }
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcMacroJobField",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1
          }
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcContactUsersGroup3",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2
          }
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "BtcSalesGroupHead",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2
          },
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcSalesUnit",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3
          },
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "BtcSalesDirectionHead",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3
          },
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcSalesDirections",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4
          },
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcSupportGroup",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4
          },
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayout2e6cd2d3",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "ContactCareerDetailV2e5cb76b3",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "TabAppeal",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabAppealTabCaption"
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
        name: "TabAppealGroup1d4bffa7",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabAppealGroup1d4bffa7GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "TabAppeal",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "TabAppealGridLayout6840f728",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "TabAppealGroup1d4bffa7",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUP8d15fb67-506e-4052-96ed-fb35c5bded0e",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "TabAppealGridLayout6840f728"
          },
          bindTo: "BtcCaseCategory",
          enabled: true,
          contentType: 3
        },
        parentName: "TabAppealGridLayout6840f728",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "STRINGe46f5add-bcf4-4e79-84aa-a27128e37146",
        values: {
          layout: {
            colSpan: 16,
            rowSpan: 3,
            column: 8,
            row: 0,
            layoutName: "TabAppealGridLayout6840f728"
          },
          bindTo: "BtcSymptoms",
          enabled: true,
          contentType: 0
        },
        parentName: "TabAppealGridLayout6840f728",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "LOOKUP09504dbc-4b7b-415f-92a3-c35d143cbf16",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "TabAppealGridLayout6840f728"
          },
          bindTo: "BtcServiceItem",
          enabled: true,
          contentType: 3
        },
        parentName: "TabAppealGridLayout6840f728",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "LOOKUP21b6c5ab-dfd2-475b-9985-c3bf37dd1b3a",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "TabAppealGridLayout6840f728"
          },
          bindTo: "BtcOrder",
          enabled: true,
          contentType: 3
        },
        parentName: "TabAppealGridLayout6840f728",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "Files",
        values: {
          itemType: 2
        },
        parentName: "TabAppeal",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "CaseDetailc5b37910",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "TabAppeal",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "Tab4e915307TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab4e915307TabLabelTabCaption"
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
        name: "LeadDetailV2a39952a7",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab4e915307TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tabc2340926TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tabc2340926TabLabelTabCaption"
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
        name: "BtcLicensesDetailPurchased",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tabc2340926TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcLicensesDetailActive",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tabc2340926TabLabel",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcLicensesDetailConsignee",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tabc2340926TabLabel",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "Tabc2340926TabLabelGroupfa979cab",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tabc2340926TabLabelGroupfa979cabGroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tabc2340926TabLabel",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "Tabc2340926TabLabelGridLayout6a5225e0",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "Tabc2340926TabLabelGroupfa979cab",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "INTEGER71d56fbf-6c48-4dcf-bd92-5a99cd98f5ac",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tabc2340926TabLabelGridLayout6a5225e0"
          },
          bindTo: "BtcClassicUcd",
          tip: {
            content: {
              bindTo: "Resources.Strings.INTEGER71d56fbf6c484dcfbd925a99cd98f5acTip"
            }
          },
          enabled: false
        },
        parentName: "Tabc2340926TabLabelGridLayout6a5225e0",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab02a112cbTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab02a112cbTabLabelTabCaption"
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
        name: "OrderDetailV224c75864",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab02a112cbTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab3e853c54TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab3e853c54TabLabelTabCaption"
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
        name: "ContractDetailV2a9927097",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab3e853c54TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab2f5ea283TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab2f5ea283TabLabelTabCaption"
          },
          items: [],
          order: 7
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 6
      },
      {
        operation: "insert",
        name: "BtcOrderProductInContactDetail",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab2f5ea283TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "HistoryTab",
        values: {
          order: 8
        }
      },
      {
        operation: "move",
        name: "HistoryTab",
        parentName: "Tabs",
        propertyName: "tabs",
        index: 7
      },
      {
        operation: "merge",
        name: "Tab106c46b6TabLabel",
        values: {
          order: 3
        }
      },
      {
        operation: "merge",
        name: "BtcESputnikIdd87a8f0f-6914-4644-9ec6-7991cad919ad",
        values: {
          enabled: false
        }
      },
      {
        operation: "merge",
        name: "BtcESputnikCleanPhoneNumber",
        values: {
          enabled: false
        }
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
        name: "CommunicationChannelsTab",
        values: {
          order: 14
        }
      },
      {
        operation: "merge",
        name: "DoNotUseEmail",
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
        name: "DoNotUseSms",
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
        name: "DoNotUseSms",
        parentName: "CommunicationChannelsContainer",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "DoNotUseCall",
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
        name: "DoNotUseMail",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1
          }
        }
      },
      {
        operation: "merge",
        name: "NotesAndFilesTab",
        values: {
          order: 12
        }
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 13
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
        operation: "merge",
        name: "EngagementTab",
        values: {
          order: 11
        }
      },
      {
        operation: "remove",
        name: "AccountName"
      },
      {
        operation: "remove",
        name: "Surnamef11520e7-5fb8-4a87-9e3c-9a491888b38a"
      },
      {
        operation: "remove",
        name: "Owner"
      },
      {
        operation: "remove",
        name: "SalutationType"
      },
      {
        operation: "remove",
        name: "Gender"
      },
      {
        operation: "remove",
        name: "Age"
      },
      {
        operation: "remove",
        name: "GivenName10531517-a82a-49e7-8594-db6e40a91810"
      },
      {
        operation: "remove",
        name: "MiddleNamedc0c3887-28be-49ab-aaec-e56bea568a8e"
      },
      {
        operation: "remove",
        name: "Language"
      },
      {
        operation: "remove",
        name: "Dear"
      },
      {
        operation: "remove",
        name: "JobTabContainer"
      },
      {
        operation: "remove",
        name: "JobInformationControlGroup"
      },
      {
        operation: "remove",
        name: "JobInformationBlock"
      },
      {
        operation: "remove",
        name: "Job"
      },
      {
        operation: "remove",
        name: "JobTitle"
      },
      {
        operation: "remove",
        name: "Department"
      },
      {
        operation: "remove",
        name: "DecisionRole"
      },
      {
        operation: "remove",
        name: "ContactCareer"
      },
      {
        operation: "remove",
        name: "EmailDetailV2"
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
        name: "EventDetail"
      },
      {
        operation: "remove",
        name: "CampaignDetail"
      },
      {
        operation: "remove",
        name: "Files"
      },
      {
        operation: "move",
        name: "Activities",
        parentName: "HistoryTab",
        propertyName: "items",
        index: 2
      },
      {
        operation: "move",
        name: "Calls",
        parentName: "HistoryTab",
        propertyName: "items",
        index: 1
      }
    ]/**SCHEMA_DIFF*/
  };
});

define("BtcPrescriptPage", [], function() {
  return {
    entitySchemaName: "BtcPrescript",

    attributes: {
      IsModelItemsEnabled: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      PrintFormsFilter: {
        dependencies: [
          {
            columns: ["BtcPriceType", "BtcAudience"],
            methodName: "filterForms"
          }
        ]
      }
    },

    messages: {
      BtcMTSFERPrescriptReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      },
      FormFilter: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    details: /**SCHEMA_DETAILS*/{
      Files: {
        schemaName: "FileDetailV2",
        entitySchemaName: "BtcPrescriptFile",
        filter: {
          masterColumn: "Id",
          detailColumn: "BtcPrescript"
        }
      },
      VisaDetailV27589b597: {
        schemaName: "VisaDetailV2",
        entitySchemaName: "BtcPrescriptVisa",
        filter: {
          masterColumn: "Id",
          detailColumn: "BtcPrescript"
        }
      },
      ActivityDetailV233edc3c8: {
        schemaName: "ActivityDetailV2",
        entitySchemaName: "Activity",
        filter: {
          detailColumn: "BtcBtcPrescript",
          masterColumn: "Id"
        }
      },
      BtcSchema10a2016aDetail3b89472d: {
        schemaName: "BtcLotDetail",
        entitySchemaName: "BtcLot",
        filter: {
          detailColumn: "BtcLotNakaz",
          masterColumn: "Id"
        }
      },
      BtcSchemabbef6280Detailfb7e23b0: {
        schemaName: "BtcPrescriptInCampaniaDetail",
        entitySchemaName: "BtcPrescriptInCampania",
        filter: {
          detailColumn: "BtcPrescript",
          masterColumn: "Id"
        }
      },
      EmailDetailV254191b04: {
        schemaName: "EmailDetailV2",
        entitySchemaName: "Activity",
        filter: {
          detailColumn: "BtcBtcPrescript",
          masterColumn: "Id"
        }
      },
      BtcSchema7550244aDetail4e6df59b: {
        schemaName: "BtcSupscriptionPeriodsDetail",
        entitySchemaName: "BtcSupscriptionPeriods",
        filter: {
          detailColumn: "BtcBtcPrescript",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcActionCondition: {
        "6e76fe6e-149f-40bc-af3b-bbff4bc6bc1a": {
          uId: "6e76fe6e-149f-40bc-af3b-bbff4bc6bc1a",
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
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcActionRecipient: {
        "3a121fdf-a5b6-4083-803c-a0c2cef09c8c": {
          uId: "3a121fdf-a5b6-4083-803c-a0c2cef09c8c",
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
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOrderManagerGroup: {
        "9d4c2714-f71b-4f64-8b35-5f815c481a48": {
          uId: "9d4c2714-f71b-4f64-8b35-5f815c481a48",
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
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcActionType: {
        "144feb86-ad7d-474e-bc4b-f7d8b298fc9d": {
          uId: "144feb86-ad7d-474e-bc4b-f7d8b298fc9d",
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
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "3acf670e-99bc-465a-bd18-0e5472160ebe",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        },
        "21193031-2dee-40b2-9500-2876724d44d9": {
          uId: "21193031-2dee-40b2-9500-2876724d44d9",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "BtcOrderType",
          comparisonType: 3,
          autoClean: true,
          autocomplete: true,
          type: 1,
          attribute: "BtcPriceType"
        },
        "28b9667b-2a11-4d99-b0e6-064a8affe35b": {
          uId: "28b9667b-2a11-4d99-b0e6-064a8affe35b",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 2,
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "3acf670e-99bc-465a-bd18-0e5472160ebe",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDiscount: {
        "06dc6859-4aba-424c-b7ef-580cacb7a8c7": {
          uId: "06dc6859-4aba-424c-b7ef-580cacb7a8c7",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 2,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcActionType"
              },
              rightExpression: {
                type: 0,
                value: "a07e0197-cdc8-4cb8-b073-3defd976ae85",
                dataValueType: 10
              }
            }
          ]
        },
        "922cfbf3-3fd6-4a5d-bab1-ed1acc4d3115": {
          uId: "922cfbf3-3fd6-4a5d-bab1-ed1acc4d3115",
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
                attribute: "BtcActionType"
              },
              rightExpression: {
                type: 0,
                value: "a07e0197-cdc8-4cb8-b073-3defd976ae85",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDiscountMonthes: {
        "5ed45c1b-e139-42e7-80b1-1bc0dec6a840": {
          uId: "5ed45c1b-e139-42e7-80b1-1bc0dec6a840",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 2,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcActionType"
              },
              rightExpression: {
                type: 0,
                value: "0ea350b1-191a-4a3b-9609-f5f7b818ac9c",
                dataValueType: 10
              }
            }
          ]
        },
        "bd63a0e2-d21a-4626-b7a7-b7831d6fc1dd": {
          uId: "bd63a0e2-d21a-4626-b7a7-b7831d6fc1dd",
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
                attribute: "BtcActionType"
              },
              rightExpression: {
                type: 0,
                value: "0ea350b1-191a-4a3b-9609-f5f7b818ac9c",
                dataValueType: 10
              }
            }
          ]
        },
        "f410aeb8-4bcb-442c-b95f-a59b829f9459": {
          uId: "f410aeb8-4bcb-442c-b95f-a59b829f9459",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 2,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcActionType"
              },
              rightExpression: {
                type: 0,
                value: "0ea350b1-191a-4a3b-9609-f5f7b818ac9c",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcActionRecipientContact: {
        "3d970961-565a-4176-823b-77a4e160ee55": {
          uId: "3d970961-565a-4176-823b-77a4e160ee55",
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
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOrder: {
        "472b6415-2519-4293-b564-7ef11e08e235": {
          uId: "472b6415-2519-4293-b564-7ef11e08e235",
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
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "a7f84126-1bf5-4953-ab1c-4f6533ba092a",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcResponsible: {
        "0f91a732-b424-42a8-b698-a0b015ce56f3": {
          uId: "0f91a732-b424-42a8-b698-a0b015ce56f3",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "CreatedBy"
            }
          },
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "656a1c6b-1bb4-48c0-b3ae-487f18a9e74f",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "3acf670e-99bc-465a-bd18-0e5472160ebe",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDate: {
        "5ddf4a25-1b19-4ca3-a560-e8bce0e660b2": {
          uId: "5ddf4a25-1b19-4ca3-a560-e8bce0e660b2",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "CreatedOn"
            }
          },
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "656a1c6b-1bb4-48c0-b3ae-487f18a9e74f",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPriceType"
              },
              rightExpression: {
                type: 0,
                value: "3acf670e-99bc-465a-bd18-0e5472160ebe",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcLotValidityDate: {
        "0ac4e787-c0ca-425b-8cfb-7a75b34798e6": {
          uId: "0ac4e787-c0ca-425b-8cfb-7a75b34798e6",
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
                value: true,
                dataValueType: 12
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
      BtcPeriodsPrepayment: {
        "1c1d6a5f-f565-4a09-bf8e-97a0a45cac75": {
          uId: "1c1d6a5f-f565-4a09-bf8e-97a0a45cac75",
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
                attribute: "BtcAudience"
              },
              rightExpression: {
                type: 0,
                value: "db8a1d44-23f8-4508-a822-4dd534572551",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcSchema7550244aDetail88d93928: {
        "4e4109fb-7c93-4eb3-84ec-3b6088981987": {
          uId: "4e4109fb-7c93-4eb3-84ec-3b6088981987",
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
                attribute: "BtcAudience"
              },
              rightExpression: {
                type: 0,
                value: "db8a1d44-23f8-4508-a822-4dd534572551",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcSubscriptionPeriodsText: {
        "5f3aae06-a549-4033-b486-1587498bfb1c": {
          uId: "5f3aae06-a549-4033-b486-1587498bfb1c",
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
                attribute: "BtcAudience"
              },
              rightExpression: {
                type: 0,
                value: "db8a1d44-23f8-4508-a822-4dd534572551",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcAudience"
              },
              rightExpression: {
                type: 0,
                value: "e86f54e5-8c2c-4d0b-9872-5d2ec78f17f5",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcSchema7550244aDetail4e6df59b: {
        "c46385c4-e32f-4fc0-a5c0-413067750572": {
          uId: "c46385c4-e32f-4fc0-a5c0-413067750572",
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
                attribute: "BtcAudience"
              },
              rightExpression: {
                type: 0,
                value: "db8a1d44-23f8-4508-a822-4dd534572551",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcAudience"
              },
              rightExpression: {
                type: 0,
                value: "e86f54e5-8c2c-4d0b-9872-5d2ec78f17f5",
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
        this.sandbox.subscribe("BtcMTSFERPrescriptReload", this.btcReload, this);
        this.subcribeBtechMessages();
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
        if (this.destroyed || !message) { //message.Body
          return;
        }
        if (message.Header.Sender === "BtcSupscriptionPeriodsEvents" && message.Body === "UpdatePrescript") {
          this.reloadEntity();
        }
      },

      btcReload: function(messageJson) {
        let userId = messageJson.userId;
        let currentUserId = Terrasoft.SysValue.CURRENT_USER.value;
        if (userId == currentUserId) {
          this.reloadEntity();
        }
      },

      filterForms: function() {
        this.initCardPrintForms2();
        this.sandbox.publish("FormFilter", {
          priceTypeId: this.get("BtcPriceType") ? this.get("BtcPriceType").value : "",
          audience: this.get("BtcAudience") ? this.get("BtcAudience").value : ""
        });
      },

      onEntityInitialized: function() {
        this.callParent(arguments);
        let orderStage = this.get("BtcOrderStage");
        if (orderStage) {
          if (orderStage.value == "d1f5c2b3-31a0-4c51-8eb4-6a9d056f18f7" ||
            orderStage.value == "095b5063-1ffd-4118-a860-a2c35739fb79") {
            this.set("IsModelItemsEnabled", false);
          } else {
            this.set("IsModelItemsEnabled", true);
          }
        }
        this.filterForms();
      },

      initCardPrintForms: function() {},

      initCardPrintForms2: function(callback, scope) {
        let reportsEsq = this.getModulePrintFormsESQ();
        this.initCardPrintFormsEsqFilters(reportsEsq);
        reportsEsq.getEntityCollection(function(result) {
          if (this.destroyed) {
            return;
          }
          if (result.success && !result.collection.isEmpty()) {
            let resultCollection = result.collection;
            let printFormsMenuCollection;
            let btcPriceType = this.get("BtcPriceType");
            if (btcPriceType && btcPriceType.value) {
              let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "BtcPrintFormsFiltration" });
              esq.addColumn("BtcPrintForm");
              esq.addColumn("BtcAudience");
              esq.addColumn("BtcPriceType");
              let filter = this.Terrasoft.createColumnFilterWithParameter(
                this.Terrasoft.ComparisonType.EQUAL, "BtcPriceType", btcPriceType.value);
              esq.filters.add("filter", filter);
              esq.getEntityCollection(function(result) {
                if (result.success && result.collection.collection.items.length > 0) {
                  let res = result.collection.collection.items;
                  let btcAudience = this.get("BtcAudience");
                  if (btcAudience && btcAudience.value) {
                    let formElement = res.filter(function(element) {
										  return element.values.BtcAudience && element.values.BtcAudience.value === btcAudience.value;
                    });
                    if (formElement) {
                      printFormsMenuCollection = resultCollection.filterByFn(function(item) {
                        return item.values && formElement.some(function(element2) {
                          return element2.values.BtcPrintForm && item.values.Id == element2.values.BtcPrintForm.value;
                        }) ? item.get("ShowInCard") === true : item.get("ShowInCard") === false;
                      }, this);
                      this.preparePrintForms(printFormsMenuCollection, callback, this);
                    } else {

                    }
                  } else {
                    printFormsMenuCollection = resultCollection.filterByFn(function(item) {
                      return item.values && res.some(function(element) {
                        return element.values.BtcPrintForm && element.values.BtcPrintForm.value === item.values.Id && !element.values.BtcAudience;
                      }) ? item.get("ShowInCard") === true : item.get("ShowInCard") === false;
                    }, this);
                    this.preparePrintForms(printFormsMenuCollection, callback, this);
                  }
                }
              }, this);
            } else {
              printFormsMenuCollection = resultCollection.filterByFn(function(item) {
                return item.get("ShowInCard") === true;
              }, this);
              this.preparePrintForms(printFormsMenuCollection, callback, this);
            }
          } else {
            Ext.callback(callback, scope || this);
          }
        }, this);
      },

      preparePrintForms: function(printFormsMenuCollection, callback, scope) {
        this.preparePrintFormsMenuCollection(printFormsMenuCollection);
        printFormsMenuCollection.each(function(item) {
          item.set("Click", { bindTo: "generateCardPrintForm" });
        }, this);
        let printMenuItems = this.preparePrintButtonCollection(this.moduleCardPrintFormsCollectionName);
        printMenuItems.loadAll(printFormsMenuCollection);
        this.set(this.moduleCardPrintFormsCollectionName, printMenuItems);
        this.getCardPrintButtonVisible();
        Ext.callback(callback, scope || this);
      }
    },
    dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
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
        name: "DATETIMEb8d93997-d448-4ad0-a06d-54f027a84519",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 8,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcDate",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcName16edc003-858b-4d55-bf80-98088f6bd24d",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcName",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "LOOKUPb2ef164c-26df-4219-984e-713d367a04d4",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 14,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcResponsible",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "LOOKUP806b4238-a193-471e-b1e5-5f40d0698e17",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 8,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcActionType",
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "LOOKUP8f7a97f5-df2d-49a6-a942-79ca0c13d376",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcPriceType",
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "STRING313fee17-dc5c-477c-88d4-9089a29b157c",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 14,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcDescription",
          enabled: true,
          contentType: 0
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcDiscount2fc09173-2a49-4663-adcb-056b93721917",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 8,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcDiscount"
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "LOOKUP2f9688be-0032-415c-a184-2480122716ab",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcActionRecipient",
          enabled: true,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "LOOKUP846b6dcb-2c18-451e-a4b2-14a87502cecc",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 14,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcOrder",
          enabled: true,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcDiscountMonthesfca392cb-2482-4755-a142-9d8304bfb5fe",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 8,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcDiscountMonthes"
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "LOOKUPc124a6af-0731-42b8-844a-7baa6540049b",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcActionRecipientContact",
          enabled: true,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "BtcLotValidityDate7ad86d30-ce67-4644-b537-25edc74fccfa",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 14,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcLotValidityDate"
        },
        parentName: "Header",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "BOOLEAN7a36b8d3-f3e8-460c-a943-5baa4824fa65",
        values: {
          layout: {
            colSpan: 3,
            rowSpan: 1,
            column: 14,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcSet",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "STRINGac154c42-fb8a-4af4-9bb3-571dda737ce0",
        values: {
          layout: {
            colSpan: 16,
            rowSpan: 1,
            column: 8,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcMarketingPromotion",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "LOOKUPcab026b3-3db2-41fe-bd9b-42b6d1f2c086",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcAudience",
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "STRING05aac3fb-dff1-4e34-a5ec-6d4195446d95",
        values: {
          layout: {
            colSpan: 14,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcSubscriptionPeriodsText",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "TabBasicInformation",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabBasicInformationTabCaption"
          },
          items: [],
          order: 0
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcSchema10a2016aDetail3b89472d",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "TabBasicInformation",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcSchemabbef6280Detailfb7e23b0",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "TabBasicInformation",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcSchema7550244aDetail4e6df59b",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "TabBasicInformation",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "Tab28328feeTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabVisaCaption"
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
        name: "VisaDetailV27589b597",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab28328feeTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "EmailDetailV254191b04",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab28328feeTabLabel",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Tab047dc743TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab047dc743TabLabelTabCaption"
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
        name: "ActivityDetailV233edc3c8",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab047dc743TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "NotesAndFilesTab",
        values: {
          caption: {
            bindTo: "Resources.Strings.NotesAndFilesTabCaption"
          },
          items: [],
          order: 3
        },
        parentName: "Tabs",
        propertyName: "tabs",
        index: 3
      },
      {
        operation: "insert",
        name: "Files",
        values: {
          itemType: 2
        },
        parentName: "NotesAndFilesTab",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "NotesControlGroup",
        values: {
          itemType: 15,
          caption: {
            bindTo: "Resources.Strings.NotesGroupCaption"
          },
          items: []
        },
        parentName: "NotesAndFilesTab",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Notes",
        values: {
          bindTo: "BtcNotes",
          dataValueType: 1,
          contentType: 4,
          layout: {
            column: 0,
            row: 0,
            colSpan: 24
          },
          labelConfig: {
            visible: false
          },
          controlConfig: {
            imageLoaded: {
              bindTo: "insertImagesToNotes"
            },
            images: {
              bindTo: "NotesImagesCollection"
            }
          }
        },
        parentName: "NotesControlGroup",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 4
        }
      }
    ]/**SCHEMA_DIFF*/
  };
});

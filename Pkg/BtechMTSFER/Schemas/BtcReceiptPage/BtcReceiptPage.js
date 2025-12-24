define("BtcReceiptPage", [], function() {
  return {
    entitySchemaName: "BtcReceipt",

    messages: {
      BtcMTSFERReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      },
      BtcGetRecordId: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    details: /**SCHEMA_DETAILS*/{
      Files: {
        schemaName: "FileDetailV2",
        entitySchemaName: "BtcReceiptFile",
        filter: {
          masterColumn: "Id",
          detailColumn: "BtcReceipt"
        }
      },
      BtcReceiptDetail: {
        schemaName: "BtcReceiptDetail",
        entitySchemaName: "BtcReceipt",
        filter: {
          detailColumn: "BtcMainReceipt",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcDateDocument: {
        "057dd666-8aaa-40d5-95c4-a8305edc1b86": {
          uId: "057dd666-8aaa-40d5-95c4-a8305edc1b86",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDocument: {
        "e5fd5e43-f515-49ad-be59-a71f66d2e94e": {
          uId: "e5fd5e43-f515-49ad-be59-a71f66d2e94e",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOperationCode: {
        "35f862b6-a6f6-402e-b55c-3e7485a8b308": {
          uId: "35f862b6-a6f6-402e-b55c-3e7485a8b308",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCorrespondent: {
        "2e977c78-55b5-4407-a745-a18c1fc02927": {
          uId: "2e977c78-55b5-4407-a745-a18c1fc02927",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcReceiptStatus: {
        "a47d6847-341f-4df6-9710-ec7c2763fc41": {
          uId: "a47d6847-341f-4df6-9710-ec7c2763fc41",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcRaspredelenie: {
        "40bfb595-33ac-4d0f-80f6-3b5555004e34": {
          uId: "40bfb595-33ac-4d0f-80f6-3b5555004e34",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPovernennya: {
        "44dfe4be-2927-4f23-8519-b0585288ae73": {
          uId: "44dfe4be-2927-4f23-8519-b0585288ae73",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOrganizationEdrpou: {
        "2e3f0d49-39c5-433c-84be-402dcc19558a": {
          uId: "2e3f0d49-39c5-433c-84be-402dcc19558a",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcAccount: {
        "1052dbf8-4d62-4eea-a858-4b96bdc75d01": {
          uId: "1052dbf8-4d62-4eea-a858-4b96bdc75d01",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCorrespondentEdrpou: {
        "3482d355-3c86-42ec-8e51-35ece634cd0e": {
          uId: "3482d355-3c86-42ec-8e51-35ece634cd0e",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOrganizationBankAccount: {
        "ba13cc94-3416-4432-a82e-484c452aa49a": {
          uId: "ba13cc94-3416-4432-a82e-484c452aa49a",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCorrespondentBank: {
        "50a22c95-ffc8-4029-a2fd-178f9d8074f4": {
          uId: "50a22c95-ffc8-4029-a2fd-178f9d8074f4",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCorrespondentMFOBank: {
        "05e165c6-e6f3-41fc-a33d-b94e76e31f7c": {
          uId: "05e165c6-e6f3-41fc-a33d-b94e76e31f7c",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcSupplier: {
        "f8f0cc0a-12f3-476c-8fc6-7ce3ef8f3528": {
          uId: "f8f0cc0a-12f3-476c-8fc6-7ce3ef8f3528",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPurposeOfPayment: {
        "9f021074-2730-413d-90b3-5d2924df86ae": {
          uId: "9f021074-2730-413d-90b3-5d2924df86ae",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCorrespondentAccount: {
        "851861f9-922e-4eb9-bd67-bc1a678ba0a0": {
          uId: "851861f9-922e-4eb9-bd67-bc1a678ba0a0",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcRozpodileno: {
        "80555a1c-2b01-4b51-b161-942ddf7eae1d": {
          uId: "80555a1c-2b01-4b51-b161-942ddf7eae1d",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      Tab011e79e4TabLabel: {
        "a0857c7f-a6b0-4254-8fb7-67a4c61faffe": {
          uId: "a0857c7f-a6b0-4254-8fb7-67a4c61faffe",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcContact: {
        "54227c52-aef4-4c8f-b93c-94c022b7bbbc": {
          uId: "54227c52-aef4-4c8f-b93c-94c022b7bbbc",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcBuyerSupplierDocument: {
        "663a84f7-381a-44ac-9d89-4fd732e9b770": {
          uId: "663a84f7-381a-44ac-9d89-4fd732e9b770",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1",
                dataValueType: 10
              }
            }
          ]
        },
        "f0397131-1ad3-403f-a7dc-9247356e4f16": {
          uId: "f0397131-1ad3-403f-a7dc-9247356e4f16",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOperationType: {
        "72f4d61b-b628-4712-8e64-4d7312fdac71": {
          uId: "72f4d61b-b628-4712-8e64-4d7312fdac71",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcAmount: {
        "5c3a7c50-b014-4685-a470-904661357f63": {
          uId: "5c3a7c50-b014-4685-a470-904661357f63",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcOrganisationMFO: {
        "4277e842-d2c2-4d95-900b-46de6408ec3d": {
          uId: "4277e842-d2c2-4d95-900b-46de6408ec3d",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcMainReceipt: {
        "2cfee726-cf98-409d-ba33-e2a05d1f4d45": {
          uId: "2cfee726-cf98-409d-ba33-e2a05d1f4d45",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcSupplierBillingInfo: {
        "db117340-ba45-4282-9c19-dc66a75643d2": {
          uId: "db117340-ba45-4282-9c19-dc66a75643d2",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcAccountBillingInfo: {
        "650629fe-df24-4cf4-8d19-883112747417": {
          uId: "650629fe-df24-4cf4-8d19-883112747417",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCurrency: {
        "5b260f54-ba69-4bdb-8bad-aca35dfdfaad": {
          uId: "5b260f54-ba69-4bdb-8bad-aca35dfdfaad",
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
                attribute: "BtcOperationType"
              },
              rightExpression: {
                type: 0,
                value: "240d27d2-e4fb-43ca-8418-3c729b2c1503",
                dataValueType: 10
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      onEntityInitialized: function() {
        this.callParent(arguments);
        this.set("BtcIsManualRecord", true);
        let btcOperationType = this.get("BtcOperationType");
        if (!btcOperationType) {
          this.loadLookupDisplayValue("BtcOperationType", "ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1");
        }
      },

      init: function() {
        this.callParent(arguments);
        this.sandbox.subscribe("BtcGetRecordId", this.getRecordId, this);
        this.sandbox.subscribe("BtcMTSFERReload", this.reloadEntity, this);
      },

      getRecordId: function() {
        return this.get("Id");
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcName",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcAmount",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 19,
            row: 0
          },
          bindTo: "BtcAmount",
          tip: {
            content: {
              bindTo: "Resources.Strings.BtcAmountTip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcAccount",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 2
          },
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "BtcReceiptStatus",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 19,
            row: 1,
            layoutName: "Header"
          },
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcSupplier",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 2
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "Tab011e79e4TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab011e79e4TabLabelTabCaption"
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
        name: "NotesAndFilesTab",
        values: {
          caption: {
            bindTo: "Resources.Strings.NotesAndFilesTabCaption"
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
          order: 2
        }
      },
      {
        operation: "insert",
        name: "BtcDateDocument",
        values: {
          layout: {
            colSpan: 4,
            rowSpan: 1,
            column: 15,
            row: 0
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcOperationType",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 0
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "BtcOrder",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 15,
            row: 1
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcOperationDate",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 1
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "BtcBuyerSupplierDocument",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 1
          },
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcRozpodileno",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 19,
            row: 2
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcDocument",
        values: {
          layout: {
            colSpan: 4,
            rowSpan: 1,
            column: 15,
            row: 2
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "BtcRaspredelenie",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 19,
            row: 3
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "BtcOperationCode",
        values: {
          layout: {
            colSpan: 4,
            rowSpan: 1,
            column: 15,
            row: 3
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "BtcContact",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 3
          },
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "BtcPovernennya",
        values: {
          layout: {
            colSpan: 5,
            rowSpan: 1,
            column: 19,
            row: 4
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "BtcIsDuplicate",
        values: {
          layout: {
            colSpan: 4,
            rowSpan: 1,
            column: 15,
            row: 4
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "BtcOrganisationMFO",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 4
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 17
      },
      {
        operation: "insert",
        name: "BtcCorrespondentMFOBank",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 4
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 18
      },
      {
        operation: "insert",
        name: "BtcCorrespondentBank",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "Header"
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 19
      },
      {
        operation: "insert",
        name: "BtcCorrespondent",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 5
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 20
      },
      {
        operation: "insert",
        name: "BtcMainReceipt",
        values: {
          layout: {
            colSpan: 9,
            rowSpan: 1,
            column: 15,
            row: 5
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 21
      },
      {
        operation: "insert",
        name: "BtcOrganizationEdrpou",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 6
          },
          enabled: false,
          tip: {
            content: {
              bindTo: "Resources.Strings.BtcOrganizationEdrpouTip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 22
      },
      {
        operation: "insert",
        name: "BtcCorrespondentEdrpou",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 6
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 23
      },
      {
        operation: "insert",
        name: "BtcOrganizationBankAccount",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 7
          },
          enabled: false,
          tip: {
            content: {
              bindTo: "Resources.Strings.BtcOrganizationBankAccountTip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 24
      },
      {
        operation: "insert",
        name: "BtcCorrespondentAccount",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 7
          },
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 25
      },
      {
        operation: "insert",
        name: "BtcSupplierBillingInfo",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 8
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
        name: "BtcAccountBillingInfo",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 7,
            row: 8
          },
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 27
      },
      {
        operation: "insert",
        name: "BtcPurposeOfPayment",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 9
          },
          enabled: false,
          contentType: 0
        },
        parentName: "Header",
        propertyName: "items",
        index: 28
      },
      {
        operation: "insert",
        name: "BtcCurrency",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 10
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 29
      },
      {
        operation: "insert",
        name: "BtcReceiptDetail",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tab011e79e4TabLabel",
        propertyName: "items",
        index: 0
      }
    ]/**SCHEMA_DIFF*/
  };
});

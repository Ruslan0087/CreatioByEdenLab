define("OrderProductPageV2", [
  "ServiceHelper",
  "@expertus"
], function(
  ServiceHelper,
  expertus
) {
  return {
    entitySchemaName: "OrderProduct",

    attributes: {
      IsUserInRoleAccountantGroup: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        type: Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
        value: false
      },
      Order: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        lookupListConfig: {
          columns: ["Account", "Contact", "BtcOrderStage"]
        }
      },
      BtcContact: {
        dataValueType: Terrasoft.DataValueType.LOOKUP,
        lookupListConfig: {
          filter: function() {
            let filterGroup = this.Terrasoft.createFilterGroup();
            if (this.get("Order").Account) {
              let filter = this.Terrasoft.createColumnFilterWithParameter(
                this.Terrasoft.ComparisonType.EQUAL, "Account", this.get("Order").Account.value);
              filterGroup.addItem(filter);
            } else if (this.get("Order").Contact) {
              let filter2 = this.Terrasoft.createColumnFilterWithParameter(
                this.Terrasoft.ComparisonType.EQUAL, "Id", this.get("Order").Contact.value);

              filterGroup.addItem(filter2);
            }
            filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;
            return filterGroup;
          }
        },
        dependencies: [
          {
            columns: ["BtcContact"],
            methodName: "setBtcContactEmail"
          }
        ]
      }
    },
    messages: {
      BtcMTSFERValidDate: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      Product: {
        BindParameterEnabledProductToCustomProduct: {
          uId: "fb51ab61-3d08-4aba-970d-166a5dbacab3",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "CustomProduct"
              }
            }
          ],
          removed: true
        },
        BindParameterRequiredProductToCustomProduct: {
          uId: "089d90d1-fb64-4b2d-b07c-9e38fe025528",
          enabled: false,
          ruleType: 0,
          property: 2,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "CustomProduct"
              }
            }
          ],
          removed: true
        },
        "6e54699c-a26d-4423-891e-44e6e4d7312c": {
          uId: "6e54699c-a26d-4423-891e-44e6e4d7312c",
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
                value: "й",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "и",
                dataValueType: 1
              }
            }
          ]
        }
      },
      CustomProduct: {
        BindParameterEnabledCustomProductToProduct: {
          uId: "05c93d30-579b-4c62-a5f9-1cbd86f74147",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "Product"
              }
            }
          ],
          removed: true
        }
      },
      Price: {
        BindParameterEnabledCustomProductToProduct: {
          uId: "2a72e4f2-214b-40eb-8d51-7a5f2913d1b4",
          enabled: true,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: "пві",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "аыва",
                dataValueType: 1
              }
            }
          ]
        },
        "c1e018a9-4279-4458-8388-4d71d832666b": {
          uId: "c1e018a9-4279-4458-8388-4d71d832666b",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: "кк",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "11",
                dataValueType: 1
              }
            }
          ]
        }
      },
      PriceList: {
        EnabledPriceList: {
          uId: "f5cdf9fc-200d-4a9c-af0e-365b3deefd1e",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "Product"
              }
            }
          ],
          removed: true
        }
      },
      Name: {
        BindParameterEnabledName: {
          uId: "53a43ce5-7daf-4496-a79e-61b140e3a2ee",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: true
              },
              rightExpression: {
                type: 0,
                value: false
              }
            }
          ],
          removed: true
        }
      },
      TotalAmount: {
        BindParameterEnabledTotalAmount: {
          uId: "eb3d1a97-1cc0-4c29-b2b9-2e198ed1bc1a",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: true
              },
              rightExpression: {
                type: 0,
                value: false
              }
            }
          ],
          removed: true
        }
      },
      PrimaryTotalAmount: {
        BindParameterEnabledPrimaryTotalAmount: {
          uId: "1d708755-d952-478d-9de9-f5784295edef",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: true
              },
              rightExpression: {
                type: 0,
                value: false
              }
            }
          ],
          removed: true
        }
      },
      DiscountTax: {
        BindParameterEnabledDiscountTax: {
          uId: "e41f5c06-0c93-468e-9b1e-1780f0b879c8",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: true
              },
              rightExpression: {
                type: 0,
                value: false
              }
            }
          ],
          removed: true
        }
      },
      TaxAmount: {
        BindParameterEnabledTaxAmount: {
          uId: "53781def-8a50-4c7a-9479-15c7b113ed10",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: "фів",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "йуц",
                dataValueType: 1
              }
            }
          ],
          removed: true
        },
        "ea6da0c4-3bef-44ec-8ade-df065758a050": {
          uId: "ea6da0c4-3bef-44ec-8ade-df065758a050",
          enabled: true,
          removed: true,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: "1",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "3",
                dataValueType: 1
              }
            }
          ]
        },
        "f2d4875a-b2d7-432c-bd8c-78ef27251232": {
          uId: "f2d4875a-b2d7-432c-bd8c-78ef27251232",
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
                value: "е",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "м",
                dataValueType: 1
              }
            }
          ]
        }
      },
      PrimaryTaxAmount: {
        BindParameterEnabledPrymaryTaxAmount: {
          uId: "53daed3b-557b-46c7-a645-e78729a46cee",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: true
              },
              rightExpression: {
                type: 0,
                value: false
              }
            }
          ],
          removed: true
        }
      },
      PrimaryAmount: {
        BindParameterEnabledPrimaryAmount: {
          uId: "867edae8-548c-453d-922b-b3054127d8c4",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: true
              },
              rightExpression: {
                type: 0,
                value: false
              }
            }
          ],
          removed: true
        }
      },
      BtcFullName: {
        "39726442-bc56-4608-95e5-e9fff1f9b532": {
          uId: "39726442-bc56-4608-95e5-e9fff1f9b532",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "Product",
              attributePath: "BtcFullName"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "Product"
              }
            }
          ]
        }
      },
      Order: {
        "a2ab4f3d-eeff-4264-a1c2-7e4642109bcd": {
          uId: "a2ab4f3d-eeff-4264-a1c2-7e4642109bcd",
          enabled: false,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Contact.Account",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcReceiver",
          attributePath: "Account"
        },
        "ad8b193c-c04c-45c0-9f29-9150a2af0075": {
          uId: "ad8b193c-c04c-45c0-9f29-9150a2af0075",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Contact",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcContact"
        },
        "9dcf490b-3375-4fe5-b8f0-c8dcd094655b": {
          uId: "9dcf490b-3375-4fe5-b8f0-c8dcd094655b",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "Contact.Account",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcContact",
          attributePath: "Account"
        },
        "5eeee73d-31cb-48a5-9fcb-8b154b737cdf": {
          uId: "5eeee73d-31cb-48a5-9fcb-8b154b737cdf",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Contact",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcReceiver"
        },
        "756003c0-5194-4b42-b085-6481f1e4c129": {
          uId: "756003c0-5194-4b42-b085-6481f1e4c129",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Contact.Account",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcReceiver",
          attributePath: "Account"
        }
      },
      BtcContactEmailLook: {
        "fc53e834-65f3-44b4-8534-311dd75ebd5b": {
          uId: "fc53e834-65f3-44b4-8534-311dd75ebd5b",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "Contact",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "BtcContact"
        },
        "2a12f21d-9d1a-4054-b9cd-fe93da765677": {
          uId: "2a12f21d-9d1a-4054-b9cd-fe93da765677",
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
        "97cc6d03-dfa0-437f-bfef-a236b44c193f": {
          uId: "97cc6d03-dfa0-437f-bfef-a236b44c193f",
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
        "3291fb4a-bd2d-4ec6-bdbc-b1fb2644a88b": {
          uId: "3291fb4a-bd2d-4ec6-bdbc-b1fb2644a88b",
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
                value: false,
                dataValueType: 12
              }
            }
          ]
        },
        "37f89c35-4856-4a5c-9781-23580e70ba7c": {
          uId: "37f89c35-4856-4a5c-9781-23580e70ba7c",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcContactEmailLook"
            }
          },
          logical: 1,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcContact"
              }
            },
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcContactEmailLook"
              }
            }
          ]
        }
      },
      BtcAction: {
        "d4fb3cbf-bd6b-4a5b-9b34-28eda3b453c5": {
          uId: "d4fb3cbf-bd6b-4a5b-9b34-28eda3b453c5",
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
      BtcSpecialIssue: {
        "711d418d-25b1-4ca1-a66d-33a9841b3e8e": {
          uId: "711d418d-25b1-4ca1-a66d-33a9841b3e8e",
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
      BtcAccessCode: {
        "46993751-98c3-4c3d-8694-98e276d7b32b": {
          uId: "46993751-98c3-4c3d-8694-98e276d7b32b",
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
                value: "Ф",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "А",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcInterval: {
        "1234c8aa-61c0-4ee3-9525-f87fbf3582d6": {
          uId: "1234c8aa-61c0-4ee3-9525-f87fbf3582d6",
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
                value: "ф",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "к",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcPeriodPlus: {
        "2dbd6680-a6eb-4776-b216-0555689a9d88": {
          uId: "2dbd6680-a6eb-4776-b216-0555689a9d88",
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
                value: "1",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "2",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcPeriod: {
        "69f43955-9b2b-4584-9bee-6933aa17f1a1": {
          uId: "69f43955-9b2b-4584-9bee-6933aa17f1a1",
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
                value: "1",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "3",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcVAT: {
        "ee526409-a47d-4d3a-823a-d31139cc9801": {
          uId: "ee526409-a47d-4d3a-823a-d31139cc9801",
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
                value: "ф",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "е",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcNacinca2: {
        "cf45b169-be56-4cd8-948b-b10ecaa3936b": {
          uId: "cf45b169-be56-4cd8-948b-b10ecaa3936b",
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
                value: "а",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "п",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcNacinca1: {
        "bb8aeb52-437f-45e9-a751-1d0a0fede200": {
          uId: "bb8aeb52-437f-45e9-a751-1d0a0fede200",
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
                value: "й",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "а",
                dataValueType: 1
              }
            }
          ]
        }
      },
      DiscountAmount: {
        "e964ab7c-a4c6-4206-a0a2-fa0bad1616e6": {
          uId: "e964ab7c-a4c6-4206-a0a2-fa0bad1616e6",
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
                value: "й",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "е",
                dataValueType: 1
              }
            }
          ]
        }
      },
      DiscountPercent: {
        "feb0b152-e6fe-42ea-87b9-214e76d48478": {
          uId: "feb0b152-e6fe-42ea-87b9-214e76d48478",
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
                value: "п",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "о",
                dataValueType: 1
              }
            }
          ]
        }
      },
      Unit: {
        "c1c2e8eb-11c5-407e-953d-ee7c5a7cdcad": {
          uId: "c1c2e8eb-11c5-407e-953d-ee7c5a7cdcad",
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
                value: "р",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "и",
                dataValueType: 1
              }
            }
          ]
        }
      },
      Quantity: {
        "cbb16249-aa3b-4652-b548-712b9e188cb0": {
          uId: "cbb16249-aa3b-4652-b548-712b9e188cb0",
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
                value: "р",
                dataValueType: 1
              },
              rightExpression: {
                type: 0,
                value: "ф",
                dataValueType: 1
              }
            }
          ]
        }
      },
      BtcReceiver2: {
        "ae4ab6d8-a1a1-4d93-9c18-7bc2b98a22ee": {
          uId: "ae4ab6d8-a1a1-4d93-9c18-7bc2b98a22ee",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcReceiver"
              }
            }
          ]
        }
      },
      BtcReceiver: {
        "e41f80e5-6a19-4e9e-a3f7-c187572bd313": {
          uId: "e41f80e5-6a19-4e9e-a3f7-c187572bd313",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcReceiver2"
              }
            }
          ]
        }
      },
      BtcDateFinish: {
        "ea9f3767-a8be-4a3e-bbc7-be5ae725b4d2": {
          uId: "ea9f3767-a8be-4a3e-bbc7-be5ae725b4d2",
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
                value: false,
                dataValueType: 12
              }
            }
          ]
        }
      },
      BtcContact: {
        "b3380a12-5f68-449d-85d7-bb6a0129b692": {
          uId: "b3380a12-5f68-449d-85d7-bb6a0129b692",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 1,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcUKDWithLink",
                attributePath: "BtcUcdProduct.BtcMainProduct2.BtcMainProductType"
              },
              rightExpression: {
                type: 0,
                value: "99992a76-e28b-49af-b796-1aa068842ed6",
                dataValueType: 10
              }
            },
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcUKDWithLink"
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcUKDWithLink",
                attributePath: "BtcUcdProduct.BtcMainProduct2.BtcMainProductType"
              },
              rightExpression: {
                type: 0,
                value: "5e33103c-8abb-476e-9a00-f54db5597ab1",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcLot: {
        "156769ab-45d2-49f5-9f05-0c41f813d1fd": {
          uId: "156769ab-45d2-49f5-9f05-0c41f813d1fd",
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
                value: false,
                dataValueType: 12
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      setBtcContactEmail: function() {
        let contact = this.get("BtcContact");
        if (contact) {
          let esq = this.Ext.create("Terrasoft.EntitySchemaQuery", {
            rootSchemaName: "ContactCommunication"
          });
          esq.addColumn("Id");
          let mainEmailFilter = esq.createColumnFilterWithParameter(Terrasoft.ComparisonType.EQUAL, "CommunicationType", "3f2d0f43-eab9-4025-8a87-6936abe598fd");
          let contactFilter = esq.createColumnFilterWithParameter(Terrasoft.ComparisonType.EQUAL, "Contact", contact);
          esq.filters.add("mainEmailFilter", mainEmailFilter);
          esq.filters.add("contactFilter", contactFilter);
          esq.getEntityCollection(function(result) {
            if (result.success) {
              let contactCommunications = result.collection.collection.items;
              let contactCommunicationId = result.collection.collection.items[0].get("Id");
              this.loadLookupDisplayValue("BtcContactEmailLook", contactCommunicationId);
            } else {
              this.loadLookupDisplayValue("BtcContactEmailLook", null);
            }
          }, this);
        } else {
          this.loadLookupDisplayValue("BtcContactEmailLook", null);
        }
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "INTEGERebf831ef-eca5-49c3-90ac-59d5458e6260",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcNumber",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "Product",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          enabled: true,
          contentType: 5
        }
      },
      {
        operation: "merge",
        name: "Unit",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          },
          enabled: true
        }
      },
      {
        operation: "merge",
        name: "Quantity",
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
        name: "LOOKUPb5b8c665-36da-4b4d-9ea8-d69b518023eb",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcVAT",
          enabled: true,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "INTEGER81204819-b5db-4366-86fe-3e71e99092a8",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcPeriod",
          enabled: true
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "INTEGER6386240a-a434-4b4a-b34c-e52ae39f8ac3",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcPeriodPlus",
          enabled: true
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "INTEGERe3df64d3-4caf-4e30-ab45-db8774997b05",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcInterval",
          enabled: true
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "LOOKUP1f042d15-f3f3-45b3-9434-dccb4933906d",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcLot",
          enabled: true,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BOOLEANae56c248-7164-4d7b-9e98-9189e596a3fe",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcAction",
          enabled: true
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "STRING68f246a7-5f4b-479d-95db-492d7277a53e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcSpecialIssue",
          enabled: true
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "STRING43e1d36c-b5e7-4744-ad25-0fbffa4bfea7",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcAccessCode",
          enabled: true
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "LOOKUPdefef772-49bd-41c5-9d15-85f14d4c04b2",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 5,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcProductType",
          enabled: false,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "BtcDateStart2395bbe9-8e0c-4d2a-9d45-08752b243567",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 6,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcDateStart"
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "BtcDateFinish7834f0ca-49e7-45ba-8c8d-dea25874b79e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 6,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcDateFinish",
          enabled: false
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "BtcContact2d02af64-7ce4-42c5-b5d4-fdf50105cfe1",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 7,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcContact",
          enabled: true,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "LOOKUPf3d6734f-7595-4193-bb5e-468512822b92",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 7,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcContactEmailLook",
          enabled: true,
          contentType: 3
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "LOOKUPa7a0c655-dfd3-4b94-a305-2fd3d2e28069",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 8,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcReceiver",
          enabled: true,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "Order26b2c52d-590e-4894-9401-d8fb4fa2d80b",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 8,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "Order",
          enabled: false,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 17
      },
      {
        operation: "insert",
        name: "BtcReceiver277daed7b-c4be-4f22-acc8-768cbc89c1e6",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 9,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcReceiver2"
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 18
      },
      {
        operation: "insert",
        name: "LOOKUP1b6740fa-7c78-444b-8482-9e38d037ef97",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 10,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "Contract",
          enabled: false,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 20
      },
      {
        operation: "insert",
        name: "LOOKUPa134c965-9d13-4e44-9a89-8f2cb144cc7d",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 11,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcDiplomReceiver",
          enabled: true,
          contentType: 5
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 21
      },
      {
        operation: "insert",
        name: "BtcLotStartDateSalesdc6efd1c-5a15-4a76-82d7-d67784451698",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 12,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcLotStartDateSales",
          enabled: false
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 22
      },
      {
        operation: "insert",
        name: "BtcLotNamec1441e99-ace1-49b5-a0c2-51addc5864d3",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 12,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcLotName",
          enabled: false
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 23
      },
      {
        operation: "insert",
        name: "BtcLotFinishDateSales57fa7bb0-ed13-40a0-9b33-c09d4f30f671",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 13,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcLotFinishDateSales",
          enabled: false
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 24
      },
      {
        operation: "insert",
        name: "BtcLotTypeName1a8202cf-a20c-4cd2-8c05-b709ca51ef4e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 13,
            layoutName: "BaseGeneralInfoBlock"
          },
          bindTo: "BtcLotTypeName",
          enabled: false
        },
        parentName: "BaseGeneralInfoBlock",
        propertyName: "items",
        index: 25
      },
      {
        operation: "merge",
        name: "Price",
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
        name: "Price",
        parentName: "AmountBlock",
        propertyName: "items",
        index: 0
      },
      {
        operation: "merge",
        name: "Amount",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0
          },
          enabled: true
        }
      },
      {
        operation: "move",
        name: "Amount",
        parentName: "AmountBlock",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "DiscountPercent",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1
          },
          enabled: true
        }
      },
      {
        operation: "move",
        name: "DiscountPercent",
        parentName: "AmountBlock",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "INTEGER4edf69f3-0593-4d82-be53-da21e24f5532",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "AmountBlock"
          },
          bindTo: "BtcNacinca1",
          enabled: true
        },
        parentName: "AmountBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "DiscountAmount",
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
        operation: "move",
        name: "DiscountAmount",
        parentName: "AmountBlock",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "FLOAT1044e948-a03e-4410-bd6c-ef302ec58320",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "AmountBlock"
          },
          bindTo: "BtcNacinca2",
          enabled: true
        },
        parentName: "AmountBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "TaxAmount",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3
          },
          enabled: true
        }
      },
      {
        operation: "insert",
        name: "BtcPriceWithoutVATb83ba27b-8ca5-4cbe-8c1a-5aa9df237fed",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "AmountBlock"
          },
          bindTo: "BtcPriceWithoutVAT",
          enabled: false
        },
        parentName: "AmountBlock",
        propertyName: "items",
        index: 7
      },
      {
        operation: "remove",
        name: "Order"
      },
      {
        operation: "remove",
        name: "PriceList"
      },
      {
        operation: "remove",
        name: "TotalAmount"
      },
      {
        operation: "remove",
        name: "DiscountTax"
      },
      {
        operation: "remove",
        name: "Tax"
      },
      {
        operation: "remove",
        name: "Currency"
      },
      {
        operation: "remove",
        name: "CurrencyRate"
      }
    ]/**SCHEMA_DIFF*/
  };
});

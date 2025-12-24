define("ContractPageV2", [], function() {
  return {
    entitySchemaName: "Contract",
    attributes: {
      BtcPaymentInInstallmentsContractMTSFER: { //01. Договір ліцензії оплата частинами ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcPaymentInInstallmentsContractTeplyakova: { //02. Договір ліцензії оплата част-ми ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcLicenseContractMTSFER: { //03. Договір ліцензії ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcLicenseContractTeplyakova: { //04. Договір ліцензії ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSubNoDateContractMTSFER: { //05. Договір підписки без дат ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSubNoDateContractTeplyakova: { //06. Договір підписки без дат ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSubscribersContractMTSFER: { //07. Договір підписки ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSubscribersContractTeplyakova: { //08. Договір підписки ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcServicesContractTeplyakova: { //09. Договір послуги ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarRecordContractMTSFER: { //10. Договір семінари запис ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarRecordContractTeplyakova: { //12. Договір семінари запис ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOnlineContractMTSFER: { //13. Договір семінари онлайн ТОВ “МЦФЕР”:
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOnlineContractTeplyakova: { //14. Договір семінари онлайн ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOfflineAbroadContractMTSFER: { //15. Договір семінари офлайн зарубіж ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOfflineAbroadContractTeplyakova: { //16. Договір семінари офл. заруб ФОП Теплякова Н.І.
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOfflineKyivContractMTSFER: { //17. Договір семінари офлайн Київ ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOfflineKyivContractTeplyakova: { //18. Договір семінари офл-н Київ ФОП Теплякова Н.І.
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOfflineUkrainContractMTSFER: { //19. Договір семінари офлайн Україна ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSeminarOfflineUkrainContractTeplyakova: { //20. Договір семінари офлайн Україна ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSchoolContractMTSFER: { //21. Договір школа ТОВ “МЦФЕР”
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      },
      BtcSchoolContractTeplyakova: { //22. Договір школа ФОП Теплякова
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: false
      }
    },

    messages: {
      BtcReinitSectionPrintForms: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    details: /**SCHEMA_DETAILS*/{
      BtcSchema8e97bbb7Detail13e04a22: {
        schemaName: "BtcOrderProductDetail",
        entitySchemaName: "OrderProduct",
        filter: {
          detailColumn: "Contract",
          masterColumn: "Id"
        }
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcPaymentScenario: {
        "3f1464b7-4a0b-4aa1-b67c-3fe9388ee490": {
          uId: "3f1464b7-4a0b-4aa1-b67c-3fe9388ee490",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcPaymentMethod"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            }
          ]
        }
      },
      BtcPaymentDateAvans: {
        "d5851082-ae30-407d-8bd0-b6ec61731afd": {
          uId: "d5851082-ae30-407d-8bd0-b6ec61731afd",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "7b4cea82-ff18-4a16-9ac2-c2649748f55f",
                dataValueType: 10
              }
            }
          ]
        },
        "dd3d36d3-f365-441e-93cc-a4bb2b99d706": {
          uId: "dd3d36d3-f365-441e-93cc-a4bb2b99d706",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcPaymentDate"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            }
          ]
        }
      },
      BtcPaymentDatePostoplata: {
        "0fa3dea9-4c8c-4e98-9b73-a6afc352a907": {
          uId: "0fa3dea9-4c8c-4e98-9b73-a6afc352a907",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "471e65d3-b9fe-4b5d-8d33-dd46a770f21f",
                dataValueType: 10
              }
            }
          ]
        },
        "b763bbc4-e085-42fd-b7cc-6a1e71c57c7f": {
          uId: "b763bbc4-e085-42fd-b7cc-6a1e71c57c7f",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcDateGaranty"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
      BtcPaymentDate1: {
        "e2653d86-947c-4e9f-a6c6-29571e6be1b3": {
          uId: "e2653d86-947c-4e9f-a6c6-29571e6be1b3",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        },
        "13bc2830-7f87-4705-9206-1bb6c7741483": {
          uId: "13bc2830-7f87-4705-9206-1bb6c7741483",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcDatePaymentOfParts1"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
      BtcPaymentDate3: {
        "d1873c2e-69ce-47a3-b7ed-e30f97726afb": {
          uId: "d1873c2e-69ce-47a3-b7ed-e30f97726afb",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        },
        "dd286bca-cced-4498-b2dd-504852ec6540": {
          uId: "dd286bca-cced-4498-b2dd-504852ec6540",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcDatePaymentOfParts3"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
      BtcPaymentDate2: {
        "c46d2736-6616-4bd3-ad99-86b8e3416440": {
          uId: "c46d2736-6616-4bd3-ad99-86b8e3416440",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        },
        "ceefee61-b898-41de-8fa2-df7170355cbf": {
          uId: "ceefee61-b898-41de-8fa2-df7170355cbf",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcDatePaymentOfParts2"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
      BtcPayment1: {
        "82891e11-280c-47d3-ae30-808286e98d10": {
          uId: "82891e11-280c-47d3-ae30-808286e98d10",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        },
        "50f28103-50f5-48ef-bfa5-af66083decb0": {
          uId: "50f28103-50f5-48ef-bfa5-af66083decb0",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 6,
              formula: {
                type: 0,
                dataType: 32,
                operatorType: 1,
                leftExpression: {
                  type: 0,
                  dataType: 32,
                  operatorType: 1,
                  leftExpression: {
                    type: 1,
                    dataType: 32,
                    operandType: 1,
                    columnPath: "BtcSumm",
                    columnOperandType: 0
                  },
                  rightExpression: {
                    type: 1,
                    dataType: 4,
                    operandType: 0,
                    value: "100"
                  },
                  arithmeticOperatorType: 3
                },
                rightExpression: {
                  type: 1,
                  dataType: 4,
                  operandType: 0,
                  value: "40"
                },
                arithmeticOperatorType: 2
              }
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
        "c86a3ab3-f808-4224-ac87-ba4f70c326ff": {
          uId: "c86a3ab3-f808-4224-ac87-ba4f70c326ff",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        },
        "5dd75dba-87c0-41e4-8c39-f7a14e569677": {
          uId: "5dd75dba-87c0-41e4-8c39-f7a14e569677",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 6,
              formula: {
                type: 0,
                dataType: 32,
                operatorType: 1,
                leftExpression: {
                  type: 0,
                  dataType: 32,
                  operatorType: 1,
                  leftExpression: {
                    type: 1,
                    dataType: 32,
                    operandType: 1,
                    columnPath: "BtcSumm",
                    columnOperandType: 0
                  },
                  rightExpression: {
                    type: 1,
                    dataType: 4,
                    operandType: 0,
                    value: "100"
                  },
                  arithmeticOperatorType: 3
                },
                rightExpression: {
                  type: 1,
                  dataType: 4,
                  operandType: 0,
                  value: "40"
                },
                arithmeticOperatorType: 2
              }
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
        "a4ab3cd7-828e-47f2-8017-11db16a2b6ab": {
          uId: "a4ab3cd7-828e-47f2-8017-11db16a2b6ab",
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
                attribute: "BtcPaymentScenario"
              },
              rightExpression: {
                type: 0,
                value: "2a23de6e-8b64-44d6-9498-49e093603136",
                dataValueType: 10
              }
            }
          ]
        },
        "f0f67464-6c64-4b08-8e4e-bf16676f51cd": {
          uId: "f0f67464-6c64-4b08-8e4e-bf16676f51cd",
          enabled: false,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 6,
              formula: {
                type: 0,
                dataType: 32,
                operatorType: 1,
                leftExpression: {
                  type: 0,
                  dataType: 32,
                  operatorType: 1,
                  leftExpression: {
                    type: 1,
                    dataType: 32,
                    operandType: 1,
                    columnPath: "BtcSumm",
                    columnOperandType: 0
                  },
                  rightExpression: {
                    type: 1,
                    dataType: 4,
                    operandType: 0,
                    value: "100"
                  },
                  arithmeticOperatorType: 3
                },
                rightExpression: {
                  type: 1,
                  dataType: 4,
                  operandType: 0,
                  value: "20"
                },
                arithmeticOperatorType: 2
              }
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcPaymentScenario"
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
      BtcSummWithoutPDV: {
        "66093562-7000-4475-9644-e1764e280c59": {
          uId: "66093562-7000-4475-9644-e1764e280c59",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 6,
              formula: {
                type: 0,
                dataType: 32,
                operatorType: 1,
                leftExpression: {
                  type: 1,
                  dataType: 32,
                  operandType: 1,
                  columnPath: "BtcSumm",
                  columnOperandType: 0
                },
                rightExpression: {
                  type: 1,
                  dataType: 32,
                  operandType: 1,
                  columnPath: "BtcPDVSumm",
                  columnOperandType: 0
                },
                arithmeticOperatorType: 1
              }
            }
          },
          logical: 1,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            },
            {
              comparisonType: 1,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            }
          ]
        }
      },
      Number: {
        "9ad17fa8-dc1b-4c56-bb6d-8cde5a25c6f7": {
          uId: "9ad17fa8-dc1b-4c56-bb6d-8cde5a25c6f7",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "Number"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            }
          ]
        }
      },
      EndDate: {
        "9a725a29-0bd6-4c11-ada7-27a8fcd31a9f": {
          uId: "9a725a29-0bd6-4c11-ada7-27a8fcd31a9f",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "BtcContractDate"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcOrder"
              }
            }
          ]
        }
      },
      BtcContact: {
        "ae264cd6-a3af-4c46-89f0-7c946b8106c5": {
          uId: "ae264cd6-a3af-4c46-89f0-7c946b8106c5",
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
                attribute: "Account"
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      onEntityInitialized: function() {
        this.callParent(arguments);
        this.setTypedAttributes();
      },

      setTypedAttributes: function() {
        let printContract = this.get("BtcPrintContract");
        let ourCompany = this.get("OurCompany");
        let paymentScenario = this.get("BtcPaymentScenario");
        if (!ourCompany) {
          return;
        }
        //Варіанти договорів
        let subNoDateContract = "без дат";
        let subscribersContract = "Договір підписки";
        let licenseContract = "Договір ліцензії";
        let servicesContract = "Договір послуги";
        let seminarRecordContract = "Договір семінари запис";
        let seminarOnlineContract = "Договір семінари онлайн";
        let seminarOfflineAbroadContract = "Договір семінари офлайн зарубіж";
        let seminarOfflineUkrainContract = "Договір семінари офлайн, Україна";
        let seminarOfflineKyivContract = "Договір семінари офлайн, Київ";
        let paymentInInstallmentsContract = "Договір ліцензії оплата частинами";
        let licenseAdvanceContract = "Договір ліцензії Авансова";
        let licensePostpaidContract = "Договір ліцензії Постоплата";
        let schoolContract = "Договір школа";

        if (printContract.indexOf(subNoDateContract, 17) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSubNoDateContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSubNoDateContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(subscribersContract) !== - 1 &&
          !this.get("BtcSubNoDateContractMTSFER") &&
          !this.get("BtcSubNoDateContractTeplyakova")) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSubscribersContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSubscribersContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(licenseContract) !== - 1 ||
          printContract.indexOf(licenseAdvanceContract) !== - 1 ||
          printContract.indexOf(licensePostpaidContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e" &&
            paymentScenario.value !== "2a23de6e-8b64-44d6-9498-49e093603136") {
            this.set("BtcLicenseContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72" &&
            paymentScenario.value !== "2a23de6e-8b64-44d6-9498-49e093603136") {
            this.set("BtcLicenseContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(servicesContract) !== - 1) {
          if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcServicesContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(seminarRecordContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSeminarRecordContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSeminarRecordContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(seminarOnlineContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSeminarOnlineContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSeminarOnlineContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(seminarOfflineAbroadContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSeminarOfflineAbroadContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSeminarOfflineAbroadContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(seminarOfflineUkrainContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSeminarOfflineUkrainContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSeminarOfflineUkrainContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(seminarOfflineKyivContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSeminarOfflineKyivContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSeminarOfflineKyivContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(paymentInInstallmentsContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e" &&
            paymentScenario.value === "2a23de6e-8b64-44d6-9498-49e093603136") {
            this.set("BtcPaymentInInstallmentsContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72" &&
            paymentScenario.value === "2a23de6e-8b64-44d6-9498-49e093603136") {
            this.set("BtcPaymentInInstallmentsContractTeplyakova", true);
          }
        }

        if (printContract.indexOf(schoolContract) !== - 1) {
          if (ourCompany.value === "e308b781-3c5b-4ecb-89ef-5c1ed4da488e") {
            this.set("BtcSchoolContractMTSFER", true);
          } else if (ourCompany.value === "dc7f9be4-30a4-452f-b1f8-d543314d6f72") {
            this.set("BtcSchoolContractTeplyakova", true);
          }
        }

        this.publishPropertyValueToSection("BtcPaymentInInstallmentsContractMTSFER",
          this.get("BtcPaymentInInstallmentsContractMTSFER"));
        this.publishPropertyValueToSection("BtcPaymentInInstallmentsContractTeplyakova",
          this.get("BtcPaymentInInstallmentsContractTeplyakova"));
        this.publishPropertyValueToSection("BtcLicenseContractMTSFER",
          this.get("BtcLicenseContractMTSFER"));
        this.publishPropertyValueToSection("BtcLicenseContractTeplyakova",
          this.get("BtcLicenseContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSubNoDateContractMTSFER",
          this.get("BtcSubNoDateContractMTSFER"));
        this.publishPropertyValueToSection("BtcSubNoDateContractTeplyakova",
          this.get("BtcSubNoDateContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSubscribersContractMTSFER",
          this.get("BtcSubscribersContractMTSFER"));
        this.publishPropertyValueToSection("BtcSubscribersContractTeplyakova",
          this.get("BtcSubscribersContractTeplyakova"));
        this.publishPropertyValueToSection("BtcServicesContractTeplyakova",
          this.get("BtcServicesContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSeminarRecordContractMTSFER",
          this.get("BtcSeminarRecordContractMTSFER"));
        this.publishPropertyValueToSection("BtcSeminarRecordContractTeplyakova",
          this.get("BtcSeminarRecordContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSeminarOnlineContractMTSFER",
          this.get("BtcSeminarOnlineContractMTSFER"));
        this.publishPropertyValueToSection("BtcSeminarOnlineContractTeplyakova",
          this.get("BtcSeminarOnlineContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSeminarOfflineAbroadContractMTSFER",
          this.get("BtcSeminarOfflineAbroadContractMTSFER"));
        this.publishPropertyValueToSection("BtcSeminarOfflineAbroadContractTeplyakova",
          this.get("BtcSeminarOfflineAbroadContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSeminarOfflineKyivContractMTSFER",
          this.get("BtcSeminarOfflineKyivContractMTSFER"));
        this.publishPropertyValueToSection("BtcSeminarOfflineKyivContractTeplyakova",
          this.get("BtcSeminarOfflineKyivContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSeminarOfflineUkrainContractMTSFER",
          this.get("BtcSeminarOfflineUkrainContractMTSFER"));
        this.publishPropertyValueToSection("BtcSeminarOfflineUkrainContractTeplyakova",
          this.get("BtcSeminarOfflineUkrainContractTeplyakova"));
        this.publishPropertyValueToSection("BtcSchoolContractMTSFER", this.get("BtcSchoolContractMTSFER"));
        this.publishPropertyValueToSection("BtcSchoolContractTeplyakova", this.get("BtcSchoolContractTeplyakova"));
      },

      initCardPrintForms: function(callback, scope) {
        this.callParent([
          function() {
            this.sandbox.publish("BtcReinitSectionPrintForms");
            let menuCollection = this.get(this.moduleCardPrintFormsCollectionName);
            if (Ext.isEmpty(menuCollection)) {
              this.preparePrintFormsMenuCollection(printFormsMenuCollection);
              menuCollection = this.preparePrintButtonCollection(this.moduleCardPrintFormsCollectionName);
            }
            let btcPaymentInInstallmentsContractMTSFER = menuCollection.collection.getByKey("2484bfe0-7e14-1770-cd78-059f9ca195ad");//01. Договір ліцензії оплата частинами ТОВ “МЦФЕР”
            let btcPaymentInInstallmentsContractTeplyakova = menuCollection.collection.getByKey("cfa4c10b-e668-5af9-eede-351710613db6");//02. Договір ліцензії оплата част-ми ФОП Теплякова
            let btcLicenseContractMTSFER = menuCollection.collection.getByKey("92e28fcf-3f5f-3f1d-097d-5ed96a5a10cf");//03. Договір ліцензії ТОВ “МЦФЕР”
            let btcLicenseContractTeplyakova = menuCollection.collection.getByKey("9f02174e-5274-9202-2adb-dc761ad6827f");//04. Договір ліцензії ФОП Теплякова
            let btcSubNoDateContractMTSFER = menuCollection.collection.getByKey("ab44679f-6d56-6429-56b4-a1960e5a0db1");//05. Договір підписки без дат ТОВ “МЦФЕР”
            let btcSubNoDateContractTeplyakova = menuCollection.collection.getByKey("20174b87-f499-22c1-acda-f2c686f9136b");//06. Договір підписки без дат ФОП Теплякова
            let btcSubscribersContractMTSFER = menuCollection.collection.getByKey("fe83535f-fc91-b70a-5354-6e266dd9804f");//07. Договір підписки ТОВ “МЦФЕР”
            let btcSubscribersContractTeplyakova = menuCollection.collection.getByKey("a5460e24-b257-c117-ee90-222abc47fb16");//08. Договір підписки ФОП Теплякова
            let btcServicesContractTeplyakova = menuCollection.collection.getByKey("847ebf39-bb8f-f956-d655-ba7fa45bf3db");//09. Договір послуги ФОП Теплякова
            let btcSeminarRecordContractMTSFER = menuCollection.collection.getByKey("790803db-84af-9563-ead8-114c33a82de1");//10. Договір семінари запис ТОВ “МЦФЕР”
            let btcSeminarRecordContractTeplyakova = menuCollection.collection.getByKey("cadec057-a95b-59d3-cc87-463107ddbc15");//12. Договір семінари запис ФОП Теплякова
            let btcSeminarOnlineContractMTSFER = menuCollection.collection.getByKey("d042e935-f5fc-1fe3-6ff8-c79ef7ce5833");//13. Договір семінари онлайн ТОВ “МЦФЕР”:
            let btcSeminarOnlineContractTeplyakova = menuCollection.collection.getByKey("1b9b844f-177c-60d5-7f1c-6cff82300e54");//14. Договір семінари онлайн ФОП Теплякова
            let btcSeminarOfflineAbroadContractMTSFER = menuCollection.collection.getByKey("8d8a0673-f9bf-2a94-fb20-f507c2a42249");//15. Договір семінари офлайн зарубіж ТОВ “МЦФЕР”
            let btcSeminarOfflineAbroadContractTeplyakova = menuCollection.collection.getByKey("5add2594-1ca8-fbfa-7432-cc5e2935fb1b");//16. Договір семінари офл. заруб ФОП Теплякова Н.І.
            let btcSeminarOfflineKyivContractMTSFER = menuCollection.collection.getByKey("91cd383f-9899-ef7c-7cb6-edf9f2aecef1");//17. Договір семінари офлайн Київ ТОВ “МЦФЕР”
            let btcSeminarOfflineKyivContractTeplyakova = menuCollection.collection.getByKey("a5c3c342-840d-11e2-0617-4e43252abc32");//18. Договір семінари офл-н Київ ФОП Теплякова Н.І.
            let btcSeminarOfflineUkrainContractMTSFER = menuCollection.collection.getByKey("f5d4229b-dd98-3dcc-a034-2ec7ef867849");//19. Договір семінари офлайн Україна ТОВ “МЦФЕР”
            let btcSeminarOfflineUkrainContractTeplyakova = menuCollection.collection.getByKey("933ddd65-fd9b-a176-444c-8fccdece85a2");//20. Договір семінари офлайн Україна ФОП Теплякова
            let btcSchoolContractMTSFER = menuCollection.collection.getByKey("f45a3722-b0d4-be86-04ab-1c73dddb7322");//21. Договір школа ТОВ “МЦФЕР”
            let btcSchoolContractTeplyakova = menuCollection.collection.getByKey("0b70d923-c5dd-6050-04ec-e11c130d2610");//22. Договір школа ФОП Теплякова
            if (!Ext.isEmpty(btcPaymentInInstallmentsContractMTSFER)) {
              btcPaymentInInstallmentsContractMTSFER.set("Enabled", {
                bindTo: "BtcPaymentInInstallmentsContractMTSFER"
              });
            }
            if (!Ext.isEmpty(btcPaymentInInstallmentsContractTeplyakova)) {
              btcPaymentInInstallmentsContractTeplyakova.set("Enabled", {
                bindTo: "BtcPaymentInInstallmentsContractTeplyakova"
              });
            }
            if (!Ext.isEmpty(btcLicenseContractMTSFER)) {
              btcLicenseContractMTSFER.set("Enabled", { bindTo: "BtcLicenseContractMTSFER" });
            }
            if (!Ext.isEmpty(btcLicenseContractTeplyakova)) {
              btcLicenseContractTeplyakova.set("Enabled", { bindTo: "BtcLicenseContractTeplyakova" });
            }
            if (!Ext.isEmpty(btcSubNoDateContractMTSFER)) {
              btcSubNoDateContractMTSFER.set("Enabled", { bindTo: "BtcSubNoDateContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSubNoDateContractTeplyakova)) {
              btcSubNoDateContractTeplyakova.set("Enabled", { bindTo: "BtcSubNoDateContractTeplyakova" });
            }
            if (!Ext.isEmpty(btcSubscribersContractMTSFER)) {
              btcSubscribersContractMTSFER.set("Enabled", { bindTo: "BtcSubscribersContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSubscribersContractTeplyakova)) {
              btcSubscribersContractTeplyakova.set("Enabled", { bindTo: "BtcSubscribersContractTeplyakova" });
            }
            if (!Ext.isEmpty(btcServicesContractTeplyakova)) {
              btcServicesContractTeplyakova.set("Enabled", { bindTo: "BtcServicesContractTeplyakova" });
            }
            if (!Ext.isEmpty(btcSeminarRecordContractMTSFER)) {
              btcSeminarRecordContractMTSFER.set("Enabled", { bindTo: "BtcSeminarRecordContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSeminarRecordContractTeplyakova)) {
              btcSeminarRecordContractTeplyakova.set("Enabled", { bindTo: "BtcSeminarRecordContractTeplyakova" });
            }
            if (!Ext.isEmpty(btcSeminarOnlineContractMTSFER)) {
              btcSeminarOnlineContractMTSFER.set("Enabled", { bindTo: "BtcSeminarOnlineContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSeminarOnlineContractTeplyakova)) {
              btcSeminarOnlineContractTeplyakova.set("Enabled", { bindTo: "BtcSeminarOnlineContractTeplyakova" });
            }
            if (!Ext.isEmpty(btcSeminarOfflineAbroadContractMTSFER)) {
              btcSeminarOfflineAbroadContractMTSFER.set("Enabled", { bindTo: "BtcSeminarOfflineAbroadContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSeminarOfflineAbroadContractTeplyakova)) {
              btcSeminarOfflineAbroadContractTeplyakova.set("Enabled", {
                bindTo: "BtcSeminarOfflineAbroadContractTeplyakova"
              });
            }
            if (!Ext.isEmpty(btcSeminarOfflineKyivContractMTSFER)) {
              btcSeminarOfflineKyivContractMTSFER.set("Enabled", { bindTo: "BtcSeminarOfflineKyivContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSeminarOfflineKyivContractTeplyakova)) {
              btcSeminarOfflineKyivContractTeplyakova.set("Enabled", {
                bindTo: "BtcSeminarOfflineKyivContractTeplyakova"
              });
            }
            if (!Ext.isEmpty(btcSeminarOfflineUkrainContractMTSFER)) {
              btcSeminarOfflineUkrainContractMTSFER.set("Enabled", {
                bindTo: "BtcSeminarOfflineUkrainContractMTSFER"
              });
            }
            if (!Ext.isEmpty(btcSeminarOfflineUkrainContractTeplyakova)) {
              btcSeminarOfflineUkrainContractTeplyakova.set("Enabled", {
                bindTo: "BtcSeminarOfflineUkrainContractTeplyakova"
              });
            }
            if (!Ext.isEmpty(btcSchoolContractMTSFER)) {
              btcSchoolContractMTSFER.set("Enabled", { bindTo: "BtcSchoolContractMTSFER" });
            }
            if (!Ext.isEmpty(btcSchoolContractTeplyakova)) {
              btcSchoolContractTeplyakova.set("Enabled", { bindTo: "BtcSchoolContractTeplyakova" });
            }
            this.set(this.moduleCardPrintFormsCollectionName, null);
            this.set(this.moduleCardPrintFormsCollectionName, menuCollection);
            this.getCardPrintButtonVisible();
            Ext.callback(callback, scope || this);
          }, scope || this
        ]);
      }
    },
    dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "StartDate",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 10,
            row: 0
          }
        }
      },
      {
        operation: "remove",
        name: "StartDate",
        properties: ["labelConfig"]
      },
      {
        operation: "move",
        name: "StartDate",
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "EndDate2eccd6b1-6884-4c9f-be82-83b91f0a1a50",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "EndDate",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "Number",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 0
          },
          enabled: false
        }
      },
      {
        operation: "remove",
        name: "Number",
        properties: ["labelConfig"]
      },
      {
        operation: "insert",
        name: "BtcSumm805ff94a-6019-4ea4-af5d-cda306b58f91",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 10,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcSumm"
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "Owner55f960bc-cea6-4215-ba0a-bfac216f6591",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "Owner",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "LOOKUP810b6d4c-5b41-4494-ae2f-33c3fe3f8094",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcContractContractType",
          enabled: false,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "FLOAT7028986f-8904-4ae2-a14b-e9c716238528",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 10,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcPDVSumm",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "BtcOrdera3dc80b6-3559-4b38-81e4-1ddc4712886e",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcOrder",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "FLOAT75faf24d-7913-4ec7-8293-49268f416d8b",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 10,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcPayment1",
          enabled: true,
          tip: {
            content: {
              bindTo: "Resources.Strings.FLOAT75faf24d79134ec7829349268f416d8bTip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "LOOKUPa975550e-fe37-41b9-8777-e6ead1adca48",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcPaymentScenario",
          enabled: false,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "DATETIMEb4ae5b4d-3070-401a-bb8f-7a1f1e3e8aae",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcPaymentDate1",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 10
      },
      {
        operation: "insert",
        name: "FLOAT2211bf84-c22d-4a62-ad5e-8e14792d2fde",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 10,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcPayment2",
          enabled: true,
          tip: {
            content: {
              bindTo: "Resources.Strings.FLOAT2211bf84c22d4a62ad5e8e14792d2fdeTip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 11
      },
      {
        operation: "insert",
        name: "DATETIMEf453be95-0ee5-4f93-ae1c-09df6572b75c",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcPaymentDatePostoplata",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 12
      },
      {
        operation: "insert",
        name: "DATETIME1ee3e417-6ca9-4eb9-8e62-3f76f704154d",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "Header"
          },
          bindTo: "BtcPaymentDate2",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 13
      },
      {
        operation: "insert",
        name: "FLOATe4a3d3e8-7581-40a3-877a-9095bd3a6c48",
        values: {
          layout: {
            colSpan: 6,
            rowSpan: 1,
            column: 10,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcPayment3",
          enabled: true,
          tip: {
            content: {
              bindTo: "Resources.Strings.FLOATe4a3d3e8758140a3877a9095bd3a6c48Tip"
            }
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 14
      },
      {
        operation: "insert",
        name: "DATETIME86b26e97-1b38-45a3-abe2-26f40fd2e8df",
        values: {
          layout: {
            colSpan: 8,
            rowSpan: 1,
            column: 16,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcPaymentDateAvans",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 15
      },
      {
        operation: "insert",
        name: "DATETIME45d215a9-7991-4c3b-b0bf-df876c75dad3",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "Header"
          },
          bindTo: "BtcPaymentDate3",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 16
      },
      {
        operation: "insert",
        name: "STRINGf3ff57b5-fcf3-47e4-87af-5fec9c4b889e",
        values: {
          layout: {
            colSpan: 10,
            rowSpan: 1,
            column: 0,
            row: 6,
            layoutName: "Header"
          },
          bindTo: "BtcPrintContract",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 17
      },
      {
        operation: "merge",
        name: "GeneralInfoTab",
        values: {
          order: 0
        }
      },
      {
        operation: "merge",
        name: "Account",
        values: {
          contentType: 5
        }
      },
      {
        operation: "remove",
        name: "OurCompany",
        properties: ["labelConfig"]
      },
      {
        operation: "insert",
        name: "LOOKUPcb51f748-825d-411f-8a10-c76e74a940eb",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "group_gridLayout"
          },
          bindTo: "BtcContact",
          enabled: true,
          contentType: 5
        },
        parentName: "group_gridLayout",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcConsignee978b49bd-a736-4715-828d-57671e7a1374",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "group_gridLayout"
          },
          bindTo: "BtcConsignee"
        },
        parentName: "group_gridLayout",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "BtcSchema8e97bbb7Detail13e04a22",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 1
      },
      {
        operation: "merge",
        name: "HistoryTab",
        values: {
          order: 1
        }
      },
      {
        operation: "merge",
        name: "ContractVisaTab",
        values: {
          order: 2
        }
      },
      {
        operation: "merge",
        name: "NotesAndFilesTab",
        values: {
          order: 3
        }
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 4
        }
      },
      {
        operation: "remove",
        name: "Owner"
      },
      {
        operation: "remove",
        name: "Type"
      },
      {
        operation: "remove",
        name: "EndDate"
      },
      {
        operation: "remove",
        name: "State"
      },
      {
        operation: "remove",
        name: "CustomerBillingInfo"
      },
      {
        operation: "remove",
        name: "Contact"
      },
      {
        operation: "remove",
        name: "ContractConnectionsGroup"
      },
      {
        operation: "remove",
        name: "ContractConnectionsBlock"
      },
      {
        operation: "remove",
        name: "Parent"
      },
      {
        operation: "remove",
        name: "SubordinateContracts"
      }
    ]/**SCHEMA_DIFF*/
  };
});

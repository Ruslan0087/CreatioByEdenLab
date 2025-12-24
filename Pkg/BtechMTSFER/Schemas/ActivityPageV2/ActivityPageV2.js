define("ActivityPageV2", [
  "ServiceHelper",
  "@expertus",
  "ProcessModuleUtilities"
], function(
  ServiceHelper,
  expertus
) {
  return {
    entitySchemaName: "Activity",

    attributes: {
      ActivityCount: {
        dataValueType: Terrasoft.DataValueType.INTEGER,
        type: Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
        value: 0
      },
      BtcAttributeCompanyVisibility: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        value: true
      }
    },

    messages: {
      BtcMTSFERReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      BtcMTSFEROpenActivitySection: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    properties: {
      validDate: true,
      validType: true
    },

    details: /**SCHEMA_DETAILS*/{
      BtcPlannedActivitiesDetail: {
        schemaName: "BtcVwPlannedActivitiesDetail",
        entitySchemaName: "BtcVwPlannedActivities",
        filterMethod: "myPlannedActivitiesFilter"
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcActivityResult: {
        "bedcbd6c-eaa9-48ba-acb7-17b85e7aa991": {
          uId: "bedcbd6c-eaa9-48ba-acb7-17b85e7aa991",
          enabled: false,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "412612bf-916f-4b43-bfb7-ff118c7bfa69",
                dataValueType: 10
              }
            }
          ]
        },
        "acf5e3ba-d452-4a00-93fc-9bc1ea128f6b": {
          uId: "acf5e3ba-d452-4a00-93fc-9bc1ea128f6b",
          enabled: false,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            }
          ]
        },
        "76e56d0a-c1ee-4037-b8f9-656967fe3eb1": {
          uId: "76e56d0a-c1ee-4037-b8f9-656967fe3eb1",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "412612bf-916f-4b43-bfb7-ff118c7bfa69",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "9039f814-b28c-44c8-8b21-f3e4cfe768d6",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "f51c4643-58e6-df11-971b-001d60e938c6",
                dataValueType: 10
              }
            }
          ]
        },
        "ca0a2888-93cf-4543-aaef-534a08dc54fd": {
          uId: "ca0a2888-93cf-4543-aaef-534a08dc54fd",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "BtcActivityCategory",
          comparisonType: 3,
          autoClean: true,
          autocomplete: true,
          type: 1,
          attribute: "ActivityCategory"
        },
        "b7599aae-dbad-41ce-a5a3-ed32da016038": {
          uId: "b7599aae-dbad-41ce-a5a3-ed32da016038",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "f51c4643-58e6-df11-971b-001d60e938c6",
                dataValueType: 10
              }
            }
          ]
        },
        "cbb95e94-478c-4e47-bf7d-acfc40344b41": {
          uId: "cbb95e94-478c-4e47-bf7d-acfc40344b41",
          enabled: true,
          removed: false,
          ruleType: 1,
          baseAttributePatch: "BtcActivityResultType",
          comparisonType: 3,
          autoClean: true,
          autocomplete: false,
          type: 1,
          attribute: "BtcActivityResultType"
        }
      },
      BtcCallResult: {
        "3008d335-610b-43ef-bddc-565cfcfd61e8": {
          uId: "3008d335-610b-43ef-bddc-565cfcfd61e8",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "BtcCampaniaSubtype",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "Lead",
          attributePath: "BtcCampaniyaSubtype"
        },
        "5f1ac5ba-d20c-4a48-b196-99011b1eae1f": {
          uId: "5f1ac5ba-d20c-4a48-b196-99011b1eae1f",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "BtcCampaniaSubtype",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "Lead",
          attributePath: "BtcCampaniyaSubtype"
        },
        "1cd62051-47a5-418c-ab15-29c41df054bb": {
          uId: "1cd62051-47a5-418c-ab15-29c41df054bb",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "BtcResultType",
          comparisonType: 3,
          autoClean: true,
          autocomplete: false,
          type: 1,
          attribute: "BtcResultType"
        }
      },
      BtcResultType: {
        "1288e41d-d4ee-483a-85a2-e213fe73a39b": {
          uId: "1288e41d-d4ee-483a-85a2-e213fe73a39b",
          enabled: true,
          removed: true,
          ruleType: 1,
          baseAttributePatch: "BtcCampaniaType",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "Lead",
          attributePath: "BtcCampaniyaType"
        }
      },
      ActivityCategory: {
        BindParameterVisibleActivityCategoryToType: {
          uId: "3bf06128-3aff-4834-a17e-7a2fbdb75f00",
          enabled: false,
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
                value: "fbe0acdc-cfc0-df11-b00f-001d60e938c6"
              }
            }
          ]
        },
        FiltrationActivityCategoryByActivityType: {
          uId: "b50a4b7b-bb7d-4768-a71a-aff81c419035",
          enabled: false,
          ruleType: 1,
          baseAttributePatch: "ActivityType",
          comparisonType: 3,
          autoClean: false,
          autocomplete: false,
          type: 1,
          attribute: "Type"
        },
        "4b922c8c-cabc-4008-a48c-ae77cd3d1529": {
          uId: "4b922c8c-cabc-4008-a48c-ae77cd3d1529",
          enabled: false,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "3b9cfc80-7998-4547-9e5e-fbd56545cca1",
                dataValueType: 10
              }
            }
          ]
        }
      },
      StartDate: {
        "56536df6-c4cc-456a-84f7-4a2c126fce2a": {
          uId: "56536df6-c4cc-456a-84f7-4a2c126fce2a",
          enabled: false,
          removed: true,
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
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            }
          ]
        },
        "48ea82ed-2864-4ad0-947c-dea87070a1cc": {
          uId: "48ea82ed-2864-4ad0-947c-dea87070a1cc",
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
                attribute: "BtcActivityKind"
              },
              rightExpression: {
                type: 0,
                value: "69fb6777-dd28-479a-a344-403683955bad",
                dataValueType: 10
              }
            },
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
      OmniChat: {
        "9f5ac385-0ebd-4881-9e4d-fa22a799ee65": {
          uId: "9f5ac385-0ebd-4881-9e4d-fa22a799ee65",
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
                attribute: "Title"
              }
            }
          ]
        }
      },
      Document: {
        "bd15f507-ec94-4346-8b8c-2fd1116d0519": {
          uId: "bd15f507-ec94-4346-8b8c-2fd1116d0519",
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
                attribute: "Title"
              }
            }
          ]
        }
      },
      Event: {
        "de17ad6b-db07-42a0-9662-c898a351a2a6": {
          uId: "de17ad6b-db07-42a0-9662-c898a351a2a6",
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
                attribute: "Title"
              }
            }
          ]
        }
      },
      Invoice: {
        "b2c66cf6-7cdd-48f1-a990-d4341dcc6266": {
          uId: "b2c66cf6-7cdd-48f1-a990-d4341dcc6266",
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
                attribute: "Title"
              }
            }
          ]
        }
      },
      RemindControlGroup: {
        "717b2bc4-2eb4-44c8-b4e7-9ab009b7b40d": {
          uId: "717b2bc4-2eb4-44c8-b4e7-9ab009b7b40d",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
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
      DetailedResult: {
        BindParameterEnabledDetailedResultToStatus: {
          uId: "ab526cf3-6951-4274-a14a-f3c5d400f4dc",
          enabled: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "Status",
                attributePath: "Finish"
              },
              rightExpression: {
                type: 0,
                value: true
              }
            }
          ]
        }
      },
      GeneralInfoTabGroupe7edaa20: {
        "ddc093ae-132e-4e90-825a-421248f6c0c1": {
          uId: "ddc093ae-132e-4e90-825a-421248f6c0c1",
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
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "0d13cf3f-0a3b-4c12-9cdd-e5ea6114dab0",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "0520845f-e5bb-4bad-a930-7e6335313ba5",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "1a4e5c0f-16fc-4c65-8b08-e71a7d4cc544",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "2f2dd2e2-9aeb-465c-962b-04687091a538",
                dataValueType: 10
              }
            }
          ]
        }
      },
      ResultControlGroup: {
        "9142b984-9241-41bc-858c-ddc5169315ec": {
          uId: "9142b984-9241-41bc-858c-ddc5169315ec",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            }
          ]
        }
      },
      TheResultOfTheLastCall: {
        "08c48188-749a-4275-9cf6-acde84e03838": {
          uId: "08c48188-749a-4275-9cf6-acde84e03838",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcTypeOfResultPreviousCall: {
        "21b97130-5cac-42dd-9383-247d341991a0": {
          uId: "21b97130-5cac-42dd-9383-247d341991a0",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcActivityResultType: {
        "9f9e01c2-94cf-419b-a85b-ffbbc1fdbd3f": {
          uId: "9f9e01c2-94cf-419b-a85b-ffbbc1fdbd3f",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "f51c4643-58e6-df11-971b-001d60e938c6",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcDatetimeNextRing: {
        "7fd42538-1e68-42ce-b21b-135cf092d31d": {
          uId: "7fd42538-1e68-42ce-b21b-135cf092d31d",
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
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "0d13cf3f-0a3b-4c12-9cdd-e5ea6114dab0",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "0520845f-e5bb-4bad-a930-7e6335313ba5",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "1a4e5c0f-16fc-4c65-8b08-e71a7d4cc544",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "2f2dd2e2-9aeb-465c-962b-04687091a538",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcActivityKind: {
        "2b0341e4-d009-40ae-8932-3b4dd7daad87": {
          uId: "2b0341e4-d009-40ae-8932-3b4dd7daad87",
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
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            }
          ]
        },
        "bee8ee80-13d4-413b-a1b5-58f7ead7965d": {
          uId: "bee8ee80-13d4-413b-a1b5-58f7ead7965d",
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
                attribute: "Owner"
              },
              rightExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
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
      BtcDateOfApproval: {
        "2c6f7935-bcd2-4611-8259-deaf6833780b": {
          uId: "2c6f7935-bcd2-4611-8259-deaf6833780b",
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
                attribute: "BtcActivityResultType"
              },
              rightExpression: {
                type: 0,
                value: "266d5d56-6ca4-40bb-9947-aca6e12215a9",
                dataValueType: 10
              }
            }
          ]
        },
        "24b60e53-d130-46b7-b2f3-cef4c3af1950": {
          uId: "24b60e53-d130-46b7-b2f3-cef4c3af1950",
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
                attribute: "BtcActivityResultType"
              },
              rightExpression: {
                type: 0,
                value: "9433ac2d-1d35-46e8-b1ed-5f98d42fa3f4",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcActivityResultType"
              },
              rightExpression: {
                type: 0,
                value: "266d5d56-6ca4-40bb-9947-aca6e12215a9",
                dataValueType: 10
              }
            }
          ]
        }
      },
      DueDate: {
        "4b3820dd-ceee-495d-a17e-5e840617f816": {
          uId: "4b3820dd-ceee-495d-a17e-5e840617f816",
          enabled: false,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              },
              rightExpression: {
                type: 1,
                attribute: "Owner"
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
        "6a9fc59f-12fb-49a9-bebd-dcb20f1bc15c": {
          uId: "6a9fc59f-12fb-49a9-bebd-dcb20f1bc15c",
          enabled: false,
          removed: true,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "ActivityCategory"
              },
              rightExpression: {
                type: 0,
                value: "e52bd583-7825-e011-8165-00155d043204",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 3,
                value: "CurrentUserContact",
                dataValueType: 10
              },
              rightExpression: {
                type: 1,
                attribute: "Owner"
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
      GeneralInfoTabGroupb7296408: {
        "152390ca-de93-42d8-8f08-116a13bd1fd0": {
          uId: "152390ca-de93-42d8-8f08-116a13bd1fd0",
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
                type: 3,
                value: "CurrentUserContact",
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
      BtcIssuedManager: {
        "e399d720-5745-4f9b-9c61-104b3deb859d": {
          uId: "e399d720-5745-4f9b-9c61-104b3deb859d",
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
      BtcNextCallTime: {
        "27a267ac-325e-44c5-a5be-9e4b6fdfe80b": {
          uId: "27a267ac-325e-44c5-a5be-9e4b6fdfe80b",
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
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "0d13cf3f-0a3b-4c12-9cdd-e5ea6114dab0",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "0520845f-e5bb-4bad-a930-7e6335313ba5",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "1a4e5c0f-16fc-4c65-8b08-e71a7d4cc544",
                dataValueType: 10
              }
            },
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcResultType"
              },
              rightExpression: {
                type: 0,
                value: "2f2dd2e2-9aeb-465c-962b-04687091a538",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcCampaniaText: {
        "9955291c-4459-453d-b462-130925403a53": {
          uId: "9955291c-4459-453d-b462-130925403a53",
          enabled: false,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcMcferCampaign",
              attributePath: "BtcName"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        },
        "616d17c9-5fae-4a68-bd76-d0675379c638": {
          uId: "616d17c9-5fae-4a68-bd76-d0675379c638",
          enabled: false,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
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
        },
        "7cb7658d-052f-4f82-bafc-fd5547222210": {
          uId: "7cb7658d-052f-4f82-bafc-fd5547222210",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "3b9cfc80-7998-4547-9e5e-fbd56545cca1",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcMcferCampaign: {
        "a85ce86c-c97a-4685-863c-147e8a734b16": {
          uId: "a85ce86c-c97a-4685-863c-147e8a734b16",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "3b9cfc80-7998-4547-9e5e-fbd56545cca1",
                dataValueType: 10
              }
            },
            {
              comparisonType: 4,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "218df42c-2a1d-48f5-9d0a-b7d581688b4b",
                dataValueType: 10
              }
            },
            {
              comparisonType: 4,
              leftExpression: {
                type: 3,
                value: "CurrentUser",
                dataValueType: 10
              },
              rightExpression: {
                type: 0,
                value: "dc71cbdb-3463-4850-b9c1-99cf0d50cadf",
                dataValueType: 10
              }
            }
          ]
        }
      },
      EntityConnections: {
        "0b748998-4f0b-4d8c-9891-8d484a7f7d93": {
          uId: "0b748998-4f0b-4d8c-9891-8d484a7f7d93",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 0,
                value: false,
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
      Contract: {
        "8521f2b3-aecc-4f2b-a232-1509c9ace261": {
          uId: "8521f2b3-aecc-4f2b-a232-1509c9ace261",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      },
      Account: {
        "267d908e-bf91-4a55-974b-0ccb6db2d4a7": {
          uId: "267d908e-bf91-4a55-974b-0ccb6db2d4a7",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      },
      BtcBtcPrescript: {
        "d143ec07-2c58-4ad7-8f73-bf3fa94196ad": {
          uId: "d143ec07-2c58-4ad7-8f73-bf3fa94196ad",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      },
      Contact: {
        "667128b8-9498-48cd-923f-2d22171e38af": {
          uId: "667128b8-9498-48cd-923f-2d22171e38af",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      },
      Order: {
        "b426a0a1-3604-499b-95f3-0a91ee0dff1f": {
          uId: "b426a0a1-3604-499b-95f3-0a91ee0dff1f",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      },
      Lead: {
        "de7f6a08-b028-4957-b53a-0eb4d4a37eff": {
          uId: "de7f6a08-b028-4957-b53a-0eb4d4a37eff",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      },
      BtcLicenses: {
        "016a78a4-818b-4856-9c7c-dfba8cadcaa1": {
          uId: "016a78a4-818b-4856-9c7c-dfba8cadcaa1",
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
                attribute: "BtcMcferCampaign"
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      init: function() {
        this.callParent(arguments);
        this.sandbox.subscribe("BtcMTSFEROpenActivitySection", this.openActivitySection, this);
        this.$BtcAttributeCompanyVisibility = !Terrasoft.SysValue.CURRENT_USER.roles.some(x => [
          expertus.db.const.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER,
          expertus.db.const.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_SUPPORT,
          expertus.db.const.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
        ].includes(x));
      },

      myPlannedActivitiesFilter: function() {
        let dateNextRing = this.get("BtcDatetimeNextRing");
        let ownerId = this.get("Owner").value;
        let filterGroup = new this.Terrasoft.createFilterGroup();
        filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;
        filterGroup.add("myPlannedActivitiesFilterForOwner", this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUAL, "BtcOwner", ownerId));

        if (dateNextRing) {
          let dateLess = new Date(dateNextRing.setHours(23, 59, 59, 0));
          let dateGreater = new Date(dateNextRing.setHours(0, 0, 0, 0));

          filterGroup.add("myStartDateLESSFilter", this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.LESS, "BtcStartDate", dateLess));
          filterGroup.add("myStartDateGREATERFilter", this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.GREATER, "BtcStartDate", dateGreater));
        } else {
          filterGroup.add("myStartDateGREATERFilter", this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.GREATER, "BtcStartDate", new Date()));
        }
        return filterGroup;
      },

      onCloseClick: function() {
        let activityCategory = this.get("ActivityCategory");
        if (activityCategory && [
          expertus.db.const.ACTIVITIES.CATEGORIES.CALL,
          expertus.db.const.ACTIVITIES.CATEGORIES.CALL2
        ].includes(activityCategory.value)) {
          this.openActivitySection();
        } else {
          this.callParent(arguments);
        }
      },

      validate: function() {
        let checkDate = this.validDate;
        let checkType = this.validType;
        if (checkDate && checkType) {
          return this.callParent(arguments);
        } else if (!checkDate && checkType) {
          this.hideBodyMask();
          this.showInformationDialog("Перевірте дату наступного дзвінка.");
          return false;
        } else if (checkDate && !checkType) {
          this.hideBodyMask();
          this.showInformationDialog(
            "Перевищено максимальний ліміт по обраному типу результату дзвінка, оберіть інший тип.");
          return false;
        } else {
          this.hideBodyMask();
          this.showInformationDialog("Перевірте дату наступного дзвінка." + "Перевищено максимальний ліміт по обраному типу результату дзвінка, оберіть інший тип.");
          return false;
        }
      },

      openActivitySection: function() {
        let requestUrl = "SectionModuleV2/ActivitySectionV2/";
        this.sandbox.publish("PushHistoryState", {
          hash: requestUrl
        });
        this.sandbox.publish("BtcMTSFERReload");
      },

      myActivityFilter: function() {
        let DateNextRing = Terrasoft.deepClone(this.get("BtcDatetimeNextRing"));
        let filterGroup = new this.Terrasoft.createFilterGroup();
        if (DateNextRing) {
          let dateLess = new Date(DateNextRing.setHours(23, 59, 59, 0));
          let dateGreater = new Date(DateNextRing.setHours(0, 0, 0, 0));
          filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;
          filterGroup.add("myActivityFilterLESS", this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.LESS, "StartDate", dateLess));
          filterGroup.add("myActivityFilterGREATER", this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.GREATER, "StartDate", dateGreater));
        }
        return filterGroup;
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "BtcActivityKind",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1
          },
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 2
      },
      {
        operation: "merge",
        name: "Owner",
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
        operation: "insert",
        name: "StartDate",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2
          }
        },
        parentName: "Header",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "ActivityCategoryc9b2ea9b-9ecb-4332-9285-923cf51449da",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "ActivityCategory",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "merge",
        name: "ESNTab",
        values: {
          order: 5
        }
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
        name: "CustomActionSelectedResultControlGroup",
        values: {
          layout: {
            colSpan: 24,
            rowSpan: 1,
            column: 0,
            row: 0
          }
        }
      },
      {
        operation: "insert",
        name: "BtcResultType6871381f-534e-4f9e-9853-ec6cbd5275b1",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "ResultControlBlock"
          },
          bindTo: "BtcResultType",
          enabled: true,
          contentType: 3
        },
        parentName: "ResultControlBlock",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUP96239e8c-6ed7-4b2d-9b37-b5ed404fb6c1",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "ResultControlBlock"
          },
          bindTo: "BtcActivityResultType",
          enabled: true,
          contentType: 3
        },
        parentName: "ResultControlBlock",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcCallResult1efa8b4c-b85d-4174-bf16-59db86d83988",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "ResultControlBlock"
          },
          bindTo: "BtcCallResult"
        },
        parentName: "ResultControlBlock",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "LOOKUP5e782ae1-dec4-4994-89e7-10e966219356",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "ResultControlBlock"
          },
          bindTo: "BtcActivityResult",
          enabled: true,
          contentType: 3
        },
        parentName: "ResultControlBlock",
        propertyName: "items",
        index: 3
      },
      {
        operation: "merge",
        name: "DetailedResult",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 3,
            column: 0,
            row: 2
          }
        }
      },
      {
        operation: "insert",
        name: "DATETIMEd5de8f98-decb-4d5f-b6f7-5c7145f3d3ec",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "ResultControlBlock"
          },
          bindTo: "BtcDateOfApproval",
          enabled: true
        },
        parentName: "ResultControlBlock",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcIsArchival16688775-f965-4d9c-9ea1-e6ea4a1fbdd8",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "ResultControlBlock"
          },
          bindTo: "BtcIsArchival"
        },
        parentName: "ResultControlBlock",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGroupe7edaa20",
        values: {
          caption: {
            bindTo: "Resources.Strings.GeneralInfoTabGroupe7edaa20GroupCaption"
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
        name: "GeneralInfoTabGridLayoutad5b71d3",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "GeneralInfoTabGroupe7edaa20",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcNextCallTime",
        values: {
          layout: {
            colSpan: 4,
            rowSpan: 1,
            column: 7,
            row: 0
          },
          startMinute: 60 * 9,
          dueMinute: 60 * 18 + 15
        },
        parentName: "GeneralInfoTabGridLayoutad5b71d3",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "DATETIMEdf62c2d9-fba7-440c-bf10-d06d5aa50829",
        values: {
          layout: {
            colSpan: 7,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "GeneralInfoTabGridLayoutad5b71d3"
          },
          bindTo: "BtcDatetimeNextRing",
          labelConfig: {
            caption: {
              bindTo: "Resources.Strings.DATETIMEdf62c2d9fba7440cbf10d06d5aa50829LabelCaption"
            }
          },
          tip: {
            content: {
              bindTo: "Resources.Strings.DATETIMEdf62c2d9fba7440cbf10d06d5aa50829Tip"
            }
          },
          enabled: true
        },
        parentName: "GeneralInfoTabGridLayoutad5b71d3",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "ActivityCount",
        values: {
          bindTo: "ActivityCount",
          caption: "Заплановані Передзвони на обрану дату",
          enabled: false,
          layout: {
            colSpan: 4,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "GeneralInfoTabGridLayoutad5b71d3"
          }
        },
        parentName: "GeneralInfoTabGridLayoutad5b71d3",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcPlannedActivitiesDetail",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 2
      },
      {
        operation: "merge",
        name: "RemindToOwner",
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
        name: "RemindToOwnerDate",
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
        name: "RemindToAuthor",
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
        name: "RemindToAuthorDate",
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
        operation: "insert",
        name: "GeneralInfoTabGroupb7296408",
        values: {
          caption: {
            bindTo: "Resources.Strings.GeneralInfoTabGroupb7296408GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGridLayoutea4cc6ca",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "GeneralInfoTabGroupb7296408",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "StartDate73ef2580-38dd-4125-9532-2d9076660b8c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "GeneralInfoTabGridLayoutea4cc6ca"
          },
          bindTo: "StartDate"
        },
        parentName: "GeneralInfoTabGridLayoutea4cc6ca",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "DueDate51de9493-7701-465b-9419-ddafb77c94ac",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "GeneralInfoTabGridLayoutea4cc6ca"
          },
          bindTo: "DueDate"
        },
        parentName: "GeneralInfoTabGridLayoutea4cc6ca",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "CreatedOnd935333d-34b0-458f-a938-d32a01e71ded",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "GeneralInfoTabGridLayoutea4cc6ca"
          },
          bindTo: "CreatedOn"
        },
        parentName: "GeneralInfoTabGridLayoutea4cc6ca",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "BtcEntityConnections",
        values: {
          caption: {
            bindTo: "Resources.Strings.BtcEntityConnectionsGroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "GeneralInfoTab",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "GeneralInfoTabGridLayouta28e5284",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "BtcEntityConnections",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Contract3995afbc-497c-43dc-ac05-86643b9b86f4",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "Contract"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Orderc33a8847-1ea7-4252-b693-daa93a2a57fa",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "Order"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Contact",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          }
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "Account33fbd4d6-b53c-4358-8405-e343bb957b97",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "Account"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "Leadca858ca1-4b47-452c-8a08-a4883eab542e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "Lead"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BtcBtcPrescriptc6750798-0919-4038-b9e1-d974d3538c04",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "BtcBtcPrescript"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "BtcLicensesaf85ee2b-a3da-4bed-a777-c4127e7b8a3c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "BtcLicenses"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "BtcCampaniaTextb5f05f38-0aea-4375-be5a-9b1ee44b61fc",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          bindTo: "BtcCampaniaText",
          enabled: false
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "BtcMcferCampaign28a0c17a-294a-45ae-9dbb-ad01a483ac3c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 4,
            layoutName: "GeneralInfoTabGridLayouta28e5284"
          },
          visible: {
            bindTo: "BtcAttributeCompanyVisibility"
          },
          bindTo: "BtcMcferCampaign"
        },
        parentName: "GeneralInfoTabGridLayouta28e5284",
        propertyName: "items",
        index: 9
      },
      {
        operation: "merge",
        name: "ActivityParticipantTab",
        values: {
          order: 1
        }
      },
      {
        operation: "merge",
        name: "ActivityFileNotesTab",
        values: {
          order: 2
        }
      },
      {
        operation: "merge",
        name: "EmailTab",
        values: {
          order: 3
        }
      },
      {
        operation: "merge",
        name: "CallTab",
        values: {
          order: 4
        }
      },
      {
        operation: "remove",
        name: "StartDate"
      },
      {
        operation: "remove",
        name: "DueDate"
      },
      {
        operation: "remove",
        name: "OwnerRole"
      },
      {
        operation: "remove",
        name: "Status"
      },
      {
        operation: "remove",
        name: "Author"
      },
      {
        operation: "remove",
        name: "ActivityCategory"
      },
      {
        operation: "remove",
        name: "CallDirection"
      },
      {
        operation: "remove",
        name: "Priority"
      },
      {
        operation: "remove",
        name: "ShowInScheduler"
      },
      {
        operation: "remove",
        name: "Result"
      },
      {
        operation: "move",
        name: "InformationOnStepButtonContainer",
        parentName: "Header",
        propertyName: "items",
        index: 0
      }
    ]/**SCHEMA_DIFF*/
  };
});

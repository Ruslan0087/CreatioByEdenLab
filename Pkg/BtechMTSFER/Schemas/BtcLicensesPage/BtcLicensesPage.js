define("BtcLicensesPage", [], function() {
  return {
    entitySchemaName: "BtcLicenses",

    attributes: {
      BtcClient: {
        caption: { bindTo: "Resources.Strings.BtcClient" },
        dataValueType: this.Terrasoft.DataValueType.LOOKUP,
        multiLookupColumns: ["BtcUcdContragentLook", "BtcContact"],
        isRequired: false
      },
      BtcFinshDate: {
        dependencies: [
          {
            columns: ["BtcUcdStartDate", "BtcPeriod"],
            methodName: "calculateFinishDate"
          }
        ]
      },
      BtcUcdContactAttribute: {
        dependencies: [
          {
            columns: ["BtcUcdContact"],
            methodName: "contactChanged"
          }
        ]
      }
    },

    details: /**SCHEMA_DETAILS*/{
      Files: {
        schemaName: "FileDetailV2",
        entitySchemaName: "BtcLicensesFile",
        filter: {
          masterColumn: "Id",
          detailColumn: "BtcLicenses"
        }
      },
      EmailDetailV22065ec95: {
        schemaName: "EmailDetailV2",
        entitySchemaName: "Activity",
        filter: {
          detailColumn: "BtcLicenses",
          masterColumn: "Id"
        },
        filterMethod: "emailFilter"
      }
    }/**SCHEMA_DETAILS*/,

    businessRules: /**SCHEMA_BUSINESS_RULES*/{
      BtcUcdPaymentDate: {
        "ff0d242d-6d66-4f53-afb0-d2c8f5d2e228": {
          uId: "ff0d242d-6d66-4f53-afb0-d2c8f5d2e228",
          enabled: true,
          removed: false,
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
      BtcUcdManager1: {
        "6c848edc-3b98-4cb6-a7a2-5c93ad916e81": {
          uId: "6c848edc-3b98-4cb6-a7a2-5c93ad916e81",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcOrder",
              attributePath: "Owner"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 3,
              leftExpression: {
                type: 1,
                attribute: "BtcUcdType"
              },
              rightExpression: {
                type: 0,
                value: "b8794283-ea41-4386-aa78-aff0f94c7ffa",
                dataValueType: 10
              }
            },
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
      BtcUcdContactPIN: {
        "d9d1772d-124a-4357-a640-4ae0ed0d690d": {
          uId: "d9d1772d-124a-4357-a640-4ae0ed0d690d",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcUcdContact",
              attributePath: "BtcPINCode"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcUcdContact"
              }
            }
          ]
        },
        "1eab8f90-e204-4a41-8dc8-9d034b9eb2db": {
          uId: "1eab8f90-e204-4a41-8dc8-9d034b9eb2db",
          enabled: true,
          removed: true,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcUcdContact",
              attributePath: "BtcPINCode"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcUcdContact"
              }
            }
          ]
        }
      },
      BtcProductFormat: {
        "86cacb20-17b9-4920-9c15-d939cfeab9d0": {
          uId: "86cacb20-17b9-4920-9c15-d939cfeab9d0",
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
                attribute: "BtcRenewalUKDType"
              },
              rightExpression: {
                type: 0,
                value: "278936eb-149e-4c52-906e-75cc6652c1ae",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcUcdLink: {
        "9dc243f2-ca03-440d-93ce-646abe1aebf1": {
          uId: "9dc243f2-ca03-440d-93ce-646abe1aebf1",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 0,
          logical: 1,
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
      BtcUcdStartDate: {
        "c9ff2067-c307-448d-9304-baa240e8cf52": {
          uId: "c9ff2067-c307-448d-9304-baa240e8cf52",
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
                attribute: "BtcUcdType"
              },
              rightExpression: {
                type: 0,
                value: "fb1b26ed-776d-4e4c-aba3-95ef4ed60927",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcPeriod: {
        "704a7077-11ca-472b-acb9-55351ebe77bc": {
          uId: "704a7077-11ca-472b-acb9-55351ebe77bc",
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
                attribute: "BtcUcdType"
              },
              rightExpression: {
                type: 0,
                value: "fb1b26ed-776d-4e4c-aba3-95ef4ed60927",
                dataValueType: 10
              }
            }
          ]
        },
        "1e649060-7840-40d7-a790-11d73f922d4c": {
          uId: "1e649060-7840-40d7-a790-11d73f922d4c",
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
                attribute: "BtcUcdType"
              },
              rightExpression: {
                type: 0,
                value: "fb1b26ed-776d-4e4c-aba3-95ef4ed60927",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcUcdProduct: {
        "81779db6-37ba-4d97-9005-fc40f088a88c": {
          uId: "81779db6-37ba-4d97-9005-fc40f088a88c",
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
                attribute: "BtcUcdType"
              },
              rightExpression: {
                type: 0,
                value: "fb1b26ed-776d-4e4c-aba3-95ef4ed60927",
                dataValueType: 10
              }
            }
          ]
        },
        "aa719238-3821-44bb-8859-e8b75ea782a4": {
          uId: "aa719238-3821-44bb-8859-e8b75ea782a4",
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
        }
      },
      BtcUcdEmail: {
        "f5251451-920c-4c3c-8a83-04ddd940a9a9": {
          uId: "f5251451-920c-4c3c-8a83-04ddd940a9a9",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcUcdContact",
              attributePath: "Email"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcUcdContact"
              }
            }
          ]
        }
      },
      BtcUcdPIN: {
        "989e2b48-94d6-43b6-8dae-129f2e056ae4": {
          uId: "989e2b48-94d6-43b6-8dae-129f2e056ae4",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcUcdContragentLook",
              attributePath: "BtcPIN"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcUcdContragentLook"
              }
            }
          ]
        }
      },
      BtcUKDStage: {
        "e4a474d8-c5f9-47d6-b0c5-682db60f8fa2": {
          uId: "e4a474d8-c5f9-47d6-b0c5-682db60f8fa2",
          enabled: true,
          removed: false,
          ruleType: 0,
          property: 1,
          logical: 0,
          conditions: [
            {
              comparisonType: 4,
              leftExpression: {
                type: 1,
                attribute: "BtcUKDStage"
              },
              rightExpression: {
                type: 0,
                value: "4549e6d3-5219-407f-a531-6c771da98814",
                dataValueType: 10
              }
            }
          ]
        }
      },
      BtcEmailActive: {
        "26c15c68-7230-4624-89c6-c408d68708a5": {
          uId: "26c15c68-7230-4624-89c6-c408d68708a5",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLookup1",
              attributePath: "Email"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcLookup1"
              }
            }
          ]
        }
      },
      BtcBitrixIDActive: {
        "e4e0f8aa-88d4-4bd0-8819-fce14d0a42a8": {
          uId: "e4e0f8aa-88d4-4bd0-8819-fce14d0a42a8",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLookup1",
              attributePath: "BtcBitrixId"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcLookup1"
              }
            }
          ]
        }
      },
      BtcPINactive: {
        "9da7e9ae-875d-4e27-b3a4-9768ddf84a79": {
          uId: "9da7e9ae-875d-4e27-b3a4-9768ddf84a79",
          enabled: true,
          removed: false,
          ruleType: 3,
          populatingAttributeSource: {
            expression: {
              type: 1,
              attribute: "BtcLookup1",
              attributePath: "BtcPINCode"
            }
          },
          logical: 0,
          conditions: [
            {
              comparisonType: 2,
              leftExpression: {
                type: 1,
                attribute: "BtcLookup1"
              }
            }
          ]
        }
      }
    }/**SCHEMA_BUSINESS_RULES*/,

    methods: {
      contactChanged: function() {
        let contact = this.get("BtcUcdContact");
        if (!contact) {
          this.set("BtcUcdEmail", null);
          this.set("BtcUcdContactPIN", null);
        }
      },

      emailFilter: function() {
        let filterGroup = new this.Terrasoft.createFilterGroup();
        filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;
        filterGroup.add("ByUKDFilter", this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUAL, "BtcLicenses", this.get("Id"))
        );
        filterGroup.add("ByEmailFilter", this.Terrasoft.createColumnFilterWithParameter(
          this.Terrasoft.ComparisonType.EQUAL, "Type", "e2831dec-cfc0-df11-b00f-001d60e938c6")
        );
        return filterGroup;
      },

      calculateFinishDate: function() {
        let startDate = this.get("BtcUcdStartDate");
        let period = this.get("BtcPeriod");
        finishDate = new Date(startDate);
        finishDate.setMonth(finishDate.getMonth() + period);
        if (finishDate != null && period != null) {
          this.set("BtcFinshDate", finishDate);
        }
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "LOOKUP1ab38de4-ff09-4a28-95c1-daeae98b5490",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcUcdType",
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUP9163f6b0-a5d9-4c66-a06a-0062da032525",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Header"
          },
          bindTo: "BtcUKDStage",
          enabled: true,
          contentType: 3
        },
        parentName: "Header",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "BtcUcdPaymentDate1e4fbd91-38ef-417b-9f08-b875b4b20c48",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcUcdPaymentDate",
          enabled: false
        },
        parentName: "Header",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "LOOKUP1591d24e-2441-4620-a1fd-17cd488f6b96",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "Header"
          },
          bindTo: "BtcUcdManager1",
          enabled: true,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "CreatedOn9c01d529-2474-4d87-85af-aa2eebeaecb6",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "CreatedOn",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "BtcUcdManager2c07f55e8-1d23-425b-810d-d4d585675eec",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "Header"
          },
          bindTo: "BtcUcdManager2"
        },
        parentName: "Header",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "BOOLEANd53b3194-c48d-4fb2-8db7-1fe871015031",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcRenewalUKDBoolean",
          enabled: true
        },
        parentName: "Header",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "LOOKUPc9d2feef-fc64-4afd-b5b8-4446fa358ea8",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3,
            layoutName: "Header"
          },
          bindTo: "BtcExperience",
          enabled: false,
          contentType: 5
        },
        parentName: "Header",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab02c9274dTabLabelTabCaption"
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
        name: "TabUcdGroup",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabUcdGroupGroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab02c9274dTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "TabUcdGroup",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "STRINGab623ece-c4d0-4039-92bc-45abbc25b044",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcUcdNumber",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcOrder",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          enabled: false,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "DATETIME95dc4222-8b7b-490d-90e5-d3f2a945a2d9",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcUcdStartDate",
          enabled: true
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "LOOKUPc75d61cd-d645-4911-8131-d345ae7def67",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcLead",
          enabled: true,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "DATETIMEe2967b96-a75d-4011-ac95-4ade84aa01ba",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 2,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcFinshDate",
          enabled: true
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "LOOKUP472e373b-3f2e-4ddf-af2a-b02dadfd8b33",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcUcdProduct",
          enabled: true,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 5
      },
      {
        operation: "insert",
        name: "INTEGER0e323f85-5fd3-4305-ac0f-341fc8c8ff4c",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 3,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcPeriod",
          enabled: true
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 6
      },
      {
        operation: "insert",
        name: "LOOKUPb7be884b-da59-4465-a8be-8c7c72f4ae3f",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 3,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcLot",
          enabled: false,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 7
      },
      {
        operation: "insert",
        name: "INTEGERcff0a0af-ab3a-4086-ad2b-2d311ea85887",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 4,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcPeriodPlus",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 8
      },
      {
        operation: "insert",
        name: "INTEGERe7780db4-c0d6-405e-a23e-22775b79503f",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 5,
            layoutName: "Tab02c9274dTabLabelGridLayoutff6f8a04"
          },
          bindTo: "BtcInterval",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayoutff6f8a04",
        propertyName: "items",
        index: 9
      },
      {
        operation: "insert",
        name: "TabContactInfoGroup",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabContactInfoGroupGroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab02c9274dTabLabel",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGridLayoute58c238d",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "TabContactInfoGroup",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUPc19e5ff5-5764-4ee8-9a05-a3f299313293",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayoute58c238d"
          },
          bindTo: "BtcUcdContact",
          enabled: true,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayoute58c238d",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "STRINGb3706f19-463b-4493-8deb-084e3ac81e12",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayoute58c238d"
          },
          bindTo: "BtcUcdEmail",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayoute58c238d",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "STRING687a5813-4f68-48ff-8541-e51181bf5264",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "Tab02c9274dTabLabelGridLayoute58c238d"
          },
          bindTo: "BtcUcdContactPIN",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayoute58c238d",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "TabContragentInfoGroup",
        values: {
          caption: {
            bindTo: "Resources.Strings.TabContragentInfoGroupGroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab02c9274dTabLabel",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGridLayout49f45741",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "TabContragentInfoGroup",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcClient",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayout49f45741"
          },
          controlConfig: {
            enableLeftIcon: false,
            leftIconConfig: {
              bindTo: "getMultiLookupIconConfig"
            }
          }
        },
        parentName: "Tab02c9274dTabLabelGridLayout49f45741",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "STRINGa52070f1-3f53-4976-8a15-11103419966e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayout49f45741"
          },
          bindTo: "BtcUcdPIN",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayout49f45741",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGroupf241f4e9",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab02c9274dTabLabelGroupf241f4e9GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab02c9274dTabLabel",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGridLayout648f19f1",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "Tab02c9274dTabLabelGroupf241f4e9",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUPfdc58870-2969-4ad6-9d5c-3ac9e389b0b4",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayout648f19f1"
          },
          bindTo: "BtcReceiver",
          enabled: true,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayout648f19f1",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "BtcReceiver2faf3a4a3-b298-4179-85a5-293e823874c9",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayout648f19f1"
          },
          bindTo: "BtcReceiver2"
        },
        parentName: "Tab02c9274dTabLabelGridLayout648f19f1",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGroup5284eb5a",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab02c9274dTabLabelGroup5284eb5aGroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab02c9274dTabLabel",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "Tab02c9274dTabLabelGridLayout9a10eae0",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "Tab02c9274dTabLabelGroup5284eb5a",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUP4dae8c49-e218-414c-a0e2-ab5dc0539ac9",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayout9a10eae0"
          },
          bindTo: "BtcLookup1",
          enabled: true,
          contentType: 5
        },
        parentName: "Tab02c9274dTabLabelGridLayout9a10eae0",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "STRINGc26d4044-d5cd-4172-a1fc-77f8b01cb806",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Tab02c9274dTabLabelGridLayout9a10eae0"
          },
          bindTo: "BtcEmailActive",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayout9a10eae0",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "DATETIME27952396-4b9a-4325-ac79-3d324bb3fc8a",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Tab02c9274dTabLabelGridLayout9a10eae0"
          },
          bindTo: "BtcDatetime1",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayout9a10eae0",
        propertyName: "items",
        index: 2
      },
      {
        operation: "insert",
        name: "STRING656536ae-cee8-4344-a79c-d2b1b6616d19",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 1,
            layoutName: "Tab02c9274dTabLabelGridLayout9a10eae0"
          },
          bindTo: "BtcPINactive",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayout9a10eae0",
        propertyName: "items",
        index: 3
      },
      {
        operation: "insert",
        name: "STRINGe2928c6c-a568-4e2f-ae55-682dd87c6ce2",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 2,
            layoutName: "Tab02c9274dTabLabelGridLayout9a10eae0"
          },
          bindTo: "BtcBitrixIDActive",
          enabled: false
        },
        parentName: "Tab02c9274dTabLabelGridLayout9a10eae0",
        propertyName: "items",
        index: 4
      },
      {
        operation: "insert",
        name: "Tabac5c2da1TabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tabac5c2da1TabLabelTabCaption"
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
        name: "EmailDetailV22065ec95",
        values: {
          itemType: 2,
          markerValue: "added-detail"
        },
        parentName: "Tabac5c2da1TabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab630c88acTabLabel",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab630c88acTabLabelTabCaption"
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
        name: "Tab630c88acTabLabelGroup4d6f8a31",
        values: {
          caption: {
            bindTo: "Resources.Strings.Tab630c88acTabLabelGroup4d6f8a31GroupCaption"
          },
          itemType: 15,
          markerValue: "added-group",
          items: []
        },
        parentName: "Tab630c88acTabLabel",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "Tab630c88acTabLabelGridLayout2d072568",
        values: {
          itemType: 0,
          items: []
        },
        parentName: "Tab630c88acTabLabelGroup4d6f8a31",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUP61ba6a9c-79ab-49f0-a9f6-8df167d72e5e",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 0,
            layoutName: "Tab630c88acTabLabelGridLayout2d072568"
          },
          bindTo: "BtcRenewalUKD",
          enabled: true,
          contentType: 5
        },
        parentName: "Tab630c88acTabLabelGridLayout2d072568",
        propertyName: "items",
        index: 0
      },
      {
        operation: "insert",
        name: "LOOKUPc050096a-5b8d-44f5-9e06-e4ea91dbdacd",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 12,
            row: 0,
            layoutName: "Tab630c88acTabLabelGridLayout2d072568"
          },
          bindTo: "BtcProductFormat",
          enabled: true,
          contentType: 3
        },
        parentName: "Tab630c88acTabLabelGridLayout2d072568",
        propertyName: "items",
        index: 1
      },
      {
        operation: "insert",
        name: "LOOKUP50e3a151-e730-4ee7-b1a3-627229dd484a",
        values: {
          layout: {
            colSpan: 12,
            rowSpan: 1,
            column: 0,
            row: 1,
            layoutName: "Tab630c88acTabLabelGridLayout2d072568"
          },
          bindTo: "BtcRenewalUKDType",
          enabled: true,
          contentType: 3
        },
        parentName: "Tab630c88acTabLabelGridLayout2d072568",
        propertyName: "items",
        index: 2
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

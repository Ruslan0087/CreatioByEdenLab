define("BtcIntegrationMappingColumn1Page", ["ConfigurationGrid", "ConfigurationGridGenerator",
	"ConfigurationGridUtilities"], function() {
	return {
		entitySchemaName: "BtcIntegrationMappingColumn",
		attributes: {
			"IsEditable": {
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				type: Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
				value: true
			},
			"BtcBPMColumn": {
				dataValueType: Terrasoft.DataValueType.LOOKUP,
				referenceSchemaName: "BtcIntegrationMappingBPMColumn",
				isLookup: true,
				lookupListConfig: {
					"filter": function () {
						var filter = this.Ext.create("Terrasoft.FilterGroup");
						filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
								this.Terrasoft.ComparisonType.EQUAL,
								"BtcIntegrationMappingBPMEntity", this.sandbox.publish("GetBtcBPMEntity")));
						return filter;
					}
				}
			}
		},
		messages: {
			"GetBtcBPMEntity": {
				"mode": Terrasoft.MessageMode.PTP,
				"direction": Terrasoft.MessageDirectionType.PUBLISH
			}
		},
		mixins: {
			ConfigurationGridUtilities: "Terrasoft.ConfigurationGridUtilities"
		},
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{
			"BtcIntegrationValueCorrespondence1Detail34a3008d": {
				"schemaName": "BtcIntegrationValueCorrespondence1Detail",
				"entitySchemaName": "BtcIntegrationValueCorrespondence",
				"filter": {
					"detailColumn": "BtcIntegrationMappingColumn",
					"masterColumn": "Id"
				}
			},
			"BtcRepeatingIntegrationMappingColumn1Detail536c1293": {
				"schemaName": "BtcRepeatingIntegrationMappingColumn1Detail",
				"entitySchemaName": "BtcRepeatingIntegrationMappingColumn",
				"filter": {
					"detailColumn": "BtcParentColumn",
					"masterColumn": "Id"
				}
			}
		}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/,
		methods: {},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "Name7758b6de-8e45-4106-994c-4a0d523d931f",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "Name"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Description669161b1-70eb-4497-ab1b-7108cf1796f5",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "Description"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcIntegrationMappingf95db8ed-a3fb-4bc3-bbfa-9dd11271d53b",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcIntegrationMapping"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcBPMColumn",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "Header"
					},
					"bindTo": "BtcBPMColumn"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcPathToExternalColumn0eb4dd97-a59e-4bda-99f3-414d84548d39",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "Header"
					},
					"bindTo": "BtcPathToExternalColumn"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcExternalType5cfbf6f1-55b2-43fc-9a91-f439d01be974",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "Header"
					},
					"bindTo": "BtcExternalType"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcCheckForDuplicates960e04b7-7e21-418e-aaef-85cc4873adae",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "Header"
					},
					"bindTo": "BtcCheckForDuplicates"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcMacrosNameb4b856e7-b8ba-4b3d-8283-d4b113c635a0",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "Header"
					},
					"bindTo": "BtcMacrosName"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "BtcMacrosArgumentsef693cc3-283e-49f6-b686-853e0bd96c02",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 2,
						"layoutName": "Header"
					},
					"bindTo": "BtcMacrosArguments"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "BtcDefaultValue5b8f4581-20c2-4e5b-ad2b-ae383558ef0b",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 3,
						"layoutName": "Header"
					},
					"bindTo": "BtcDefaultValue"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "BtcUseOnlyOnCreate3cabd300-30ac-4772-9f4e-2e83927c9c8e",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 3,
						"layoutName": "Header"
					},
					"bindTo": "BtcUseOnlyOnCreate"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "BOOLEAN0e8dcd92-6f42-4c00-8a03-dac01d12f055",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "Header"
					},
					"bindTo": "BtcDontSend",
					"enabled": true
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "insert",
				"name": "BOOLEAN6f0dca6e-d8f6-49b8-afe0-416c191c9416",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 4,
						"layoutName": "Header"
					},
					"bindTo": "BtcDontReceive",
					"enabled": true
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 9
			},
			{
				"operation": "insert",
				"name": "Tabe08ea461TabLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tabe08ea461TabLabelTabCaption"
					},
					"items": [],
					"order": 0
				},
				"parentName": "Tabs",
				"propertyName": "tabs",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcIntegrationValueCorrespondence1Detail34a3008d",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tabe08ea461TabLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcRepeatingIntegrationMappingColumn1Detail536c1293",
				"values": {
					"itemType": 2,
					"markerValue": "added-detail"
				},
				"parentName": "Tabe08ea461TabLabel",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Tab90e10853TabLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tab90e10853TabLabelTabCaption"
					},
					"items": [],
					"order": 1
				},
				"parentName": "Tabs",
				"propertyName": "tabs",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Tab90e10853TabLabelGroup078a4865",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tab90e10853TabLabelGroup078a4865GroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "Tab90e10853TabLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Tab90e10853TabLabelGridLayout5f95c307",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "Tab90e10853TabLabelGroup078a4865",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcCorrespondingLookup0b1f3708-1dc2-4f21-90e3-e9cb66ac7405",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "Tab90e10853TabLabelGridLayout5f95c307"
					},
					"bindTo": "BtcCorrespondingLookup"
				},
				"parentName": "Tab90e10853TabLabelGridLayout5f95c307",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcFallThroughOnSending485ebbc3-c5d1-434d-8d7b-f4205dbd9aae",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "Tab90e10853TabLabelGridLayout5f95c307"
					},
					"bindTo": "BtcFallThroughOnSending"
				},
				"parentName": "Tab90e10853TabLabelGridLayout5f95c307",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcLookupIdentificationColumn3a4b0c5f-77e6-46b6-a629-6794720e57aa",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "Tab90e10853TabLabelGridLayout5f95c307"
					},
					"bindTo": "BtcLookupIdentificationColumn"
				},
				"parentName": "Tab90e10853TabLabelGridLayout5f95c307",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcLookupValueColumne02b4dac-7399-43a9-812b-1543236fde3c",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "Tab90e10853TabLabelGridLayout5f95c307"
					},
					"bindTo": "BtcLookupValueColumn"
				},
				"parentName": "Tab90e10853TabLabelGridLayout5f95c307",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "Tabceadca4dTabLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tabceadca4dTabLabelTabCaption"
					},
					"items": [],
					"order": 2
				},
				"parentName": "Tabs",
				"propertyName": "tabs",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "Tabceadca4dTabLabelGroup43c5ef48",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tabceadca4dTabLabelGroup43c5ef48GroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "Tabceadca4dTabLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Tabceadca4dTabLabelGridLayout37477972",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "Tabceadca4dTabLabelGroup43c5ef48",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcDecimalSeparatora614ef42-3cdd-474e-bd52-39d73e96e335",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "Tabceadca4dTabLabelGridLayout37477972"
					},
					"bindTo": "BtcDecimalSeparator"
				},
				"parentName": "Tabceadca4dTabLabelGridLayout37477972",
				"propertyName": "items",
				"index": 0
			}
		]/**SCHEMA_DIFF*/
	};
});

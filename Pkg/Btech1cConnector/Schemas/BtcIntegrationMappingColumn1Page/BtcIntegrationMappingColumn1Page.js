define("BtcIntegrationMappingColumn1Page", [], function() {
	return {
		entitySchemaName: "BtcIntegrationMappingColumn",
		attributes: {},
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{
			"BtcSource": {
				"1b01e9a3-5039-40e5-91d4-6f5d0a95ff54": {
					"uId": "1b01e9a3-5039-40e5-91d4-6f5d0a95ff54",
					"enabled": true,
					"removed": true,
					"ruleType": 1,
					"baseAttributePatch": "BtcSourceType",
					"comparisonType": 3,
					"type": 1,
					"attribute": "BtcExternalType",
					"attributePath": "BtcCode"
				}
			}
		}/**SCHEMA_BUSINESS_RULES*/,
		methods: {},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "BtcSource8df8b2ab-d07f-4697-9f74-1f1cc77880f7",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "Header"
					},
					"bindTo": "BtcSource"
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "move",
				"name": "BtcExternalType5cfbf6f1-55b2-43fc-9a91-f439d01be974",
				"parentName": "Header",
				"propertyName": "items",
				"index": 2
			}
		]/**SCHEMA_DIFF*/
	};
});

define("BtcConditionForIntegrationMapping1Page", [], function() {
	return {
		entitySchemaName: "BtcConditionForIntegrationMapping",
		attributes: {
			"BtcColumn": {
				dataValueType: Terrasoft.DataValueType.LOOKUP,
				referenceSchemaName: "BtcColumn",
				isLookup: true,
				lookupListConfig: {
					"filter": function () {
						var filter = this.Ext.create("Terrasoft.FilterGroup");
						var mapping = this.get("BtcIntegrationMapping");
						var mappingId = mapping && mapping.value;
						filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
								this.Terrasoft.ComparisonType.EQUAL,
								"[BtcIntegrationMapping:BtcBPMEntity:BtcIntegrationMappingBPMEntity].Id", mappingId));
						return filter;
					}
				}
			},
			"BtcOperator": {
				dataValueType: Terrasoft.DataValueType.LOOKUP,
				referenceSchemaName: "BtcOperator",
				isLookup: true,
				lookupListConfig: {
					"filter": function () {
						var filter = this.Ext.create("Terrasoft.FilterGroup");
						if (this.get("BtcForReceiving")) {
							filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
								this.Terrasoft.ComparisonType.EQUAL,
								"BtcIsForReceiving", true));
						}
						else {
							filter.add("mainFilterGroup", this.Terrasoft.createColumnFilterWithParameter(
								this.Terrasoft.ComparisonType.EQUAL,
								"BtcIsForSending", true));
						}
						return filter;
					}
				}
			},
		},
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/,
		methods: {
			isGroup: function(){
				var type = this.get("BtcType");
				type = type && type.value;
				return type === "0a3d9fe7-c1d4-4f6d-9a9b-5b64a2df9264"; // Группа условий
			},
			isCondition: function(){
				var type = this.get("BtcType");
				type = type && type.value;
				return type === "bd4a74bc-4f18-4acf-8179-d678355be4cd"; // Условие
			},
			isBtcColumnVisible: function(){
				var purpose = this.get("BtcPurpose");
				purpose = purpose && purpose.value;
				return this.isCondition() && purpose !== "f86efa18-ccf8-4896-a00d-b7ef43b4afcc"; // Не для приема
			},
			isBtcExternalColumnVisible: function(){
				var purpose = this.get("BtcPurpose");
				purpose = purpose && purpose.value;
				return this.isCondition() && purpose === "f86efa18-ccf8-4896-a00d-b7ef43b4afcc"; // Для приема
			}
		},
		messages: {
			"GetBtcBPMEntity": {
				"mode": Terrasoft.MessageMode.PTP,
				"direction": Terrasoft.MessageDirectionType.PUBLISH
			}
		},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "Name01109763-987e-4042-b283-f1cc4155b400",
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
				"name": "BtcIntegrationMappinga6b1d01e-9f0e-4582-b323-8a1223b3512d",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcIntegrationMapping"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "BtcParentConditionadf727f9-0f98-42bc-a6b0-412110403d95",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcParentCondition"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcTypea56ccfdc-5780-4fe6-a215-5b28101592cc",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 3,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "BtcType"
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "BtcOperator5e89bb5d-b541-4801-beea-d21122603a78",
				"values": {
					"layout": {
						"colSpan": 6,
						"rowSpan": 1,
						"column": 9,
						"row": 0,
						"layoutName": "Header"
					},
					"bindTo": "BtcOperator",
					"visible": { "bindTo": "isCondition" }
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "BtcColumnBlock",
				"parentName": "Header",
				"propertyName": "items",
				"values": {
					"itemType": Terrasoft.ViewItemType.GRID_LAYOUT,
					"items": [],
					"layout": {
						"colSpan": 9,
						"column": 0,
						"row": 0,
						"layoutName": "Header"
					},
				}
			},
			{
				"operation": "insert",
				"name": "BtcColumna57776dc-4655-4893-89b9-869d4d9d4251",
				"values": {
					"layout": {
						"colSpan": 24,
						"column": 0,
						"row": 0,
					},
					"bindTo": "BtcColumn",
					"visible": { "bindTo": "isBtcColumnVisible" }
				},
				"parentName": "BtcColumnBlock",
				"propertyName": "items",
			},
			{
				"operation": "insert",
				"name": "BtcExternalColumna57776dc-4655-4893-89b9-869d4d9d4362",
				"values": {
					"layout": {
						"colSpan": 24,
						"column": 0,
						"row": 0,
					},
					"bindTo": "BtcExternalColumn",
					"visible": { "bindTo": "isBtcExternalColumnVisible" }
				},
				"parentName": "BtcColumnBlock",
				"propertyName": "items",
			},
			{
				"operation": "insert",
				"name": "BtcValue217054f8-bc98-4626-b39a-86a6db9e9ca8",
				"values": {
					"layout": {
						"colSpan": 9,
						"rowSpan": 1,
						"column": 15,
						"row": 0,
						"layoutName": "Header"
					},
					"bindTo": "BtcValue",
					"visible": { "bindTo": "isCondition" }
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "BtcUseOrf47f441a-3e11-417f-ae18-690a802b0d39",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "Header"
					},
					"bindTo": "BtcUseOr",
					"visible": { "bindTo": "isGroup" }
				},
				"parentName": "Header",
				"propertyName": "items",
				"index": 3
			}
		]/**SCHEMA_DIFF*/
	};
});

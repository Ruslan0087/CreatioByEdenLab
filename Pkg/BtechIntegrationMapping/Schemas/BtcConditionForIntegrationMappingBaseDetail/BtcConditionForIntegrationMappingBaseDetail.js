define("BtcConditionForIntegrationMappingBaseDetail", [], function() {
	return {
		entitySchemaName: "BtcConditionForIntegrationMapping",
		attributes: {
			"BtcIsAddAsChild": {
				dataValueType: Terrasoft.DataValueType.BOOLEAN,
				type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN
			}
		},
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "merge",
				"name": "DataGrid",
				"values": {
					"hierarchical": true,
					"hierarchicalColumnName": "BtcParentCondition"
				}
			},
			{
				"operation": "insert",
				"name": "AddRecordButtonV2",
				"parentName": "Detail",
				"propertyName": "tools",
				"index": 0,
				"values": {
					"itemType": Terrasoft.ViewItemType.BUTTON,
					"caption": {"bindTo": "Resources.Strings.AddButtonCaption"},
					"controlConfig": {
						"menu": {
							"items": [
								{
								"caption": {"bindTo": "Resources.Strings.AddParentCaption"},
								"click": {bindTo: "addRootRecord"}
								},
								{
								"caption": {"bindTo": "Resources.Strings.AddChildCaption"},
								"click": {"bindTo": "addChildRecord"},
								"enabled": {"bindTo": "isGroupSelected"}
							 	}
							]
						}
					},
					"visible": {"bindTo": "getAddRecordButtonVisible"},
					"enabled": {"bindTo": "getAddRecordButtonEnabled"}
				}
			},
			{
				"operation": "remove",
				"name": "AddRecordButton",
			}

		]/**SCHEMA_DIFF*/,
		methods: {
			addGridDataColumns: function (esq) {
				this.callParent(arguments);
				if (!esq.columns.contains("BtcParentCondition")) {
					esq.addColumn("BtcParentCondition");
				}
				if (!esq.columns.contains("BtcType")) {
					esq.addColumn("BtcType");
				}
			},
			addChildRecord: function () {
				this.set("BtcIsAddAsChild", true);
				this.addRecord();
			},
			addRootRecord: function () {
				this.set("BtcIsAddAsChild", false);
				this.addRecord();
			},
			getOpenCardConfig: function() {
				var config = this.callParent(arguments);
				var index = config.defaultValues.findIndex(function(element){ return element.name === "BtcParentCondition";});
				if (index !== -1){
					config.defaultValues.splice(index, 1);
				}
				config.defaultValues.push({
					name: "BtcType",
					value: "bd4a74bc-4f18-4acf-8179-d678355be4cd"
				});
				if (Ext.isEmpty(this.$ActiveRow) || !this.get("BtcIsAddAsChild")) {
					return config;
				}
				config.defaultValues.push({
					name: "BtcParentCondition",
					value: this.$ActiveRow
				});
				return config;
			},
			isGroupSelected: function() {
				var type = this.getActiveRow();
				type = type && type.get("BtcType");
				type = type && type.value;
				return type === "0a3d9fe7-c1d4-4f6d-9a9b-5b64a2df9264"; // Группа условий
			}
		}
	};
});

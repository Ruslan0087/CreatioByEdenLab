define("BtcLogBase1Section", [], function() {
	return {
		entitySchemaName: "BtcLogBase",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,
		methods: {
			prepareResponseCollectionItem: function(item){
				this.callParent(arguments);
				item.customStyle = null;
				var value = item.get("BtcTypeErrorLog").value;
				if (value === "fb18add9-1b1c-42f7-85dc-f27e22198d7e") {
					item.customStyle = {
						"color": "black",
						"background": "#C0C0C0"
					};
				} else {
					if (value === "f00e7d25-728c-4cb4-8120-c21e380ae424") {
						item.customStyle = {
							"color": "black",
							"background": "#fcabab"
						};
					} else {
						if (value === "c2adc305-8bda-4045-8da7-6a39282bbe6f") {
							item.customStyle = {
								"color": "black",
								"background": "#B0E0E6"
							};
						} else {
							if (value === "46311590-e905-4287-86ea-ef72fdfeb95c") {
								item.customStyle = {
									"color": "black",
									"background": "#EEE8AA"
								};
							}
						}
					}
				}

				
			},
			getGridDataColumns: function() {
				var baseGridDataColumns = this.callParent(arguments);
				var gridDataColumns = {
					"BtcTypeErrorLog": {path: "BtcTypeErrorLog"}
				};
				return Ext.apply(baseGridDataColumns, gridDataColumns);
			}
		}
	};
});

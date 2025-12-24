define("BtcConditionForIntegrationMapping3Detail", [], function() {
	return {
		entitySchemaName: "BtcConditionForIntegrationMapping",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,
		methods: {
			getOpenCardConfig: function() {
				var config = this.callParent(arguments);
				config.defaultValues.push({
					name: "BtcPurpose",
					value: "da1c1ce6-ec92-4fa0-a96c-b2c31ba68177" //Для удаления
				});
				return config;
			}
		}
	};
});

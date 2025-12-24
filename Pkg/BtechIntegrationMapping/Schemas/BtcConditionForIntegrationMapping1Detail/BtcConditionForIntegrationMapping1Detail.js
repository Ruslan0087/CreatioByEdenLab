define("BtcConditionForIntegrationMapping1Detail", [], function() {
	return {
		entitySchemaName: "BtcConditionForIntegrationMapping",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,
		methods: {
			getOpenCardConfig: function() {
				var config = this.callParent(arguments);
				config.defaultValues.push({
					name: "BtcPurpose",
					value: "2fdabfbc-f44b-44d6-a6ae-3989c825319d" //Для отправки
				});
				return config;
			}
		}
	};
});

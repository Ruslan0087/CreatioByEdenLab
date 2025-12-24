define("BtcConditionForIntegrationMapping2Detail", [], function() {
	return {
		entitySchemaName: "BtcConditionForIntegrationMapping",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,
		methods: {
			getOpenCardConfig: function() {
				var config = this.callParent(arguments);
				config.defaultValues.push({
					name: "BtcPurpose",
					value: "f86efa18-ccf8-4896-a00d-b7ef43b4afcc" //Для приема
				});
				return config;
			}
		}
	};
});

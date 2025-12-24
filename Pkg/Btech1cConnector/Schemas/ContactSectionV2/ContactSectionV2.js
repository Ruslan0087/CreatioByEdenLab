define("ContactSectionV2", ["ContactSectionV2Resources", "ServiceHelper", "GridUtilitiesV2", "RightUtilities", "ConfigurationConstants",
		"GoogleIntegrationUtilitiesV2"],
	function(resources, ServiceHelper, gridUtilitiesV2, RightUtilities, ConfigurationConstants) {
		return {
			entitySchemaName: "Contact",
			attributes: {},
			messages: {},
			mixins: {},
			methods: {
				getSectionActions: function() {
					var actionMenuItems = this.callParent(arguments);
					actionMenuItems.addItem(this.getButtonMenuItem({
						"Caption": resources.localizableStrings.GetServiceUserFrom1C,
						"Enabled": true,
						"Click": {"bindTo": "GetServiceUserFrom1C"}
					}));
					return actionMenuItems;
				},
				GetServiceUserFrom1C: function() {
					var serviceData = {
						Top: "500"
					};
					ServiceHelper.callService("BtcServiceFor1C", "ServiceUserFrom1C",
						function(response) {
							var result = response["ServiceUserFrom1CResult"];
							if (Terrasoft.isGUID(result)) {
								var message = resources.localizableStrings.ActionSuccessfully;
								return this.showInformationDialog(message);
							} else {
								var message = resources.localizableStrings.ActionRejected;
								return this.showInformationDialog(message);
							}
						}, serviceData, this);
				}
			}
		};
	});

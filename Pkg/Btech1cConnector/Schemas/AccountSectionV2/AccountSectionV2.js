define("AccountSectionV2", ["AccountSectionV2Resources", "RightUtilities", "ConfigurationConstants", "ServiceHelper"],
	function(resources,RightUtilities, ConfigurationConstants, ServiceHelper) {
	return {
		entitySchemaName: "Account",
		attributes: {
			"IsOpenIn1CButtonVisible": {
				dataValueType: this.Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
		},
		messages: {
			"OpenIn1C": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.PUBLISH
			}
		},
		methods: {
			getSectionActions: function() {
				var actionMenuItems = this.callParent(arguments);
				actionMenuItems.add("GetServiceAccountFrom1C", this.getButtonMenuItem({
					"Caption": resources.localizableStrings.GetServiceAccountFrom1C,
					"Enabled": true,
					"Click": {"bindTo": "GetServiceAccountFrom1C"}
				}));
				return actionMenuItems;
			},
			GetServiceAccountFrom1C: function() {
				var serviceData = {
					Top: "500"
				};
				ServiceHelper.callService("BtcServiceFor1C", "ServiceAccountFrom1C",
					function(response) {
						var result = response.ServiceAccountFrom1CResult;
						if (Terrasoft.isGUID(result)) {
							var message = resources.localizableStrings.ActionSuccessfully;
							return this.showInformationDialog(message);
						} else {
							var message = resources.localizableStrings.ActionRejected;
							return this.showInformationDialog(message);
						}
					}, serviceData, this);
			},
			SendAccountTo1C: function() {
				var serviceData = {
					Id: this.getActiveRow().get("Id")
				};
				ServiceHelper.callService("BtcServiceFor1C", "ShapingAccount",
					function(response) {
						var result = response.ShapingAccountResult;
						if (result === "Отправили успешно") {
							var message = resources.localizableStrings.ActionSuccessfully;
							return this.showInformationDialog(message);
						} else {
							var message = resources.localizableStrings.ActionRejected;
							return this.showInformationDialog(message);
						}
					}, serviceData, this);
			},
			openIn1CButtonClick: function() {
				this.sandbox.publish("OpenIn1C");
			},
			init: function() {
				this.callParent(arguments);
				Terrasoft.SysSettings.querySysSettingsItem("BtcShowSendTo1CButton", function(value) {
					this.set("IsOpenIn1CButtonVisible", value);
				}, this);
			}
		},
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"parentName": "CombinedModeActionButtonsCardLeftContainer",
				"propertyName": "items",
				"name": "OpenIn1CButton",
				"values": {
					"itemType": Terrasoft.ViewItemType.BUTTON,
					"caption": resources.localizableStrings.OpenIn1CButtonCaption,
					"style": "green",
					"click": {
						"bindTo": "openIn1CButtonClick"
					},
					"visible": {
						"bindTo": "IsOpenIn1CButtonVisible"
					},
					"classes": {"textClass": ["actions-button-margin-right"]}
				}
			}
		]/**SCHEMA_DIFF*/
	};
});

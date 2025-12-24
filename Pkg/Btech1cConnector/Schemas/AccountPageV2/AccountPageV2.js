define("AccountPageV2", [
		"AccountPageV2Resources",
		"ServiceHelper",
		"BusinessRuleModule",
		"ProcessModuleUtilities"
	], 
	function(resources,ServiceHelper,BusinessRuleModule,ProcessModuleUtilities) {
	return {
		entitySchemaName: "Account",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		messages: {
			"OpenIn1C": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.SUBSCRIBE
			}
		},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"parentName": "LeftContainer",
				"propertyName": "items",
				"name": "OpenIn1CButton",
				"values": {
					"itemType": Terrasoft.ViewItemType.BUTTON,
					"caption": resources.localizableStrings.OpenIn1CButtonCaption,
					"style": "green",
					"click": {
						"bindTo": "intermediateOpenIn1C"
					},
					"classes": {"textClass": ["actions-button-margin-right"]},
					"visible": {
						"bindTo": "IsOpenIn1CButtonVisible"
					},
				}
			}
		]/**SCHEMA_DIFF*/,
		attributes: {
			"IsOpenIn1CButtonVisible": {
				dataValueType: this.Terrasoft.DataValueType.BOOLEAN,
				value: false
			},
		},
		methods: {
			getActions: function() {
				var actionMenuItems = this.callParent(arguments);
				actionMenuItems.add("SendAccountTo1C", this.getButtonMenuItem({
					"Caption": resources.localizableStrings.SendAccountTo1C,
					"Enabled": true,
					"Click": {"bindTo": "SendAccountTo1C"}
				}));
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
						var message;
						if (Terrasoft.isGUID(result)) {
							message = resources.localizableStrings.ActionSuccessfully;
							return this.showInformationDialog(message);
						} else {
							message = resources.localizableStrings.ActionRejected;
							return this.showInformationDialog(message);
						}
					}, serviceData, this);
			},
			SendAccountTo1C: function() {
				var serviceData = {
					Id: this.get("Id")
				};
				ServiceHelper.callService("BtcServiceFor1C", "ShapingAccount",
					function(response) {
						var result = response.ShapingAccountResult;
						var message;
						if (result === "Отправили успешно") {
							message = resources.localizableStrings.ActionSuccessfully;
							return this.showInformationDialog(message);
						} else {
							message = resources.localizableStrings.ActionRejected;
							return this.showInformationDialog(message);
						}
					}, serviceData, this);
			},
			openIn1C: function() {
				this.showBodyMask();
				var serviceData = {
					recordId: this.get("Id"),
					entityName: "Account",
					formName: "ФормаЭлемента"
				};
				ServiceHelper.callService("BtcActiveDocumentIn1CService", "SetActiveDocumentIn1C",
					function(response) {
						var result = response.SetActiveDocumentIn1CResult;
						var message;
						if (result === "OK") {
							message = resources.localizableStrings.ActionSuccessfully;
							this.showInformationDialog(message);
						} else {
							message = resources.localizableStrings.ActionRejected;
							this.showInformationDialog(message);
						}
						this.hideBodyMask();
					}, serviceData, this);
			},
			onSaved: function(res, config) {
				
				var needOpenIn1C = (config && config.needOpenIn1C) || false;
				
				if (needOpenIn1C) {
					this.openIn1C();
				}
				
				this.callParent(arguments);
			},
			subscribeSandboxEvents: function() {
				this.callParent(arguments);
				this.sandbox.subscribe("OpenIn1C", this.intermediateOpenIn1C, this);
			},
			intermediateOpenIn1C: function() {
				var isNeedSave = this.get("ShowSaveButton");
				
				if (isNeedSave) {
					var saveConfig = {
						"needOpenIn1C": true
					};
					this.save(saveConfig);
				}
				else {
					this.openIn1C();
				}
			},
			init: function() {
				this.callParent(arguments);
				Terrasoft.SysSettings.querySysSettingsItem("BtcShowSendTo1CButton", function(value) {
					this.set("IsOpenIn1CButtonVisible", value);
				}, this);
			}
		},
		rules: {},
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/
	};
});

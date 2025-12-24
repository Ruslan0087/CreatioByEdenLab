define("BtcIntegrationMapping1Section", ["ServiceHelper"], function(ServiceHelper) {
	return {
		messages: {
			"BtcPullFromWithoutPagingMethod1C": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.PUBLISH
			},
			"BtcPullFromMethod1C": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.PUBLISH
			},
		},
		entitySchemaName: "BtcIntegrationMapping",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"parentName": "CombinedModeActionButtonsCardLeftContainer",
				"propertyName": "items",
				"name": "PullFrom1CButton",
				"values": {
					"itemType": Terrasoft.ViewItemType.BUTTON,
					"caption": {"bindTo": "Resources.Strings.PullFrom1CButtonCaption"},
					"style": Terrasoft.controls.ButtonEnums.style.GREEN,
					"click": {"bindTo": "pullFrom1CButton"},
				}
			},
			{
				"operation": "insert",
				"parentName": "CombinedModeActionButtonsCardLeftContainer",
				"propertyName": "items",
				"name": "PullFrom1CWithoutPagingButton",
				"values": {
					"itemType": Terrasoft.ViewItemType.BUTTON,
					"caption": {"bindTo": "Resources.Strings.PullFrom1CWithoutPagingButtonCaption"},
					"style": Terrasoft.controls.ButtonEnums.style.GREEN,
					"click": {"bindTo": "pullFrom1CWithoutPagingButton"},
				}
			},
		]/**SCHEMA_DIFF*/,
		methods: {
			pullFrom1CButton: function(){
				this.sandbox.publish("BtcPullFromMethod1C");
			},
			pullFrom1CWithoutPagingButton: function(){
				this.sandbox.publish("BtcPullFromWithoutPagingMethod1C");
			}
		}
	};
});

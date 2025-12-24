define("AccountSectionV2", [], function() {
	return {
		entitySchemaName: "Account",
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		messages: {
			"BtcStartYouScoreTest": {
				mode: Terrasoft.MessageMode.PTP,
				direction: Terrasoft.MessageDirectionType.PUBLISH
			},
			"PublishEDRPOU": {
                mode: Terrasoft.MessageMode.PTP,
                direction: Terrasoft.MessageDirectionType.PUBLISH
            }
		},
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
                "parentName": "CombinedModeActionButtonsCardLeftContainer",
				"propertyName": "items",
                "name": "BtcYouscoreButton",
				"values": {
                    "itemType": Terrasoft.ViewItemType.BUTTON,
                    "caption": {"bindTo" : "Resources.Strings.BtcYouscoreButtonCaption"},
                    "click": {"bindTo" : "btcOnBtcYouscoreButtonClick"},
                    "enabled": {"bindTo" : "BtcIsEDRPOUFilled"},
                    "style": Terrasoft.controls.ButtonEnums.style.GREEN,
					"layout": {"column": 1, "row": 6, "colSpan": 2, "rowSpan": 1}
				}
			},
		]/**SCHEMA_DIFF*/,
		methods: {
			onEntityInitialized: function()
			{
				this.callParent(arguments);
				//this.btcIsEDRPOUFilled();
			},
			btcOnBtcYouscoreButtonClick: function()
			{
				this.sandbox.publish("BtcStartYouScoreTest");
			},
			btcIsEDRPOUFilled: function(){
				var btcEDRPOUCode = this.get("BtcEDRPOUCode")||"";
                if(btcEDRPOUCode != "" && btcEDRPOUCode)
                {
                    return true;
                }
                return false;
            },
		}
	};
});

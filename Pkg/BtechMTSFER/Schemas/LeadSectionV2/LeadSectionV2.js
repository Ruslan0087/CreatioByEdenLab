define("LeadSectionV2", [], function() {
  return {
    entitySchemaName: "Lead",

    messages: {
      BtcOperatorDemoAccess: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "DataGridActiveRowQualificationProcessAction",
        values: {
          visible: false
        }
      },
      {
        operation: "merge",
        name: "QualificationProcessButton",
        values: {
          visible: false
        }
      },
      {
        operation: "insert",
        name: "BtcOperatorDemoAccessButton",
        values: {
          itemType: 5,
          caption: "Операторський демо-доступ",
          style: "green",
          click: {
            bindTo: "btcOperatorDemoAccess"
          }
        },
        parentName: "CombinedModeActionButtonsCardLeftContainer",
        propertyName: "items",
        index: 15
      }

    ]/**SCHEMA_DIFF*/,

    methods: {
      btcOperatorDemoAccess: function() {
        this.sandbox.publish("BtcOperatorDemoAccess");
      },

      onBtcSTOpenCallPage: function(messageJson) {
        let state = this.sandbox.publish("GetHistoryState");
        if (state && state.hash && state.hash.entityName === "LeadPageV2") {
          return;
        } else {
          this.callParent(arguments);
        }
      }
    }
  };
});

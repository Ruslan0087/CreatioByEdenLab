define("OrderSectionV2", ["OrderSectionV2Resources", "MaskHelper"], function(resources, MaskHelper) {
  return {
    entitySchemaName: "Order",

    messages: {
      BtcPreparePaidDocuments: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        name: "PreparePaidDocumentsButton",
        parentName: "CombinedModeActionButtonsCardLeftContainer",
        propertyName: "items",
        values: {
          itemType: Terrasoft.ViewItemType.BUTTON,
          caption: resources.localizableStrings.BtcPeparePaidDocumentsButtonCaption,
          style: "green",
          click: {
            bindTo: "preparePaidDocumentsMessage"
          },
          visible: { bindTo: "getIsPreparePaidDocumentsButtonVisible" }
        }
      }
    ]/**SCHEMA_DIFF*/,

    methods: {
      preparePaidDocumentsMessage: function() {
        MaskHelper.showBodyMask();
        this.sandbox.publish("BtcPreparePaidDocuments");
      }
    }
  };
});

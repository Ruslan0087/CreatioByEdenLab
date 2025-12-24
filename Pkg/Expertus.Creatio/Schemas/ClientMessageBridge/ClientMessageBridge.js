define("ClientMessageBridge", [], function() {
  return {
    messages: {
      OpenPrescriptPage: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      ReloadActivityAfterCallInfoInitialize: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      ReloadLeadAfterCallInfoInitialize: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      ReloadOrderDocumentLinkDetailMessage: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    methods: {
      init: function() {
        this.callParent(arguments);
        this.addMessageConfig({
          sender: "OpenPrescriptPage",
          messageName: "OpenPrescriptPage"
        });
        this.addMessageConfig({
          sender: "ReloadActivityAfterCallInfoInitialize",
          messageName: "ReloadActivityAfterCallInfoInitialize"
        });
        this.addMessageConfig({
          sender: "ReloadLeadAfterCallInfoInitialize",
          messageName: "ReloadLeadAfterCallInfoInitialize"
        });
        this.addMessageConfig({
          sender: "ReloadOrderDocumentLinkDetailMessage",
          messageName: "ReloadOrderDocumentLinkDetailMessage"
        });
      }
    }
  };
});

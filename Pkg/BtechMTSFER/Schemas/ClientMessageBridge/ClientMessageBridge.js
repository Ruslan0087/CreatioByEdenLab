define("ClientMessageBridge", [], function() {
  return {
    messages: {
      BtcMTSFERLotReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      BtcMTSFERContactReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      BtcMTSFEROrderReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      BtcMTSFERPrescriptReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      BtcMTSFEROpenActivitySection: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      },
      BtcMTSFERActivityReload: {
        mode: Terrasoft.MessageMode.BROADCAST,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },

    methods: {
      init: function() {
        this.callParent(arguments);
        this.addMessageConfig({
          sender: "BtcMTSFERActivityReload",
          messageName: "BtcMTSFERActivityReload"
        });
        this.addMessageConfig({
          sender: "BtcMTSFERContactReload",
          messageName: "BtcMTSFERContactReload"
        });
        this.addMessageConfig({
          sender: "BtcMTSFERPrescriptReload",
          messageName: "BtcMTSFERPrescriptReload"
        });
        this.addMessageConfig({
          sender: "BtcMTSFEROrderReload",
          messageName: "BtcMTSFEROrderReload"
        });
        this.addMessageConfig({
          sender: "BtcMTSFERLotReload",
          messageName: "BtcMTSFERLotReload"
        });
        this.addMessageConfig({
          sender: "BtcMTSFEROpenActivitySection",
          messageName: "BtcMTSFEROpenActivitySection"
        });
      }
    }
  };
});

define("OrderDetailV2", ["ProcessModuleUtilities"], function(ProcessModuleUtilities) {
  return {
    entitySchemaName: "Order",
    messages: {
      BtcGetRecordId: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.PUBLISH
      }
    },
    methods: {
      init: function() {
        this.callParent(arguments);
      },
      addToolsButtonMenuItems: function() {
        this.callParent(arguments);
        let tbm = this.get("ToolsButtonMenu");
        tbm.addItem(this.getButtonMenuSeparator());
        tbm.addItem(this.getButtonMenuItem({
          Caption: { bindTo: "Resources.Strings.CreateNewReceiptCaption" },
          Click: { bindTo: "createNewReceipt" }
        }));
        this.set("ToolsButtonMenu", tbm);
      },

      createNewReceipt: function() {
        let orderId = this.getActiveRow();
        let receiptId = this.sandbox.publish("BtcGetRecordId");
        if (orderId) {
          let args = {
            sysProcessName: "BtcCreateNewReceiptProcess",
            parameters: {
              OrderId: orderId.values.Id,
              ReceiptId: receiptId
            }
          };
          ProcessModuleUtilities.executeProcess(args);
        } else {
          this.showInformationDialog(this.get("Resources.Strings.BtcExceptionOrderId"));
        }
      }
    },

    diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/
  };
}
);

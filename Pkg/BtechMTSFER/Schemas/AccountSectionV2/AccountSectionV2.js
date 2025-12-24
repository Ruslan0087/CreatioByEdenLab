define("AccountSectionV2", [
  "AccountSectionV2Resources",
  "ServiceHelper"
], function(
  resources,
  ServiceHelper
) {
  return {
    entitySchemaName: "Account",

    diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,

    methods: {
      getSectionActions: function() {
        let actions = this.callParent(arguments);
        actions.addItem(this.getButtonMenuItem({
          Caption: "",
          Type: "Terrasoft.MenuSeparator",
          Visible: true
        }));
        actions.addItem(this.getButtonMenuItem(this.getUpdateInfoYouControlButton()));
        return actions;
      },

      getUpdateInfoYouControlButton: function() {
        return {
          Click: { bindTo: "onUpdateInfoYouControl" },
          Caption: { bindTo: "Resources.Strings.BtcUpdateInfoYouControlCaption" },
          Enabled: true,
          Visible: true,
          IsEnabledForSelectedAll: true
        };
      },

      btcIsEDRPOUFilled: function() {
        let btcEDRPOUCode = this.get("BtcEDRPOUCode") || "";
        let btcUpdateInformationDate = this.get("BtcUpdateInformationDate");
        if (btcEDRPOUCode != "" && btcEDRPOUCode && !btcUpdateInformationDate) {
          return true;
        }
        return false;
      },

      onUpdateInfoYouControl: function() {
        let selectedRows = this.getSelectedItems();
        if (!Ext.isEmpty(selectedRows)) {
          let serviceData = {
            accountsId: selectedRows
          };
          ServiceHelper.callService("BtcYouScoreServiceMTSFER", "MTSFERCheckAccountsByEDRPOU",
            function(response) {
              let result = response.MTSFERCheckAccountsByEDRPOUResult;
              this.showInformationDialog(result);
              this.reloadGridData();
            }, serviceData, this);
        } else {
          this.showInformationDialog(resources.localizableStrings.BtcYouscoreEmptyArray);
        }
      }
    }
  };
});

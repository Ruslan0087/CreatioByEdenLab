define("OrderProductDetailV2", [
  "ConfigurationGrid",
  "ConfigurationGridGenerator",
  "ConfigurationGridUtilitiesV2"
], function() {
  return {
    entitySchemaName: "OrderProduct",

    attributes: {
      IsEditable: {
        dataValueType: Terrasoft.DataValueType.BOOLEAN,
        type: Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
        value: true
      }
    },
    messages: {
      BtcMTSFERValidDate: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    mixins: {
      ConfigurationGridUtilitiesV2: "Terrasoft.ConfigurationGridUtilitiesV2"
    },

    properties: {
      validDate: true,
      errorText: ""
    },

    methods: {
      initQueryColumns: function(esq) {
        this.addGridDataColumns(esq);
        this.addProfileColumns(esq);
        this.addTypeColumns(esq);
        this.addProcessEntryPointColumn(esq);
        this.addAllColumns(esq);
        this.mixins.RelatedEntityColumnsMixin.addRelatedEsqColumns.call(this, esq, this.columns);
      },

      shouldAddLink: function(column) {
        if (column.isLookup || column.columnPath === "Product" || column.columnPath === "BtcLot") {
          return true;
        } else {
          return this.callParent(arguments);
        }
      },

      onActiveRowAction: function(buttonTag, primaryColumnValue) {
        this.mixins.ConfigurationGridUtilitiesV2.onActiveRowAction.call(this, buttonTag, primaryColumnValue);
      },

      onProductSelectionButtonClick: function() {
        const isNewCard = this.getIsCardNewRecordState();
        const isCardChanged = this.getIsCardChanged();
        if (isNewCard || isCardChanged) {
          const args = {
            isSilent: true,
            BtcOpenFillCandidateAudience: true,
            messageTags: [this.sandbox.id]
          };
          this.sandbox.publish("SaveRecord", args, [this.sandbox.id]);
        } else {
          this.sandbox.publish("PushHistoryState", {
            hash: "BtcLotSectionModule/BtcLotOrderSection",
            stateObj: {
              entitySchema: "BtcLot",
              recordId: this.get("MasterRecordId"),
              canSaveFilter: false
            }
          });
        }
      }
    },
    diff: /**SCHEMA_DIFF*/[
      {
        operation: "merge",
        name: "DataGrid",
        values: {
          useLinks: true,
          className: "Terrasoft.ConfigurationGrid",
          generator: "ConfigurationGridGenerator.generatePartial",
          generateControlsConfig: { bindTo: "generateActiveRowControlsConfig" },
          changeRow: { bindTo: "changeRow" },
          unSelectRow: { bindTo: "unSelectRow" },
          onGridClick: { bindTo: "onGridClick" },
          activeRowActions: [
            {
              className: "Terrasoft.Button",
              style: this.Terrasoft.controls.ButtonEnums.style.TRANSPARENT,
              tag: "save",
              markerValue: "save",
              imageConfig: { bindTo: "Resources.Images.SaveIcon" }
            },
            {
              className: "Terrasoft.Button",
              style: this.Terrasoft.controls.ButtonEnums.style.TRANSPARENT,
              tag: "cancel",
              markerValue: "cancel",
              imageConfig: { bindTo: "Resources.Images.CancelIcon" }
            },
            {
              className: "Terrasoft.Button",
              style: this.Terrasoft.controls.ButtonEnums.style.TRANSPARENT,
              tag: "card",
              markerValue: "card",
              imageConfig: { bindTo: "Resources.Images.CardIcon" }
            },
            {
              className: "Terrasoft.Button",
              style: Terrasoft.controls.ButtonEnums.style.TRANSPARENT,
              tag: "copy",
              markerValue: "copy",
              imageConfig: { bindTo: "Resources.Images.CopyIcon" }
            },
            {
              className: "Terrasoft.Button",
              style: this.Terrasoft.controls.ButtonEnums.style.TRANSPARENT,
              tag: "remove",
              markerValue: "remove",
              imageConfig: { bindTo: "Resources.Images.RemoveIcon" }
            }
          ],
          initActiveRowKeyMap: { bindTo: "initActiveRowKeyMap" },
          activeRowAction: { bindTo: "onActiveRowAction" },
          multiSelect: { bindTo: "MultiSelect" }
        }
      }
    ]/**SCHEMA_DIFF*/
  };
});

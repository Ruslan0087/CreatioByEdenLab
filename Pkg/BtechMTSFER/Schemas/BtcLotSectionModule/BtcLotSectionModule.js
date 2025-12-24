define("BtcLotSectionModule", ["SectionModuleV2", "css!SectionModuleV2"], function() {
  Ext.define("Btech.configuration.LotSectionModule", {
    alternateClassName: "Btech.BtcLotSectionModule",
    extend: "Terrasoft.SectionModule",

    sectionSuffix: "SectionV2",

    gridViewSuffix: "GridSettingsGridDataView",

    entitySchemaName: "BtcLot",

    getProfileKey: function() {
      return this.entitySchemaName + this.sectionSuffix + this.gridViewSuffix;
    },

    actualizeCardHistoryState: Terrasoft.emptyFn

  });
  return Btech.BtcLotSectionModule;
});

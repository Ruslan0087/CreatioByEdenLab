define("EdlLookupSectionGridRowViewModel", ["LookupSectionGridRowViewModel"], function() {
  Ext.define("Edenlab.ViewModel.LookupSectionGridRowViewModel", {
    extend: "Terrasoft.LookupSectionGridRowViewModel",

    alternateClassName: "Edenlab.LookupSectionGridRowViewModel",

    /**
     * @inheritDoc BaseSectionGridRowViewModel#canDeleteRecords
     * @override
     */
    canDeleteRecords: function() {
      return this.get("CanEditLookups");
    },

    getDataGridActiveRowOpenConfigurationActionVisible: function() {
      return this.get("CanEditLookups");
    }

  });

  return Edenlab.LookupSectionGridRowViewModel;
});

define("EdlDocumentLinkGridRowViewModel", [
  "@expertus",
  "EdlDocumentLinkGridRowViewModelResources",
  "BaseSectionGridRowViewModel"
], function(expertus, resources) {
  Ext.define("Edenlab.ViewModel.DocumentLinkGridRowViewModel", {
    extend: "Terrasoft.BaseSectionGridRowViewModel",

    alternateClassName: "Edenlab.DocumentLinkGridRowViewModel",

    getDownloadFileButtonCaption: function() {
      let caption = resources.localizableStrings.DownloadFileButtonCaption;
      if (this.$EdlFileExtension?.value === expertus.db.const.FILES.EXTENSIONS.PDF) {
        caption = resources.localizableStrings.OpenFileButtonCaption;
      }
      return caption;
    }

  });

  return Edenlab.DocumentLinkGridRowViewModel;
});

define("edl-configuration-view-module", ["ConfigurationViewModule"], function() {
  var module = Ext.define("Edenlab.ConfigurationViewModule", {
    override: "Terrasoft.ConfigurationViewModule",

    loadNonVisibleModules: function() {
      this.callParent(arguments);
      this.preloadLookupFreedomUIModule();
    },

    preloadLookupFreedomUIModule: function() {
      this.sandbox.loadModule("Edl7xAngularAdapter");
    }
  });

  return module;
});

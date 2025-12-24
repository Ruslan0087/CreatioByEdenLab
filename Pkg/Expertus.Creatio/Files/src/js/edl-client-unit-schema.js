define("edl-client-unit-schema", [], () => {
  Ext.define("Edenlab.manager.ClientUnitSchema", {
    override: "Terrasoft.manager.ClientUnitSchema",

    areAllSchemaBusinessRulesValid: function () {
      return true;
    },

    validateSchemaMarkerComments: function () {
      return { success: true };
    }
  });
});

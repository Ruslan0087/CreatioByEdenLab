define("OrderPageV2", ["@expertus"], function(expertus) {
  const schema = expertus.ui.pages.OrderPage.schema();
  const methods = {
    /**
     * @inheritDoc BasePageV2#save
     * @override
     */
    save: function(config) {
      config = Object.assign(config ?? {}, { isSilent: true });
      this.callParent(arguments);
    }
  };
  Object.assign(schema.methods, methods);
  return schema;
});

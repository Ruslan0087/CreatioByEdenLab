define("AccountCommunicationDetail", [], function() {
  return {
    entitySchemaName: "AccountCommunication",

    methods: {
      onSaved: function(response) {
        let message = response.ResponseStatus && response.ResponseStatus.Message;
        if (response.success && !message) {
          let deletedItems = this.get("DeletedItems");
          let collection = this.get("Collection");
          collection.each(function(item) {
            item.isNew = false;
            item.changedValues = null;
          }, this);
          deletedItems.clear();
          this.publishSaveResponse(response);
        } else {
          this.publishSaveResponse({
            success: false,
            message: response.errorInfo.message
          });
        }
      }
    }
  };
});

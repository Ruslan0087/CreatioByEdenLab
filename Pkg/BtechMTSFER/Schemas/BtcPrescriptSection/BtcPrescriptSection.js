define("BtcPrescriptSection", [], function() {
  return {
    entitySchemaName: "BtcPrescript",

    diff: /**SCHEMA_DIFF*/[]/**SCHEMA_DIFF*/,

    messages: {
      FormFilter: {
        mode: Terrasoft.MessageMode.PTP,
        direction: Terrasoft.MessageDirectionType.SUBSCRIBE
      }
    },

    methods: {
      init: function() {
        this.callParent(arguments);
        this.sandbox.subscribe("FormFilter", this.initCardPrintForms2, this);
      },
      initCardPrintForms: function(callback, scope) {},

      initCardPrintForms2: function(message, callback, scope) {
        let btcPriceType = message ? message.priceTypeId : "";
        let btcAudience = message ? message.audience : "";
        let reportsEsq = this.getModulePrintFormsESQ();
        this.initCardPrintFormsEsqFilters(reportsEsq);
        reportsEsq.getEntityCollection(function(result) {
          if (this.destroyed) {
            return;
          }
          if (result.success && !result.collection.isEmpty()) {
            let resultCollection = result.collection;
            let printFormsMenuCollection;
            if (btcPriceType) {
              let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "BtcPrintFormsFiltration" });
              esq.addColumn("BtcPrintForm");
              esq.addColumn("BtcAudience");
              esq.addColumn("BtcPriceType");
              let filter = this.Terrasoft.createColumnFilterWithParameter(
                this.Terrasoft.ComparisonType.EQUAL, "BtcPriceType", btcPriceType);
              esq.filters.add("filter", filter);
              esq.getEntityCollection(function(result) {
                if (result.success && result.collection.collection.items.length > 0) {
                  let res = result.collection.collection.items;
                  if (btcAudience) {
                    let formElement = res.filter(function(element) {
										  return element.values.BtcAudience && element.values.BtcAudience.value === btcAudience;
                    });
                    if (formElement) {
                      printFormsMenuCollection = resultCollection.filterByFn(function(item) {
                        return item.values && formElement.some(function(element2) {
                          return element2.values.BtcPrintForm && item.values.Id == element2.values.BtcPrintForm.value;
                        }) ? item.get("ShowInCard") === true : item.get("ShowInCard") === false;
                      }, this);
                      this.preparePrintForms(printFormsMenuCollection, callback, this);
                    } else {

                    }
                  } else {
                    printFormsMenuCollection = resultCollection.filterByFn(function(item) {
                      return item.values && res.some(function(element) {
                        return element.values.BtcPrintForm && element.values.BtcPrintForm.value === item.values.Id && !element.values.BtcAudience;
                      }) ? item.get("ShowInCard") === true : item.get("ShowInCard") === false;
                    }, this);
                    this.preparePrintForms(printFormsMenuCollection, callback, this);
                  }
                }
              }, this);
            } else {
              printFormsMenuCollection = resultCollection.filterByFn(function(item) {
                return item.get("ShowInCard") === true;
              }, this);
              this.preparePrintForms(printFormsMenuCollection, callback, this);
            }
          } else {
            Ext.callback(callback, scope || this);
          }
        }, this);
      },

      preparePrintForms: function(printFormsMenuCollection, callback, scope) {
        this.preparePrintFormsMenuCollection(printFormsMenuCollection);
        printFormsMenuCollection.each(function(item) {
          item.set("Click", { bindTo: "generateCardPrintForm" });
        }, this);
        let printMenuItems = this.preparePrintButtonCollection(this.moduleCardPrintFormsCollectionName);
        printMenuItems.loadAll(printFormsMenuCollection);
        this.set(this.moduleCardPrintFormsCollectionName, printMenuItems);
        this.getCardPrintButtonVisible();
        Ext.callback(callback, scope || this);
      }
    }
  };
});

define("Edl7xAngularAdapter", ["@creatio-devkit/common"], function(devkit) {
  Ext.define("Edenlab.Edl7xAngularAdapterModule", {
    extend: "Terrasoft.BaseModule",
    Ext: null,
    sandbox: null,
    Terrasoft: null,

    constructor: function() {
      this.callParent(arguments);
      this.subscribeFiltersHandler();
    },

    subscribeFiltersHandler: function() {
      const moduleRef = this;
      this.registerMessages(moduleRef.sandbox);

      const loadFilterHandlerType = class extends devkit.BaseRequestHandler {
        handle(request) {
          moduleRef.sandbox.loadModule("FilterEditModule", {
            renderTo: request.renderTo,
            id: request.moduleId
          }, this);
        }
      };

      const loadFilterValueHandlerType = class extends devkit.BaseRequestHandler {
        handle(request) {
          moduleRef.sandbox.subscribe("OnFiltersChanged", function({ serializedFilter }) {
            devkit.HandlerChainService.instance.process({
              type: "edl.FilterValueChangedRequest",
              value: serializedFilter
            });
          }, this, [request.moduleId]);
          moduleRef.sandbox.subscribe("GetFilterModuleConfig", function() {
            return {
              rootSchemaName: request.rootSchemaName || "",
              filters: request.value
            };
          }, this, [request.moduleId]);

          moduleRef.sandbox.publish("SetFilterModuleConfig", {
            rootSchemaName: request.rootSchemaName,
            filters: request.value
          }, [request.moduleId]);
        }
      };

      devkit.HandlerChainService.instance.register({
        requestType: "edl.LoadAdvancedFilterRequest",
        createHandler: () => new loadFilterHandlerType(),
        scopes: [],
        source: { type: devkit.HandlerSourceType.Host }
      });
      devkit.HandlerChainService.instance.register({
        requestType: "edl.LoadAdvancedFilterValuesRequest",
        createHandler: () => new loadFilterValueHandlerType(),
        scopes: [],
        source: { type: devkit.HandlerSourceType.Host }
      });
    },

    registerMessages: function(sandbox) {
      sandbox.registerMessages({
        SetFilterModuleConfig: {
          mode: Terrasoft.MessageMode.BROADCAST,
          direction: Terrasoft.MessageDirectionType.PUBLISH
        },
        GetFilterModuleConfig: {
          mode: Terrasoft.MessageMode.PTP,
          direction: Terrasoft.MessageDirectionType.SUBSCRIBE
        },
        OnFiltersChanged: {
          mode: Terrasoft.MessageMode.BROADCAST,
          direction: Terrasoft.MessageDirectionType.SUBSCRIBE
        }
      });
    }
  });

  return Edenlab.Edl7xAngularAdapterModule;
});

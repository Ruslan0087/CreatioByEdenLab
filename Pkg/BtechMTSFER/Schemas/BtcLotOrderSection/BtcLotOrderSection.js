define("BtcLotOrderSection", [
  "ConfigurationEnums",
  "@creatio-devkit/common",
  "css!BtcProductInLotSchemaModule"
], function(
  ConfigurationEnums,
  devkit
) {
  return {
    entitySchemaName: "BtcLot",

    mixins: {
      GridUtilities: "Terrasoft.GridUtilities",
      ConfigurationGridUtilities: "Terrasoft.ConfigurationGridUtilities"
    },

    attributes: {
      CanAddAllLots: {
        dataValueType: this.Terrasoft.DataValueType.BOOLEAN,
        type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
        value: false
      },
      RecordId: {
        dataValueType: this.Terrasoft.DataValueType.GUID,
        type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN
      },
      RecordName: {
        dataValueType: this.Terrasoft.DataValueType.TEXT,
        type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN
      },
      CanProcessByFilter: {
        dataValueType: this.Terrasoft.DataValueType.BOOLEAN,
        type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN,
        value: false
      },
      ProductCollection: {
        dataValueType: this.Terrasoft.DataValueType.COLLECTION,
        value: this.Ext.create("Terrasoft.BaseViewModelCollection")
      },
      OrderOrganizationId: {
        dataValueType: this.Terrasoft.DataValueType.GUID,
        type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN
      },
      OrderProductVatId: {
        dataValueType: this.Terrasoft.DataValueType.GUID,
        type: this.Terrasoft.ViewModelColumnType.VIRTUAL_COLUMN
      }
    },

    methods: {
      init: function() {
        this.initSection();
        let parentMethod = this.getParentMethod(this, arguments);
        this.loadOrderProductVat(parentMethod);
        this.checkRoleForFillters();
        this.setProductCollection();
      },

      setOrganizationId: function() {
        let recordId = this.get("RecordId");
        let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "Order" });
        esq.addColumn("BtcOrganization");
        esq.filters.add("MainFilter", esq.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.EQUAL, "Id", recordId));
        esq.getEntityCollection(function(result) {
          if (result.success) {
            let length = result.collection.collection.length;
            if (length > 0) {
              this.set("OrderOrganizationId", result.collection.collection.items[0].values.BtcOrganization.value);
            }
          }
        }, this);
      },

      loadOrderProductVat: function(callback) {
        let orderId = this.get("RecordId");
        let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "OrderProduct" });
        esq.addColumn("BtcVAT");
        esq.rowCount = 1;
        esq.filters.add("MainFilter", esq.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.EQUAL, "Order", orderId));
        esq.filters.add("ProductTypeFilter", esq.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.NOT_EQUAL, "BtcProductType", "2ab8536b-775f-4729-9757-233bc77a5fe3"));
        esq.getEntityCollection(function(result) {
          if (result.success && result.collection.getCount()) {
            this.set("OrderProductVatId", result.collection.getItems()[0].values.BtcVAT?.value);
          }
          callback();
        }, this);
      },

      checkRoleForFillters: function() {
        let currentUser = Terrasoft.core.enums.SysValue.CURRENT_USER.value;
        let esq = Ext.create("Terrasoft.EntitySchemaQuery", { rootSchemaName: "SysUserInRole" });
        esq.addColumn("SysRole");
        esq.addColumn("SysUser");
        esq.filters.add("UserFilter", esq.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.EQUAL, "SysUser", currentUser));
        esq.filters.add("RoleFilter", esq.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.EQUAL, "SysRole", "63a3b41f-ff47-4404-8e43-981e381019f5"));
        esq.getEntityCollection(function(result) {
          if (!result.success) {
            this.set("CanAddAllLots", false);
            return;
          } else {
            let length = result.collection.collection.length;
            if (length === 0) {
              this.set("CanAddAllLots", true);
            } else {
              this.set("CanAddAllLots", false);
            }
          }
        }, this);
      },

      getFilters: function() {
        let filters = this.callParent(arguments);
        let canAddAllLots = this.get("CanAddAllLots");
        let filterGroup = new this.Terrasoft.createFilterGroup();
        let today = new Date().setHours(0, 0, 0, 0);
        today = new Date(today);
        if (!canAddAllLots) {
          filterGroup.logicalOperation = this.Terrasoft.LogicalOperatorType.AND;
          filterGroup.add("CampainFill", Terrasoft.createColumnFilterWithParameter(
            Terrasoft.ComparisonType.EQUAL,
            "[BtcPrescriptInCampania:BtcPrescript:BtcLotNakaz].[Lead:BtcLeadCampaign:BtcBtcMcferCampaign].[Order:BtcLead:Id].Id",
            this.get("RecordId")));
          filterGroup.add("OrderStageFill", Terrasoft.createColumnFilterWithParameter(
            Terrasoft.ComparisonType.EQUAL,
            "BtcLotNakaz.BtcOrderStage",
            "095b5063-1ffd-4118-a860-a2c35739fb79"));
        }
        filterGroup.add("LotTermTodayGREATER", Terrasoft.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.GREATER_OR_EQUAL, "BtcLotTerm2", today));
        filterGroup.add("OrganizationFill", Terrasoft.createColumnFilterWithParameter(
          Terrasoft.ComparisonType.EQUAL,
          "[BtcLotOrganization:BtcBtcLot:Id].BtcOrganization.Id",
          this.get("OrderOrganizationId")));
        filters.add(filterGroup);

        if (this.$OrderProductVatId) {
          let existsFilters = this.Terrasoft.createExistsFilter(
            "[EdlVwLotWithOneVAT:Lot:Id].Id");
          filterGroup.add("LotWithOneVATFilter", existsFilters);

          let vatFilter = this.Terrasoft.createNotExistsFilter(
            "[BtcMainDial:BtcLotVNabore:Id].Id");
          let vatSubFilter = this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.NOT_EQUAL,
            "BtcPDV",
            this.get("OrderProductVatId"));
          vatFilter.subFilters.addItem(vatSubFilter);

          let productTypeSubFilter = this.Terrasoft.createColumnFilterWithParameter(
            this.Terrasoft.ComparisonType.NOT_EQUAL,
            "BtcNomenclature.BtcProductType",
            "2ab8536b-775f-4729-9757-233bc77a5fe3");
          vatFilter.subFilters.addItem(productTypeSubFilter);

          filterGroup.add("VATFilter", vatFilter);
        }

        return filters;
      },

      /**
       * @private
       * @param {Array} filtersToSkip List of filter keys to skip.
       */
      _isAnyFilterSelected: function(filtersToSkip) {
        let filters = this.getFilters();
        let result = filters && !filters.isEmpty() &&
          filters.filterByFn(function(filter, key) {
            if (filtersToSkip && filtersToSkip.indexOf(key) > - 1) {
              return false;
            }
            return typeof filter.isEmpty === "function" && !filter.isEmpty();
          }).getCount() > 0;
        return Boolean(result);
      },

      removeCardHistoryState: Terrasoft.emptyFn,

      getDefaultDataViews: function() {
        let gridDataView = {
          name: this.get("GridDataViewName"),
          caption: this.getDefaultGridDataViewCaption(),
          icon: this.getDefaultGridDataViewIcon()
        };
        return {
          GridDataView: gridDataView
        };
      },

      linkClicked: function(recordId, columnName) {
        let result = this.callParent(arguments);
        this.set("IsSectionVisible", false);
        this.saveSectionVisibleStateToProfile(false);
        this.hideSection();
        return result;
      },

      getQuickFilterModuleId: function() {
        return `${this.entitySchemaName + this.sandbox.id}_QuickFilterModuleV2`;
      },

      getHistoryStateInfo: function() {
        let info = this.callParent(arguments);
        info.workAreaMode = ConfigurationEnums.WorkAreaMode.SECTION;
        return info;
      },

      initSection: function() {
        this.set("MultiSelect", true);
        this.set("IsSectionVisible", true);
        this.set("UseStaticFolders", true);
        let historyState = this.sandbox.publish("GetHistoryState");
        if (historyState && historyState.state) {
          this.set("RecordId", historyState.state.recordId);
          this.set("RecordName", historyState.state.recordName);
          this.setOrganizationId();
        }
      },

      getFiltersKey: function() {
        let key = this.callParent(arguments);
        return this.entitySchemaName + key;
      },

      getProfileKey: function() {
        return `${this.entitySchemaName}SectionV2GridSettingsGridDataView`;
      },

      onCloseButtonClick: function() {
        this.sandbox.publish("BackHistoryState");
      },

      getSectionActions: function() {
        return new Terrasoft.Collection();
      },

      initPrintButtonsMenu: Terrasoft.emptyFn,

      onFilterUpdate: function() {
        this.callParent(arguments);
        this.$CanProcessByFilter = this._isAnyFilterSelected();
      },

      getSessionFiltersKey: function() {
        return this.entitySchemaName + this.name;
      },

      getSessionFilters: function() {
        this.callParent(arguments);
        let storageFilters = Terrasoft.configuration.Storage.Filters;
        let key = this.getSessionFiltersKey();
        if (!storageFilters[key]) {
          storageFilters[key] = {};
        }
        return storageFilters[key];
      },

      initSummarySettingsProfile: function(callback, scope) {
        this.set("SummaryHasCount", true);
        this.Ext.callback(callback, scope);
      },
      getAddRowActions: function() {
        return this.addRowActions;
      },

      rowSelected: function(itemId) {
        let resItemId = itemId && itemId.split("_")[0];
        this.setProductCollection(resItemId);
      },

      setProductCollection: function(lotId) {
        let collection = null;
        if (lotId) {
          let filters = [];
          filters.push(Terrasoft.createColumnFilterWithParameter(
            Terrasoft.ComparisonType.EQUAL, "BtcLotVNabore", lotId));

          let stockBalanceESQ = this.getEntityQuery("BtcMainDial",
            [
              "BtcNomenclature", "BtcNomenclature.Name", "BtcOldPrice", "BtcDiscountPercentage",
              "BtcDiscountSum", "BtcNacinca1", "BtcNacinca2", "BtcPDV", "BtcPDV.Name", "BtcSumPDV", "BtcPriceWithPDV",
              "BtcPeriod", "BtcPeriodPlus", "BtcInterval"
            ], filters);
          collection = this.get("ProductCollection");
          stockBalanceESQ.getEntityCollection(function(result) {
            if (!result.success) {
              this.showInformationDialog(this.get("Resources.Strings.BtcDataRequestError") + lotId);
              return;
            }
            let entities = result.collection;
            if (entities.getCount() > 0) {
              this.set("IsStoreGridEmpty", false);
              collection.clear();
              collection.loadAll(entities);
            } else {
              this.set("IsStoreGridEmpty", true);
              collection.clear();
            }
          }, this);
        } else {
          collection = this.get("ProductCollection");
          this.set("IsStoreGridEmpty", true);
          collection.clear();
        }
      },

      getEntityQuery: function(schemaName, columns, filters, sortColumn) {
        let select = this.Ext.create("Terrasoft.EntitySchemaQuery", {
          rootSchemaName: schemaName
        });
        for (let i = 0; i < columns.length; i++) {
          let currColumn = select.addColumn(columns[i]);
          if (!Ext.isEmpty(sortColumn) && columns[i] === sortColumn) {
            currColumn.orderDirection = Terrasoft.OrderDirection.ASC;
            currColumn.orderPosition = 1;
          }
        }
        if (filters) {
          for (let w = 0; w < filters.length; w++) {
            select.filters.addItem(filters[w]);
          }
        }
        return select;
      },

      onGridDataLoaded: function() {
        this.callParent(arguments);
        this.reloadGridColumnsConfig(true);
        this.setProductCollection();
      },

      getEsqWithFilters: function() {
        let esq = this.getGridDataESQ();
        esq.addColumn(this.primaryColumnName);
        this.initQueryFilters(esq);
        return esq;
      },

      processSelectedRecords: async function() {
        try {
          const selectedRows = this.$SelectedRows;
          const orderId = this.$RecordId;

          this.showBodyMask();
          const httpClient = new devkit.HttpClientService();
          await httpClient.post(`api/orders/${orderId}/lots/selected`, {
            lots: selectedRows
          });
          this.hideBodyMask();
          this.sandbox.publish("BackHistoryState");
        } catch (exception) {
          this.hideBodyMask();
          const errorKey = exception?.error?.error?.key;
          if (errorKey === "validation.order.same_vat") {
            this.showInformationDialog(this.get("Resources.Strings.ValidationOrderSameVAT"));
          }
        }
      },

      processFilteredRecords: async function() {
        const orderId = this.$RecordId;
        let esq = this.getEsqWithFilters();
        let filters = esq.filters.serialize();

        try {
          this.showBodyMask();
          const httpClient = new devkit.HttpClientService();
          await httpClient.post(`api/orders/${orderId}/lots/filtered`, {
            filter: filters
          });
          this.hideBodyMask();
          this.sandbox.publish("BackHistoryState");
        } catch (exception) {
          this.hideBodyMask();
          const errorKey = exception?.error?.error?.key;
          if (errorKey === "validation.order.same_vat") {
            this.showInformationDialog(this.get("Resources.Strings.ValidationOrderSameVAT"));
          }
        }
      },

      onProcessSelectedRecordsClick: function() {
        let confirmationMessage = this.get("Resources.Strings.OnImportSelectedRecordsMessage");
        this.showConfirmationDialog(confirmationMessage,
          function(returnCode) {
            if (returnCode === Terrasoft.MessageBoxButtons.OK.returnCode) {
              this.processSelectedRecords();
            }
          }, ["ok", "cancel"]);
      },

      onProcessByFilterClick: function() {
        let confirmationMessage = this.get("Resources.Strings.OnImportSelectedRecordsMessage");
        this.showConfirmationDialog(confirmationMessage,
          function(returnCode) {
            if (returnCode === Terrasoft.MessageBoxButtons.OK.returnCode) {
              this.processFilteredRecords();
            }
          }, ["ok", "cancel"]);
      },

      getImportLotMenuItems: function() {
        let items = new Terrasoft.BaseViewModelCollection();
        items.add(new Terrasoft.BaseViewModel({
          values: {
            Caption: "$Resources.Strings.ImportSelectedMenuItemCaption",
            Click: "$onProcessSelectedRecordsClick",
            Enabled: "$isAnyRowSelected",
            Tag: "importSelected"
          }
        }));
        items.add(new Terrasoft.BaseViewModel({
          values: {
            Caption: "$Resources.Strings.ImportByFilterMenuItemCaption",
            Click: "$onProcessByFilterClick",
            Enabled: "$CanProcessByFilter",
            Tag: "importByFilter"
          }
        }));
        return items;
      },

      isAnyRowSelected: function() {
        return Terrasoft.isNotEmpty(this.$SelectedRows);
      }

    },

    diff: /**SCHEMA_DIFF*/[
      {
        operation: "insert",
        parentName: "SeparateModeActionButtonsLeftContainer",
        propertyName: "items",
        name: "CloseLotSectionButton",
        values: {
          itemType: Terrasoft.ViewItemType.BUTTON,
          style: Terrasoft.controls.ButtonEnums.style.BLUE,
          caption: "$Resources.Strings.CloseButtonCaption",
          classes: { textClass: "actions-button-margin-right" },
          click: "$onCloseButtonClick"
        }
      },
      {
        operation: "merge",
        name: "GridDataView",
        values: {
          itemType: Terrasoft.ViewItemType.CONTAINER,
          classes: { wrapClassName: ["main-lot-grid-container"]}
        }
      },
      {
        operation: "merge",
        name: "DataGrid",
        values: {
          type: Terrasoft.GridType.LISTED,
          unSelectRow: { bindTo: "rowSelected" },
          multiSelect: true,
          canChangeMultiSelectWithGridClick: false
        }
      },
      {
        operation: "remove",
        name: "SeparateModeAddRecordButton"
      },
      {
        operation: "remove",
        name: "DataGridActiveRowOpenAction"
      },
      {
        operation: "remove",
        name: "DataGridActiveRowCopyAction"
      },
      {
        operation: "remove",
        name: "DataGridActiveRowDeleteAction"
      },
      {
        operation: "merge",
        name: "CloseSectionButton",
        values: {
          visible: false
        }
      },
      {
        operation: "merge",
        name: "ToggleSectionButton",
        values: {
          visible: false
        }
      },
      {
        operation: "insert",
        parentName: "SeparateModeActionButtonsLeftContainer",
        propertyName: "items",
        name: "ImportLotButton",
        values: {
          itemType: Terrasoft.ViewItemType.BUTTON,
          style: Terrasoft.controls.ButtonEnums.style.GREEN,
          caption: "$Resources.Strings.ImportLotButtonCaption",
          classes: {
            wrapperClass: ["actions-button-margin-right"]
          },
          menu: {
            items: "$getImportLotMenuItems"
          }
        }
      },
      //Нижняя панель с продуктами
      {
        operation: "insert",
        name: "BtcMainStoreGridContainer",
        parentName: "DataViewsContainer",
        propertyName: "items",
        values: {
          itemType: this.Terrasoft.ViewItemType.CONTAINER,
          classes: { wrapClassName: ["main-store-grid-container"]},
          items: []
        },
        index: 5
      },
      {
        operation: "insert",
        name: "ProductDataGrid",
        parentName: "BtcMainStoreGridContainer",
        propertyName: "items",
        values: {
          generateId: false,
          itemType: this.Terrasoft.ViewItemType.GRID,
          type: this.Terrasoft.GridType.LISTED,
          collection: { bindTo: "ProductCollection" },
          isEmpty: { bindTo: "IsStoreGridEmpty" },
          addRowActions: { bindTo: "getAddRowActions" },
          captionsConfig: [
            /*24 = */
            {
              cols: 5,
              name: "Номенклатура"
            },
            {
              cols: 2,
              name: "Базова ціна"
            },
            {
              cols: 1,
              name: "% знижки"
            },
            {
              cols: 2,
              name: "Сума знижки"
            },
            {
              cols: 1,
              name: "% націнки"
            },
            {
              cols: 2,
              name: "Сума націнки"
            },
            {
              cols: 1,
              name: "ПДВ"
            },
            {
              cols: 2,
              name: "Сума ПДВ"
            },
            {
              cols: 2,
              name: "Ціна з ПВД"
            },
            {
              cols: 2,
              name: "Період"
            },
            {
              cols: 2,
              name: "Період плюс"
            },
            {
              cols: 2,
              name: "Інтервал"
            }

          ],
          columnsConfig: [
            {
              cols: 5,
              key: [
                {
                  name: { bindTo: "BtcNomenclature.Name" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcOldPrice" }
                }
              ]
            },
            {
              cols: 1,
              key: [
                {
                  name: { bindTo: "BtcDiscountPercentage" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcDiscountSum" }
                }
              ]
            },
            {
              cols: 1,
              key: [
                {
                  name: { bindTo: "BtcNacinca1" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcNacinca2" }
                }
              ]
            },
            {
              cols: 1,
              key: [
                {
                  name: { bindTo: "BtcPDV.Name" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcSumPDV" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcPriceWithPDV" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcPeriod" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcPeriodPlus" }
                }
              ]
            },
            {
              cols: 2,
              key: [
                {
                  name: { bindTo: "BtcInterval" }
                }
              ]
            }
          ]
        }
      }
    ]/**SCHEMA_DIFF*/
  };
}
);

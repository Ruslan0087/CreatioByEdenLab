import {
  Attributes, BaseSection, Messages, ViewModelColumnType, View, ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import {
  createEqualsFilter, createFilterGroup, Filter, FilterGroup
} from '@edenlabllc/sdk/db/filters';
import {
  useDialog,
  useRights,
  useSysSetting
} from '@edenlabllc/sdk/hooks';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import {
  ComparisonType, DataValueType, FilterGroup as FreedomFilterGroup, Guid
} from '@creatio-devkit/common';
import {
  RunBusinessProcessRequest,
  lcz,
  navigate,
  openLookup,
  runProcess
} from '@edenlabllc/sdk/ui/freedom-ui';

export default class ActivitySection extends BaseSection {
  private $ShowArchived: boolean;
  private $NeedReloadData: boolean;
  private $ShowActivityArchivedQuickFilter: boolean;
  private $SalesDepartmentSellerCurrentActivityId?: Guid;
  private $CanClickNextActivityButton: boolean;
  private $IsVisibleChangeOwnerButton: boolean;
  private hideBodyMask = (): void => {};
  private getGridDataESQ = (): any => {};
  private initQueryFilters = (esq: any): void => {};
  private primaryColumnName: string;

  public constructor() {
    super('Activity');
  }

  protected messages: Messages = {
    BtcMTSFERActivityReload: {
      mode: 'broadcast',
      direction: 'subscribe'
    }
  };

  protected override attributes: Attributes = {
    ShowArchived: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      value: false
    },
    ShowActivityArchivedQuickFilter: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN
    },
    SalesDepartmentSellerCurrentActivityId: {
      dataValueType: DataValueType.Guid,
      type: ViewModelColumnType.VIRTUAL_COLUMN
    },
    CanClickNextActivityButton: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      value: true
    },
    IsVisibleChangeOwnerButton: {
      dataValueType: DataValueType.Boolean,
      value: false
    }
  };

  protected override diff: Array<View> = [
    {
      operation: 'insert',
      name: 'ShowArchivedFiltersContainer',
      parentName: 'FiltersContainer',
      propertyName: 'items',
      index: 0,
      values: {
        itemType: ViewItemType.CONTAINER,
        visible: { bindTo: 'ShowActivityArchivedQuickFilter' },
        wrapClass: ['isActive-filter-container-wrapClass'],
        items: []
      }
    },
    {
      operation: 'insert',
      parentName: 'ShowArchivedFiltersContainer',
      propertyName: 'items',
      name: 'ShowArchived',
      values: {
        caption: {
          bindTo: 'Resources.Strings.ShowArchivedFilterCaption'
        },
        bindTo: 'ShowArchived',
        controlConfig: {
          className: 'Terrasoft.CheckBoxEdit',
          checkedchanged: {
            bindTo: 'onShowArchivedChanged'
          },
          checked: {
            bindTo: 'ShowArchived'
          }
        }
      }
    },
    {
      operation: 'merge',
      name: 'SaveRecordButton',
      values: {
        tag: 'onSaveButtonClick'
      }
    },
    {
      operation: 'merge',
      name: 'SaveNewRecordButton',
      values: {
        tag: 'onSaveButtonClick'
      }
    },
    {
      operation: 'insert',
      name: 'GetNextLeadButton',
      parentName: 'CombinedModeActionButtonsCardLeftContainer',
      propertyName: 'items',
      values: {
        itemType: ViewItemType.BUTTON,
        style: 'green',
        caption: { bindTo: 'getNextLeadButtonCaption' },
        click: { bindTo: 'onGetNextLeadButtonClick' },
        enabled: { bindTo: 'CanClickNextActivityButton' }
      }
    },
    {
      operation: 'insert',
      name: 'SectionGetNextLeadButton',
      parentName: 'SeparateModeActionButtonsLeftContainer',
      propertyName: 'items',
      values: {
        itemType: ViewItemType.BUTTON,
        style: 'green',
        caption: { bindTo: 'getNextLeadButtonCaption' },
        click: { bindTo: 'onGetNextLeadButtonClick' },
        enabled: { bindTo: 'CanClickNextActivityButton' },
        visible: { bindTo: 'isSeparateModeActionsButtonVisible' }
      }
    }
  ];

  /**
   * @inheritdoc BaseSectionV2#loadGridDataView
   * @overridden
   */
  public init(): void {
    this.callBase(arguments);
    this.checkRoleRightChangeOwnerInActivity();
    this.setShowActivityArchivedQuickFilter();
    this.sandbox.subscribe('BtcMTSFERActivityReload', this.btcReloadGrid, this);
  }

  /**
   * @inheritdoc BaseSectionV2#changeDataView
   * @overridden
   */
  public changeDataView(): void {
    this.callBase(arguments);
    if (this.$NeedReloadData) {
      this.reloadGridData();
      this.$NeedReloadData = false;
    }
  }

  /**
   *@inheritDoc GridUtilitiesV2#getFilters
   *@overriden
   */
  public getFilters(): FilterGroup {
    const filters: FilterGroup = this.callBase(arguments);
    const archivedActivitiesFilter = this.getArchivedActivitiesFilter();
    if (archivedActivitiesFilter) {
      filters.addItem(archivedActivitiesFilter);
    }
    const salesDepartmentSellerFilters = this.getSalesDepartmentSellerFilters();
    if (salesDepartmentSellerFilters) {
      return salesDepartmentSellerFilters;
    }
    return filters;
  }

  /**
   *@inheritDoc GridUtilitiesV2#loadGridData
   *@overriden
   */
  public loadGridData(): void {
    if (CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER)) {
      const parentMethod = this.getBaseMethod(this, arguments);
      this.loadGridDataForSalesDepartmentSeller(parentMethod);
      return;
    }

    this.callBase(arguments);
  }

  public getSectionActions() {
    const actions = this.callBase(arguments);
    actions.addItem(this.getButtonMenuItem(this.getChangeOwnerByFilterButton()));
    actions.addItem(this.getButtonMenuItem(this.getChangeOwnerBySelectButton()));
    return actions;
  }

  public async loadGridDataForSalesDepartmentSeller(callback: Function): Promise<void> {
    await this.setSalesDepartmentSellerCurrentActivityId();
    if (this.$SalesDepartmentSellerCurrentActivityId) {
      callback();
      return;
    }
    this.set('IsGridEmpty', true);
    this.set('LastRecord', null);
    this.hideBodyMask();
  }

  public async setShowActivityArchivedQuickFilter(): Promise<void> {
    this.$ShowActivityArchivedQuickFilter = await useRights()
      .canExecuteOperation('ShowActivityArchivedQuickFilter');
  }

  public getArchivedActivitiesFilter(): Filter | null {
    if (!this.$ShowActivityArchivedQuickFilter || this.$ShowArchived) {
      return null;
    }
    return createEqualsFilter('BtcIsArchival', false);
  }

  public getSalesDepartmentSellerFilters(): FilterGroup | null {
    if (!CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER) ||
      !this.$SalesDepartmentSellerCurrentActivityId) {
      return null;
    }
    const filters = createFilterGroup();
    filters.addItem(createEqualsFilter('Id', this.$SalesDepartmentSellerCurrentActivityId));
    return filters;
  }

  public onShowArchivedChanged(value: boolean): void {
    this.$NeedReloadData = true;
    this.$ShowArchived = value;
    this.sandbox.publish('FiltersChanged', null, [this.sandbox.id]);
    this.$ActiveRow = null;
    this.reloadGridData();
    const activeViewName = this.getActiveViewName();
    if (activeViewName === this.get('AnalyticsDataViewName')) {
      this.sandbox.publish('SectionUpdateFilter',
        null, [(this as any).getQuickFilterModuleId()]);
    }
  }

  public async setSalesDepartmentSellerCurrentActivityId(): Promise<void> {
    const [requestSetting, updateSetting] =
      useSysSetting<Guid | undefined>('SalesDepartmentSellerCurrentActivity');
    await requestSetting().then(value => this.$SalesDepartmentSellerCurrentActivityId = value)
      .catch(_ => updateSetting(undefined));
  }

  public async onChangeOwnerBySelectButtonClick(): Promise<void> {
    const selectedRows = this.getSelectedItems();
    if (!selectedRows) {
      const dialog = useDialog();
      dialog.showInfoDialog(lcz('activity.activities_not_selected') ?? '');
      return;
    }

    const filters = new FreedomFilterGroup();
    filters.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'Type', constants.CONTACTS.TYPES.EMPLOYEE
    );
    await openLookup({
      entitySchemaName: 'Contact',
      features: {
        create: {
          enabled: true
        }
      },
      $context: this,
      filtersConfig: {
        attributesConfig: {
          TypeFilter: {
            value: filters
          }
        },
        filterAttributes: [
          {
            loadOnChange: true,
            name: 'TypeFilter'
          }
        ]
      },
      afterClosed: async owner => {
        await this.onOwnerForActivitySelected(owner, selectedRows);
      }
    } as any);
  }

  public async onChangeOwnerByFilterButtonClick(): Promise<void> {
    const filters = new FreedomFilterGroup();
    filters.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'Type', constants.CONTACTS.TYPES.EMPLOYEE
    );
    await openLookup({
      entitySchemaName: 'Contact',
      features: {
        create: {
          enabled: true
        }
      },
      $context: this,
      filtersConfig: {
        attributesConfig: {
          TypeFilter: {
            value: filters
          }
        },
        filterAttributes: [
          {
            loadOnChange: true,
            name: 'TypeFilter'
          }
        ]
      },
      afterClosed: async owner => {
        await this.onOwnerForActivityByFilterSelected(owner);
      }
    } as any);
  }

  public async onOwnerForActivitySelected(owner: any, selectedRows: Array<string>): Promise<void> {
    await navigate({
      mode: 'view',
      page: 'EdlActivityReassignOwnerNewDate_PreconfiguredPage',
      modelInitConfigs: [
        {
          action: 'add',
          defaultValues: [
            {
              attributeName: 'Type',
              value: 'select'
            },
            {
              attributeName: 'NewOwnerId',
              value: owner.value
            },
            {
              attributeName: 'SelectedIds',
              value: selectedRows
            }
          ]
        }
      ],
      $context: this as any
    });
  }

  public async onOwnerForActivityByFilterSelected(owner: any): Promise<void> {
    const esq = this.getEsqWithFilters() as any;
    const esqJson = esq.serialize();

    await navigate({
      mode: 'view',
      page: 'EdlActivityReassignOwnerNewDate_PreconfiguredPage',
      modelInitConfigs: [
        {
          action: 'add',
          defaultValues: [
            {
              attributeName: 'Type',
              value: 'filter'
            },
            {
              attributeName: 'NewOwnerId',
              value: owner.value
            },
            {
              attributeName: 'EsqJson',
              value: esqJson
            }
          ]
        }
      ],
      $context: this as any
    });
  }

  public getEsqWithFilters() {
    const esq = this.getGridDataESQ();
    esq.addColumn(this.primaryColumnName);
    this.initQueryFilters(esq);
    return esq;
  }

  public checkRoleRightChangeOwnerInActivity(): void {
    this.$IsVisibleChangeOwnerButton = CURRENT_USER.hasRole(
      constants.SYS_ADMIN_UNIT.ACTIVITY_OWNER_CHANGE_RIGHT);
  }

  public getChangeOwnerByFilterButton() {
    return {
      Click: { bindTo: 'onChangeOwnerByFilterButtonClick' },
      Caption: { bindTo: 'Resources.Strings.BtcChangeOwnerByFilterButtonCaption' },
      Enabled: true,
      Visible: { bindTo: 'IsVisibleChangeOwnerButton' },
      IsEnabledForSelectedAll: true
    };
  }

  public getChangeOwnerBySelectButton() {
    return {
      Click: { bindTo: 'onChangeOwnerBySelectButtonClick' },
      Caption: { bindTo: 'Resources.Strings.BtcChangeOwnerBySelectButtonCaption' },
      Enabled: true,
      Visible: { bindTo: 'IsVisibleChangeOwnerButton' },
      IsEnabledForSelectedAll: true
    };
  }

  public btcReloadGrid(messageJson): void {
    const userId = messageJson.userId;
    const currentUserId = CURRENT_USER.value;
    if (userId === currentUserId) {
      this.reloadGridData();
    }
  }

  public onBtcSTOpenCallPage(): void {
    const state = this.sandbox.publish('GetHistoryState');
    if (state?.hash && state.hash.entityName === 'ActivityPageV2') {
      return;
    } else {
      this.callBase(arguments);
    }
  }

  public async onGetNextLeadButtonClick(): Promise<void> {
    this.$CanClickNextActivityButton = false;
    await runProcess({
      processName: 'BtcGetNextActivity',
      processRunType: 'RegardlessOfThePage'
    } as RunBusinessProcessRequest);
    this.reloadGridData();
    this.$CanClickNextActivityButton = true;
  }

  public getNextLeadButtonCaption(): string {
    return lcz('activity.get_next_lead_button_caption')!;
  }
}

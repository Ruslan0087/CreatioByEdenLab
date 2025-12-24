import {
  Attributes, BaseSection, ViewModelColumnType, View
} from '@edenlabllc/sdk/ui/7x';
import { useRights } from '@edenlabllc/sdk/hooks';
import { DataValueType, LogicalOperatorType } from '@creatio-devkit/common';
import { createEqualsFilter, createFilterGroup } from '@edenlabllc/sdk/db/filters';

export default class LookupSection extends BaseSection {
  public constructor() {
    super('Lookup');
  }

  private $IsFoldersVisible: boolean;
  private $IsAddRecordButtonVisible: boolean;
  private $CanEditLookups: boolean;
  private $CanEditCampaignParameters: boolean;
  private showBodyMask : () => void;
  private saveCardScroll : () => void;
  private scrollCardTop : () => void;
  private renderTo: any;

  public override attributes: Attributes = {
    CanEditLookups: {
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      dataValueType: DataValueType.Boolean
    },
    CanEditCampaignParameters: {
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      dataValueType: DataValueType.Boolean
    }
  };

  /**
   * @inheritDoc BaseDataView#init
   * @override
   */
  public init(): void {
    const parentMethod = this.getBaseMethod(this, arguments);
    this.setCanEditLookups().then(_ => parentMethod());
  }

  /**
   * @inheritDoc BaseDataView#initQueryFilters
   * @override
   */
  public initQueryFilters(esq: any): void {
    this.callBase(arguments);
    this.addLookupsFilter(esq);
  }

  /**
   * @inheritDoc BaseDataView#isSeparateModeActionsButtonVisible
   * @override
   */
  public isSeparateModeActionsButtonVisible(): boolean {
    return this.callBase(arguments) && this.$CanEditLookups;
  }

  /**
   * @inheritDoc LookupSection#getGridRowViewModelClassName
   * @override
   */
  public getGridRowViewModelClassName(): string {
    return 'Edenlab.LookupSectionGridRowViewModel';
  }

  /**
   * @inheritDoc GridUtilitiesV2#createViewModel
   * @override
   */
  public createViewModel(config : any) : any {
    const viewModel = this.callBase(arguments);
    viewModel.set('CanEditLookups', this.$CanEditLookups);
    return viewModel;
  }

  /**
   * @inheritDoc LookupSection#createViewModel
   * @override
   */
  public openSectionInChain(config: any): void {
    this.showBodyMask();
    this.saveCardScroll();
    this.scrollCardTop();
    const schemaName = config.schemaName || this.getLookupSectionSchemaName();
    const newHash = Terrasoft.combinePath('LookupSectionModule', schemaName);
    this.sendPushHistoryState(config, newHash);
    this.loadLookupSectionModule(config);
  }

  public sendPushHistoryState(config: any, newHash: string): void {
    this.sandbox.publish('PushHistoryState', {
      hash: newHash,
      silent: true,
      stateObj: {
        caption: config.caption,
        entitySchemaName: config.entitySchemaName
      }
    });
  }

  public loadLookupSectionModule(config: any): void {
    this.sandbox.loadModule('LookupSectionModule', {
      renderTo: this.renderTo,
      id: config.moduleId,
      keepAlive: true
    });
  }

  public getLookupSectionSchemaName(): string {
    return this.$CanEditLookups ? 'BaseLookupConfigurationSection' : 'EdlBaseReadOnlyLookupConfigurationSection';
  }

  public addLookupsFilter(esq: any): void {
    if (!this.$CanEditLookups) {
      const filterGroup = createFilterGroup(LogicalOperatorType.Or);
      Terrasoft.each(this.getReadonlyLookups(), x => filterGroup.addItem(createEqualsFilter('Id', x)), this);
      esq.filters.addItem(filterGroup);
    }
  }

  public async setCanEditLookups(): Promise<void> {
    this.$CanEditLookups = await useRights().canExecuteOperation('CanEditLookups');
    this.$CanEditCampaignParameters = await useRights().canExecuteOperation('CanEditCampaignParameters');
  }

  public getReadonlyLookups(): any {
    const lookups = {
      BtcProductServiceLookup: 'b982ca05-bf14-40ca-ab75-d46188034d1f',
      BtcProductScoringConditionsDetail: '2adbb656-a9bf-4538-8902-0dde884f6e51',
      BtcScoringEvent: 'a89166e1-11ae-407b-871a-c1fc999c06ff',
      BtcPositionScoringConditionsDetail: '1d44d377-aadb-4724-b0d2-36be548ea274'
    } as any;
    if (this.$CanEditCampaignParameters) {
      lookups.EdlCampaignParameterInMailing = '49b15b2e-986b-42c7-bbc6-39f2e717fe45';
    }
    return lookups;
  }

  public getAddFolderButtonVisible(): boolean {
    return this.$IsFoldersVisible && this.$CanEditLookups;
  }

  public getSeparateModeAddRecordButtonVisible(): boolean {
    return this.$IsAddRecordButtonVisible && this.$CanEditLookups;
  }

  public getDataGridActiveRowDeleteActionVisible(): boolean {
    return this.$IsAddRecordButtonVisible && this.$CanEditLookups;
  }

  public override diff?: Array<View> | undefined = [
    {
      name: 'AddFolderButton',
      operation: 'merge',
      values: {
        visible: {
          bindTo: 'getAddFolderButtonVisible'
        }
      }
    },
    {
      name: 'SeparateModeAddRecordButton',
      operation: 'merge',
      values: {
        visible: {
          bindTo: 'getSeparateModeAddRecordButtonVisible'
        }
      }
    },
    {
      name: 'DataGridActiveRowOpenConfigurationAction',
      operation: 'merge',
      values: {
        visible: {
          bindTo: 'getDataGridActiveRowOpenConfigurationActionVisible'
        }
      }
    }
  ];
}

import {
  Attributes,
  BaseSection,
  ViewModelColumnType
} from '@edenlabllc/sdk/ui/7x';
import {
  useRequest,
  useRights
} from '@edenlabllc/sdk/hooks';
import { DataValueType } from '@creatio-devkit/common';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';

export default class ContactSection extends BaseSection {
  public constructor() {
    super('Contact');
  }

  private $IsUpdateContactsJobEnabled: boolean;
  private getButtonMenuSeparator: () => any;

  public override attributes: Attributes = {
    IsUpdateContactsJobEnabled: {
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      dataValueType: DataValueType.Boolean
    }
  };
  private request;

  /**
   * @inheritDoc BaseDataView#init
   * @override
   */
  public init(): void {
    const parentMethod = this.getBaseMethod(this, arguments);
    this.setIsUpdateContactsJobEnabled().then(_ => parentMethod());
  }

  /**
   * @inheritDoc BaseSectionV2#getSectionActions
   * @overridden
   */
  public getSectionActions() : any {
    const actionMenuItems = this.callBase(arguments);
    actionMenuItems.addItem(this.getButtonMenuSeparator());
    actionMenuItems.addItem(this.getButtonMenuItem({
      Caption: lcz('contact.update_contacts_job_action_caption')!,
      Click: { bindTo: 'onUpdateContactsJobClick' },
      Enabled: { bindTo: 'IsUpdateContactsJobEnabled' }
    }));
    return actionMenuItems;
  }

  public async setIsUpdateContactsJobEnabled(): Promise<void> {
    this.$IsUpdateContactsJobEnabled = await useRights().canExecuteOperation('CanUpdateContactsJob');
  }

  public async onUpdateContactsJobClick(): Promise<void> {
    await this.openUpdateContactsJobPage();
  }

  public async openUpdateContactsJobPage(): Promise<void> {
    const updateContactsRequest = useRequest();
    await updateContactsRequest({
      type: 'crt.OpenPageRequest',
      schemaName: 'EdlUpdateContactsJob_MiniPage',
      $context: this
    } as any);
  }
}

import {
  BaseSection, View
} from '@edenlabllc/sdk/ui/7x';

export default class BaseReadOnlyLookupConfigurationSection extends BaseSection {
  public constructor() {
    super('');
  }

  /**
   * @inheritDoc BaseDataView#isSeparateModeActionsButtonVisible
   * @override
   */
  public isSeparateModeActionsButtonVisible(): boolean {
    return false;
  }

  /**
   * @inheritDoc BaseDataView#editCurrentRecord
   * @override
   */
  public editCurrentRecord(): void {}

  public override diff?: Array<View> | undefined = [
    {
      operation: 'remove',
      name: 'SeparateModeAddRecordButton'
    },
    {
      operation: 'remove',
      name: 'DataGridActiveRowOpenAction'
    },
    {
      operation: 'remove',
      name: 'DataGridActiveRowCopyAction'
    },
    {
      operation: 'remove',
      name: 'DataGridActiveRowDeleteAction'
    }
  ];
}

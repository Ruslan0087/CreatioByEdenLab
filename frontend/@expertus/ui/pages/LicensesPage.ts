import {
  Attributes, BasePage, ViewModelColumnType, View
} from '@edenlabllc/sdk/ui/7x';
import { DataValueType } from '@creatio-devkit/common';
import { useRights } from '@edenlabllc/sdk/hooks';

export default class LicensesPage extends BasePage {
  public constructor() {
    super('BtcLicenses');
  }

  private $CanEditOrderLicenses: boolean;

  public override attributes: Attributes = {
    CanEditOrderLicenses: {
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      dataValueType: DataValueType.Boolean
    }
  };

  /**
   * @inheritDoc BasePageV2#onEntityInitialized
   * @override
   */
  public onEntityInitialized(): void {
    this.callBase(arguments);
    this.setCanEditOrderLicenses();
  }

  public async setCanEditOrderLicenses(): Promise<void> {
    this.$CanEditOrderLicenses = await useRights().canExecuteOperation('CanEditOrderLicenses');
  }

  public override diff?: Array<View> | undefined = [
    {
      operation: 'merge',
      name: 'BtcOrder',
      values: {
        enabled: { bindTo: 'CanEditOrderLicenses' }
      }
    },
    {
      operation: 'insert',
      name: 'IsAutoactivated',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 0,
          row: 4
        }
      },
      parentName: 'Header',
      propertyName: 'items'
    }
  ];
}

import { useRights } from '@edenlabllc/sdk/hooks';
import {
  Attributes, BasePage, ViewModelColumnType, View
} from '@edenlabllc/sdk/ui/7x';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import { DataValueType } from '@creatio-devkit/common';

export default class AccountPage extends BasePage {
  public constructor() {
    super('Account');
  }

  private $CanEditFullNameAccount: boolean;

  public override attributes: Attributes = {
    CanEditFullNameAccount: {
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
    this.setCanEditFullNameAccount();
  }

  /**
   * @inheritdoc Terrasoft.BasePageV2ViewModel#setValidationConfig.
   * @override
   */
  public setValidationConfig() : void {
    this.callBase(arguments);
    this.addColumnValidator('BtcEDRPOU1', this.BtcEDRPOU1Validator);
  }

  public BtcEDRPOU1Validator(value?: string): any {
    let message = '';
    const digitRegex = /^\d+$/;
    const lengthRegex = /^(?:\d{8}|\d{10}|\d{12})$/;
    if (value) {
      if (!lengthRegex.test(value)) {
        message = lcz('account.edrpou_not_correct_length')!;
      }
      if (!digitRegex.test(value)) {
        message = lcz('account.edrpou_not_digit')!;
      }
    }
    return { invalidMessage: message };
  }

  public isSysAdminCurrenUser(): boolean {
    return CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
  }

  public getBudgetEnabled(): boolean {
    return CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
    ].includes(x));
  }

  public async setCanEditFullNameAccount(): Promise<void> {
    this.$CanEditFullNameAccount = await useRights().canExecuteOperation('CanEditFullNameAccount');
  }

  public override diff?: Array<View> | undefined = [
    {
      operation: 'merge',
      name: 'BtcEDRPOU1',
      values: {
        enabled: { bindTo: 'isSysAdminCurrenUser' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcBudget',
      values: {
        enabled: { bindTo: 'getBudgetEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcFullName',
      values: {
        enabled: { bindTo: 'CanEditFullNameAccount' }
      }
    },
    {
      operation: 'insert',
      name: 'EdlRegistrationDate',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 3
        },
        enabled: { bindTo: 'isSysAdminCurrenUser' }
      },
      parentName: 'AccountPageGeneralInfoBlock',
      propertyName: 'items'
    },
    {
      operation: 'insert',
      name: 'EdlRegistrationNumber',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 3
        },
        enabled: { bindTo: 'isSysAdminCurrenUser' }
      },
      parentName: 'AccountPageGeneralInfoBlock',
      propertyName: 'items'
    }
  ];
}

import {
  Attributes,
  BasePage, BusinessRule,
  BusinessRuleProperty,
  BusinessRuleType, BusinessRuleValueType,
  ViewModelColumnType,
  View
} from '@edenlabllc/sdk/ui/7x';
import {
  ComparisonType, DataValueType, Guid, LookupValue
} from '@creatio-devkit/common';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import { get } from '@edenlabllc/sdk/http';

export default class OrderProductPage extends BasePage {
  public constructor() {
    super('OrderProduct');
  }

  private $IsBtcUKDWithLinkEnabled: boolean;
  private $IsAmountEnabled: boolean;
  private $IsDateStartEnabled: boolean;
  private $BtcReceiver: LookupValue;
  private $BtcReceiver2: LookupValue;
  private $BtcDateStart: Date;
  private $Order: LookupValue & {
    BtcOrderStage: LookupValue
  };
  private $BtcDateFinish?: Date;
  private $BtcInterval: number;
  private $Product?: LookupValue & {
    'BtcLeadProduct.BtcMainProduct2.BtcMainProductType': LookupValue
  };
  private $BtcLot?: LookupValue;
  private $StartDateValidationMessage: string;

  public override attributes: Attributes = {
    IsBtcUKDWithLinkEnabled: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN
    },
    IsAmountEnabled: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      value: true
    },
    IsDateStartEnabled: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      value: true
    },
    Order: {
      dataValueType: DataValueType.Lookup,
      lookupListConfig: {
        columns: ['BtcOrderStage']
      }
    },
    BtcDateFinish: {
      dependencies: [
        {
          columns: ['BtcDateStart'],
          methodName: 'setDateFinish'
        }
      ]
    },
    StartDateValidationMessage: {
      dataValueType: DataValueType.Text,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      value: ''
    },
    Product: {
      lookupListConfig: {
        columns: ['BtcLeadProduct.BtcMainProduct2.BtcMainProductType']
      }
    }
  };

  /**
   * @inheritDoc BasePageV2#onEntityInitialized
   * @override
   */
  public onEntityInitialized(): void {
    this.callBase(arguments);
    this.setIsBtcUKDWithLinkEnabled();
    this.setIsAmountEnabled();
    this.setIsDateStartEnabled();
  }

  /**
   * @inheritdoc Terrasoft.BasePageV2ViewModel#setValidationConfig.
   * @override
   */
  public setValidationConfig() : void {
    this.callBase(arguments);
    this.addColumnValidator('BtcReceiver', this.btcReceiverValidator);
    this.addColumnValidator('BtcReceiver2', this.btcReceiverValidator);
    this.addColumnValidator('BtcDateStart', this.startDateValidator);
  }

  public setIsAmountEnabled(): void {
    this.$IsAmountEnabled = CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_SUPPORT,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE
    ].includes(x));
  }

  public setIsDateStartEnabled(): void {
    const stages = [
      constants.ORDER.STAGE.PAID,
      constants.ORDER.STAGE.CANCELLED
    ];

    if (stages.includes(this.$Order.BtcOrderStage?.value)) {
      this.$IsDateStartEnabled = CURRENT_USER.roles.some(x => [
        constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
        constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
      ].includes(x));
      return;
    }

    this.$IsDateStartEnabled = this.$Product?.['BtcLeadProduct.BtcMainProduct2.BtcMainProductType']?.value !==
      constants.PRODUCT.MAIN_PRODUCT_TYPES.SEMINARS;
  }

  public setIsBtcUKDWithLinkEnabled(): void {
    this.$IsBtcUKDWithLinkEnabled = CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
  }

  public btcReceiverValidator(value?: string): any {
    let message = '';
    const today = new Date();
    if (value && this.$BtcDateStart) {
      const dayDifference = (this.$BtcDateStart.getTime() - today.getTime()) / (1000 * 3600 * 24);
      if (dayDifference < 1 && !CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR)) {
        message = lcz('order_product.date_start_warning')!;
      }
    }
    return { invalidMessage: message };
  }

  public isBtcReceiverFilled(): boolean {
    return !!this.$BtcReceiver;
  }

  public isBtcReceiver2Filled(): boolean {
    return !!this.$BtcReceiver2;
  }

  public async setDateFinish(): Promise<void> {
    if (!this.$BtcDateStart) {
      return;
    }

    const startDateUtc = new Date(Date.UTC(
      this.$BtcDateStart.getFullYear(),
      this.$BtcDateStart.getMonth(),
      this.$BtcDateStart.getDate()));
    const response = await get('api/orders/products/end-date', {
      orderId: this.$Order.value,
      startDate: startDateUtc.toJSON().split('T')[0],
      interval: this.$BtcInterval,
      productId: this.$Product?.value,
      lotId: this.$BtcLot?.value
    });
    if (response.success) {
      this.$StartDateValidationMessage = '';
      this.$BtcDateFinish = new Date(response.data);
      this.save({ isSilent: true });
    } else {
      this.$StartDateValidationMessage = response.data.detail!;
    }
    this.validateColumn('BtcDateStart');
  }

  public startDateValidator(): any {
    return { invalidMessage: this.$StartDateValidationMessage };
  }

  public override diff: Array<View> = [
    //#region
    {
      operation: 'insert',
      propertyName: 'items',
      parentName: 'BaseGeneralInfoBlock',
      name: 'BtcUKDWithLink',
      values: {
        layout: {
          colSpan: 12,
          column: 12,
          row: 9
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcReceiver',
      values: {
        enabled: {
          bindTo: 'isBtcReceiver2Filled'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcReceiver2 ',
      values: {
        enabled: {
          bindTo: 'isBtcReceiverFilled'
        }
      }
    }

    //#endregion
  ];

  public override businessRules: Record<string, Record<string, BusinessRule>> = {
    BtcUKDWithLink: {
      DisabledRule: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsBtcUKDWithLinkEnabled'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: true
            }
          }
        ]
      }
    },
    Amount: {
      DisabledRule: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsAmountEnabled'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: true
            }
          }
        ]
      }
    },
    BtcDateStart: {
      DisabledRule: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsDateStartEnabled'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: true
            }
          }
        ]
      }
    }
  };
}

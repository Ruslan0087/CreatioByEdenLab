import {
  Attributes,
  BasePage,
  BusinessRule,
  BusinessRuleProperty,
  BusinessRuleType,
  BusinessRuleValueType,
  Details,
  getDisabledAlwaysRule,
  Messages,
  View,
  ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import {
  ComparisonType, LogicalOperatorType, LookupValue
} from '@creatio-devkit/common';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import {
  createEqualsFilter, createFilterGroup, FilterGroup
} from '@edenlabllc/sdk/db/filters';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import { formatString } from 'typescript-string-operations';

export default class ContactPage extends BasePage {
  public constructor() {
    super('Contact');
  }

  private $CommunicationDetailName: string;
  private $BtcJobId3?: string;
  private $Job?: LookupValue & {
    BtcJobId3?: string
    BtcMacroJob?: LookupValue
  };
  private $BtcContactUsersGroup3?: LookupValue & {
    BtcSalesGroupHead?: LookupValue
    BtcSalesUnit?: LookupValue
    BtcSalesDirectionHead?: LookupValue
    BtcSalesDirection?: LookupValue
  };
  private $BtcMacroJobField?: LookupValue;
  private $Type?: LookupValue;
  private $BtcSalesGroupHead?: LookupValue;
  private $BtcSalesUnit?: LookupValue;
  private $BtcSalesDirectionHead?: LookupValue;
  private $BtcSalesDirections?: LookupValue;
  private $MobilePhone?: string;
  private $EdlIsMobilePhoneVerified: boolean;

  public override attributes: Attributes = {
    Job: {
      lookupListConfig: {
        columns: [
          'BtcJobId3',
          'BtcMacroJob'
        ],
        filter: this.getJobFilters
      },
      dependencies: [
        {
          columns: ['Job'],
          methodName: 'onJobChanged'
        }
      ]
    },
    BtcContactUsersGroup3: {
      lookupListConfig: {
        columns: [
          'BtcSalesDirection',
          'BtcSalesDirectionHead',
          'BtcSalesGroupHead',
          'BtcSalesUnit'
        ]
      },
      dependencies: [
        {
          columns: ['BtcContactUsersGroup3'],
          methodName: 'onBtcContactUsersGroup3Changed'
        }
      ]
    },
    MobilePhoneChange: {
      dependencies: [
        {
          columns: ['MobilePhone'],
          methodName: 'onMobilePhoneChanged'
        }
      ]
    }
  };

  protected override messages: Messages = {
    GetContactVerifiedPhone: {
      mode: 'ptp',
      direction: 'subscribe'
    }
  };

  /**
   * @inheritDoc Terrasoft.configuration.mixins.CommunicationSynchronizerMixin
   * @override
   * @protected
   */
  public clearChangedValuesSynchronizedByDetail() : any {
    const communicationDetailId = this.getDetailId(this.$CommunicationDetailName);
    if (communicationDetailId) {
      const communicationsSavedByDetail =
        this.sandbox.publish('GetCommunicationsSynchronizedByDetail', null, [communicationDetailId]);
      communicationsSavedByDetail.forEach(function(item: string): void {
        const modelColumn = this.getColumnByName(item);
        if (modelColumn && !modelColumn.isRequired && modelColumn.name !== 'MobilePhone') {
          delete this.changedValues[item];
        }
      }.bind(this));
    }
  }

  /**
   * @inheritdoc BasePageV2#subscribeSandboxEvents
   * @overridden
   */
  public subscribeSandboxEvents(): void {
    this.callBase(arguments);
    const communicationDetailId = this.getDetailId(this.$CommunicationDetailName);
    this.sandbox.subscribe('GetContactVerifiedPhone', () => ({
      MobilePhone: this.$MobilePhone,
      EdlIsMobilePhoneVerified: this.$EdlIsMobilePhoneVerified
    }), this, [communicationDetailId]);
  }

  /**
   * @inheritdoc Terrasoft.BasePageV2ViewModel#setValidationConfig.
   * @override
   */
  public setValidationConfig() : void {
    this.callBase(arguments);
    this.addColumnValidator('Phone', this.phoneValidator);
    this.addColumnValidator('GivenName', this.nameValidator);
    this.addColumnValidator('MiddleName', this.nameValidator);
    this.addColumnValidator('Surname', this.nameValidator);
  }

  /**
   * @inheritdoc BtechMTSFER.ContactPageV2#phoneValidator.
   * @override
   */
  public phoneValidator(value: string): any {
    if (this.$Type?.value === constants.CONTACTS.TYPES.EMPLOYEE) {
      return { invalidMessage: '' };
    }

    const regExpString = /^380[0-9]{9}$/;
    const number = value || this.$MobilePhone;
    const isValid = !number || regExpString.test(number);
    if (!isValid) {
      return { invalidMessage: '380XXXXXXXXX' };
    }

    return { invalidMessage: '' };
  }

  public onJobChanged(): void {
    this.$BtcJobId3 = this.$Job?.BtcJobId3;
    this.$BtcMacroJobField = this.$Job?.BtcMacroJob;
  }

  public isSysAdminCurrenUser(): boolean {
    return CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
  }

  public isSalesManagerJob(): boolean {
    return this.$Type?.value === constants.CONTACTS.TYPES.EMPLOYEE &&
      this.$Job?.value === constants.JOBS.SALES_MANAGER;
  }

  public getBtcSupportGroupVisible(): boolean {
    return this.$Type?.value === constants.CONTACTS.TYPES.EMPLOYEE;
  }

  public getJobFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    filterGroup.addItem(createEqualsFilter('BtcMacroJob', this.$BtcMacroJobField?.value));
    return filterGroup;
  }

  public onBtcContactUsersGroup3Changed(): void {
    this.$BtcSalesGroupHead = this.$BtcContactUsersGroup3?.BtcSalesGroupHead;
    this.$BtcSalesUnit = this.$BtcContactUsersGroup3?.BtcSalesUnit;
    this.$BtcSalesDirectionHead = this.$BtcContactUsersGroup3?.BtcSalesDirectionHead;
    this.$BtcSalesDirections = this.$BtcContactUsersGroup3?.BtcSalesDirection;
  }

  public getBtcUkdDovidkoviSystVisible(): boolean {
    return this.isSalesManagerJob() && this.isSysAdminCurrenUser();
  }

  public getBtcUkdPeriodycaNeOsvitaVisible(): boolean {
    return this.isSalesManagerJob() && this.isSysAdminCurrenUser();
  }

  public getBtcUkdPeriodycaOsvitaVisible(): boolean {
    return this.isSalesManagerJob();
  }

  public isPrimaryEmailEnabled(): boolean {
    return CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
  }

  public isTypeEnabled(): boolean {
    return CURRENT_USER.roles.some(role => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.ANALYST
    ].includes(role));
  }

  public getEmailDetailFilter(): FilterGroup {
    const filters = createFilterGroup();
    filters.addItem(createEqualsFilter('Contact', this.$Id));
    filters.addItem(createEqualsFilter('Type', constants.ACTIVITIES.TYPES.EMAIL));
    return filters;
  }

  public onMobilePhoneChanged(): void {
    this.save({ isSilent: true });
  }

  public nameValidator(value: string, column: any): any {
    const regExpString = new RegExp(
      '^(?!.*[^а-яієїґА-ЯІЄЇҐ\'.-])' +
      '(?=.{2,})' +
      '(?:(?:[а-яієїґА-ЯІЄЇҐ]{1,3}\\.)|' +
      '(?:[а-яієїґА-ЯІЄЇҐ]+([\'-][а-яієїґА-ЯІЄЇҐ]+)*))$'
    );
    if (value && !regExpString.test(value)) {
      return {
        invalidMessage: formatString(lcz('contact.invalid_character_message'), column.caption)
      };
    }

    return { invalidMessage: '' };
  }

  public override details: Details = {
    DirectionInContactDetail: {
      schemaName: 'EdlDirectionInContactDetail',
      filter: {
        masterColumn: 'Id',
        detailColumn: 'Contact'
      },
      defaultValues: {
        SubscriptionStatusSource: { value: constants.SUBSCRIPTION_STATUS_SOURCE.MANAGER }
      }
    },
    EmailDetail: {
      schemaName: 'EmailDetailV2',
      entitySchemaName: 'Activity',
      filterMethod: 'getEmailDetailFilter'
    }
  };

  public override diff: Array<View> = [
    //#region ProfileContainer

    {
      operation: 'insert',
      name: 'BirthDate',
      parentName: 'ProfileContainer',
      propertyName: 'items',
      values: {
        layout: {
          colSpan: 24,
          rowSpan: 1,
          column: 0,
          row: 5
        }
      },
      index: 2
    },
    {
      operation: 'merge',
      name: 'Type',
      values: {
        enabled: { bindTo: 'isTypeEnabled' }
      }
    },
    {
      operation: 'insert',
      name: 'EdlIsMobilePhoneVerified',
      parentName: 'ProfileContainer',
      propertyName: 'items',
      values: {
        layout: {
          column: 0,
          row: 8,
          colSpan: 24
        }
      }
    },
    {
      operation: 'merge',
      name: 'AccountPhone',
      values: {
        layout: {
          colSpan: 24,
          column: 0,
          row: 9
        }
      }
    },
    {
      operation: 'merge',
      name: 'AccountEmail',
      values: {
        layout: {
          colSpan: 24,
          column: 0,
          row: 10
        },
        enabled: { bindTo: 'isPrimaryEmailEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcUkdDovidkoviSyst',
      values: {
        layout: {
          colSpan: 24,
          rowSpan: 1,
          column: 0,
          row: 11
        },
        visible: {
          bindTo: 'getBtcUkdDovidkoviSystVisible'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcUkdPeriodycaNeOsvita',
      values: {
        layout: {
          colSpan: 24,
          rowSpan: 1,
          column: 0,
          row: 12
        },
        visible: {
          bindTo: 'getBtcUkdPeriodycaNeOsvitaVisible'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcUkdPeriodycaOsvita',
      values: {
        layout: {
          colSpan: 24,
          rowSpan: 1,
          column: 0,
          row: 13
        },
        visible: {
          bindTo: 'getBtcUkdPeriodycaOsvitaVisible'
        }
      }
    },

    //#endregion

    //#region GeneralInfoTab

    {
      operation: 'remove',
      name: 'ContactAnniversary'
    },
    {
      operation: 'merge',
      name: 'BtcJobId3',
      values: {
        visible: {
          bindTo: 'isSysAdminCurrenUser'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcMacroJobField',
      values: {
        visible: {
          bindTo: 'isSysAdminCurrenUser'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcContactUsersGroup3',
      values: {
        visible: {
          bindTo: 'isSalesManagerJob'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcSalesGroupHead',
      values: {
        visible: {
          bindTo: 'isSalesManagerJob'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcSalesUnit',
      values: {
        visible: {
          bindTo: 'isSalesManagerJob'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcSalesDirectionHead',
      values: {
        visible: {
          bindTo: 'isSalesManagerJob'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcSalesDirections',
      values: {
        visible: {
          bindTo: 'isSalesManagerJob'
        }
      }
    },
    {
      operation: 'merge',
      name: 'BtcSupportGroup',
      values: {
        visible: {
          bindTo: 'getBtcSupportGroupVisible'
        }
      }
    },

    //#endregion

    //#region EngagementTab

    {
      operation: 'insert',
      name: 'DirectionInContactDetail',
      values: {
        itemType: ViewItemType.DETAIL
      },
      parentName: 'EngagementTab',
      propertyName: 'items',
      index: 0
    },

    //#endregion

    //#region HistoryTab

    {
      operation: 'insert',
      name: 'EmailDetail',
      values: {
        itemType: ViewItemType.DETAIL
      },
      parentName: 'HistoryTab',
      propertyName: 'items',
      index: 6
    }

    //#endregion
  ];

  public override businessRules?: Record<string, Record<string, BusinessRule>> = {
    EdlIsMobilePhoneVerified: { DisabledAlways: getDisabledAlwaysRule() },
    MobilePhone: {
      EnabledByIsVerified: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'EdlIsMobilePhoneVerified'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: false
            }
          }
        ]
      }
    },
    Email: {
      EnabledByNewMode: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.ENABLED,
        logical: LogicalOperatorType.Or,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'Operation'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: 'add'
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'Operation'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: 'copy'
            }
          }
        ]
      }
    },
    BtcEmailVerified: { DisabledAlways: getDisabledAlwaysRule() },
    BtcBitrixId: { DisabledAlways: getDisabledAlwaysRule() },
    BtcJobId3: { DisabledAlways: getDisabledAlwaysRule() },
    BtcPINCode: { DisabledAlways: getDisabledAlwaysRule() }
  };
}

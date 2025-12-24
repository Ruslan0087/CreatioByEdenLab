import {
  ComparisonType, DataValueType, LogicalOperatorType, LookupValue
} from '@creatio-devkit/common';
import {
  createEqualsFilter, createExistsFilter, createFilterGroup, createNotExistsFilter, FilterGroup
} from '@edenlabllc/sdk/db/filters';
import {
  Attributes,
  BasePage,
  BusinessRule,
  BusinessRuleProperty,
  BusinessRuleType,
  BusinessRuleValueType,
  getDisabledAlwaysRule,
  getRequiredAlwaysRule,
  ViewModelColumnType,
  View
} from '@edenlabllc/sdk/ui/7x';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { useQuery } from '@edenlabllc/sdk/hooks';
import { GetContactDirectionsDocument } from '../../../types';

export default class DirectionInContactPage extends BasePage {
  public constructor() {
    super('EdlDirectionInContact');
  }

  private $Contact?: LookupValue;
  private $IsSubscribedToEmailNewsletterEnabled?: boolean;
  private $IsHasAccessToDirectionBaseEnabled?: boolean;
  private $Direction?: LookupValue;

  public override attributes: Attributes = {
    Direction: {
      lookupListConfig: {
        filter: this.getDirectionFilters
      },
      dependencies: [
        {
          columns: ['Direction'],
          methodName: 'onDirectionChanged'
        }
      ]
    },
    IsSubscribedToEmailNewsletter: {
      dependencies: [
        {
          columns: ['IsSubscribedToEmailNewsletter'],
          methodName: 'onIsSubscribedToEmailNewsletterChanged'
        }
      ]
    },
    IsHasAccessToDirectionBaseEnabled: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN
    },
    IsSubscribedToEmailNewsletterEnabled: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN
    }
  };

  public getDirectionFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    const notExistsFilter = createNotExistsFilter('[EdlDirectionInContact:Direction].Id');
    notExistsFilter.subFilters.addItem(createEqualsFilter('Contact', this.$Contact?.value));
    filterGroup.addItem(notExistsFilter);

    if (!CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.MARKETING_DIRECTOR
    ].includes(x))) {
      const existsFilter = createExistsFilter('[EdlDirectionInContact:Direction].Id');
      existsFilter.subFilters.addItem(createEqualsFilter('Contact', CURRENT_USER.contact.value));
      existsFilter.subFilters.addItem(createEqualsFilter('HasAccessToDirectionBase', true));
      filterGroup.addItem(existsFilter);
    }

    return filterGroup;
  }

  public async onIsSubscribedToEmailNewsletterChanged(): Promise<void> {
    await this.loadLookupDisplayValueAsync('SubscriptionStatusSource', constants.SUBSCRIPTION_STATUS_SOURCE.MANAGER);
  }

  public getIsRemoveRecordActionVisible(): boolean {
    return CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
  }

  public async onDirectionChanged(): Promise<void> {
    this.$IsHasAccessToDirectionBaseEnabled = this.getUserHasAccessToDirectionBase();
    this.$IsSubscribedToEmailNewsletterEnabled = await this.getIsSubscribedToEmailNewsletterEnabled();
  }
  public async getIsSubscribedToEmailNewsletterEnabled() : Promise<boolean> {
    const query = useQuery(GetContactDirectionsDocument);
    const userDirections = (await query({ contactId: CURRENT_USER.contact.value })).edl_direction_in_contact;
    return this.getUserHasAccessToDirectionBase() ||
        (userDirections?.some(x => x?.direction_id === this.$Direction?.value &&
        x?.has_access_to_direction_base) ?? false);
  }

  public getUserHasAccessToDirectionBase() : boolean {
    return CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.MARKETING_DIRECTOR
    ].includes(x)) ?? false;
  }

  public override diff?: Array<View> | undefined = [
    {
      operation: 'merge',
      name: 'CardContentWrapper',
      values: {
        generator: 'DisableControlsGenerator.generatePartial'
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'Direction',
      values: {
        layout: {
          column: 0,
          row: 0,
          colSpan: 12
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'Contact',
      values: {
        layout: {
          column: 12,
          row: 0,
          colSpan: 12
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'IsSubscribedToEmailNewsletter',
      values: {
        layout: {
          column: 0,
          row: 1,
          colSpan: 12
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'HasAccessToDirectionBase',
      values: {
        layout: {
          column: 12,
          row: 1,
          colSpan: 12
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'SubscriptionStatusSource',
      values: {
        layout: {
          column: 0,
          row: 2,
          colSpan: 12
        }
      }
    }
  ];

  public override businessRules?: Record<string, Record<string, BusinessRule>> = {
    Contact: {
      DisabledRule: getDisabledAlwaysRule()
    },
    HasAccessToDirectionBase: {
      DisabledRule: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        logical: LogicalOperatorType.And,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsHasAccessToDirectionBaseEnabled'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: true
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsModelItemsEnabled'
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
    IsSubscribedToEmailNewsletter: {
      DisabledRule: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        logical: LogicalOperatorType.And,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsSubscribedToEmailNewsletterEnabled'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: true
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'Direction'
            },
            comparisonType: ComparisonType.Is_not_null
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsModelItemsEnabled'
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
    SubscriptionStatusSource: {
      DisabledRule: getDisabledAlwaysRule()
    },
    Direction: {
      RequiredRule: getRequiredAlwaysRule(),
      DisabledByAttributeRule: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        logical: LogicalOperatorType.And,
        property: BusinessRuleProperty.ENABLED,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'Direction'
            },
            comparisonType: ComparisonType.Is_null
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'IsModelItemsEnabled'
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

import {
  Attributes,
  BasePage,
  BusinessRule,
  BusinessRuleProperty,
  BusinessRuleType,
  BusinessRuleValueType,
  Messages,
  getRequiredByConstantRule,
  openCardInChain,
  View,
  ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import {
  ComparisonType, Guid, LogicalOperatorType, LookupValue
} from '@creatio-devkit/common';
import { constants } from '../../db/consts';
import { get, post } from '@edenlabllc/sdk/http';
import {
  useDialog, useMask, useQuery, useRequest
} from '@edenlabllc/sdk/hooks';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import {
  GetActivityCallDataDocument, GetActivityClientDataDocument, GetContactAccountDocument
} from '../../../types';
import { formatString } from 'typescript-string-operations';
import {
  createEqualsFilter, createFilterGroup, createNotEqualsFilter, FilterGroup
} from '@edenlabllc/sdk/db/filters';

export default class ActivityPage extends BasePage {
  public constructor() {
    super('Activity');
  }

  private $Type?: LookupValue;
  private $Contact?: LookupValue;
  private $Lead?: LookupValue & {
    BtcCampaniyaSubtype?: LookupValue
    BtcCampaniyaType?: LookupValue
  };
  private $Account?: LookupValue;
  private $ActivityCategory?: LookupValue;
  private $Owner?: LookupValue;
  private $Title?: string;
  private $BtcDatetimeNextRing?: Date | null;
  private $BtcNextCallTime?: Date | null;
  private $ActivityCount: Number;
  private $BtcResultType?: LookupValue;
  private $BtcCallResult?: LookupValue | null;
  private $BtcMcferCampaign?: LookupValue & {
    BtcCampaniaType?: LookupValue
    BtcCampaniaType2?: LookupValue
  };
  private validType: boolean;
  private validDate: boolean;

  private openActivitySection: () => void;

  public override attributes: Attributes = {
    Owner: {
      dependencies: [
        {
          columns: ['Owner'],
          methodName: 'onOwnerChanged'
        }
      ]
    },
    Lead: {
      lookupListConfig: {
        columns: [
          'BtcLeadCampaign.BtcCampaniaLifeTime',
          'LeadType',
          'BtcCampaniyaSubtype',
          'BtcCampaniyaType'
        ]
      },
      dependencies: [
        {
          columns: ['Lead'],
          methodName: 'onLeadChanged'
        }
      ]
    },
    BtcResultType: {
      dependencies: [
        {
          columns: ['BtcResultType'],
          methodName: 'onBtcResultTypeChanged'
        }
      ],
      lookupListConfig: {
        filter: this.getBtcResultTypeFilters
      }
    },
    BtcCallResult: {
      lookupListConfig: {
        filter: this.getBtcCallResultFilters
      }
    },
    BtcMcferCampaign: {
      lookupListConfig: {
        columns: [
          'BtcCampaniaType',
          'BtcCampaniaType2'
        ]
      }
    },
    BtcNextCallTime: {
      dependencies: [
        {
          columns: [
            'BtcNextCallTime',
            'BtcDatetimeNextRing'
          ],
          methodName: 'onBtcNextCallTimeChanged'
        }
      ]
    }
  };

  protected override messages: Messages = {
    ReloadActivityAfterCallInfoInitialize: {
      mode: 'broadcast',
      direction: 'subscribe'
    }
  };

  /**
   * @inheritDoc BasePageV2#onEntityInitialized
   * @override
   */
  public onEntityInitialized(): void {
    this.callBase(arguments);
    this.setActivityCount();
    this.setBtcCallResultRequired();
    this.setBtcResultTypeRequired();
  }

  /**
   * @inheritdoc BasePageV2#subscribeSandboxEvents
   * @overridden
   */
  public subscribeSandboxEvents(): void {
    this.callBase(arguments);
    this.sandbox.subscribe('ReloadActivityAfterCallInfoInitialize', this.reloadActivityAfterCallInfoInitialize, this);
  }

  /**
   * @inheritdoc ActivityPageV2#onActivityCategoryChange
   * @overridden
   */
  public onActivityCategoryChange(): void {
    this.setBtcCallResultRequired();
    this.setBtcResultTypeRequired();
  }

  public getIsCaseVisible(): boolean {
    return this.$Type?.value === constants.ACTIVITIES.TYPES.CALL;
  }

  public getCreateLeadButtonCaption(): string {
    return this.getLocalizedString('CreateLeadButtonCaption');
  }

  public async onCreateLeadButtonClick(): Promise<void> {
    if (this.$Lead) {
      const message = lcz('activity.lead_already_created')!;
      const dialog = useDialog();
      await dialog.showInfoDialog(message);
      return;
    }
    if (this.get<boolean>('ShowSaveButton')) {
      this.save({
        isSilent: true,
        callback: this.createLead,
        scope: this
      });
    } else {
      await this.createLead();
    }
  }

  public async createLead(): Promise<void> {
    const response = await post(`api/activities/${this.$Id}/leads`);
    if (response.success && response.data.id) {
      this.reloadEntity();
      await openCardInChain({
        sandbox: this.sandbox,
        entitySchemaName: 'Lead',
        operation: 'edit',
        primaryColumnValue: response.data.id
      });
    }
  }

  public getIsCreateLeadButtonVisible(): boolean {
    return !this.isNewMode() && this.$Type?.value === constants.ACTIVITIES.TYPES.CALL;
  }

  public async onSearchContactButtonClick(): Promise<void> {
    const request = useRequest();
    await this.populateContactSearchDefaultValues();
    await request({
      type: 'crt.OpenLookupPageRequest',
      schemaName: 'EdlContactSearch_MiniPage',
      $context: this,
      entitySchemaName: 'Contact',
      features: {
        create: {
          enabled: true
        }
      },
      afterClosed: this.searchContactAfterClosedCallback.bind(this)
    } as any);
  }

  public searchContactAfterClosedCallback(selectedItem: LookupValue): void {
    this.$Contact = selectedItem;
    this.setAccountFromContact(selectedItem.value);
  }

  public async setAccountFromContact(contactId: Guid): Promise<void> {
    const query = useQuery(GetContactAccountDocument);
    const activity = await query({ id: contactId });
    const account = activity.contact?.[0]?.account;
    if (account) {
      this.$Account = {
        value: account.id,
        displayValue: account.name!
      };
    } else {
      this.$Account = undefined;
    }
  }

  public async populateContactSearchDefaultValues(): Promise<void> {
    const defaultValues = [
      {
        attributeName: 'MobilePhoneAttribute',
        value: await this.fetchActivityCallerCallNumber()
      }
    ];
    window.localStorage.setItem('ContactSearchMiniPage_DefaultValues', JSON.stringify(defaultValues));
  }

  public async fetchActivityCallerCallNumber(): Promise<string | null | undefined> {
    const query = useQuery(GetActivityCallDataDocument);
    const call = (await query({
      activityId: this.$Id
    })).call?.[0];
    return call?.caller_id;
  }

  public async fetchActivityCallCenterNumber(): Promise<string | null | undefined> {
    const query = useQuery(GetActivityCallDataDocument);
    const call = (await query({
      activityId: this.$Id
    })).call?.[0];
    return call?.edl_call_center_number;
  }

  public getIsSearchContactButtonVisible(): boolean {
    return this.$Type?.value === constants.ACTIVITIES.TYPES.CALL;
  }

  public async reloadActivityAfterCallInfoInitialize(activityId: Guid): Promise<void> {
    if (this.$Id !== activityId) {
      return;
    }
    const query = useQuery(GetActivityClientDataDocument);
    const activity = await query({ id: this.$Id });
    const contact = activity.activity?.[0]?.contact;
    if (contact) {
      this.$Contact = {
        value: contact.id,
        displayValue: contact.name!
      };
      const callCenterNumber = await this.fetchActivityCallCenterNumber();
      this.$Title = formatString(
        lcz('activity.incoming_call_activity_title_template')!,
        callCenterNumber,
        contact.name!);
    }

    const account = activity.activity?.[0]?.account;
    if (account) {
      this.$Account = {
        value: account.id,
        displayValue: account.name!
      };
    }
  }

  public setBtcResultTypeRequired(): void {
    const required =
        !!this.$Lead &&
        !!this.$Owner &&
        (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL ||
            this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL2);
    this.set('IsBtcResultTypeRequired', required);
  }

  public setBtcCallResultRequired(): void {
    const required =
        !!this.$Lead &&
        !!this.$Owner &&
        (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL ||
            this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL2);
    this.set('IsBtcCallResultRequired', required);
  }

  public onOwnerChanged(): void {
    this.setBtcCallResultRequired();
    this.setBtcResultTypeRequired();
  }

  public onLeadChanged(): void {
    this.setBtcCallResultRequired();
    this.setBtcResultTypeRequired();
  }

  public onSaveButtonClick(): void {
    this.save({
      isSilent: true,
      callback: this.saveButtonCallback,
      scope: this
    });
  }

  public saveButtonCallback(): void {
    if (this.$ActivityCategory && [
      constants.ACTIVITIES.CATEGORIES.CALL,
      constants.ACTIVITIES.CATEGORIES.CALL2
    ].includes(this.$ActivityCategory.value)) {
      this.openActivitySection();
    }
  }

  public async setActivityCount(): Promise<void> {
    const id = this.$Id;
    const nextCallDate = this.$BtcDatetimeNextRing?.toJSON();
    const ownerId = this.$Owner?.value;

    if (id && nextCallDate && ownerId) {
      const response = await get<Number>('api/activities/calls/recalls', {
        ownerId,
        nextCallDate
      });
      this.$ActivityCount = response.success ? response.data : 0;
    }
  }

  public getBtcResultTypeFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    if (this.$Lead?.BtcCampaniyaSubtype) {
      filterGroup.addItem(this.getBtcResultTypeCampaignSubtypesFilters());
    } else if (this.$Lead?.BtcCampaniyaType) {
      filterGroup.addItem(this.getBtcResultTypeCampaignTypesFilters());
    }
    if (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL2) {
      filterGroup.addItem(this.getResultTypeCallFilters());
    }
    if (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL_PAYMENT) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultTypeForPaymentVerCall:BtcResultType].BtcActivityCategory',
        constants.ACTIVITIES.CATEGORIES.CALL_PAYMENT));
    }

    filterGroup.addItem(createEqualsFilter('BtcOnlySystem', false));

    return filterGroup;
  }

  public getBtcResultTypeCampaignSubtypesFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    filterGroup.addItem(createEqualsFilter(
      '[BtcCallResultByResultAndSubtype:BtcResultType].BtcCampaniaType',
      this.$Lead?.BtcCampaniyaSubtype?.value));
    if (this.$BtcMcferCampaign?.value === constants.MCFER_CAMPAIGNS.RECEIVABLES_ZERO) {
      filterGroup.addItem(createNotEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcResultType].Id',
        constants.RESULT_TYPES.WRITE_OFF));
    }

    return filterGroup;
  }

  public getBtcResultTypeCampaignTypesFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    filterGroup.addItem(createEqualsFilter(
      '[BtcCallResultByResultAndSubtype:BtcResultType].BtcCampaniaMainType',
      this.$Lead?.BtcCampaniyaType?.value));
    if (this.$BtcMcferCampaign?.value === constants.MCFER_CAMPAIGNS.RECEIVABLES_ZERO) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcResultType].Id',
        constants.RESULT_TYPES.WRITE_OFF));
    }

    return filterGroup;
  }

  public getResultTypeCallFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    if (this.$BtcMcferCampaign?.BtcCampaniaType2) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcResultType].BtcCampaniaType',
        this.$BtcMcferCampaign?.BtcCampaniaType2?.value));
    }
    if (this.$BtcMcferCampaign?.BtcCampaniaType) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcResultType].BtcCampaniaMainType',
        this.$BtcMcferCampaign?.BtcCampaniaType?.value));
    }

    return filterGroup;
  }

  public getBtcCallResultFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    if (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL) {
      filterGroup.addItem(this.getCallResultCallFilters(
        this.$Lead?.BtcCampaniyaType, this.$Lead?.BtcCampaniyaSubtype));
    }
    if (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL2) {
      filterGroup.addItem(this.getCallResultCallFilters(
        this.$BtcMcferCampaign?.BtcCampaniaType, this.$BtcMcferCampaign?.BtcCampaniaType2));
    }
    if (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL_PAYMENT) {
      filterGroup.addItem(this.getCallResultCallPaymentFilters());
    }

    return filterGroup;
  }

  public getCallResultCallFilters(campaignType?: LookupValue, campaignSubtype?: LookupValue): FilterGroup {
    const filterGroup = createFilterGroup();
    if (this.$BtcResultType) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcCallResult].BtcResultType',
        this.$BtcResultType?.value));
    }
    if (campaignType) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcCallResult].BtcCampaniaMainType',
        campaignType?.value));
    }
    if (campaignSubtype) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultAndSubtype:BtcCallResult].BtcCampaniaType',
        campaignSubtype?.value));
    }

    return filterGroup;
  }

  public getCallResultCallPaymentFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    if (this.$BtcResultType) {
      filterGroup.addItem(createEqualsFilter(
        '[BtcCallResultByResultTypeForPaymentVerCall:BtcCallResult].BtcResultType',
        this.$BtcResultType?.value));
    }
    filterGroup.addItem(createEqualsFilter(
      '[BtcCallResultByResultTypeForPaymentVerCall:BtcCallResult].BtcActivityCategory',
      constants.ACTIVITIES.CATEGORIES.CALL_PAYMENT));

    return filterGroup;
  }

  public async onBtcResultTypeChanged(): Promise<void> {
    this.$BtcCallResult = null;

    if (this.$BtcResultType?.value === constants.RESULT_TYPES.DID_NOT_GET_CALL ||
      this.$BtcResultType?.value === constants.RESULT_TYPES.TRANSFER) {
      await this.validateRecallThreshold();
    }
  }

  public async onBtcNextCallTimeChanged(): Promise<void> {
    this.updateDetail({ detail: 'BtcPlannedActivitiesDetail' });
    await this.setActivityCount();

    if (this.$ActivityCategory?.value === constants.ACTIVITIES.CATEGORIES.CALL) {
      await this.validateRecallNextDateTime();
    }
  }

  public async validateRecallThreshold(): Promise<void> {
    const mask = useMask();
    await mask.showMask();
    const response = await post(`api/activities/${this.$Id}/calls/recalls/threshold`, {
      recordId: this.$Id,
      callResultTypeId: this.$BtcResultType?.value,
      noCall: this.$BtcResultType?.value === constants.RESULT_TYPES.DID_NOT_GET_CALL
    });
    await mask.hideMask();
    this.validType = response.success;
    if (!response.success) {
      const dialog = useDialog();
      await dialog.showInfoDialog(response.data.detail ?? response.data.title);
    }
  }

  public async validateRecallNextDateTime(): Promise<void> {
    if (!this.$BtcNextCallTime || !this.$BtcDatetimeNextRing) {
      return;
    }

    const newDateTime = new Date(this.$BtcDatetimeNextRing);
    newDateTime.setHours(this.$BtcNextCallTime.getHours(), this.$BtcNextCallTime.getMinutes());

    const mask = useMask();
    await mask.showMask();
    const response = await post(`api/activities/${this.$Id}/calls/recalls/date-time`, {
      newDateTime: newDateTime
    });
    await mask.hideMask();
    this.validDate = response.success;
    if (!response.success) {
      const dialog = useDialog();
      await dialog.showInfoDialog(response.data.detail ?? response.data.title);
    }
  }

  public override diff: Array<View> = [
    {
      operation: 'merge',
      name: 'SaveButton',
      values: {
        click: { bindTo: 'onSaveButtonClick' }
      }
    },
    {
      operation: 'insert',
      name: 'Case',
      propertyName: 'items',
      parentName: 'GeneralInfoTabGridLayouta28e5284',
      values: {
        layout: {
          colSpan: 12,
          column: 0,
          row: 1
        },
        visible: { bindTo: 'getIsCaseVisible' }
      }
    },
    {
      operation: 'merge',
      name: 'Contact',
      values: {
        layout: {
          colSpan: 10,
          column: 12,
          row: 1
        }
      }
    },
    {
      operation: 'insert',
      name: 'SearchContactButton',
      values: {
        itemType: ViewItemType.BUTTON,
        caption: { bindTo: 'Resources.Strings.SearchContactButtonCaption' },
        style: 'green',
        click: {
          bindTo: 'onSearchContactButtonClick'
        },
        visible: { bindTo: 'getIsSearchContactButtonVisible' },
        layout: {
          colSpan: 2,
          column: 22,
          row: 1
        }
      },
      parentName: 'GeneralInfoTabGridLayouta28e5284',
      propertyName: 'items'
    },
    {
      operation: 'insert',
      name: 'CreateLeadButton',
      values: {
        itemType: ViewItemType.BUTTON,
        caption: { bindTo: 'getCreateLeadButtonCaption' },
        style: 'green',
        click: {
          bindTo: 'onCreateLeadButtonClick'
        },
        visible: { bindTo: 'getIsCreateLeadButtonVisible' },
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 3
        }
      },
      parentName: 'ResultControlBlock',
      propertyName: 'items'
    }
  ];

  protected override businessRules: Record<string, Record<string, BusinessRule>> = {
    Contact: {
      FiltrationContactByAccount: {
        ruleType: BusinessRuleType.DISABLED
      }
    },
    Case: {
      EnabledByType: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.ENABLED,
        logical: LogicalOperatorType.Or,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'Type'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.TYPES.CALL
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'BtcMcferCampaign'
            },
            comparisonType: ComparisonType.Is_null
          }
        ]
      }
    },
    BtcResultType: {
      VisibleByCategory: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.VISIBLE,
        logical: LogicalOperatorType.Or,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL2
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL_PAYMENT
            }
          }
        ]
      },
      Required: getRequiredByConstantRule('IsBtcResultTypeRequired', true)
    },
    BtcCallResult: {
      VisibleByCategory: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.VISIBLE,
        logical: LogicalOperatorType.Or,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL2
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL_PAYMENT
            }
          }
        ]
      },
      Required: getRequiredByConstantRule('IsBtcCallResultRequired', true)
    },
    StartDate: {
      VisibleByCategory: {
        ruleType: BusinessRuleType.BINDPARAMETER,
        property: BusinessRuleProperty.VISIBLE,
        logical: LogicalOperatorType.Or,
        conditions: [
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL
            }
          },
          {
            leftExpression: {
              type: BusinessRuleValueType.ATTRIBUTE,
              attribute: 'ActivityCategory'
            },
            comparisonType: ComparisonType.Equal,
            rightExpression: {
              type: BusinessRuleValueType.CONSTANT,
              value: constants.ACTIVITIES.CATEGORIES.CALL2
            }
          }
        ]
      }
    }
  };
}

import {
  Attributes,
  BasePage,
  BusinessRule,
  Details,
  getDisabledAlwaysRule,
  Messages,
  openCardInWindow,
  View,
  ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import { post } from '@edenlabllc/sdk/http';
import {
  EMPTY_GUID, Guid, LogicalOperatorType, LookupValue
} from '@creatio-devkit/common';
import { useQuery } from '@edenlabllc/sdk/hooks';
import { GetLeadClientDataDocument, GetLeadCallDataDocument } from '../../../types';
import { formatString } from 'typescript-string-operations';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import {
  createEqualsFilter, createFilterGroup, FilterGroup
} from '@edenlabllc/sdk/db/filters';

export default class LeadPage extends BasePage {
  public constructor() {
    super('Lead');
  }

  private $QualifiedContact?: LookupValue & {
    MobilePhone?: string
    EdlIsMobilePhoneVerified?: boolean
  };
  private $QualifiedAccount?: LookupValue;
  private $LeadName?: string;

  protected override messages: Messages = {
    ReloadLeadAfterCallInfoInitialize: {
      mode: 'broadcast',
      direction: 'subscribe'
    },
    GetContactVerifiedPhone: {
      mode: 'ptp',
      direction: 'subscribe'
    }
  };

  public override attributes: Attributes = {
    QualifiedContact: {
      lookupListConfig: {
        columns: ['MobilePhone', 'EdlIsMobilePhoneVerified']
      }
    }
  };

  public override details?: Details = {
    ActivityDetailV2: {
      schemaName: 'ActivityDetailV2',
      entitySchemaName: 'Activity',
      filter: {
        detailColumn: 'Lead',
        masterColumn: 'Id'
      },
      filterMethod: 'getActivityDetailFilter'
    },
    ContactCommunication: {
      schemaName: 'ContactCommunicationDetail',
      filter: {
        masterColumn: 'QualifiedContact',
        detailColumn: 'Contact'
      },
      filterMethod: 'getContactCommunicationFilter'
    }
  };

  public override diff: Array<View> = [
    {
      operation: 'insert',
      name: 'CreateOrderButton',
      values: {
        itemType: ViewItemType.BUTTON,
        caption: { bindTo: 'getCreateOrderButtonCaption' },
        style: 'green',
        click: {
          bindTo: 'onCreateOrderButtonClick'
        },
        enabled: { bindTo: 'getIsCreateOrderButtonEnabled' }
      },
      parentName: 'LeftContainer',
      propertyName: 'items',
      index: 9
    },
    //#region ProfileContainer

    {
      operation: 'insert',
      name: 'CreatedOn',
      values: {
        layout: {
          colSpan: 24,
          column: 0,
          row: 4
        },
        enabled: false
      },
      parentName: 'ProfileContainer',
      propertyName: 'items'
    },

    //#endregion

    //#region GeneralInfoTabGridLayoutd604048a

    {
      operation: 'insert',
      name: 'BtcProductCoefficient',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 9
        },
        enabled: false,
        visible: { bindTo: 'isAnalystOrSysAdmin' }
      },
      parentName: 'GeneralInfoTabGridLayoutd604048a',
      propertyName: 'items'
    },
    {
      operation: 'insert',
      name: 'BtcEventCoefficient',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 0,
          row: 10
        },
        enabled: false,
        visible: { bindTo: 'isAnalystOrSysAdmin' }
      },
      parentName: 'GeneralInfoTabGridLayoutd604048a',
      propertyName: 'items'
    },
    {
      operation: 'insert',
      name: 'BtcJobCoefficient',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 10
        },
        enabled: false,
        visible: { bindTo: 'isAnalystOrSysAdmin' }
      },
      parentName: 'GeneralInfoTabGridLayoutd604048a',
      propertyName: 'items'
    },
    {
      operation: 'insert',
      parentName: 'GeneralInfoTab',
      propertyName: 'items',
      name: 'ContactCommunication',
      values: {
        itemType: ViewItemType.DETAIL,
        visible: {
          bindTo: 'QualifiedContact',
          bindConfig: {
            converter: 'isNotEmpty'
          }
        }
      },
      index: 2
    },

    //#endregion

    //#region HistoryTab

    {
      operation: 'insert',
      name: 'ActivityDetailV2',
      values: {
        itemType: 2,
        markerValue: 'added-detail'
      },
      parentName: 'HistoryTab',
      propertyName: 'items',
      index: 2
    }

    //#endregion
  ];

  protected override businessRules: Record<string, Record<string, BusinessRule>> = {
    BtcMainProductCode: { DisabledAlways: getDisabledAlwaysRule() },
    BtcLeadCampaign: { DisabledAlways: getDisabledAlwaysRule() },
    Contact: { DisabledAlways: getDisabledAlwaysRule() },
    Account: { DisabledAlways: getDisabledAlwaysRule() },
    MobilePhone: { DisabledAlways: getDisabledAlwaysRule() },
    UtmCampaignStr: { DisabledAlways: getDisabledAlwaysRule() },
    UtmMediumStr: { DisabledAlways: getDisabledAlwaysRule() },
    UtmSourceStr: { DisabledAlways: getDisabledAlwaysRule() },
    UtmContentStr: { DisabledAlways: getDisabledAlwaysRule() },
    UtmTermStr: { DisabledAlways: getDisabledAlwaysRule() },
    LeadMedium: { DisabledAlways: getDisabledAlwaysRule() },
    Event: { DisabledAlways: getDisabledAlwaysRule() },
    LeadSource: { DisabledAlways: getDisabledAlwaysRule() },
    Owner: { DisabledAlways: getDisabledAlwaysRule() },
    BtcProductServiceLook: { DisabledAlways: getDisabledAlwaysRule() },
    BtcProductService: { DisabledAlways: getDisabledAlwaysRule() },
    Job: { DisabledAlways: getDisabledAlwaysRule() },
    LeadType: { DisabledAlways: getDisabledAlwaysRule() }
  };

  /**
   * @inheritdoc BasePageV2#subscribeSandboxEvents
   * @overridden
   */
  public subscribeSandboxEvents(): void {
    this.callBase(arguments);
    this.sandbox.subscribe(
      'ReloadLeadAfterCallInfoInitialize',
      this.reloadLeadAfterCallInfoInitialize,
      this);
    const communicationDetailId = this.getDetailId('ContactCommunication');
    this.sandbox.subscribe('GetContactVerifiedPhone', () => ({
      MobilePhone: this.$QualifiedContact?.MobilePhone,
      EdlIsMobilePhoneVerified: this.$QualifiedContact?.EdlIsMobilePhoneVerified
    }), this, [communicationDetailId]);
  }

  /**
   * @inheritdoc LeadPageV2#onQualifiedContactChanged
   * @overridden
   */
  public onQualifiedContactChanged(callback, scope): void {
    this.callBase([
      function(): void {
        this.updateDetail({ detail: 'ContactCommunication' });
        callback.call(scope || this);
      }, this
    ]);
  }

  /**
   * @inheritdoc LeadPageV2#getDuplicateDetail
   * @overridden
   */
  public getDuplicateDetail(): Array<string> {
    const list = this.callBase(arguments) as Array<string>;
    list.push('ContactCommunication');
    return list;
  }

  public isAnalystOrSysAdmin(): boolean {
    return CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.ANALYST
    ].includes(x));
  }

  public getCreateOrderButtonCaption(): string {
    const caption = this.getLocalizedString('CreateOrderButtonCaption');
    this.publishPropertyValueToSection('getCreateOrderButtonCaption', caption);
    return caption;
  }

  public async onCreateOrderButtonClick(): Promise<void> {
    const response = await post(`api/leads/${this.$Id}/orders`);
    if (response.success && response.data.id) {
      await openCardInWindow({
        entitySchema: 'Order',
        operation: 'edit',
        primaryColumnValue: response.data.id
      });
    }
  }

  public getIsCreateOrderButtonEnabled(): boolean {
    const isEnabled = !this.isNewMode();
    this.publishPropertyValueToSection('getIsCreateOrderButtonEnabled', isEnabled);
    return isEnabled;
  }

  public async fetchLeadCallCenterNumber(): Promise<string | null | undefined> {
    const query = useQuery(GetLeadCallDataDocument);
    const call = (await query({
      leadId: this.$Id
    })).call?.[0];
    return call?.edl_call_center_number;
  }

  public async reloadLeadAfterCallInfoInitialize(leadId: Guid): Promise<void> {
    if (this.$Id !== leadId) {
      return;
    }
    const query = useQuery(GetLeadClientDataDocument);
    const result = await query({ id: this.$Id });
    const contact = result.lead?.[0]?.qualified_contact;
    if (contact) {
      this.$QualifiedContact = {
        value: contact.id,
        displayValue: contact.name!
      };
      const callCenterNumber = await this.fetchLeadCallCenterNumber();
      this.$LeadName = formatString(lcz(
        'activity.lead_from_incoming_call_name_mask')!,
      callCenterNumber, contact.name!);
    }

    const account = result.lead?.[0]?.qualified_account;
    if (account) {
      this.$QualifiedAccount = {
        value: account.id,
        displayValue: account.name!
      };
    }
  }

  public getActivityDetailFilter(): FilterGroup {
    const filters = createFilterGroup(LogicalOperatorType.Or);
    filters.addItem(createEqualsFilter('Lead', this.$Id));
    filters.addItem(createEqualsFilter('Contact', this.$QualifiedContact?.value));
    return filters;
  }

  public getContactCommunicationFilter(): FilterGroup {
    const filters = createFilterGroup();
    filters.addItem(createEqualsFilter('Contact', this.$QualifiedContact?.value ?? EMPTY_GUID));
    return filters;
  }
}

import {
  Attributes,
  BasePage,
  BusinessRule,
  getDisabledAlwaysRule,
  Details,
  Messages,
  openCardInChain,
  View, ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import {
  Guid, LookupValue
} from '@creatio-devkit/common';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import {
  createEqualsFilter, createFilterGroup, FilterGroup
} from '@edenlabllc/sdk/db/filters';

export default class OrderPage extends BasePage {
  public constructor() {
    super('Order');
  }

  private $SourceOrder: string;
  private $BtcOrderStage?: LookupValue;
  private $Account?: LookupValue;
  private $BtcPaymentMethod?: LookupValue;
  private $BtcClientDetails?: LookupValue | null;
  private $BtcOurDetails?: LookupValue | null;
  private $Contact?: LookupValue & {
    Account?: LookupValue
  };

  protected override attributes: Attributes = {
    BtcOurDetails: {
      lookupListConfig: {
        filter: this.getBtcOurDetailsFilters
      }
    },
    BtcOrganization: {
      dependencies: [
        {
          columns: ['BtcOrganization'],
          methodName: 'onBtcOrganizationChanged'
        }
      ]
    },
    ContactChange: {
      dependencies: [
        {
          columns: ['Contact'],
          methodName: 'setAccount'
        }
      ]
    },
    AccountChange: {
      dependencies: [
        {
          columns: ['Account'],
          methodName: 'onAccountChanged'
        }
      ]
    }
  };

  protected override messages: Messages = {
    OpenPrescriptPage: {
      mode: 'broadcast',
      direction: 'subscribe'
    },
    ReloadOrderDocumentLinkDetailMessage: {
      mode: 'broadcast',
      direction: 'subscribe'
    }
  };

  /**
   * @inheritdoc BasePageV2#subscribeSandboxEvents
   * @overridden
   */
  public subscribeSandboxEvents(): void {
    this.callBase(arguments);
    this.sandbox.subscribe('OpenPrescriptPage', this.openPrescriptPage, this);
    this.sandbox.subscribe('ReloadOrderDocumentLinkDetailMessage', this.reloadDocumentLinkDetail, this);
  }

  public onBtcOrganizationChanged(): void {
    const stages = [
      constants.ORDER.STAGE.NEW,
      constants.ORDER.STAGE.WAITING_FOR_PAYMENT,
      constants.ORDER.STAGE.INVOICE_SENT
    ];

    if (this.$BtcOrderStage && stages.includes(this.$BtcOrderStage.value)) {
      this.$BtcOurDetails = null;
    }
  }

  public getIsSourceOrderVisible(): boolean {
    return !!this.$SourceOrder;
  }

  public async openPrescriptPage(configJson: { userId: Guid, prescriptId: Guid }): Promise<void> {
    if (configJson.userId === CURRENT_USER.value) {
      await openCardInChain({
        sandbox: this.sandbox,
        entitySchemaName: 'BtcPrescript',
        operation: 'edit',
        primaryColumnValue: configJson.prescriptId
      });
    }
  }

  public getBtcOurDetailsFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    filterGroup.addItem(createEqualsFilter('EdlIsMain', true));
    return filterGroup;
  }

  public getIsFinalStage(): boolean {
    const stages = [
      constants.ORDER.STAGE.PAID,
      constants.ORDER.STAGE.CANCELLED
    ];

    return !!this.$BtcOrderStage && stages.includes(this.$BtcOrderStage.value);
  }

  public isOwnerEnabled(): boolean {
    if (this.isSalesDepartmentSellerRole()) {
      return false;
    }

    if (CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR) &&
      this.getIsFinalStage()) {
      return true;
    }

    const saleRoles = [
      constants.SYS_ADMIN_UNIT.HEAD_OF_SALES_DEPARTMENT,
      constants.SYS_ADMIN_UNIT.GROUP_LEADER_OF_SALES_DEPARTMENT
    ];

    return CURRENT_USER.roles.some(x => saleRoles.includes(x));
  }

  public isContactEnabled(): boolean {
    if (this.getIsFinalStage() && this.isSalesDepartmentSellerRole()) {
      return false;
    }

    const roles = [
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT,
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR
    ];

    if (this.getIsFinalStage()) {
      return CURRENT_USER.roles.some(x => roles.includes(x));
    }
    return true;
  }

  public isAccountEnabled(): boolean {
    if (this.getIsFinalStage() && this.isSalesDepartmentSellerRole()) {
      return false;
    }

    const roles = [
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT,
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR
    ];

    if (this.getIsFinalStage()) {
      return CURRENT_USER.roles.some(x => roles.includes(x));
    }
    return true;
  }

  public getIsNotFinalStage(): boolean {
    return !this.getIsFinalStage();
  }

  public getIsPreparePaidDocumentsButtonVisible(): boolean {
    const isVisible = !this.isNewMode() && (!this.getIsFinalStage() || CURRENT_USER.hasRoles([
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
    ]));
    this.publishPropertyValueToSection('getIsPreparePaidDocumentsButtonVisible', isVisible);
    return isVisible;
  }

  public isSalesDepartmentSellerRole(): boolean {
    return CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER);
  }

  public getIsNotSalesDepartmentSellerRole(): boolean {
    return !this.isSalesDepartmentSellerRole();
  }

  public getIsNotFinalStageWithRole(): boolean {
    if (this.getIsFinalStage() && this.isSalesDepartmentSellerRole()) {
      return false;
    }

    return this.getIsNotFinalStage();
  }

  public getisStatusGLVisible(): boolean {
    return !!this.$BtcPaymentMethod &&
      this.$BtcPaymentMethod.value === constants.ORDER.PAYMENT.METHOD.GUARANTEE_LETTER;
  }

  public isBtcLeadEnabled(): boolean {
    if (this.isSalesDepartmentSellerRole()) {
      return false;
    }

    return this.getIsNotFinalStage();
  }

  public isDateFromEnabled(): boolean {
    if (this.isSalesDepartmentSellerRole()) {
      return false;
    }

    return this.getIsNotFinalStage();
  }

  public setAccount(): void {
    this.$Account = this.$Contact?.Account;
  }

  public reloadDocumentLinkDetail(data: { orderId: Guid }): void {
    if (data.orderId === this.$Id) {
      this.updateDetail({ detail: 'DocumentLinkDetail' });
    }
  }

  public onAccountChanged(): void {
    if (!this.$Account) {
      this.$BtcClientDetails = null;
    }
  }

  protected override details: Details = {
    InvoiceInOrderDetail: {
      schemaName: 'EdlInvoiceInOrderDetail',
      filter: {
        masterColumn: 'Id',
        detailColumn: 'Order'
      }
    },
    DocumentLinkDetail: {
      schemaName: 'EdlDocumentLinkDetail',
      filter: {
        masterColumn: 'Id',
        detailColumn: 'Document.Order'
      }
    }
  };

  protected override diff: Array<View> = [
    {
      operation: 'merge',
      name: 'Owner',
      values: {
        enabled: { bindTo: 'isOwnerEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'Contact',
      values: {
        enabled: { bindTo: 'isContactEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'Account',
      values: {
        enabled: { bindTo: 'isAccountEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcContractDate',
      values: {
        enabled: { bindTo: 'getIsNotFinalStage' }
      }
    },
    {
      operation: 'merge',
      name: 'PaymentStatus',
      values: {
        enabled: { bindTo: 'getIsNotSalesDepartmentSellerRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcLead',
      values: {
        enabled: { bindTo: 'isBtcLeadEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcOurDetails',
      values: {
        enabled: { bindTo: 'getIsNotFinalStageWithRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcPlanDate',
      values: {
        enabled: { bindTo: 'getIsNotFinalStage' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcPaymentMethod',
      values: {
        enabled: { bindTo: 'getIsNotFinalStageWithRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcDateFrom',
      values: {
        enabled: { bindTo: 'isDateFromEnabled' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcOrganization',
      values: {
        enabled: { bindTo: 'getIsNotFinalStageWithRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcContactEmailLook',
      values: {
        enabled: { bindTo: 'getIsNotFinalStageWithRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcPaymentMethodChange',
      values: {
        enabled: { bindTo: 'getIsNotFinalStage' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcPaymentMethodChangeDate',
      values: {
        enabled: { bindTo: 'getIsNotFinalStage' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcDateOfApproval',
      values: {
        enabled: { bindTo: 'getIsNotSalesDepartmentSellerRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcPrescript',
      values: {
        enabled: { bindTo: 'getIsNotSalesDepartmentSellerRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcDateGaranty',
      values: {
        enabled: { bindTo: 'getIsNotFinalStageWithRole' }
      }
    },
    {
      operation: 'merge',
      name: 'BtcContractDate',
      values: {
        enabled: { bindTo: 'getIsNotFinalStageWithRole' }
      }
    },
    {
      operation: 'merge',
      name: 'PreparePaidDocumentsButton',
      values: {
        visible: { bindTo: 'getIsPreparePaidDocumentsButtonVisible' }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'BtcPaymentDate',
      values: {
        layout: {
          colSpan: 6,
          column: 18,
          row: 1
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'SourceOrder',
      values: {
        layout: {
          colSpan: 10,
          column: 0,
          row: 5
        },
        visible: {
          bindTo: 'getIsSourceOrderVisible'
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'BtcStatusGL',
      values: {
        layout: {
          colSpan: 10,
          column: 0,
          row: 6
        },
        enabled: false,
        visible: {
          bindTo: 'getisStatusGLVisible'
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'BtcStatusAgreement',
      values: {
        layout: {
          colSpan: 10,
          column: 0,
          row: 7
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'BtcDatePaymentOfParts1',
      values: {
        layout: {
          colSpan: 10,
          column: 0,
          row: 8
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'BtcDatePaymentOfParts2',
      values: {
        layout: {
          colSpan: 10,
          column: 0,
          row: 9
        }
      }
    },
    {
      operation: 'insert',
      parentName: 'Header',
      propertyName: 'items',
      name: 'BtcDatePaymentOfParts3',
      values: {
        layout: {
          colSpan: 10,
          column: 0,
          row: 10
        }
      }
    },

    //#region OrderHistoryTab

    {
      operation: 'insert',
      name: 'InvoiceInOrderDetail',
      values: {
        itemType: ViewItemType.DETAIL
      },
      parentName: 'OrderHistoryTab',
      propertyName: 'items',
      index: 0
    },
    {
      operation: 'insert',
      name: 'DocumentLinkDetail',
      values: {
        itemType: ViewItemType.DETAIL
      },
      parentName: 'OrderHistoryTab',
      propertyName: 'items'
    }

    //#endregion
  ];

  protected override businessRules: Record<string, Record<string, BusinessRule>> = {
    BtcStatusAgreement: { DisabledRule: getDisabledAlwaysRule() },
    SourceOrder: { DisabledRule: getDisabledAlwaysRule() },
    PaymentStatus: { DisabledRule: getDisabledAlwaysRule() },
    BtcPaymentDate: { DisabledRule: getDisabledAlwaysRule() }
  };
}

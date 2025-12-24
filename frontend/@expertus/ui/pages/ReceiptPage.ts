import {
  Attributes, BasePage, Details, View
} from '@edenlabllc/sdk/ui/7x';
import {
  createEqualsFilter, createFilterGroup, createIsNullFilter, createNotEqualsFilter, FilterGroup
} from '@edenlabllc/sdk/db/filters';
import { LookupValue } from '@creatio-devkit/common';
import { constants } from '../../db/consts';

export default class ReceiptPage extends BasePage {
  private $BtcAccount?: LookupValue;
  private $BtcContact?: LookupValue;
  private $BtcSupplier?: LookupValue;
  private $BtcOperationType?: LookupValue;

  public constructor() {
    super('BtcReceipt');
  }

  public override attributes: Attributes = {
    BtcAccount: {
      dependencies: [
        {
          columns: ['BtcAccount'],
          methodName: 'reloadOrderDetail'
        }
      ]
    },
    BtcContact: {
      dependencies: [
        {
          columns: ['BtcContact'],
          methodName: 'reloadOrderDetail'
        }
      ]
    },
    BtcSupplier: {
      dependencies: [
        {
          columns: ['BtcSupplier'],
          methodName: 'reloadOrderDetail'
        }
      ]
    },
    BtcOrder: {
      lookupListConfig: {
        filter: this.getBtcOrderFilters
      }
    }
  };

  public override details: Details = {
    OrderDetailV2: {
      schemaName: 'OrderDetailV2',
      entitySchemaName: 'Order',
      filterMethod: 'getOrderDetailFilter'
    }
  };

  public override diff: Array<View> = [
    {
      operation: 'insert',
      name: 'OrderDetailV2',
      values: {
        itemType: 2,
        markerValue: 'added-detail'
      },
      parentName: 'Tab011e79e4TabLabel',
      propertyName: 'items',
      index: 1
    },
    {
      operation: 'insert',
      name: 'EdlOperationProcessError',
      values: {
        layout: {
          colSpan: 9,
          column: 15,
          row: 6
        }
      },
      parentName: 'Header',
      propertyName: 'items'
    },
    {
      operation: 'insert',
      name: 'BtcComment',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 10
        }
      },
      parentName: 'Header',
      propertyName: 'items'
    }
  ];

  public reloadOrderDetail(): void {
    this.updateDetail({ detail: 'OrderDetailV2' });
  }

  public getOrderDetailFilter() : FilterGroup {
    const filterGroup = createFilterGroup();
    filterGroup.addItem(createNotEqualsFilter('PaymentStatus', constants.ORDER.PAYMENT.STATUS.PAID));
    if (this.$BtcSupplier) {
      filterGroup.addItem(createEqualsFilter('BtcOrganization', this.$BtcSupplier?.value));
    } else {
      filterGroup.addItem(createIsNullFilter('BtcOrganization'));
    }

    if (this.$BtcAccount) {
      filterGroup.addItem(createEqualsFilter('Account', this.$BtcAccount.value));
    } else if (this.$BtcContact) {
      filterGroup.addItem(createEqualsFilter('Contact', this.$BtcContact.value));
    }
    return filterGroup;
  }

  public getBtcOrderFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    if (this.$BtcOperationType?.value === constants.RECEIPT.TYPE.MAIN) {
      filterGroup.addItem(createEqualsFilter('BtcOrganization', this.$BtcSupplier?.value));
    }
    return filterGroup;
  }
}

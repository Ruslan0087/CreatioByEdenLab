import { BasePage, View } from '@edenlabllc/sdk/ui/7x';

export default class ContractPage extends BasePage {
  public constructor() {
    super('Contract');
  }

  public override diff: Array<View> = [
    {
      operation: 'insert',
      name: 'CustomerBillingInfo',
      values: {
        layout: {
          colSpan: 12,
          column: 0,
          row: 1
        }
      },
      parentName: 'group_gridLayout',
      propertyName: 'items',
      index: 1
    },
    {
      operation: 'insert',
      name: 'EdlConsigneeAccount',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 0,
          row: 4
        }
      },
      parentName: 'group_gridLayout',
      propertyName: 'items',
      index: 5
    }
  ];
}

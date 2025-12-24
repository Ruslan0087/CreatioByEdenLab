import {
  BaseDetail, View
} from '@edenlabllc/sdk/ui/7x';
import OrderProductPage from '../pages/OrderProductPage';
import { useRequest } from '@edenlabllc/sdk/hooks';
import { OpenPageRequest } from '@edenlabllc/sdk/ui/freedom-ui';

export default class OrderProductDetail extends BaseDetail {
  public constructor() {
    super('OrderProduct');
  }

  /**
   * @inheritDoc ConfigurationGridUtilities#addNewRowToCollection
   * @override
   */
  public addNewRowToCollection(newRow: OrderProductPage): void {
    this.mixins.ConfigurationGridUtilities.addNewRowToCollection.apply(this, arguments);
    this.applyRowModelProperties(newRow);
  }

  /**
   * @inheritDoc GridUtilitiesV2#onGridDataLoaded
   * @override
   */
  public onGridDataLoaded(): void {
    this.callBase(arguments);
    this.getGridData()?.each(this.applyRowModelProperties, this);
  }

  public applyRowModelProperties(row: OrderProductPage): void {
    row.setValidationConfig();
    row.setIsBtcUKDWithLinkEnabled();
    row.setIsAmountEnabled();
    row.setIsDateStartEnabled();
  }

  public loadTempCollection(): void {
    this.callBase(arguments);
    this.reloadGridData();
  }

  public async onProductSelectionButtonClick():Promise<void> {
    const openPageRequest = useRequest<OpenPageRequest>();

    await openPageRequest({
      type: 'crt.OpenPageRequest',
      schemaName: 'EdlOrderLot_SearchPage',
      //@ts-ignore
      $context: this,
      modelInitConfigs: [
        {
          action: 'add',
          defaultValues: [
            {
              attributeName: 'Order',
              value: this.$MasterRecordId
            }
          ]
        }
      ]
    });
  }
}

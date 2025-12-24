import {
  CancelRecordChangesRequest,
  ClosePageRequest,
  FreedomUIHandler,
  HandleViewModelAttributeChangeRequest,
  SaveRecordRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import { post } from '@edenlabllc/sdk/http';
import {
  useDefault,
  useDialog, useEffect, useQuery, useRequest, useState
} from '@edenlabllc/sdk/hooks';
import { serializeModel } from '@edenlabllc/sdk/ui/serialize-model';
import {
  ComparisonType, FilterGroup, Guid, LookupValue
} from '@creatio-devkit/common';
import {
  GetVatFromOrderProductDocument,
  GetOrderOrganizationDocument
} from '../../../types';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import { NoDialogButton, YesDialogButton } from '@edenlabllc/sdk/dialog';

export const EdlOrderLot_SearchPage = (): Array<FreedomUIHandler> => {
  const { showDialog, showInfoDialog } = useDialog();
  const closePageRequest = useRequest<ClosePageRequest>();
  const cancelRecordChangesRequest = useRequest<CancelRecordChangesRequest>();
  const [, setLotsPredefinedFilter] = useState<FilterGroup>('DataGrid_Lots_PredefinedFilter');
  const [, setProductsPredefinedFilter] = useState<FilterGroup>('DataGrid_Products_PredefinedFilter');
  const orderId = useDefault<Guid>('Order');
  const [getLot] = useState<LookupValue | null>('SelectedLot');

  const fetchOrderProductVat = async(): Promise<Guid | null> => {
    const query = useQuery(GetVatFromOrderProductDocument);
    const vats = await query({
      orderId: orderId(),
      productTypeId: constants.PRODUCT.TYPES.PRESENT
    });
    const value = vats.order_product?.[0]?.btc_vat_id;
    return value ?? null;
  };

  const fetchOrderOrganizationId = async(): Promise<Guid | null> => {
    const getOrderOrganizationQuery = useQuery(GetOrderOrganizationDocument);
    const organizations = await getOrderOrganizationQuery({ orderId: orderId() });
    const value = organizations.order?.[0]?.btc_organization_id;
    return value ?? null;
  };

  const setupProductsFilter = async(): Promise<void> => {
    const filterGroup = new FilterGroup();
    filterGroup.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal,
      'BtcLotVNabore',
      getLot()
    );

    await setProductsPredefinedFilter(filterGroup);
  };

  useEffect(async() => {
    const filters = new FilterGroup();
    filters.addSchemaColumnFilterWithParameter(ComparisonType.Greater_or_equal, 'BtcLotTerm2',
      new Date(new Date().setHours(0, 0, 0, 0)));
    filters.addSchemaColumnFilterWithParameter(ComparisonType.Equal,
      '[BtcLotOrganization:BtcBtcLot:Id].BtcOrganization.Id',
      await fetchOrderOrganizationId());
    if (CURRENT_USER.hasRole(constants.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER)) {
      const sellerFilterGroup = new FilterGroup();
      sellerFilterGroup.addSchemaColumnFilterWithParameter(ComparisonType.Equal,
        '[BtcPrescriptInCampania:BtcPrescript:BtcLotNakaz].[Lead:BtcLeadCampaign:BtcBtcMcferCampaign].[Order:BtcLead:Id].Id',
        orderId());
      sellerFilterGroup.addSchemaColumnFilterWithParameter(ComparisonType.Equal,
        'BtcLotNakaz.BtcOrderStage',
        constants.ORDER.STAGE.APPROVED);
      filters.add(sellerFilterGroup, 'SellerFilterGroup');
    }

    const vatValue = await fetchOrderProductVat();
    if (vatValue) {
      filters.addExistsFilter('[EdlVwLotWithOneVAT:Lot:Id].Id');
      const subFilters = new FilterGroup();
      subFilters.addSchemaColumnFilterWithParameter(ComparisonType.Not_equal, 'BtcPDV', vatValue);
      subFilters.addSchemaColumnFilterWithParameter(ComparisonType.Not_equal,
        'BtcNomenclature.BtcProductType',
        constants.PRODUCT.TYPES.PRESENT);
      filters.addNotExistsFilter('[BtcMainDial:BtcLotVNabore:Id].Id', subFilters);
    }
    await setLotsPredefinedFilter(filters);
  });

  return [
    {
      request: 'crt.HandleViewModelAttributeChangeRequest',
      handler: async(request: HandleViewModelAttributeChangeRequest, next) => {
        const result = await next?.handle(request);

        if (request.attributeName === 'DataGrid_Lots_ActiveRow') {
          request.$context.SelectedLot = {
            value: request.value
          };
          await setupProductsFilter();
        }

        return result;
      }
    },
    {
      request: 'edl.AddSelectedToOrderButtonClickedRequest',
      handler: async(request): Promise<void> => {
        const lotActiveRow = await request.$context.DataGrid_Lots_ActiveRow;
        const selectedLots = (await request.$context.DataGrid_Lots_SelectionState)?.selected;
        //eslint-disable-next-line no-nested-ternary
        const filteredLots = selectedLots && selectedLots.length > 0
          ? selectedLots
          : lotActiveRow ? [lotActiveRow] : null;

        if (!filteredLots?.length) {
          const message = await request.$context.Resources.Strings.NoLotsSelectedMessage;
          await showInfoDialog(message!);
          return;
        }

        const message = await request.$context.Resources.Strings.OnImportSelectedRecordsMessage;
        const importSelectedRecordsChoice = await showDialog(message!, [YesDialogButton, NoDialogButton]);
        if (importSelectedRecordsChoice === 'NO') {
          return;
        }

        const response = await post(`api/orders/${orderId()}/lots/selected`, {
          lots: filteredLots
        });
        if (response.success) {
          await cancelRecordChangesRequest({
            type: 'crt.CancelRecordChangesRequest',
            $context: request.$context,
            scopes: request.scopes
          });
        } else if (response.data.errorCode === 'validation.order.same_vat') {
          const errorText = await request.$context.Resources.Strings.ValidationOrderSameVAT;
          await showInfoDialog(errorText!);
        }
      }
    },
    {
      request: 'edl.AddFilterToOrderButtonClickedRequest',
      handler: async(request): Promise<void> => {
        const primaryModelName = request.$context.models.find(x => x.getDataSource().dataSchema.name === 'BtcLot')
          .getDataSource().dataSourceName;
        const primaryModel = request.$context.getModelByName(primaryModelName);
        const esq = serializeModel(primaryModel);
        const filters = JSON.parse(esq).filters;
        const response = await post(`api/orders/${orderId()}/lots/filtered`, {
          filter: JSON.stringify(filters)
        });
        if (response.success) {
          await closePageRequest({
            type: 'crt.ClosePageRequest',
            $context: request.$context,
            scopes: request.scopes
          });
        } else if (response.data.errorCode === 'validation.order.same_vat') {
          const errorText = await request.$context.Resources.Strings.ValidationOrderSameVAT;
          await showInfoDialog(errorText!);
        }
      }
    }
  ];
};

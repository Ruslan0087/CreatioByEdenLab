import {
  ComparisonType, FilterGroup
} from '@creatio-devkit/common';
import { useState } from '@edenlabllc/sdk/hooks';
import {
  DataGridCreateItemRequest,
  FreedomUIHandler,
  FreedomUIValidator,
  LoadDataRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import { constants } from '../../db/consts';

export const EdlMcferCampaign_FormPage_Validators = (): Record<string, FreedomUIValidator> => ({
  'edl.HoursValidator': {
    validator: function(config) {
      return function(control) {
        const isValidHour = control.value >= 0 && control.value <= 24;
        return isValidHour
          ? null
          : {
            'edl.HoursValidator': { message: config.message }
          };
      };
    },
    params: [
      {
        name: 'message'
      }
    ],
    async: false
  },
  'edl.MinutesValidator': {
    validator: function(config) {
      return function(control) {
        const isValidMinute = control.value >= 0 && control.value <= 60;
        return isValidMinute
          ? null
          : {
            'edl.MinutesValidator': { message: config.message }
          };
      };
    },
    params: [
      {
        name: 'message'
      }
    ],
    async: false
  }
});

export const EdlMcferCampaign_FormPage = (): Array<FreedomUIHandler> => {
  const [productsList] = useState('GridDetail_syzj1g9');
  const [decreesList] = useState('GridDetail_gj8fqzn');

  const setupProductsListProductFilter = (): void => {
    const list = productsList() as any;
    list?.forEach(productItem => {
      const filterGroup = new FilterGroup();
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'Category', constants.PRODUCT.CATEGORIES.MAIN_PRODUCT
      );
      productItem.GridDetail_syzj1g9DS_BtcProduct_List_BusinessRule_Filter = filterGroup;
    });
  };

  const setupDecreesListFilters = (): void => {
    const list = decreesList() as any;
    list?.forEach(decreeItem => {
      const filterGroup = new FilterGroup();
      filterGroup.addSchemaColumnInFilterWithParameters(
        ComparisonType.Equal, 'BtcPriceType', [
          constants.DECREES.PRICE_TYPES.BASIC_PRICES,
          constants.DECREES.PRICE_TYPES.SALE_PRICES
        ]
      );
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'BtcOrderStage', constants.DECREES.STAGES.APPROVED
      );

      decreeItem.GridDetail_gj8fqznDS_BtcPrescript_List_BusinessRule_Filter = filterGroup;
    });
  };

  return [
    {
      request: 'crt.DataGridCreateItemRequest',
      handler: async(request: DataGridCreateItemRequest, next): Promise<void> => {
        await next?.handle(request);

        if (request.dataGridName === 'ProductsList') {
          setupProductsListProductFilter();
        }

        if (request.dataGridName === 'DecreesList') {
          setupDecreesListFilters();
        }
      }
    },
    {
      request: 'crt.LoadDataRequest',
      handler: async(request: LoadDataRequest, next): Promise<void> => {
        await next?.handle(request);

        if (request.dataSourceName === 'GridDetail_syzj1g9DS') {
          setupProductsListProductFilter();
        }

        if (request.dataSourceName === 'GridDetail_gj8fqznDS') {
          setupDecreesListFilters();
        }
      }
    }
  ];
};

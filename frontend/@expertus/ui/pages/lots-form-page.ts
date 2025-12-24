import {
  useEffect,
  useInit, useRequest, useRights, useState
} from '@edenlabllc/sdk/hooks';
import {
  DataGridCreateItemRequest,
  FreedomUIHandler, FreedomUIValidator, HandleViewModelAttributeChangeRequest, LoadDataRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import {
  ComparisonType,
  FilterGroup, LookupValue, ViewModelContext
} from '@creatio-devkit/common';

export const EdlLots_FormPage_Validators = (): Record<string, FreedomUIValidator> => ({
  'edl.AdditionalMultiAccessAmountValidator': {
    validator: function(config: any) {
      return function(control: { value: any }) {
        const isValid = control.value >= 0 && control.value <= 50;
        return isValid
          ? null
          : { 'edl.AdditionalMultiAccessAmountValidator': { message: config.message } };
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

export const EdlLots_FormPage = (): Array<FreedomUIHandler> => {
  const [isChanged] = useState<boolean>('IsChanged');
  const [nakaz] = useState<LookupValue | null>('BtcLotNakaz');
  const [orderStage] = useState<LookupValue | null>('BtcOrderStage');
  const [organizationsList] = useState('GridDetail_jid8yvo');

  const [, setIsAdditionalMultiAccessAmountDisabled] = useState<boolean>('IsAdditionalMultiAccessAmountDisabled');

  const { canExecuteOperation } = useRights();

  const reloadPageRequest = useRequest<LoadDataRequest>();

  useEffect(() => {
    const isDisabled = CURRENT_USER.hasRoles([
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.BILLING_MANAGER
    ]) && orderStage()?.value !== constants.ORDER.STAGE.APPROVED;
    setIsAdditionalMultiAccessAmountDisabled(!isDisabled);
  });

  const isUserInRoleAdminOrAnalyticOrBillingManager = (): boolean => CURRENT_USER.roles.some(x => [
    constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
    constants.SYS_ADMIN_UNIT.BILLING_MANAGER,
    constants.SYS_ADMIN_UNIT.ANALYST
  ].includes(x));

  const tryLockAllFields = async($context: ViewModelContext): Promise<void> => {
    const lockFields = !!nakaz() &&
      !isUserInRoleAdminOrAnalyticOrBillingManager() &&
      orderStage()?.value !== constants.DECREES.STAGES.NEW &&
      orderStage()?.value !== constants.DECREES.STAGES.IN_PROGRESS;

    await $context.setValue({
      LockAllFields: lockFields
    }, {
      preventStateChange: true
    });
  };

  useInit(async $context => {
    await tryLockAllFields($context!);
    await setupCanEditSpecialFieldsLot($context!);
  });

  const setupCanEditSpecialFieldsLot = async($context: ViewModelContext): Promise<void> => {
    const canExecute = await canExecuteOperation('CanEditSpecialFieldsLot');
    await $context.setValue({
      CanEditSpecialFieldsLot: canExecute
    }, {
      preventStateChange: true
    });
  };

  const setupOrganizationFilter = async(): Promise<void> => {
    const list = await organizationsList() as any;
    list?.forEach(productItem => {
      const filterGroup = new FilterGroup();
      filterGroup.rootSchemaName = 'Account';
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'Type', constants.ACCOUNTS.TYPES.OUR_COMPANY
      );
      productItem.GridDetail_jid8yvoDS_BtcOrganization_List_BusinessRule_Filter = filterGroup;
    });
  };

  return [
    {
      request: 'crt.HandleViewModelAttributeChangeRequest',
      handler: async(request: HandleViewModelAttributeChangeRequest, next): Promise<unknown> => {
        const result = await next?.handle(request);

        if (isChanged() && request.attributeName === 'BtcLotNakaz_BtcOrderStage') {
          request.$context.BtcOrderStage = request.value;
        }

        if (isChanged() && request.attributeName === 'BtcLotNakaz_BtcPriceType') {
          request.$context.BtcLotType = request.value;
        }

        if (request.attributeName === 'State' && request.oldValue === 'Paused') {
          await reloadPageRequest({
            type: 'crt.LoadDataRequest',
            dataSourceName: 'PDS',
            $context: request.$context,
            scopes: request.scopes,
            config: {
              loadType: 'reload'
            },
            parameters: [
              {
                type: 'primaryColumnValue',
                value: await request.$context.Id
              }
            ]
          });
        }
        return result;
      }
    },
    {
      request: 'crt.LoadDataRequest',
      handler: async(request: LoadDataRequest, next): Promise<void> => {
        await next?.handle(request);
        if (request.dataSourceName === 'GridDetail_jid8yvoDS') {
          await setupOrganizationFilter();
        }
      }
    },
    {
      request: 'crt.DataGridCreateItemRequest',
      handler: async(request: DataGridCreateItemRequest, next): Promise<void> => {
        await next?.handle(request);
        if (request.dataGridName === 'OrganizationsList') {
          await setupOrganizationFilter();
        }
      }
    }
  ];
};

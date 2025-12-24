import {
  FreedomUIHandler,
  OpenPageRequest,
  CardState
} from '@edenlabllc/sdk/ui/freedom-ui';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import {
  useEffect,
  useInit,
  useRequest,
  useState
} from '@edenlabllc/sdk/hooks';
import { constants } from '../../db/consts';
import {
  ComparisonType, FilterGroup, Guid, LogicalOperatorType, LookupValue, ViewModelContext
} from '@creatio-devkit/common';
import { post } from '@edenlabllc/sdk/http';

export const Leads_FormPage = (): Array<FreedomUIHandler> => {
  const [id] = useState<Guid>('Id');
  const [ownerJob] = useState<LookupValue | null>('Owner_Job');
  const [cardState] = useState<CardState>('CardState');
  const [, setIsCreateOrderButtonDisabled] = useState<boolean>('IsCreateOrderButtonDisabled');
  const [qualifiedContact] = useState<LookupValue | null>('PDS_QualifiedContact_lwemf86');
  const [, setActivitiesListFilter] = useState<FilterGroup>('ActivitiesList_Main_PredefinedFilter');

  useInit(async($context?: ViewModelContext) => {
    await setupPageParameters($context!);
  });

  useEffect(async() => {
    if (cardState()) {
      await setIsCreateOrderButtonDisabled(cardState() !== 'edit');
    }
  });

  useEffect(async args => {
    if (ownerJob() || !ownerJob()) {
      const ownerJobId = ownerJob()?.value ?? (await args?.$context.Owner_Job)?.value;
      const isOwnerJobSalesManager = ownerJobId === constants.JOBS.SALES_MANAGER;
      await args!.$context.setValue({
        PageParameters_IsOwnerJobSalesManager: isOwnerJobSalesManager
      }, {
        preventStateChange: true
      });
    }
  });

  useEffect(async() => {
    const contactValue = qualifiedContact();
    const leadValue = id();
    const filterGroup = new FilterGroup(LogicalOperatorType.Or);
    if (leadValue) {
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'Lead', leadValue
      );
    }
    if (contactValue) {
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'Contact', contactValue
      );
    }
    await setActivitiesListFilter(filterGroup);
  });

  const setupPageParameters = async($context: ViewModelContext): Promise<void> => {
    const isCurrentUserAdminOrAnalyst = CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.ANALYST
    ].includes(x));
    await $context.setValue({
      PageParameters_IsCurrentUserAdminOrAnalyst: isCurrentUserAdminOrAnalyst
    }, {
      preventStateChange: true
    });

    const isCurrentUserSalesDepartment = CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SALES_DEPARTMENT_SELLER);
    await $context.setValue({
      PageParameters_IsCurrentUserSalesDepartment: isCurrentUserSalesDepartment
    }, {
      preventStateChange: true
    });
  };

  const openOrderPage = async(recordId: Guid | undefined): Promise<void> => {
    if (recordId) {
      const openPageRequest = useRequest<OpenPageRequest>();
      await openPageRequest({
        type: 'crt.OpenPageRequest',
        schemaName: 'Orders_FormPage',
        $context: {},
        modelInitConfigs: [
          {
            action: 'edit',
            recordId: recordId
          }
        ]
      } as any);
    }
  };

  return [
    {
      request: 'edl.CreateOrderRequest',
      handler: async(): Promise<void> => {
        const response = await post(`api/leads/${id()}/orders`);
        if (response.success) {
          await openOrderPage(response.data.id);
        }
      }
    }
  ];
};

import {
  ClosePageRequest,
  CreateRecordRequest,
  FreedomUIHandler,
  HandleViewModelAttributeChangeRequest,
  HandleViewModelInitRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import {
  ComparisonType, FilterGroup, ViewModelContext
} from '@creatio-devkit/common';
import { useRequest, useState } from '@edenlabllc/sdk/hooks';
import { constants } from '../../db/consts';

export const EdlContactSearch_MiniPage = (): Array<FreedomUIHandler> => {
  const [alternativeNumber] = useState<string>('AlternativeNumberAttribute');
  const [, setPredefinedFilter] = useState<FilterGroup>('DataGridMain_PredefinedFilter');

  const applyDefaultValuesFromCache = ($context: ViewModelContext): void => {
    const cacheData = window.localStorage.getItem('ContactSearchMiniPage_DefaultValues');
    if (cacheData) {
      const defaultValues = JSON.parse(cacheData) as Array<{attributeName: string, value: any}>;
      for (const defaultValue of defaultValues) {
        $context[defaultValue.attributeName] = defaultValue.value;
      }
    }
  };

  const reapplyDefaultValueFromCache = ($context: ViewModelContext, attributeName: string): void => {
    const cacheData = window.localStorage.getItem('ContactSearchMiniPage_DefaultValues');
    if (cacheData) {
      const defaultValues = JSON.parse(cacheData) as Array<{attributeName: string, value: any}>;
      const attributeDefaultValue = defaultValues.find(x => x.attributeName === attributeName);
      if (attributeDefaultValue) {
        $context[attributeDefaultValue.attributeName] = attributeDefaultValue.value;
      }
    }
  };

  const removeDefaultValuesFromCache = (): void => {
    window.localStorage.removeItem('ContactSearchMiniPage_DefaultValues');
  };

  const setupPredefinedFilters = (): void => {
    const filters = new FilterGroup();
    if (alternativeNumber()) {
      const subFilters = new FilterGroup();
      subFilters.addSchemaColumnFilterWithParameter(
        ComparisonType.Contain, 'Number', alternativeNumber(), 'NumberFilter'
      );
      subFilters.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal,
        '[ComTypebyCommunication:CommunicationType:CommunicationType].Communication',
        constants.COMMUNICATION.PHONE
      );

      filters.addExistsFilter('[ContactCommunication:Contact].Id', subFilters, 'ExistsFilter');
    }

    setPredefinedFilter(filters);
  };

  const createNewRecord = async($context: ViewModelContext) : Promise<void> => {
    const createRecordRequest = useRequest<CreateRecordRequest>();
    await createRecordRequest({
      type: 'crt.CreateRecordRequest',
      $context: {},
      entityName: 'Contact',
      defaultValues: [
        {
          attributeName: 'Surname',
          value: await $context.SurnameAttribute
        },
        {
          attributeName: 'GivenName',
          value: await $context.GivenNameAttribute
        },
        {
          attributeName: 'MiddleName',
          value: await $context.MiddleNameAttribute
        },
        {
          attributeName: 'Email',
          value: await $context.EmailAttribute
        },
        {
          attributeName: 'MobilePhone',
          value: await $context.MobilePhoneAttribute
        },
        {
          attributeName: 'EdlIsMobilePhoneVerified',
          value: true
        }
      ]
    } as any);
  };

  const closePage = async($context: ViewModelContext, scopes: any) : Promise<void> => {
    const closePageRequest = useRequest<ClosePageRequest>();
    await closePageRequest({
      type: 'crt.ClosePageRequest',
      $context: $context,
      scopes: scopes
    } as any);
  };

  return [
    {
      request: 'edl.CreateRecordRequest',
      handler: async(request: CreateRecordRequest, next) : Promise<void> => {
        await closePage(request.$context, request.scopes);
        await createNewRecord(request.$context);
      }
    },
    {
      request: 'crt.CanDiscardUnsavedDataRequest',
      handler: (request, next): Promise<boolean> => Promise.resolve(true)
    },
    {
      request: 'crt.HandleViewModelInitRequest',
      handler: async(request: HandleViewModelInitRequest, next): Promise<any> => {
        const result = await next?.handle(request);
        applyDefaultValuesFromCache(request.$context);
        return result;
      }
    },
    {
      request: 'crt.ClosePageRequest',
      handler: async(request: ClosePageRequest, next) : Promise<void> => {
        await removeDefaultValuesFromCache();
        await next?.handle(request);
      }
    },
    {
      request: 'edl.ApplyPhoneFilterRequest',
      handler: async(request, next): Promise<void> => {
        await next?.handle(request);
        setupPredefinedFilters();
      }
    },
    {
      request: 'crt.HandleViewModelAttributeChangeRequest',
      handler: async(request: HandleViewModelAttributeChangeRequest, next): Promise<void> => {
        await next?.handle(request);
        if (request.oldValue && !request.value && request.silent) {
          reapplyDefaultValueFromCache(request.$context, request.attributeName);
        }
      }
    }
  ];
};

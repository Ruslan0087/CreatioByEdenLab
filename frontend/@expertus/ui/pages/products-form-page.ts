import {
  ComparisonType, FilterGroup, LookupValue
} from '@creatio-devkit/common';
import {
  useEffect, useInit, useRequest, useSave, useState,
  useSysSetting
} from '@edenlabllc/sdk/hooks';
import {
  CardState, DeleteRecordRequest, FreedomUIHandler, LoadDataRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';

export const Products_FormPage = (): Array<FreedomUIHandler> => {
  const [cardState] = useState<CardState>('CardState');
  const [code, setCode] = useState<string>('Code');
  const [category] = useState<LookupValue>('LookupAttribute_1nnnb6d');
  const [url, setUrl] = useState<string>('URL');
  const [mainCode, setMainCode] = useState<string>('BtcMainProductCode');
  const [getLastVersionCode, setLastVersionCode] = useSysSetting<number>('BtcLastProductVersionCode');
  const [unitsList] = useState('GridDetail_snzncmy');

  const [mainProduct2Code] = useState<string>('BtcMainProduct2_Code');
  const [mainProduct2Type] = useState<LookupValue>('BtcMainProduct2_BtcMainProductType');
  const [leadProductFormat] = useState<LookupValue>('BtcLeadProduct_BtcFormatProduct');

  const [, setIsSeminarDateVisible] = useState<boolean>('IsSeminarDateVisible');
  const [, setIsCanAddNewUnit] = useState<boolean>('IsCanAddNewUnit');
  const [, setIsCanNotAddNewUnit] = useState<boolean>('IsCanNotAddNewUnit');
  const [, setIsMultiAccessDisabled] = useState<boolean>('IsMultiAccessDisabled');

  const [, setProductTypeFilter] = useState<FilterGroup>('BtcProductType_List_BusinessRule_Filter');
  const [, setFormatFilter] = useState<FilterGroup>('BtcFormatProduct_List_BusinessRule_Filter');

  const reloadPageRequest = useRequest<LoadDataRequest>();

  useInit(async $context => {
    $context?.setValue({
      IsCurrentUserAdmin: CURRENT_USER.hasRole(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR)
    }, {
      preventStateChange: true
    });

    $context?.setValue({
      IsCurrentUserBillingManager: CURRENT_USER.hasRole(constants.SYS_ADMIN_UNIT.BILLING_MANAGER)
    }, {
      preventStateChange: true
    });
    await setAbilityToAddNewUnits($context);
  });

  useEffect(async() => {
    const categories = [
      constants.PRODUCT.CATEGORIES.MAIN_PRODUCT,
      constants.PRODUCT.CATEGORIES.PRODUCT_VERSION
    ];

    if (categories.includes(category()?.value) && !code()) {
      const lastVersionCode = await getLastVersionCode() + 1;
      setLastVersionCode(lastVersionCode);
      setCode(lastVersionCode.toString());
    }
  });

  useEffect(args => {
    const mainProduct2CodeValue = mainProduct2Code();
    if (!args?.initial || mainProduct2CodeValue && cardState() === 'add') {
      setMainCode(mainProduct2CodeValue);
    }
  });

  useEffect(() => {
    setIsSeminarDateVisible(
      category()?.value === constants.PRODUCT.CATEGORIES.PRODUCT_VERSION &&
      mainProduct2Type()?.value === constants.PRODUCT.MAIN_PRODUCT_TYPES.SEMINARS
    );
  });

  useEffect(() => {
    const visible = CURRENT_USER.hasRoles([
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.BILLING_MANAGER
    ]);
    setIsMultiAccessDisabled(!visible);
  });

  useEffect(() => {
    if (leadProductFormat()) {
      const filterGroup = new FilterGroup();
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal,
        '[BtcMainProductTypeWithFormat:BtcProductType].BtcProductFormat',
        leadProductFormat().value
      );
      setProductTypeFilter(filterGroup);
    } else {
      setProductTypeFilter(new FilterGroup());
    }
  });

  useEffect(() => {
    if (mainProduct2Type()) {
      const filterGroup = new FilterGroup();
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal,
        '[BtcMainProductTypeWithFormat:BtcProductFormat].BtcMainProductType',
        mainProduct2Type().value
      );
      setFormatFilter(filterGroup);
    } else {
      setFormatFilter(new FilterGroup());
    }
  });

  useSave(next => {
    if (!url()) {
      setUrl('0');
    }

    if (!mainCode()) {
      setMainCode('0');
    }

    return next();
  });

  const reloadPageAsync = async($context): Promise<void> => {
    await reloadPageRequest({
      type: 'crt.LoadDataRequest',
      dataSourceName: 'PDS',
      $context: $context,
      config: {
        loadType: 'load'
      },
      parameters: [
        {
          type: 'primaryColumnValue',
          value: await $context.Id
        }
      ]
    });
  };

  const setAbilityToAddNewUnits = async($context): Promise<void> => {
    if (category()?.value !== constants.PRODUCT.CATEGORIES.NOMENCLATURE) {
      setIsCanAddNewUnit(false);
      setIsCanNotAddNewUnit(false);
      return;
    }
    const isRecordsExists = (await unitsList() as any).length > 0;
    $context?.setValue({
      IsCanAddNewUnit: !isRecordsExists
    }, {
      preventStateChange: true
    });

    $context?.setValue({
      IsCanNotAddNewUnit: isRecordsExists
    }, {
      preventStateChange: true
    });
  };

  return [
    {
      request: 'crt.LoadDataRequest',
      handler: async(request: LoadDataRequest, next): Promise<void> => {
        if (['GridDetail_snzncmyDS', 'DataGrid_0ykadyuDS'].includes(request.dataSourceName) &&
          !request.$context.attributes.HasUnsavedData) {
          await setAbilityToAddNewUnits(request.$context);
        }
        await next?.handle(request);
      }
    },
    {
      request: 'crt.DeleteRecordRequest',
      handler: async(request: DeleteRecordRequest, next): Promise<void> => {
        await next?.handle(request);
        if (['GridDetail_snzncmy', 'DataGrid_0ykadyu'].includes(request.itemsAttributeName)) {
          await setAbilityToAddNewUnits(request.$context);
        }
      }
    },
    {
      request: 'crt.SaveRecordRequest',
      handler: async(request, next): Promise<void> => {
        await setAbilityToAddNewUnits(request.$context);
        await next!.handle(request);
        await reloadPageAsync(request.$context);
      }
    }
  ];
};

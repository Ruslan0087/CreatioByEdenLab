import {
  CancelRecordChangesRequest,
  FreedomUIHandler,
  HandleViewModelAttributeChangeRequest,
  HandleViewModelInitRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import {
  useQuery, useSave, useState
} from '@edenlabllc/sdk/hooks';
import {
  ComparisonType, FilterGroup, Guid, isGuid, LookupValue, ViewModelContext
} from '@creatio-devkit/common';
import { constants } from '../../db/consts';
import {
  GetAccountTaxFormByIdDocument,
  GetFileExtensionByIdDocument,
  GetOrderAccountBudgetaryDocument,
  GetOrderDataDocument,
  GetPrintFormSettingByIdDocument,
  GetPrintFormSettingRuleByBudgetaryDocument,
  GetPrintFormSettingRuleByBudgetaryQuery,
  GetStateProductAndServiceClassifierByIdDocument,
  GetSysModuleReportByIdDocument
} from '../../../types';
import { CURRENT_USER } from '@edenlabllc/sdk/users';

interface PrintFormSettingMetadata {
  attributeName: string
  valueColumnName: 'GuidValue' | 'BooleanValue' | 'DateValue'
  defaultValueColumnName?: 'boolean_default_value' | 'lookup_default_value'
  valueConverter?: Function
}

export const EdlPrintFormSettings_PreconfiguredPage = (): Array<FreedomUIHandler> => {
  const [printForms] = useState('PageParameters_PrintForms');
  const [order] = useState<LookupValue>('PageParameters_Order');
  const [fileExtension] = useState<LookupValue>('PageParameters_FileExtension');
  const [, setFileExtensionText] = useState<string>('PageParameters_FileExtensionText');
  const [printFormSettingsList] = useState('PrintFormSettingsList');
  const [, setPrintFormSettingsDSFilter] = useState<FilterGroup>('PrintFormSettingsDS_PredefinedFilter');
  let _postponedPageInitialized: Function | null;

  useSave(async(next, $context?: ViewModelContext) => {
    await deactivateUnusedContractDateRequired($context!);
    if ($context!.formApiModel.valid) {
      await savePrintFormPageAttributesToDS($context!);
      await serializePrintFormsParameter($context!);
      await setFileExtensionText(fileExtension()?.value);
    }

    return await next();
  });

  const serializePrintFormsParameter = async($context: ViewModelContext): Promise<void> => {
    if (!printForms() || typeof printForms() === 'string') {
      return;
    }

    await $context.setValue({ PageParameters_PrintForms: JSON.stringify(printForms()) });
  };

  const getPrintForms = (): Array<{PrintFormId: Guid}> | null | undefined => {
    if (printForms() && typeof printForms() === 'string') {
      return JSON.parse(printForms() as string);
    }

    return printForms() as Array<{PrintFormId: Guid}>;
  };

  const setPrintFormsPanelsVisibility = ($context: ViewModelContext): void => {
    const mapConfig = getPrintFormsVisibilityConfig();
    const forms = getPrintForms();
    for (const [key, value] of mapConfig) {
      $context[value] = forms!.some(x => x.PrintFormId === key);
    }
  };

  const getPrintFormsVisibilityConfig = (): Map<Guid, string> => new Map<Guid, string>([
    [constants.SYS_MODULE_REPORTS.SERVICE_CONTRACT_FOP, 'IsServiceContractExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.INVOICE_FOP, 'IsInvoiceFopExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.INVOICE_LLC, 'IsInvoiceLlcExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.ACCEPTANCE_ACT_FOP, 'IsAcceptanceActFopExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.PERIODICALS_PURCHASE_CONTRACT, 'IsPeriodicalsPurchaseContractPanelVisible'],
    [constants.SYS_MODULE_REPORTS.SEMINARS_OFFLINE_CONTRACT, 'IsSeminarsOfflineExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.SEMINARS_ONLINE_CONTRACT, 'IsSeminarsOnlineExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.SEMINARS_OFFLINE_UKRAINE_CONTRACT, 'IsSeminarsOfflineUkraineExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.SCHOOL_SEMINAR_CONTRACT, 'IsSchoolSeminarAgreementExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS, 'IsDbLicenseAgreementExpertPlatformsExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.CALCULATION, 'IsCalculationExpansionPanelVisible'],
    [constants.SYS_MODULE_REPORTS.WAYBILL, 'IsWaybillExpansionPanelVisible']
  ]);

  const setFileExtensionOnInit = async($context: ViewModelContext): Promise<void> => {
    const query = useQuery(GetFileExtensionByIdDocument);
    const pdfExtensionQuery = await query({ id: constants.FILES.EXTENSIONS.PDF });
    const pdfExtension = pdfExtensionQuery.file_extension?.[0];
    if (pdfExtension && !await $context.PageParameters_FileExtension) {
      await $context.setValue({
        PageParameters_FileExtension: {
          displayValue: pdfExtension.name,
          value: pdfExtension.id
        }
      }, {
        silent: true,
        preventAttributeChangeRequest: true
      });
    }
  };

  const setupFileExtensionFilter = ($context: ViewModelContext): void => {
    const filterGroup = new FilterGroup();
    filterGroup.addSchemaColumnInFilterWithParameters(
      ComparisonType.Equal, 'Id', [
        constants.FILES.EXTENSIONS.PDF,
        constants.FILES.EXTENSIONS.DOCX
      ]
    );
    $context.PageParameters_FileExtension_List_BusinessRule_Filter = filterGroup;
  };

  const setupPrintFormSettingsDSFilter = async(): Promise<void> => {
    const filterGroup = new FilterGroup();
    filterGroup.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal,
      'Order',
      order().value
    );

    await setPrintFormSettingsDSFilter(filterGroup);
  };

  const setupStateClassifierFilters = ($context: ViewModelContext): void => {
    $context.PageParameters_ContractServiceStateClassifier_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.SERVICE_CONTRACT_FOP);
    $context.PageParameters_ContractServiceStateClassifier_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.SERVICE_CONTRACT_FOP);
    $context.PageParameters_SeminarsOfflineStateClassifier_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.SEMINARS_OFFLINE_CONTRACT);
    $context.PageParameters_SeminarsOfflineUkraineStateClassifier_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.SEMINARS_OFFLINE_UKRAINE_CONTRACT);
    $context.PageParameters_SchoolSeminarStateClassifier_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.SCHOOL_SEMINAR_CONTRACT);
    $context.PageParameters_DbLicenseAgreementExpertPlatformsContractDate_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS);
    $context.PageParameters_SeminarsOnlineStateClassifier_List_BusinessRule_Filter =
      getStateClassifierFilter(constants.SYS_MODULE_REPORTS.SEMINARS_ONLINE_CONTRACT);
  };

  const getStateClassifierFilter = (printFormId: Guid): FilterGroup => {
    const filters = new FilterGroup();
    const sysModuleReportFilter = new FilterGroup();
    sysModuleReportFilter.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'SysModuleReport', printFormId
    );

    filters.addExistsFilter(
      '[state_product_and_service_print_form_classifier:ProductClassifier:Id].Id', sysModuleReportFilter);
    return filters;
  };

  const setupIsFileExtensionComboBoxDisabled = ($context: ViewModelContext): void => {
    const roles = [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
    ];
    if (CURRENT_USER.roles.some(x => roles.includes(x))) {
      $context.IsFileExtensionComboBoxDisabled = false;
    }
  };

  const onPageInitialized = async($context: ViewModelContext): Promise<void> => {
    if (_postponedPageInitialized) {
      return;
    }
    if (isPageParametersInitialized()) {
      await setupPrintFormSettingsDSFilter();
      setPrintFormsPanelsVisibility($context);
      await loadPrintFormPageAttributesFromDS($context);
      await setPageAttributesVisibility($context);
      await deactivateUnusedContractDateRequired($context);
    } else {
      _postponedPageInitialized = onPageInitialized;
    }
  };

  const onPageInitializedPostponed = async($context: ViewModelContext): Promise<void> => {
    const pageInitializedFn = _postponedPageInitialized;
    if (pageInitializedFn) {
      _postponedPageInitialized = null;
      await pageInitializedFn($context);
    }
  };

  const isPageParametersInitialized = (): boolean =>
    !!order() && !!getPrintForms() && !!printFormSettingsList();

  const getIsOrderAccountBudgetary = async(orderId: Guid): Promise<boolean> => {
    const query = useQuery(GetOrderAccountBudgetaryDocument);
    const queryResult = await query({ id: orderId });
    return queryResult.order?.[0]?.account?.btc_budget ?? false;
  };

  const getPrintFormSettingRulesQuery = async(): Promise<GetPrintFormSettingRuleByBudgetaryQuery> => {
    const isBudgetary = await getIsOrderAccountBudgetary(order().value);
    const query = useQuery(GetPrintFormSettingRuleByBudgetaryDocument);
    return await query({ isBudgetary: isBudgetary });
  };

  const getPrintFormSettingByIdFromDB = async(printFormSettingId: Guid): Promise<LookupValue | undefined> => {
    const query = useQuery(GetPrintFormSettingByIdDocument);
    const queryResult = await query({ id: printFormSettingId });
    const item = queryResult.print_form_setting?.[0];
    return item ? {
      displayValue: item.name,
      value: item.id
    } as LookupValue : undefined;
  };

  const getSysModuleReportByIdFromDB = async(printFormId: Guid | null | undefined): Promise<LookupValue | null> => {
    if (!printFormId) {
      return null;
    }
    const query = useQuery(GetSysModuleReportByIdDocument);
    const queryResult = await query({ id: printFormId });
    const item = queryResult.sys_module_report?.[0];
    return item ? {
      displayValue: item.caption,
      value: item.id
    } as LookupValue : null;
  };

  const getContractServiceAccountTaxFormValueConverter = async(id: Guid | null | undefined)
    : Promise<LookupValue | null> => {
    if (!id) {
      return null;
    }
    const query = useQuery(GetAccountTaxFormByIdDocument);
    const queryResult = await query({ id: id });
    const item = queryResult.account_tax_form?.[0];
    return item ? {
      displayValue: item.name,
      value: item.id
    } as LookupValue : null;
  };

  const getStateClassifierConverter = async(id: Guid | null | undefined)
    : Promise<LookupValue | null> => {
    if (!id) {
      return null;
    }
    const query = useQuery(GetStateProductAndServiceClassifierByIdDocument);
    const queryResult = await query({ id: id });
    const item = queryResult.state_product_and_service_classifier?.[0];
    return item ? {
      displayValue: item.name,
      value: item.id
    } as LookupValue : null;
  };

  const getContractDateConverter = async(value: Date | null | undefined)
    : Promise<Date | null | undefined> => {
    if (value) {
      return value;
    }

    return (await useQuery(GetOrderDataDocument)({
      id: order().value
    }))?.order?.[0]?.btc_date_from;
  };

  const getPrintFormSettingFromDS = async(settingId: Guid) : Promise<any> => {
    const list = printFormSettingsList() as Array<any>;
    for (const item of list) {
      const setting = await item.PrintFormSetting;
      const settingOrder = await item.Order;
      if (setting?.value === settingId && settingOrder?.value === order().value) {
        return item;
      }
    }
    return null;
  };

  const createPrintFormSettingListValue = async(
    printFormId: Guid,
    printFormSettingId: Guid,
    printFormSettingValue?: boolean | Guid | undefined | null
  ) : Promise<any> => {
    const list = printFormSettingsList() as any;
    const newItemConfig = {
      initialAttributeValues: {
        Order: order(),
        PrintFormSetting: await getPrintFormSettingByIdFromDB(printFormSettingId),
        SysModuleReport: await getSysModuleReportByIdFromDB(printFormId),
        GuidValue: isGuid(printFormSettingValue) ? printFormSettingValue : null,
        BooleanValue: typeof printFormSettingValue === 'boolean' ? printFormSettingValue : null
      }
    };
    return await list.createItem(newItemConfig);
  };

  const getPrintFormPageAttributesLoadConfig = (): Map<Guid, Map<Guid, PrintFormSettingMetadata>> =>
    new Map<Guid, Map<Guid, PrintFormSettingMetadata>>([
      [
        constants.SYS_MODULE_REPORTS.SERVICE_CONTRACT_FOP,
        getServiceContractFopPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.INVOICE_FOP,
        getInvoiceFopPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.INVOICE_LLC,
        getInvoiceLlcPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.ACCEPTANCE_ACT_FOP,
        getAcceptanceActFopPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.PERIODICALS_PURCHASE_CONTRACT,
        getPeriodicalsPurchaseContractPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.SEMINARS_OFFLINE_CONTRACT,
        getSeminarsOfflineContractPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.SEMINARS_ONLINE_CONTRACT,
        getSeminarsOnlineContractPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.SEMINARS_OFFLINE_UKRAINE_CONTRACT,
        getSeminarsOfflineUkraineContractPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.SCHOOL_SEMINAR_CONTRACT,
        getSchoolSeminarPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS,
        getDbLicenseAgreementExpertPlatformsPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.CALCULATION,
        getCalculationPrintFormPageAttributesLoadConfig()
      ],
      [
        constants.SYS_MODULE_REPORTS.WAYBILL,
        getWaybillPrintFormPageAttributesLoadConfig()
      ]
    ]);

  const getServiceContractFopPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.SHOW_STAMP, {
          attributeName: 'ShowContractServiceStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.SHOW_SIGNATURE, {
          attributeName: 'ShowContractServiceSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.SHOW_CONTRACT_DATE, {
          attributeName: 'ShowContractServiceDate',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.SHOW_PERIOD, {
          attributeName: 'ShowContractServicePeriod',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.SHOW_DURATION, {
          attributeName: 'ShowContractServiceDuration',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.USE_PIECES_UNIT, {
          attributeName: 'UseContractServicePiecesUnit',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.SHOW_AGREEMENT_EFFECT, {
          attributeName: 'ShowContractServiceEffect',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.PAYMENT_FROM_ACT_SIGNING_DATE, {
          attributeName: 'ServiceContractPaymentFromActSigningDate',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.STATE_CLASSIFIER, {
          attributeName: 'PageParameters_ContractServiceStateClassifier',
          valueColumnName: 'GuidValue',
          defaultValueColumnName: 'lookup_default_value',
          valueConverter: getStateClassifierConverter
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SERVICE_CONTRACT_FOP.ACCOUNT_TAX_FORM, {
          attributeName: 'PageParameters_ContractServiceAccountTaxForm',
          valueColumnName: 'GuidValue',
          defaultValueColumnName: 'lookup_default_value',
          valueConverter: getContractServiceAccountTaxFormValueConverter
        }
      ]
    ]);

  const getInvoiceFopPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.INVOICE_FOP.SHOW_STAMP, {
          attributeName: 'ShowInvoiceFopStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.INVOICE_FOP.SHOW_SIGNATURE, {
          attributeName: 'ShowInvoiceFopSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.INVOICE_FOP.USE_PIECES_UNIT, {
          attributeName: 'UseInvoiceFopPiecesUnit',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ]
    ]);

  const getInvoiceLlcPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.INVOICE_LLC.SHOW_STAMP, {
          attributeName: 'ShowInvoiceLlcStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.INVOICE_LLC.SHOW_SIGNATURE, {
          attributeName: 'ShowInvoiceLlcSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.INVOICE_LLC.SHOW_DURATION, {
          attributeName: 'ShowInvoiceLlcDuration',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ]
    ]);

  const getAcceptanceActFopPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.ACCEPTANCE_ACT_FOP.SHOW_STAMP, {
          attributeName: 'ShowAcceptanceActFopStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.ACCEPTANCE_ACT_FOP.SHOW_SIGNATURE, {
          attributeName: 'ShowAcceptanceActFopSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.ACCEPTANCE_ACT_FOP.SHOW_CONTRACT_DATE, {
          attributeName: 'ShowAcceptanceActFopDate',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.ACCEPTANCE_ACT_FOP.SHOW_PERIOD, {
          attributeName: 'ShowAcceptanceActFopPeriod',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.ACCEPTANCE_ACT_FOP.SHOW_DURATION, {
          attributeName: 'ShowAcceptanceActFopDuration',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.ACCEPTANCE_ACT_FOP.USE_PIECES_UNIT, {
          attributeName: 'UseAcceptanceActFopUnit',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ]
    ]);

  const getSeminarsOfflineContractPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_CONTRACT.SHOW_AGREEMENT_EFFECT, {
          attributeName: 'ShowSeminarsOfflineEffect',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_CONTRACT.STAMP_VISIBLE, {
          attributeName: 'ShowSeminarsOfflineStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_CONTRACT.SIGNATURE_VISIBLE, {
          attributeName: 'ShowSeminarsOfflineSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_CONTRACT.STATE_CLASSIFIER, {
          attributeName: 'PageParameters_SeminarsOfflineStateClassifier',
          valueColumnName: 'GuidValue',
          defaultValueColumnName: 'lookup_default_value',
          valueConverter: getStateClassifierConverter
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_CONTRACT.CONTRACT_START_DATE, {
          attributeName: 'PageParameters_SeminarsOfflineContractDate',
          valueColumnName: 'DateValue',
          valueConverter: getContractDateConverter
        }
      ]
    ]);

  const getSeminarsOnlineContractPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_ONLINE_CONTRACT.SHOW_AGREEMENT_EFFECT, {
          attributeName: 'ShowSeminarsOnlineEffect',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_ONLINE_CONTRACT.STAMP_VISIBLE, {
          attributeName: 'ShowSeminarsOnlineStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_ONLINE_CONTRACT.SIGNATURE_VISIBLE, {
          attributeName: 'ShowSeminarsOnlineSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_ONLINE_CONTRACT.STATE_CLASSIFIER, {
          attributeName: 'PageParameters_SeminarsOnlineStateClassifier',
          valueColumnName: 'GuidValue',
          defaultValueColumnName: 'lookup_default_value',
          valueConverter: getStateClassifierConverter
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_ONLINE_CONTRACT.CONTRACT_START_DATE, {
          attributeName: 'PageParameters_SeminarsOnlineContractDate',
          valueColumnName: 'DateValue',
          valueConverter: getContractDateConverter
        }
      ]
    ]);

  const getSeminarsOfflineUkraineContractPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_UKRAINE_CONTRACT.SHOW_AGREEMENT_EFFECT, {
          attributeName: 'ShowSeminarsOfflineUkraineEffect',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_UKRAINE_CONTRACT.STAMP_VISIBLE, {
          attributeName: 'ShowSeminarsOfflineUkraineStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_UKRAINE_CONTRACT.SIGNATURE_VISIBLE, {
          attributeName: 'ShowSeminarsOfflineUkraineSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_UKRAINE_CONTRACT.STATE_CLASSIFIER, {
          attributeName: 'PageParameters_SeminarsOfflineUkraineStateClassifier',
          valueColumnName: 'GuidValue',
          defaultValueColumnName: 'lookup_default_value',
          valueConverter: getStateClassifierConverter
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SEMINARS_OFFLINE_UKRAINE_CONTRACT.CONTRACT_START_DATE, {
          attributeName: 'PageParameters_SeminarsOfflineUkraineContractDate',
          valueColumnName: 'DateValue',
          valueConverter: getContractDateConverter
        }
      ]
    ]);

  const getSchoolSeminarPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.SHOW_AGREEMENT_EFFECT, {
          attributeName: 'ShowSchoolSeminarEffect',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.STAMP_VISIBLE, {
          attributeName: 'ShowSchoolSeminarStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.SIGNATURE_VISIBLE, {
          attributeName: 'ShowSchoolSeminarSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.PAYMENT_BASED_ON_SERVICE_ACT_VISIBLE, {
          attributeName: 'ShowSchoolSeminarPaymentBasedOnServiceAct',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.PAYMENT_WITHIN_THIRTY_DAYS_VISIBLE, {
          attributeName: 'ShowSchoolSeminarPaymentWithinThirtyDays',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.STATE_CLASSIFIER, {
          attributeName: 'PageParameters_SchoolSeminarStateClassifier',
          valueColumnName: 'GuidValue',
          defaultValueColumnName: 'lookup_default_value',
          valueConverter: getStateClassifierConverter
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.SCHOOL_SEMINAR_CONTRACT.CONTRACT_START_DATE, {
          attributeName: 'PageParameters_SchoolSeminarContractDate',
          valueColumnName: 'DateValue',
          valueConverter: getContractDateConverter
        }
      ]
    ]);

  const getDbLicenseAgreementExpertPlatformsPrintFormPageAttributesLoadConfig = ():
    Map<Guid, PrintFormSettingMetadata> => new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS.STAMP_VISIBLE, {
          attributeName: 'ShowDbLicenseAgreementExpertPlatformsStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS.SIGNATURE_VISIBLE, {
          attributeName: 'ShowDbLicenseAgreementExpertPlatformsSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS.SHOW_AGREEMENT_EFFECT, {
          attributeName: 'ShowDbLicenseAgreementExpertPlatformsEffect',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS.SHOW_STATE_CLASSIFIER, {
          attributeName: 'ShowDbLicenseAgreementExpertPlatformsStateClassifier',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS.SHOW_DURATION, {
          attributeName: 'ShowDbLicenseAgreementExpertPlatformsDuration',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.DB_LICENSE_AGREEMENT_EXPERT_PLATFORMS.CONTRACT_START_DATE, {
          attributeName: 'PageParameters_DbLicenseAgreementExpertPlatformsContractDate',
          valueColumnName: 'DateValue',
          valueConverter: getContractDateConverter
        }
      ]
    ]);

  const getCalculationPrintFormPageAttributesLoadConfig = ():
    Map<Guid, PrintFormSettingMetadata> => new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.CALCULATION.STAMP_VISIBLE, {
          attributeName: 'ShowCalculationStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.CALCULATION.SIGNATURE_VISIBLE, {
          attributeName: 'ShowCalculationSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.CALCULATION.CONTRACT_START_DATE, {
          attributeName: 'PageParameters_CalculationContractDate',
          valueColumnName: 'DateValue',
          valueConverter: getContractDateConverter
        }
      ]
    ]);

  const getWaybillPrintFormPageAttributesLoadConfig = ():
    Map<Guid, PrintFormSettingMetadata> => new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.WAYBILL.STAMP_VISIBLE, {
          attributeName: 'ShowWaybillStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.WAYBILL.SIGNATURE_VISIBLE, {
          attributeName: 'ShowWaybillSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.WAYBILL.INTERVAL_VISIBLE, {
          attributeName: 'ShowWaybillDuration',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.WAYBILL.PERIOD_VISIBLE, {
          attributeName: 'ShowWaybillPeriod',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ]
    ]);

  const getPeriodicalsPurchaseContractPrintFormPageAttributesLoadConfig = (): Map<Guid, PrintFormSettingMetadata> =>
    new Map<Guid, PrintFormSettingMetadata>([
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.CONTRACT_START_DATE_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractStartDate',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.PRESS_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractPress',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.NEWSPAPERS_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractNewspapers',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.PERIODICALS_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractPeriodicals',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.MAGAZINES_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractMagazines',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.TABLE_PART_INTERVAL_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractInterval',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.TABLE_PART_PERIOD_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractPeriod',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.CONTRACT_END_DATE_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractEndDate',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.SIGNATURE_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractSignature',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ],
      [
        constants.PRINT_FORM_SETTINGS.PERIODICALS_PURCHASE_CONTRACT.STAMP_VISIBLE, {
          attributeName: 'ShowPeriodicalsPurchaseContractStamp',
          valueColumnName: 'BooleanValue',
          defaultValueColumnName: 'boolean_default_value'
        }
      ]
    ]);

  const loadPrintFormPageAttributesFromDS = async($context: ViewModelContext) : Promise<void> => {
    const loadConfig = getPrintFormPageAttributesLoadConfig();
    const printFormRulesQuery = await getPrintFormSettingRulesQuery();
    const forms = getPrintForms();
    for (const [printFormId, printFormLoadConfig] of loadConfig) {
      if (forms!.some(x => x.PrintFormId === printFormId)) {
        for (const [settingId, metadata] of printFormLoadConfig) {
          await loadPageAttributeFromDS($context, printFormId, settingId, metadata, printFormRulesQuery);
        }
      }
    }
  };

  const savePrintFormPageAttributesToDS = async($context: ViewModelContext) : Promise<void> => {
    const loadConfig = getPrintFormPageAttributesLoadConfig();
    const forms = getPrintForms();
    for (const [printFormId, printFormLoadConfig] of loadConfig) {
      if (forms!.some(x => x.PrintFormId === printFormId)) {
        for (const [settingId, metadata] of printFormLoadConfig) {
          await savePageAttributeToDS($context, settingId, metadata);
        }
      }
    }
  };

  const loadPageAttributeFromDS = async(
    $context: ViewModelContext,
    printFormId: Guid,
    settingId: Guid,
    metadata: PrintFormSettingMetadata,
    printFormRulesQuery: GetPrintFormSettingRuleByBudgetaryQuery
  ) : Promise<void> => {
    const setting = await getPrintFormSettingFromDS(settingId);
    const defaultValue = metadata.defaultValueColumnName ? printFormRulesQuery?.print_form_setting_rule?.find(
      x => x?.print_form_setting_id === settingId)?.[metadata.defaultValueColumnName] : null;
    let value = setting ? await setting[metadata.valueColumnName] : defaultValue;
    if (!setting) {
      await createPrintFormSettingListValue(printFormId, settingId, value);
    }
    if (metadata.valueConverter) {
      value = await metadata.valueConverter(value);
    }
    await $context.setValue({ [metadata.attributeName]: value }, { silent: true });
  };

  const savePageAttributeToDS = async(
    $context: ViewModelContext,
    settingId: Guid,
    metadata: PrintFormSettingMetadata
  ) : Promise<void> => {
    const setting = await getPrintFormSettingFromDS(settingId);
    if (setting) {
      let attributeValue = await $context[metadata.attributeName];
      if (attributeValue && metadata.valueColumnName === 'GuidValue') {
        attributeValue = attributeValue?.value;
      }
      setting[metadata.valueColumnName] = attributeValue;
    }
  };

  const setPageAttributesVisibility = async($context: ViewModelContext) : Promise<void> => {
    const loadConfig = getPrintFormPageAttributesLoadConfig();
    const printFormRulesQuery = await getPrintFormSettingRulesQuery();
    const forms = getPrintForms();
    for (const [printFormId, printFormLoadConfig] of loadConfig) {
      if (forms!.some(x => x.PrintFormId === printFormId)) {
        for (const [settingId, metadata] of printFormLoadConfig) {
          $context[`Is${metadata.attributeName}Visible`] = printFormRulesQuery?.print_form_setting_rule?.find(
            x => x?.print_form_setting_id === settingId)?.is_visible ?? true;
        }
      }
    }
  };

  const deactivateUnusedContractDateRequired = async($context: ViewModelContext): Promise<void> => {
    for (const [, printFormLoadConfig] of getPrintFormPageAttributesLoadConfig()) {
      for (const [, metadata] of printFormLoadConfig) {
        if (metadata.valueColumnName === 'DateValue' &&
            !await $context[`Is${metadata.attributeName}Visible`]) {
          $context.disableAttributeValidator(metadata.attributeName, 'required');
        }
      }
    }
  };

  return [
    {
      request: 'crt.HandleViewModelInitRequest',
      handler: async(request: HandleViewModelInitRequest, next): Promise<any> => {
        const result = await next?.handle(request);
        await setFileExtensionOnInit(request.$context);
        setupFileExtensionFilter(request.$context);
        setupStateClassifierFilters(request.$context);
        setupIsFileExtensionComboBoxDisabled(request.$context);
        await onPageInitialized(request.$context);
        return result;
      }
    },
    {
      request: 'crt.HandleViewModelAttributeChangeRequest',
      handler: async(request: HandleViewModelAttributeChangeRequest, next): Promise<void> => {
        await next?.handle(request);
        if (request.silent && isPageParametersInitialized()) {
          await onPageInitializedPostponed(request.$context);
        }
      }
    },
    {
      request: 'crt.CancelRecordChangesRequest',
      handler: async(request: CancelRecordChangesRequest, next): Promise<unknown> => {
        const result = await next?.handle(request);
        await setFileExtensionOnInit(request.$context);
        await loadPrintFormPageAttributesFromDS(request.$context);
        return result;
      }
    }
  ];
};

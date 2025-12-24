import {
  ClosePageRequest,
  FreedomUIHandler, lcz, OldUIRequest, OpenPageRequest,
  runProcess
} from '@edenlabllc/sdk/ui/freedom-ui';
import {
  useDialog,
  useEffect, useInit, useQuery, useRequest, useState
} from '@edenlabllc/sdk/hooks';
import {
  BaseRequest,
  ComparisonType, FilterGroup, Guid, LookupValue, ViewModelContext
} from '@creatio-devkit/common';
import { GetCaseCallerCallNumberDocument, GetQueueItemByProcessIdDocument } from '../../../types';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { post } from '@edenlabllc/sdk/http';

export const Cases_FormPage = (): Array<FreedomUIHandler> => {
  const [id] = useState<Guid>('Id');
  const [serviceItem] = useState<LookupValue>('LookupAttribute_651gjhe');
  const [, setContact] = useState<LookupValue>('LookupAttribute_ctwt6pv');
  const [, setBtcRefusalReasonFilter] = useState<FilterGroup>('BtcRefusalReason_List_BusinessRule_Filter');
  const [, setOrderDocumentLinksListFilter] = useState<FilterGroup>('OrderDocumentLinksList_Filter');
  const [order] = useState<LookupValue>('BtcOrder');
  const [, setIsCreatePaidDocumentsButtonVisible] = useState<boolean>('IsCreatePaidDocumentsButtonVisible');
  const [queueItem] = useState<LookupValue | null>('PageParameter_QueueItem');

  useInit(async(context?: ViewModelContext): Promise<void> => {
    setupOrderDocumentLinksFilter();
    await initializeQueueItem(context!);
    await initializeIsCurrentUserAdmin(context!);
  });

  useEffect(() => {
    if (serviceItem()) {
      const filterGroup = new FilterGroup();
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, '[BtcRefusalReasonTypeLookup:BtcRefusalReason].BtcServiceItem', serviceItem().value
      );
      setBtcRefusalReasonFilter(filterGroup);
    }
  });

  useEffect(() => {
    setupOrderDocumentLinksFilter();
  });

  useEffect(() => {
    const visible = CURRENT_USER.hasRoles([
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT,
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR
    ]);
    setIsCreatePaidDocumentsButtonVisible(visible);
  });

  const onSearchContactButtonClick = async($context: ViewModelContext): Promise<void> => {
    const request = useRequest();
    await populateContactSearchDefaultValues();
    await request({
      type: 'crt.OpenLookupPageRequest',
      schemaName: 'EdlContactSearch_MiniPage',
      $context: $context,
      entitySchemaName: 'Contact',
      features: {
        create: {
          enabled: true
        }
      },
      afterClosed: searchContactAfterClosedCallback.bind(this)
    } as any);
  };

  const searchContactAfterClosedCallback = (selectedItem: LookupValue) : void => {
    setContact(selectedItem);
  };

  const populateContactSearchDefaultValues = async(): Promise<void> => {
    const defaultValues = [
      {
        attributeName: 'MobilePhoneAttribute',
        value: await fetchCaseCallerCallNumber()
      }
    ];
    window.localStorage.setItem('ContactSearchMiniPage_DefaultValues', JSON.stringify(defaultValues));
  };

  const fetchCaseCallerCallNumber = async(): Promise<string | null | undefined> => {
    const query = useQuery(GetCaseCallerCallNumberDocument);
    const call = (await query({
      caseId: id()
    })).call?.[0];
    return call?.caller_id;
  };

  const onCreatePaidDocumentsButtonClick = async(request: BaseRequest): Promise<void> => {
    await runProcess({
      processName: 'EdlPreparePaidDocumentsProcess',
      processRunType: 'RegardlessOfThePage',
      processParameters: {
        OrderId: order().value
      },
      $context: request.$context!,
      scopes: request.scopes
    } as any);
  };

  const setupOrderDocumentLinksFilter = (): void => {
    const filters = new FilterGroup();

    filters.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'Type', constants.FILES.TYPES.LINK
    );
    filters.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'Document.Order', order()?.value
    );

    if (!isDocxFilesEnabled()) {
      filters.addSchemaColumnFilterWithParameter(
        ComparisonType.Not_equal, 'EdlFileExtension', constants.FILES.EXTENSIONS.DOCX
      );
    }

    setOrderDocumentLinksListFilter(filters);
  };

  const isDocxFilesEnabled = (): boolean => CURRENT_USER.hasRoles([
    constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
    constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
  ]);
  const onFileDocumentClick = (request : any): void => {
    window.open(request?.link, '_blank')?.focus();
  };

  const getProcessData = async(): Promise<any> => {
    const oldUIRequest = useRequest<OldUIRequest>();
    const currentHistory = await oldUIRequest({
      type: 'crt.7XRequest',
      action: 'GetHistoryState'
    } as OldUIRequest) as any;
    const processExecData = currentHistory.state?.executionData;
    return processExecData?.[processExecData.currentProcElUId];
  };

  const initializeQueueItem = async(context: ViewModelContext): Promise<void> => {
    const processData = await getProcessData();
    if (!processData) {
      return;
    }

    const query = useQuery(GetQueueItemByProcessIdDocument);
    const result = await query({ processId: processData.processId });
    const queue_item = result?.queue_item?.[0];
    if (queue_item) {
      await context.setValue({
        PageParameter_QueueItem: {
          value: queue_item.id,
          displayValue: queue_item.caption!
        }
      }, {
        preventStateChange: true
      });
    }
  };

  const postponeQueueItem = async(): Promise<void> => {
    const response = await post('rest/QueuesService/PostponeQueueItem', {
      queueItemId: queueItem()!.value
    });
    if (!response.success) {
      return;
    }

    const message = response.data === 1
      ? lcz('queue.item.postpone_succeed')
      : lcz('queue.item.postpone_failed');
    const { showInfoDialog } = useDialog();
    await showInfoDialog(message!);
    const closePageRequest = useRequest<ClosePageRequest>();
    await closePageRequest({
      type: 'crt.ClosePageRequest'
    } as ClosePageRequest);
  };

  const loadQueueItemEditMiniPage = async(): Promise<void> => {
    const openPageRequest = useRequest<OpenPageRequest>();
    await openPageRequest({
      type: 'crt.OpenPageRequest',
      schemaName: 'EdlQueueItemNextProcessingDate_MiniPage',
      modelInitConfigs: [
        {
          action: 'edit',
          defaultValues: [
            {
              attributeName: 'QueueItemId',
              value: queueItem()!.value
            }
          ]
        }
      ]
    } as OpenPageRequest);
  };

  const initializeIsCurrentUserAdmin = async(context: ViewModelContext): Promise<void> => {
    await context.setValue({
      PageParameters_IsCurrentUserAdmin: CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR)
    },
    {
      preventStateChange: true
    });
  };

  return [
    {
      request: 'edl.SearchContactClickRequest',
      handler: async(request, next): Promise<void> => {
        await next?.handle(request);
        await onSearchContactButtonClick(request.$context);
      }
    },
    {
      request: 'edl.CreatePaidDocumentsClickRequest',
      handler: async(request, next): Promise<void> => {
        await next?.handle(request);
        await onCreatePaidDocumentsButtonClick(request);
      }
    },
    {
      request: 'edl.GetFileClickRequest',
      handler: async(request, next): Promise<void> => {
        await next?.handle(request);
        onFileDocumentClick(request);
      }
    },
    {
      request: 'edl.PostponeQueueItemRequest',
      handler: async(): Promise<void> => {
        await postponeQueueItem();
      }
    },
    {
      request: 'edl.ChangeQueueItemDateRequest',
      handler: async(): Promise<void> => {
        await loadQueueItemEditMiniPage();
      }
    }
  ];
};

export const Cases_FormPage_Converters = (): Record<string, (value: any) => any> => (
  {
    'edl.GetFileMenuItemCaptionConverter': function(extension : LookupValue) : string {
      if (extension?.value === constants.FILES.EXTENSIONS.PDF) {
        return lcz('files.open')!;
      } else {
        return lcz('files.download')!;
      }
    }
  });

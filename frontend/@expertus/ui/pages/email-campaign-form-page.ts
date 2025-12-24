import {
  Guid,
  LookupValue,
  ViewModelContext
} from '@creatio-devkit/common';
import {
  useEffect,
  useInit,
  useQuery,
  useRequest,
  useSave,
  useState,
  useSockets,
  useDefault
} from '@edenlabllc/sdk/hooks';
import {
  FreedomUIHandler,
  CardState,
  ClosePageRequest,
  lcz,
  FreedomUIValidator
} from '@edenlabllc/sdk/ui/freedom-ui';
import { constants } from '../../db/consts';
import * as _ from 'lodash';
import {
  GetEmailCampaignTemplateDocument,
  GetCampaignParametersDocument
} from '../../../types';
import { isBefore } from 'date-fns';

export const EdlEmailCampaign_FormPage = (): Array<FreedomUIHandler> => {
  const [id] = useState<Guid>('Id');
  const [, setFilter] = useState<string>('Filter');
  const [activeFolderTreeFilter] = useState<string>('AudienceContactsFolderTree_active_folder_filter');
  const [isEsputnikChannel, setIsEsputnikChannel] = useState<boolean>('IsEsputnikChannel');
  const [startDate] = useState<Date>('StartDate');
  const [templateChannel, setTemplateChannel] = useState<LookupValue>('Channel');
  const [template] = useState<LookupValue>('Template');
  const [cardState] = useState<CardState>('CardState');
  const [, setName] = useState<string>('Name');
  const [esputnikTemplate] = useState<string>('EsputnikTemplate');
  const [esputnikAccount] = useState<LookupValue>('EsputnikAccount');
  const [, setIsTemplateNotExistVisible] = useState<boolean>('IsTemplateNotExistInEsputnikLabelVisible');
  const [, setCampaignParameter] = useState<LookupValue>('CampaignParameter');

  const channel = useDefault<LookupValue>('Channel');

  const getEmailTemplateQuery = useQuery(GetEmailCampaignTemplateDocument);
  const getCampaignParametersQuery = useQuery(GetCampaignParametersDocument);

  useInit(async $context => {
    switch (cardState()) {
      case 'add':
        setTemplateChannel(channel());
        break;
      case 'edit':
        await setupCampaignParameters();
        break;
    }

    //DO NOT REMOVE. 8.1 introduced bug, where property will not track onChange if its getter is not triggered first
    $context?.AudienceContactsFolderTree_active_folder_filter;
  });

  const setupCampaignParameters = async(): Promise<void> => {
    const campaignParams =
      (await getCampaignParametersQuery({ email_campaignId: id() })).edl_campaign_parameter_in_mailing?.[0];
    if (campaignParams) {
      setCampaignParameter({
        displayValue: campaignParams?.mailing_id as string,
        value: campaignParams?.id as Guid
      });
    }
  };

  useEffect(async() => {
    if (cardState() === 'copy' && template()) {
      const result = (await getEmailTemplateQuery({
        id: template()?.value
      })).edl_email_campaign_template?.[0];
      setTemplateChannel({
        value: result?.channel?.id as Guid,
        displayValue: result?.channel?.name as string
      });
    }
  });

  useEffect(() => {
    const activeFilter = activeFolderTreeFilter();
    if (!isFolderTreeFilterEmpty(activeFilter)) {
      setFilter(activeFolderTreeFilter()!);
    }
  });

  useEffect(args => {
    setIsEsputnikChannel(templateChannel()?.value === constants.EMAIL_CAMPAIGN_TEMPLATE.CHANNEL.ESPUTNIK);
    setIsEsputnikAccountRequired(args?.$context);
  });

  useEffect(args => {
    updateName(args!.initial);
  });

  useSave(async(next, $context) => {
    await resetFolderTree($context!);
    return await next();
  });

  useSockets('SetEmailCampaignErrorVisible', message => {
    setIsTemplateNotExistVisible(message.Body.IsVisible);
  });

  useSockets('SetCampaignParameters', message => {
    setCampaignParameter({
      displayValue: message.Body.displayValue,
      value: message.Body.value
    });
  });

  const resetFolderTree = async($context: ViewModelContext): Promise<void> => {
    const folderTreeRequest = useRequest();
    await folderTreeRequest({
      type: 'crt.FolderTreeActiveFolderChangedRequest',
      $context: $context,
      filterData: undefined,
      folderTreeName: 'AudienceContactsFolderTree',
      id: undefined,
      isFavorite: undefined,
      name: undefined
    } as any);
  };

  const isFolderTreeFilterEmpty = (filter: string | undefined): boolean => _.isEmpty(filter) || filter === '{}';

  const setIsEsputnikAccountRequired = ($context : ViewModelContext | undefined): void => {
    if (isEsputnikChannel()) {
      $context!.enableAttributeValidator('EsputnikAccount', 'required');
    } else {
      $context!.disableAttributeValidator('EsputnikAccount', 'required');
    }
  };

  const updateName = (isInitial: boolean): void => {
    const startDateValue = startDate()?.toLocaleDateString() ?? '';
    const isEsputnikValue = isEsputnikChannel();
    const accountValue = esputnikAccount();
    const templateValue = esputnikTemplate();

    if (cardState() === 'edit' && isInitial) {
      return;
    }

    if (isEsputnikValue) {
      const esputnikAccountName = accountValue?.displayValue ?? '';
      const esputniktemplate = templateValue ?? '';
      setName(`${esputnikAccountName} ${esputniktemplate} ${startDateValue}`);
    } else {
      setName(startDateValue);
    }
  };

  return [
    {
      request: 'crt.FolderTreeVisibleRequest',
      handler: (request, next): Promise<void> => Promise.resolve()
    },
    {
      request: 'crt.ClosePageRequest',
      handler: async(request: ClosePageRequest, next) : Promise<void> => {
        await resetFolderTree(request.$context);
        await next?.handle(request);
      }
    }
  ];
};

export const EdlEmailCampaign_FormPage_Validators = (): Record<string, FreedomUIValidator> => {
  const startDateValidator = (value: Date | null)
    : null | Record<string, { message: string }> => {
    if (value && isBefore(value, new Date())) {
      const message = lcz('email_campaign.start_date_is_not_valid_message');
      return {
        'edl.StartDateValidator': { message: message }
      };
    }
    return null;
  };

  return {
    'edl.StartDateValidator': {
      validator: function(config: any) {
        return function(control: { value: any }) {
          return startDateValidator(control.value);
        };
      },
      params: [
        {
          name: 'message'
        }
      ],
      async: false
    }
  };
};

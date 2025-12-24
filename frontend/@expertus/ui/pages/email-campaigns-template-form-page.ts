import { ViewModelContext } from '@creatio-devkit/common';
import {
  useEffect, useInit, useRequest, useSave, useState
} from '@edenlabllc/sdk/hooks';
import {
  CardState,
  ClosePageRequest, FreedomUIHandler
} from '@edenlabllc/sdk/ui/freedom-ui';
import * as _ from 'lodash';

export const EdlEmailCampaignTemplate_FormPage = (): Array<FreedomUIHandler> => {
  const [, setFilter] = useState<string>('Filter');
  const [activeFolderTreeFilter] = useState<string | undefined>('ContactsFolderTree_active_folder_filter');
  const [cardState] = useState<CardState>('CardState');
  const [name, setName] = useState<string | undefined>('Name');

  useInit($context => {
    //DO NOT REMOVE. 8.1 introduced bug, where property will not track onChange if its getter is not triggered first
    $context?.ContactsFolderTree_active_folder_filter;
    if (cardState() === 'copy') {
      //DO NOT REMOVE. 8.1 introduced bug, where page validation not triggered in copy mode if add detail record
      triggerChanges();
    }
  });

  useEffect(() => {
    const activeFilter = activeFolderTreeFilter();
    if (!isFolderTreeFilterEmpty(activeFilter)) {
      setFilter(activeFolderTreeFilter()!);
    }
  });
  useSave(async(next, $context) => {
    await resetFolderTree($context!);
    return await next();
  });

  const resetFolderTree = async($context: ViewModelContext): Promise<void> => {
    const folderTreeRequest = useRequest();
    await folderTreeRequest({
      type: 'crt.FolderTreeActiveFolderChangedRequest',
      $context: $context,
      filterData: undefined,
      folderTreeName: 'ContactsFolderTree',
      id: undefined,
      isFavorite: undefined,
      name: undefined
    } as any);
  };

  const isFolderTreeFilterEmpty = (filter: string | undefined): boolean => _.isEmpty(filter) || filter === '{}';

  const triggerChanges = (): void => {
    const nameValue = name();
    setName('@@@@@@');
    setName(nameValue === null ? '' : nameValue);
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

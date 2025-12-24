import {
  useDefault,
  useDialog, useRequest
} from '@edenlabllc/sdk/hooks';
import { post } from '@edenlabllc/sdk/http';
import {
  ClosePageRequest, FreedomUIHandler, lcz
} from '@edenlabllc/sdk/ui/freedom-ui';

export const EdlActivityReassignOwnerNewDate_PreconfiguredPage = (): Array<FreedomUIHandler> => {
  const { showInfoDialog } = useDialog();
  const closePageRequest = useRequest<ClosePageRequest>();

  const type = useDefault<'filter' | 'select' | undefined>('Type');
  const newOwnerId = useDefault<string>('NewOwnerId');
  const esqJson = useDefault<string | undefined>('EsqJson');
  const selectedIds = useDefault<Array<string> | undefined>('SelectedIds');

  const submitSuccessMessage = lcz('activity.owner_change_started');

  const getNewDateForChangeOwner = (date: Date | undefined): string | null => {
    if (date) {
      const day = `0${date.getDate()}`.slice(- 2);
      const month = `0${date.getMonth() + 1}`.slice(- 2);
      const year = date.getFullYear();
      return `${year}-${month}-${day}`;
    }

    return null;
  };

  return [
    {
      request: 'crt.CanDiscardUnsavedDataRequest',
      handler: (request, next): Promise<boolean> => Promise.resolve(true)
    },
    {
      request: 'edl.ReassignOwnerConfirmClicked',
      handler: async(request, next): Promise<void> => {
        const newDate = await request.$context.NewDate as Date | undefined;

        if (type() === 'filter') {
          const response = await post('api/activities/owners/reassign/filter', {
            filter: esqJson(),
            newOwnerId: newOwnerId(),
            newDate: getNewDateForChangeOwner(newDate)
          });
          if (response.success) {
            await showInfoDialog(submitSuccessMessage!);
          }
        }

        if (type() === 'select') {
          const response = await post('api/activities/owners/reassign/selected', {
            selectedIds: selectedIds(),
            newOwnerId: newOwnerId(),
            newDate: getNewDateForChangeOwner(newDate)
          });
          if (response.success) {
            await showInfoDialog(submitSuccessMessage!);
          }
        }

        await closePageRequest({
          type: 'crt.ClosePageRequest',
          $context: request.$context,
          scopes: request.scopes
        });
      }
    }
  ];
};

import {
  FreedomUIHandler, FreedomUIValidator, OldUIRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import {
  useDefault, useDialog, useMutation, useRequest, useState
} from '@edenlabllc/sdk/hooks';
import { UpdateQueueItemNextProcessingDateDocument } from '../../../types';
import { Guid } from '@creatio-devkit/common';

export const EdlQueueItemNextProcessingDate_MiniPage = (): Array<FreedomUIHandler> => {
  const [newNextProcessingDate] = useState<Date>('PageParameter_NextProcessingDate');
  const queueItemId = useDefault<Guid>('QueueItemId');

  const updateQueueItemDate = async(): Promise<void> => {
    const mutation = useMutation(UpdateQueueItemNextProcessingDateDocument);
    await mutation({
      id: queueItemId(),
      nextProcessingDate: newNextProcessingDate()
    });
  };

  const validate = async(context: any): Promise<boolean> => {
    const validationResults = context.validate() as
      Record<string, Record<string, { message: string }>>;
    const validationResult = Object.values(validationResults)[0];
    if (!validationResult) {
      return true;
    }

    const message = Object.values(validationResult)[0].message;
    const { showInfoDialog } = useDialog();
    await showInfoDialog(message);
    return false;
  };

  const gotoOperatorSingleWindow = async(): Promise<void> => {
    const oldUIRequest = useRequest<OldUIRequest>();
    await oldUIRequest({
      type: 'crt.7XRequest',
      action: 'PushHistoryState',
      hash: 'OperatorSingleWindowModule/'
    } as any);
  };

  return [
    {
      request: 'edl.SaveQueueItemDateRequest',
      async handler(request: any, next): Promise<void> {
        if (!await validate(request.$context)) {
          return;
        }

        await updateQueueItemDate();
        await gotoOperatorSingleWindow();
      }
    }
  ];
};

export const EdlQueueItemNextProcessingDate_MiniPage_Validators =
  (): Record<string, FreedomUIValidator> => {
    const nextProcessingDateValidator = (value: Date | null, message: string)
      : null | Record<string, { message: string }> => {
      if (!value) {
        return null;
      }

      if (value <= new Date()) {
        return {
          'edl.NextProcessingDateValidator': { message: message }
        };
      }
      return null;
    };

    return {
      'edl.NextProcessingDateValidator': {
        validator: function(config: any) {
          return function(control: { value: any }) {
            return nextProcessingDateValidator(control.value, config.message);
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

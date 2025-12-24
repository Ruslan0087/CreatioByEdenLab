import { FreedomUIHandler, lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import {
  useDialog,
  useSave,
  useState
} from '@edenlabllc/sdk/hooks';
import {
  LookupValue
} from '@creatio-devkit/common';
import { post } from '@edenlabllc/sdk/http';

export const EdlUpdateContactsJob_MiniPage = (): Array<FreedomUIHandler> => {
  const { showInfoDialog } = useDialog();
  const [currentJob] = useState<LookupValue>('CurrentJob');
  const [newJob] = useState<LookupValue>('NewJob');

  useSave(async next => {
    await callUpdateContactsJobService();
    return await next();
  });

  const callUpdateContactsJobService = async(): Promise<void> => {
    const response = await post('api/v1/contacts/job', {
      currentJobId: currentJob().value,
      newJobId: newJob().value
    });
    if (!response.success) {
      await showInfoDialog(response.data.detail ?? response.data.title);
      return;
    }
    await showInfoDialog(lcz('contact.contacts_job_was_updated_message')!);
  };

  return [];
};

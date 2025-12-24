import {
  FreedomUIHandler
} from '@edenlabllc/sdk/ui/freedom-ui';
import {
  useEffect, useQuery, useState
} from '@edenlabllc/sdk/hooks';
import { GetBtcBankNameDocument } from '../../../types';
import { LookupValue } from '@creatio-devkit/common';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';

export const AccountBillingInfo_MiniPage = (): Array<FreedomUIHandler> => {
  const [accountNumber] = useState<string>('BtcAccountNumber');
  const [mfo, setMfo] = useState<string>('BtcMFO');
  const [, setBank] = useState<string>('BtcBank');
  const [, setIsAttachmentPanelVisible] = useState<boolean>('IsAttachmentPanelVisible');
  const [, setAttachmentListDisabled] = useState<boolean>('AttachmentListDisabled');
  const [accountType] = useState<LookupValue>('AccountType');

  const getBankNameQuery = useQuery(GetBtcBankNameDocument);

  useEffect(args => {
    if (accountNumber() && !args?.initial) {
      setMfo(accountNumber().substring(4, 10));
    }
  });

  useEffect(async args => {
    if (mfo() && !args?.initial) {
      const btcBank = (await getBankNameQuery({ btcCode: mfo() })).btc_bank?.[0];
      setBank(btcBank?.name ?? '');
    }
  });

  useEffect(args => {
    if (accountType()) {
      const visible = accountType().value === constants.ACCOUNTS.TYPES.OUR_COMPANY;
      setIsAttachmentPanelVisible(visible);
    }
    const disabled = !CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
    setAttachmentListDisabled(disabled);
  });

  return [];
};

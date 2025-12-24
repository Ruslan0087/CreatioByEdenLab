import {
  ComparisonType, FilterGroup, LookupValue
} from '@creatio-devkit/common';
import {
  useDialog,
  useEffect, useInit, useState
} from '@edenlabllc/sdk/hooks';
import {
  CardState, FreedomUIHandler,
  runProcess
} from '@edenlabllc/sdk/ui/freedom-ui';

export const EdlReceipts_FormPage = (): Array<FreedomUIHandler> => {
  const { showInfoDialog } = useDialog();

  const [cardState] = useState<CardState>('CardState');
  const [, setIsManualRecord] = useState<boolean>('BtcIsManualRecord');
  const [supplier] = useState<LookupValue | null>('BtcSupplier');
  const [account] = useState<LookupValue | null>('BtcAccount');
  const [contact] = useState<LookupValue | null>('BtcContact');
  const [, setOrdersOrganizationFilter] =
    useState<FilterGroup | null>('OrdersList_Organization_PredefinedFilter');
  const [, setOrdersAccountFilter] =
    useState<FilterGroup>('OrdersList_Account_PredefinedFilter');
  const [, setOrdersContactFilter] =
    useState<FilterGroup>('OrdersList_Contact_PredefinedFilter');

  useInit(() => {
    if (cardState() === 'add') {
      setIsManualRecord(true);
    }
  });

  useEffect(() => {
    const filterGroup = new FilterGroup();
    if (supplier()) {
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'BtcOrganization', supplier()
      );
    } else {
      filterGroup.addSchemaColumnIsNullFilter('BtcOrganization');
    }

    setOrdersOrganizationFilter(filterGroup);
  });

  useEffect(() => {
    const accountValue = account();
    const filterGroup = new FilterGroup();
    if (accountValue) {
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'Account', accountValue
      );
    }

    setOrdersAccountFilter(filterGroup);
  });

  useEffect(() => {
    const contactValue = contact();
    const filterGroup = new FilterGroup();
    if (contactValue) {
      filterGroup.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'Contact', contactValue
      );
    }
    setOrdersContactFilter(filterGroup);
  });

  return [
    {
      request: 'edl.CreateServiceOperationButtonClickRequest',
      handler: async(request, next): Promise<void> => {
        const selectedOrder = await request.$context.GridDetail_hwecvbi_ActiveRow;
        const mainReceiptId = await request.$context.Id;

        if (!selectedOrder) {
          const message = await request.$context.Resources.Strings.NoOrderSelectedMessage;
          await showInfoDialog(message);
          return;
        }

        await runProcess({
          processName: 'BtcCreateNewReceiptProcess',
          processRunType: 'RegardlessOfThePage',
          processParameters: {
            OrderId: selectedOrder,
            ReceiptId: mainReceiptId
          },
          $context: request.$context,
          scopes: request.scopes
        });

        await next?.handle(request);
      }
    }
  ];
};

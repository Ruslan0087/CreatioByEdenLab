import { FreedomUIHandler, lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import {
  ComparisonType, FilterGroup, LookupValue
} from '@creatio-devkit/common';
import {
  useEffect, useInit, useState
} from '@edenlabllc/sdk/hooks';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';

export const Documents_FormPage = (): Array<FreedomUIHandler> => {
  const [, setAttachmentListTypeFilter] = useState<FilterGroup>('AttachmentList_TypeFilter');
  const [, setDocumentLinkListTypeFilter] = useState<FilterGroup>('DocumentLinkList_TypeFilter');
  const [, setDocumentLinkDeleteBulkActionDisabled] = useState<boolean>('DocumentLinkDeleteBulkActionDisabled');
  const [orderStage] = useState<LookupValue>('OrderStage');

  useInit(() => {
    setupAttachmentListTypeFilter();
    setupDocumentLinkListTypeFilter();
    setupDocumentLinkDeleteBulkActionDisabled();
  });

  const setupAttachmentListTypeFilter = (): void => {
    const filters = new FilterGroup();
    filters.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'Type', constants.FILES.TYPES.FILE
    );

    setAttachmentListTypeFilter(filters);
  };

  const setupDocumentLinkListTypeFilter = (): void => {
    const filters = new FilterGroup();
    filters.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'Type', constants.FILES.TYPES.LINK
    );

    if (!CURRENT_USER.hasRoles([
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
    ])) {
      filters.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'EdlFileExtension', constants.FILES.EXTENSIONS.PDF
      );
    }

    setDocumentLinkListTypeFilter(filters);
  };

  const setupDocumentLinkDeleteBulkActionDisabled = (): void => {
    const userHasNecessaryRole = CURRENT_USER.hasRoles([
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
    ]);
    const blockedStages = [
      constants.ORDER.STAGE.PAID,
      constants.ORDER.STAGE.CANCELLED
    ];

    orderStage()
      ? setDocumentLinkDeleteBulkActionDisabled(blockedStages.includes(orderStage().value) || !userHasNecessaryRole)
      : setDocumentLinkDeleteBulkActionDisabled(!userHasNecessaryRole);
  };

  const onFileDocumentClick = (request : any): void => {
    window.open(request?.link, '_blank')?.focus();
  };

  return [
    {
      request: 'edl.GetFileClickRequest',
      handler: async(request, next): Promise<void> => {
        await next?.handle(request);
        onFileDocumentClick(request);
      }
    }
  ];
};

export const Documents_FormPage_Converters = (): Record<string, (value: any) => any> => ({
  'edl.GetFileMenuItemCaptionConverter': function(extension : LookupValue) : string {
    if (extension?.value === constants.FILES.EXTENSIONS.PDF) {
      return lcz('files.open')!;
    } else {
      return lcz('files.download')!;
    }
  }
});

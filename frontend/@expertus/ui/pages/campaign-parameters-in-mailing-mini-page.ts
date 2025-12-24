import { FreedomUIHandler } from '@edenlabllc/sdk/ui/freedom-ui';
import {
  ComparisonType, FilterGroup, LookupValue
} from '@creatio-devkit/common';
import { useState, useEffect } from '@edenlabllc/sdk/hooks';

export const EdlCampaignParameterInMailing_MiniPage = (): Array<FreedomUIHandler> => {
  const [, setSysModuleReportFilter] = useState<FilterGroup>('SysModuleReport_List_BusinessRule_Filter');
  const [sysModuleReport, setSysModuleReport] = useState<LookupValue | null>('SysModuleReport');
  const [lot] = useState<LookupValue>('Lot');
  const [id] = useState<string>('Id');
  const [, setMailingId] = useState<string>('MailingId');

  useEffect(() => {
    setMailingId(id()?.replace(/-/g, '') + sysModuleReport()?.value.replace(/-/g, ''));
    setupSysModuleReportFilter();
  });

  useEffect(args => {
    if ((lot() || !lot()) && !args?.initial) {
      setSysModuleReport(null);
    }
  });

  const setupSysModuleReportFilter = (): void => {
    const filterGroup = new FilterGroup();

    filterGroup.addSchemaColumnFilterWithParameter(
      ComparisonType.Equal, 'ConvertInPDF', true
    );

    if (lot()?.value) {
      const logOrganizationFilter = new FilterGroup();
      logOrganizationFilter.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'BtcBtcLot', lot()?.value
      );
      logOrganizationFilter.addSchemaColumnFilterWithParameter(
        ComparisonType.Equal, 'IsOnlineSaleAllowed', true
      );

      const organizationFilter = new FilterGroup();
      organizationFilter.addExistsFilter('[BtcLotOrganization:BtcOrganization:Organization].Id', logOrganizationFilter);

      filterGroup.addExistsFilter('[EdlOrganizationTemplateOnlineOrder:Template:Id].Id', organizationFilter);
      filterGroup.items.OrganizationFilter = organizationFilter;
    }

    setSysModuleReportFilter(filterGroup);
  };

  return [];
};

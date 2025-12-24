import { BaseSection } from '@edenlabllc/sdk/ui/7x';
import { createEqualsFilter } from '@edenlabllc/sdk/db/filters';
import { FilterGroup } from '@edenlabllc/sdk/db/filters';

export default class BaseSectionV2 extends BaseSection {
  public constructor() {
    super('');
  }

  /**
   *@inheritDoc PrintReportUtilities#getModulePrintFormsESQ
   *@override
   */
  public getModulePrintFormsESQ(): any {
    const esq = this.callBase(arguments);
    const filters: FilterGroup = esq.filters;
    filters.addItem(createEqualsFilter('ConvertInPDF', false));
    return esq;
  }
}

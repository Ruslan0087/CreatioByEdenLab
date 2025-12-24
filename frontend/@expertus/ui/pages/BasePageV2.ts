import { BasePage } from '@edenlabllc/sdk/ui/7x';
import { FilterGroup } from '@edenlabllc/sdk/db/filters';
import { createEqualsFilter } from '@edenlabllc/sdk/db/filters';

export default class BasePageV2 extends BasePage {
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

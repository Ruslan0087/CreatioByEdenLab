import {
  Attributes,
  BasePage,
  View
} from '@edenlabllc/sdk/ui/7x';
import { constants } from '../../db/consts';
import {
  createEqualsFilter, createFilterGroup, FilterGroup
} from '@edenlabllc/sdk/db/filters';

export default class EdlNomenclatureAndContractDetailPage extends BasePage {
  public constructor() {
    super('EdlNomenclatureAndContractDetail');
  }

  public override attributes: Attributes = {
    Nomenclature: {
      lookupListConfig: {
        filter: this.getNomenclatureFilters
      }
    }
  };

  public getNomenclatureFilters(): FilterGroup {
    const filterGroup = createFilterGroup();
    filterGroup.addItem(createEqualsFilter('Category', constants.PRODUCT.CATEGORIES.NOMENCLATURE));
    return filterGroup;
  }

  public override diff?: Array<View> | undefined = [
    {
      operation: 'insert',
      name: 'Nomenclature',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 0,
          row: 0,
          layoutName: 'Header'
        },
        bindTo: 'Nomenclature'
      },
      parentName: 'Header',
      propertyName: 'items',
      index: 0
    },
    {
      operation: 'insert',
      name: 'ContractNumber',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 0,
          layoutName: 'Header'
        },
        bindTo: 'ContractNumber'
      },
      parentName: 'Header',
      propertyName: 'items',
      index: 0
    },
    {
      operation: 'insert',
      name: 'ContractDate',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 0,
          row: 1,
          layoutName: 'Header'
        },
        bindTo: 'ContractDate'
      },
      parentName: 'Header',
      propertyName: 'items',
      index: 0
    },
    {
      operation: 'insert',
      name: 'IsActual',
      values: {
        layout: {
          colSpan: 12,
          rowSpan: 1,
          column: 12,
          row: 1,
          layoutName: 'Header'
        },
        bindTo: 'IsActual'
      },
      parentName: 'Header',
      propertyName: 'items',
      index: 0
    },
    {
      operation: 'remove',
      name: 'TabsContainer'
    }
  ];
}

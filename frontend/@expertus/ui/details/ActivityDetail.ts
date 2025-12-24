import {
  Attributes, BaseDetail, ViewModelColumnType, View, ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import { DataValueType } from '@creatio-devkit/common';
import {
  createEqualsFilter, createFilterGroup, FilterGroup
} from '@edenlabllc/sdk/db/filters';

export default class ActivityDetail extends BaseDetail {
  private $ShowArchived: boolean;

  public constructor() {
    super('Activity');
  }

  protected override attributes: Attributes = {
    ShowArchived: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      onChange: 'onShowArchivedChanged',
      value: false
    }
  };

  public override diff: Array<View> = [
    {
      operation: 'remove',
      name: 'AddRecordButton'
    },
    {
      operation: 'insert',
      name: 'FilterContainer',
      parentName: 'Detail',
      propertyName: 'tools',
      values: {
        itemType: ViewItemType.CONTAINER,
        items: [],
        wrapClass: ['show-archived-filter-container']
      }
    },
    {
      operation: 'insert',
      name: 'ShowArchived',
      parentName: 'FilterContainer',
      propertyName: 'items',
      values: {
        caption: { bindTo: 'Resources.Strings.ShowArchivedFilterCaption' },
        styles: { width: '300%' }
      }
    }
  ];

  /**
   * @inheritDoc GridUtilitiesV2#getFilters
   * @override
   */
  public getFilters(): FilterGroup {
    const filters = this.callBase(arguments) as FilterGroup;
    filters.addItem(this.getArchivedActivitiesFilter());
    return filters;
  }

  public getArchivedActivitiesFilter(): FilterGroup {
    const filterGroup = createFilterGroup();
    if (!this.$ShowArchived) {
      filterGroup.addItem(createEqualsFilter('BtcIsArchival', false));
    }
    return filterGroup;
  }

  public onShowArchivedChanged(): void {
    this.set('ActiveRow', null);
    this.reloadGridData();
  }
}

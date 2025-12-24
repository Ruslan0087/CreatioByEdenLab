import {
  BaseDetail, View, ViewItemType
} from '@edenlabllc/sdk/ui/7x';
import {
  createEqualsFilter, createFilterGroup, createNotEqualsFilter, FilterGroup
} from '@edenlabllc/sdk/db/filters';
import { constants } from '../../db/consts';
import { CURRENT_USER } from '@edenlabllc/sdk/users';

export default class DocumentLinkDetail extends BaseDetail {
  public constructor() {
    super('DocumentFile');
  }

  /**
   * @inheritDoc ConfigurationGridUtilities#onActiveRowAction
   * @override
   */
  public onActiveRowAction(buttonTag) : void {
    this.callBase(arguments);
    switch (buttonTag) {
      case 'download':
        this.downloadFileButtonClick();
        break;
    }
  }

  /**
   * @inheritDoc GridUtilities#getGridRowViewModelClassName
   * @override
   */
  public getGridRowViewModelClassName(): string {
    return 'Edenlab.DocumentLinkGridRowViewModel';
  }

  /**
   * @inheritDoc GridUtilities#initQueryColumns
   * @override
   */
  public initQueryColumns(esq) : void {
    this.callBase(arguments);
    if (!esq.columns.contains('EdlFileExtension')) {
      esq.addColumn('EdlFileExtension');
    }
  }

  /**
   * @inheritDoc GridUtilitiesV2#getFilters
   * @override
   */
  public getFilters(): FilterGroup {
    const filters = this.callBase(arguments) as FilterGroup;
    filters.addItem(this.getLinksFilter());
    return filters;
  }

  public getLinksFilter(): FilterGroup {
    const filterGroup = createFilterGroup();

    const typeFilter = createEqualsFilter('Type', constants.FILES.TYPES.LINK);
    filterGroup.addItem(typeFilter);

    if (!this.isDocxFilesEnabled()) {
      const extensionFilter = createNotEqualsFilter('EdlFileExtension', constants.FILES.EXTENSIONS.DOCX);
      filterGroup.addItem(extensionFilter);
    }

    return filterGroup;
  }

  public isDocxFilesEnabled(): boolean {
    const docxRoles = [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.CUSTOMER_SERVICE_GROUP_ACCOUNTANT
    ];

    return CURRENT_USER.roles.some(x => docxRoles.includes(x));
  }

  public downloadFileButtonClick(): void {
    window.open(this.getActiveRow().values.Name, '_blank')?.focus();
  }

  public override diff?: Array<View> = [
    {
      operation: 'merge',
      name: 'DataGrid',
      parentName: 'DataGridContainer',
      propertyName: 'items',
      values: {
        itemType: ViewItemType.GRID,
        activeRowAction: { bindTo: 'onActiveRowAction' },
        activeRowActions: [
          {
            className: 'Terrasoft.Button',
            style: 'blue',
            caption: { bindTo: 'getDownloadFileButtonCaption' },
            tag: 'download'
          }
        ]
      }
    }
  ];
}

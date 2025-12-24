import {
  BaseDetail
} from '@edenlabllc/sdk/ui/7x';
import { DataValueType } from '@creatio-devkit/common';
import {
  Attributes, ViewModelColumnType, View
} from '@edenlabllc/sdk/ui/7x';

export default class BaseEditableDetail extends BaseDetail {
  public constructor(entitySchemaName?: string) {
    super(entitySchemaName ?? '');
  }

  public override mixins: Record<string, any> = {
    ConfigurationGridUtilities: 'Terrasoft.ConfigurationGridUtilities'
  };

  public override attributes: Attributes = {
    IsEditable: {
      dataValueType: DataValueType.Boolean,
      type: ViewModelColumnType.VIRTUAL_COLUMN,
      value: true
    }
  };

  public override diff?: Array<View> = [
    {
      operation: 'merge',
      name: 'DataGrid',
      values: {
        className: 'Terrasoft.ConfigurationGrid',
        generator: 'ConfigurationGridGenerator.generatePartial',
        generateControlsConfig: { bindTo: 'generateActiveRowControlsConfig' },
        changeRow: { bindTo: 'changeRow' },
        unSelectRow: { bindTo: 'unSelectRow' },
        onGridClick: { bindTo: 'onGridClick' },
        activeRowActions: [
          {
            className: 'Terrasoft.Button',
            style: 'transparent',
            tag: 'save',
            markerValue: 'save',
            imageConfig: { bindTo: 'Resources.Images.SaveIcon' }
          },
          {
            className: 'Terrasoft.Button',
            style: 'transparent',
            tag: 'cancel',
            markerValue: 'cancel',
            imageConfig: { bindTo: 'Resources.Images.CancelIcon' }
          },
          {
            className: 'Terrasoft.Button',
            style: 'transparent',
            tag: 'remove',
            markerValue: 'remove',
            imageConfig: { bindTo: 'Resources.Images.RemoveIcon' }
          }
        ],
        initActiveRowKeyMap: { bindTo: 'initActiveRowKeyMap' },
        activeRowAction: { bindTo: 'onActiveRowAction' },
        multiSelect: { bindTo: 'MultiSelect' }
      }
    }
  ];
}

import { BaseRequest } from '@creatio-devkit/common';

export interface LoadAdvancedFilterRequest extends BaseRequest {
  type: 'edl.LoadAdvancedFilterRequest',
  renderTo: string
  moduleId: string
}

export interface LoadAdvancedFilterValuesRequest extends BaseRequest {
  type: 'edl.LoadAdvancedFilterValuesRequest',
  rootSchemaName: string,
  value: string
  moduleId: string
}

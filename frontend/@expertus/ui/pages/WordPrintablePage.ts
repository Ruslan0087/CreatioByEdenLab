import { BasePage, View } from '@edenlabllc/sdk/ui/7x';

export default class WordPrintablePage extends BasePage {
  public constructor() {
    super('SysModuleReport');
  }

  public override diff: Array<View> = [
    {
      operation: 'insert',
      name: 'ConvertInPDF',
      values: {
        layout: {
          colSpan: 24,
          column: 0,
          row: 5
        }
      },
      parentName: 'ProfileContainer',
      propertyName: 'items'
    }
  ];
}

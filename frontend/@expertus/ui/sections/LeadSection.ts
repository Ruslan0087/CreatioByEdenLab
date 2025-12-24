import {
  BaseSection, View, ViewItemType
} from '@edenlabllc/sdk/ui/7x';

export default class LeadSection extends BaseSection {
  public constructor() {
    super('Lead');
  }

  protected override diff: Array<View> = [
    {
      operation: 'insert',
      name: 'CreateOrderButton',
      values: {
        itemType: ViewItemType.BUTTON,
        caption: { bindTo: 'getCreateOrderButtonCaption' },
        style: 'green',
        click: { bindTo: 'onCardAction' },
        tag: 'onCreateOrderButtonClick',
        enabled: { bindTo: 'getIsCreateOrderButtonEnabled' }
      },
      parentName: 'CombinedModeActionButtonsCardLeftContainer',
      propertyName: 'items',
      index: 9
    }
  ];
}

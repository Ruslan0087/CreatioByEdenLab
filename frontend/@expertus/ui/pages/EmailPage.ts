import { Attributes, BasePage } from '@edenlabllc/sdk/ui/7x';
import { Guid, LookupValue } from '@creatio-devkit/common';
import { CURRENT_USER } from '@edenlabllc/sdk/users';

export default class EmailPage extends BasePage {
  public constructor() {
    super('Activity');
  }

  private $Owner?: LookupValue;
  private $Contact?: LookupValue;
  private $ActivityConnection?: LookupValue;

  public override attributes: Attributes = {
    Contact: {
      lookupListConfig: {
        columns: ['Email']
      },
      onChange: 'onContactChange'
    }
  };

  /**
   * @inheritDoc BasePageV2#onEntityInitialized
   * @override
   */
  public onEntityInitialized(): void {
    this.callBase(arguments);
    this.setDefaultOwner();
    this.setRecipient();
  }

  /**
   * @inheritdoc EmailRelationsMixin#updateSenderContactEmail.
   * @override
   */
  public updateSenderContactEmail(contactId: Guid, callback: Function, scope: any) : void {
    const boundCallback = callback.bind(scope);
    boundCallback();
  }

  public setDefaultOwner(): void {
    if (this.isNewMode() && !this.$Owner) {
      this.$Owner = CURRENT_USER.contact;
    }
  }

  public async setRecipient(): Promise<void> {
    if (this.isNewMode() && this.$ActivityConnection && this.$Contact) {
      await this.loadLookupDisplayValueAsync('Contact', this.$Contact?.value);
    }
  }
}

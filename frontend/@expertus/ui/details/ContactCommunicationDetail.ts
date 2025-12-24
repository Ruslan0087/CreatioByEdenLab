import { BaseDetail, Messages } from '@edenlabllc/sdk/ui/7x';
import { constants } from '../../db/consts';
import { useDialog } from '@edenlabllc/sdk/hooks';
import { Guid } from '@creatio-devkit/common';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';
import { formatString } from 'typescript-string-operations';

export default class ContactCommunicationDetail extends BaseDetail {
  protected getTypeButtonConfig = (typeMenuItems: Array<any>): any => {};
  protected getIconTypeButtonConfig = (): any => {};
  protected _getCommunicationEditItemViewConfig = (viewModelItem: any): any => {};
  private $Collection?: any;

  public constructor() {
    super('ContactCommunication');
  }

  protected override messages: Messages = {
    GetContactVerifiedPhone: {
      mode: 'ptp',
      direction: 'publish'
    }
  };

  public init(): void {
    this.callBase(arguments);
    this.set('BaseCommunicationViewModelClassName', 'Edenlab.ContactCommunicationViewModel');
  }

  public getItemViewConfig(): void {
    this.callBase(arguments);
    this.disableCommunicationTypeChangingAbility(arguments);
  }

  public disableCommunicationTypeChangingAbility(args: any): void {
    const [itemViewConfig, communicationItem] = args;
    const columnsValues = this.sandbox.publish('GetContactVerifiedPhone', null, [this.sandbox.id]);

    const isVerifiedPhone =
        columnsValues?.EdlIsMobilePhoneVerified &&
        communicationItem.$Number === columnsValues?.MobilePhone &&
        communicationItem.$CommunicationType?.value === constants.COMMUNICATION_TYPE.MOBILE_PHONE;

    itemViewConfig.config.items.forEach(item => {
      if (item.selectors && item.selectors.wrapEl === '#type') {
        item.menu.visible = !isVerifiedPhone;
      }
    });
  }

  /**
   * @inheritdoc ContactCommunicationDetail#initMasterDetailColumnMapping
   * @overridden
   */
  public initMasterDetailColumnMapping(): void {
    this.set('MasterDetailColumnMapping', [
      {
        CommunicationType: constants.COMMUNICATION_TYPE.EMAIL_MAIN,
        MasterEntityColumn: 'Email'
      },
      {
        CommunicationType: constants.COMMUNICATION_TYPE.PHONE,
        MasterEntityColumn: 'Phone'
      },
      {
        CommunicationType: constants.COMMUNICATION_TYPE.MOBILE_PHONE,
        MasterEntityColumn: 'MobilePhone'
      },
      {
        CommunicationType: constants.COMMUNICATION_TYPE.HOME_PHONE,
        MasterEntityColumn: 'HomePhone'
      },
      {
        CommunicationType: constants.COMMUNICATION_TYPE.SKYPE,
        MasterEntityColumn: 'Skype'
      }
    ]);
  }

  /**
   * @inheritDoc BaseCommunicationDetail#updateMasterEntityColumn
   * @override
   */
  public updateMasterEntityColumn(item : any, masterEntityColumnName: any) : void {
    const columnsValues = this.sandbox.publish('GetContactVerifiedPhone', null, [this.sandbox.id]);

    if (columnsValues?.EdlIsMobilePhoneVerified && masterEntityColumnName === 'MobilePhone') {
      return;
    } else {
      this.callBase(arguments);
    }
  }

  /**
   * @inheritDoc BaseCommunicationDetail#deleteItem
   * @override
   */
  public deleteItem(item: any): void {
    const columnsValues = this.sandbox.publish('GetContactVerifiedPhone', null, [this.sandbox.id]);

    if (columnsValues?.EdlIsMobilePhoneVerified &&
      item.values?.Number === columnsValues?.MobilePhone &&
      item.values?.CommunicationType === constants.COMMUNICATION_TYPE.MOBILE_PHONE) {
      const { showInfoDialog } = useDialog();
      const message = lcz('contact_communication.cannot_delete_a_verified_number_error_message')!;
      showInfoDialog(message);
    } else {
      this.callBase(arguments);
    }
  }

  /**
   * @inheritDoc BaseCommunicationDetail#getCommunicationItemViewConfig
   * @override
   */
  public getCommunicationItemViewConfig(viewModelItem: any): any {
    const itemViewConfig = this.callBase(arguments);
    if (viewModelItem.get('CommunicationType')?.value === constants.COMMUNICATION_TYPE.EMAIL_MAIN) {
      this.changeTypeButtonConfigForMainEmail(itemViewConfig, viewModelItem);
    }
    if (viewModelItem.get('CommunicationType')?.value === constants.COMMUNICATION_TYPE.MOBILE_PHONE) {
      this.changeTypeButtonConfigForMobilePhone(itemViewConfig, viewModelItem);
    }
    return itemViewConfig;
  }

  /**
   * @inheritDoc BaseCommunicationDetail#getTypeMenuItems
   * @override
   */
  public getTypeMenuItems(): any {
    const typeMenuItems = this.callBase(arguments);
    return typeMenuItems.filter((x: any) => x.tag !== constants.COMMUNICATION_TYPE.EMAIL_MAIN);
  }

  /**
   * @inheritDoc BaseCommunicationDetail#getTypeMenuItems
   * @override
   */
  public addItem(communicationTypeId: Guid): any {
    if (this.canAddCommunication(communicationTypeId)) {
      return this.callBase(arguments);
    } else {
      const { showInfoDialog } = useDialog();
      showInfoDialog(this.getLocalizedString('ExistCommunicationTypeErrorMessage'));
      return null;
    }
  }

  /**
   * @inheritDoc BaseCommunicationDetail#addDeleteMenuItem
   * @override
   */
  public addDeleteMenuItem(typeMenuItems: Array<any>): void {
    typeMenuItems.push({
      caption: this.getLocalizedString('DeleteMenuItemCaption'),
      imageConfig: this.getLocalizedImage('DeleteIcon'),
      tag: 'delete',
      click: { bindTo: 'deleteItem' },
      enabled: { bindTo: 'isDeleteItemEnabled' }
    });
  }

  /**
   * @inheritDoc BaseCommunicationDetail#getValidationMessage
   * @override
   */
  public getValidationMessage(invalidCommunicationInfo: any): string {
    const invalidColumnName = invalidCommunicationInfo.invalidColumn.name;
    if (invalidColumnName !== 'Number') {
      return this.callBase(arguments);
    }

    const invalidCommunicationType = invalidCommunicationInfo.communication.$CommunicationType;
    return formatString(
      lcz('contact_communication.validation_message_template'),
      invalidCommunicationType?.displayValue,
      invalidCommunicationInfo.communication.validationInfo.attributes.Number.invalidMessage);
  }

  public changeTypeButtonConfigForMainEmail(itemViewConfig: any, viewModelItem: any): void {
    const typeMenuItems = [];
    this.addDeleteMenuItem(typeMenuItems);
    const typeButtonConfig = this.getTypeButtonConfig(typeMenuItems);
    const iconTypeButtonConfig = this.getIconTypeButtonConfig();
    const editConfig = this._getCommunicationEditItemViewConfig(viewModelItem);
    itemViewConfig.items = [
      typeButtonConfig,
      editConfig,
      iconTypeButtonConfig
    ];
  }

  public changeTypeButtonConfigForMobilePhone(itemViewConfig: any, viewModelItem: any): void {
    const typeMenuItems = this.getTypeMenuItems();
    const typeButtonConfig = this.getTypeButtonConfig(typeMenuItems);
    typeButtonConfig.hint = {
      bindTo: 'getTypeFieldHintCaption'
    };
    const iconTypeButtonConfig = this.getIconTypeButtonConfig();
    const editConfig = this._getCommunicationEditItemViewConfig(viewModelItem);
    editConfig.hint = {
      bindTo: 'getEditFieldHintCaption'
    };
    itemViewConfig.items = [
      typeButtonConfig,
      editConfig,
      iconTypeButtonConfig
    ];
  }

  public getUniqueCommunicationTypes(): Array<Guid> {
    return [constants.COMMUNICATION_TYPE.EMAIL_MAIN];
  }

  public canAddCommunication(communicationTypeId: Guid): boolean {
    return !(this.getUniqueCommunicationTypes().includes(communicationTypeId) &&
      this.$Collection.any(item => item.$CommunicationType.value === communicationTypeId && !item.$NonActual));
  }
}

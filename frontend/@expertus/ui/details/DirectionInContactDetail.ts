import BaseEditableDetail from './BaseEditableDetail';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import { Attributes, View } from '@edenlabllc/sdk/ui/7x';
import { DataValueType } from '@creatio-devkit/common';
import { useQuery } from '@edenlabllc/sdk/hooks';
import { GetContactDirectionsDocument } from '../../../types';

export default class DirectionInContactDetail extends BaseEditableDetail {
  public constructor() {
    super('EdlDirectionInContact');
  }

  private $UserDirections?: any;

  public override attributes: Attributes = {
    UserDirections: {
      dataValueType: DataValueType.OBJECT_LIST
    }
  };

  /**
   * @inheritDoc BaseGridDetailV2#init
   * @overridden
   */
  public init(): void {
    const parentMethod = this.getBaseMethod(this, arguments);
    this.setUserDirections().then(_ => parentMethod());
    this.setIsEnabled();
  }

  /**
   * @inheritDoc BaseGridDetailV2#getEditRecordMenuItem
   * @overridden
   */
  public getEditRecordMenuItem(): any { }

  /**
   * @inheritDoc BaseGridDetailV2#getCopyRecordMenuItem
   * @overridden
   */
  public getCopyRecordMenuItem(): any { }
  /**
   * @inheritDoc BaseGridDetailV2#getDeleteRecordMenuItem
   * @override
   */
  public getDeleteRecordMenuItem(): any {}

  /**
   * @inheritDoc BaseGridDetailV2#updateDetail
   * @override
   */
  public updateDetail(): void {
    this.callBase(arguments);
    this.setIsEnabled();
  }

  /**
   * @inheritDoc GridUtilitiesV2#createViewModel
   * @override
   */
  public createViewModel(config : any) : any {
    const viewModel = this.callBase(arguments);
    const hasAccessToDirectionBase = this.getUserHasAccessToDirectionBase();
    viewModel.$IsHasAccessToDirectionBaseEnabled = hasAccessToDirectionBase;
    viewModel.$IsSubscribedToEmailNewsletterEnabled = hasAccessToDirectionBase ||
        this.getIsSubscribedToEmailNewsletterEnabled(config.viewModel.$Direction?.value);
    return viewModel;
  }

  public async setUserDirections(): Promise<void> {
    const query = useQuery(GetContactDirectionsDocument);
    this.$UserDirections = (await query({ contactId: CURRENT_USER.contact.value })).edl_direction_in_contact;
  }

  public getIsSubscribedToEmailNewsletterEnabled(directionId : string) : boolean {
    return this.$IsEnabled &&
        this.$UserDirections?.some(x => x.direction_id === directionId && x.has_access_to_direction_base);
  }

  public getUserHasAccessToDirectionBase() : boolean {
    return CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.MARKETING_DIRECTOR
    ].includes(x)) ?? false;
  }

  public setIsEnabled(): void {
    this.$IsEnabled = CURRENT_USER.roles.some(x => [
      constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR,
      constants.SYS_ADMIN_UNIT.MARKETING_DIRECTOR,
      constants.SYS_ADMIN_UNIT.MARKETER,
      constants.SYS_ADMIN_UNIT.INTERNET_MARKETER
    ].includes(x));
  }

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
            imageConfig: { bindTo: 'Resources.Images.RemoveIcon' },
            visible: { bindTo: 'getIsRemoveRecordActionVisible' }
          }
        ],
        initActiveRowKeyMap: { bindTo: 'initActiveRowKeyMap' },
        activeRowAction: { bindTo: 'onActiveRowAction' },
        multiSelect: { bindTo: 'MultiSelect' }
      }
    }
  ];
}

import { BaseClientSchema } from '@edenlabllc/sdk/ui/7x';
import { methods } from '@edenlabllc/sdk/ui/class-utils';
import { useDialog, useSysSetting } from '@edenlabllc/sdk/hooks';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';
import { formatString } from 'typescript-string-operations';
import {
  format as formatDate,
  parseISO
} from 'date-fns';
import { lcz } from '@edenlabllc/sdk/ui/freedom-ui';

export default class MainHeaderSchema extends BaseClientSchema {
  public constructor() {
    super('');
  }

  public override methods(): any {
    const classMethods = methods.call(this);
    return Object.assign(classMethods, {
      getLocalizedString: this.getLocalizedString,
      getLocalizedImage: this.getLocalizedImage
    });
  }

  public onServerChannelMessage(scope: any, message: any): void {
    this.callBase(arguments);
    this.showMaintenanceNotification(scope, message);
  }

  public init(): void {
    if (!CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR)) {
      const parentMethod = this.getBaseMethod(this, arguments);
      this.checkMaintenanceMode(parentMethod);
      return;
    }

    this.callBase(arguments);
  }

  public showMaintenanceNotification(scope: any, message: any): void {
    if (message?.Header?.Sender !== 'ShowMaintenanceNotificationMessage') {
      return;
    }

    const { showInfoDialog } = useDialog();
    const template = lcz('maintenance.notification_message')!;
    const receivedMessage = JSON.parse(message.Body);
    const dateValue = parseISO(receivedMessage.maintenanceDateTime);
    showInfoDialog(formatString(template, formatDate(dateValue, 'HH:mm')));
  }

  public async checkMaintenanceMode(callback: Function): Promise<void> {
    const [maintenanceMode] = useSysSetting<boolean>('MaintenanceMode');
    if (await maintenanceMode()) {
      await this.Terrasoft.MainMenuUtilities.logout();
    }

    callback();
  }
}

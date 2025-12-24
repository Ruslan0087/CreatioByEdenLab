import {
  HandleViewModelInitRequest,
  FreedomUIHandler,
  HandleViewModelAttributeChangeRequest
} from '@edenlabllc/sdk/ui/freedom-ui';
import { CURRENT_USER } from '@edenlabllc/sdk/users';
import { constants } from '../../db/consts';

export const Contacts_FormPage = (): Array<FreedomUIHandler> => [
  {
    request: 'crt.HandleViewModelAttributeChangeRequest',
    handler: async(request: HandleViewModelAttributeChangeRequest, next): Promise<void> => {
      await next?.handle(request);

      if (request.attributeName === 'Job' || request.attributeName === 'Type') {
        request.$context.PageParameters_IsSalesManager =
            (await request.$context.Job)?.value === constants.JOBS.SALES_MANAGER &&
            (await request.$context.Type)?.value === constants.CONTACTS.TYPES.EMPLOYEE;
      }

      if (request.attributeName === 'Job_BtcJobId3' && await request.$context.IsChanged) {
        request.$context.PDS_BtcJobId3 = request.value;
      }

      if (request.attributeName === 'BtcContactUsersGroup3_BtcSalesDirection' && await request.$context.IsChanged) {
        request.$context.PDS_BtcSalesDirections = request.value;
      }

      if (request.attributeName === 'BtcContactUsersGroup3_BtcSalesUnit' && await request.$context.IsChanged) {
        request.$context.PDS_BtcSalesUnit = request.value;
      }

      if (request.attributeName === 'BtcContactUsersGroup3_BtcSalesGroupHead' && await request.$context.IsChanged) {
        request.$context.PDS_BtcSalesGroupHead = request.value;
      }

      if (request.attributeName === 'BtcContactUsersGroup3_BtcSalesDirectionHead' && await request.$context.IsChanged) {
        request.$context.PDS_BtcSalesDirectionHead = request.value;
      }
    }
  },
  {
    request: 'crt.HandleViewModelInitRequest',
    handler: async(request: HandleViewModelInitRequest, next): Promise<void> => {
      await next?.handle(request);

      const isCurrentUserAdmin = CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.SYSTEM_ADMINISTRATOR);
      request.$context.PageParameters_IsCurrentUserAdmin = isCurrentUserAdmin;
      const isCurrentUserAnalyst = CURRENT_USER.roles.includes(constants.SYS_ADMIN_UNIT.ANALYST);
      request.$context.PageParameters_IsCurrentUserAnalyst = isCurrentUserAnalyst;
    }
  }
];

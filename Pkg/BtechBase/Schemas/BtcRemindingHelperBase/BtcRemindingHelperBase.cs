using System;
using System.Collections.Generic;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Factories;
using Terrasoft.Configuration;

namespace Btech.Base.Reminding
{
	public class BtcRemindingHelperBase
	{
		public static string CreateReminding(string description, string popupTitle, Entity courseParticipantEntity, List<Guid> contactIdList, UserConnection UserConnection)
		{
			foreach(var contactId in contactIdList)
			{
				var remindingConfig = new RemindingConfig(courseParticipantEntity);
				remindingConfig.AuthorId = UserConnection.CurrentUser.ContactId;
				remindingConfig.ContactId = contactId;
				remindingConfig.NotificationTypeId = RemindingConsts.NotificationTypeNotificationId;
				remindingConfig.RemindTime = DateTime.Now.AddSeconds(-5);
				remindingConfig.Description = description;
				remindingConfig.PopupTitle = popupTitle;
				var remindingUtilities = ClassFactory.Get<RemindingUtilities>();
				remindingUtilities.CreateReminding(UserConnection, remindingConfig);
			}
			return "OK";
		}
	}
}

using System;
using Terrasoft.Core;
using Btech.Base.Entities;

namespace Btech.Base.Images
{

	public static class BtcImageHelperBase
	{
		public static Guid CopyImage(Guid imageId, UserConnection UserConnection)
		{
			var oldImageEntity = BtcEntityHelperBase.GetEntity("SysImage", imageId, UserConnection);

			if (oldImageEntity == null)
				throw new ArgumentException("No image with this guid exists", nameof(imageId));
			var newImageEntity = BtcEntityHelperBase.CreateEntity("SysImage", UserConnection);
			newImageEntity.SetColumnValue("Name", oldImageEntity.GetColumnValue("Name"));
			newImageEntity.SetColumnValue("Data", oldImageEntity.GetColumnValue("Data"));
			newImageEntity.SetColumnValue("MimeType", oldImageEntity.GetColumnValue("MimeType"));
			newImageEntity.Save(false);
			return newImageEntity.GetTypedColumnValue<Guid>("Id");
		}
	}
}
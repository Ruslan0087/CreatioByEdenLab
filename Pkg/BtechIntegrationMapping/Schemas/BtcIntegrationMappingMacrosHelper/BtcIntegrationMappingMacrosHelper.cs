using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using Btech.Base.Entities;
using Btech.Base.Log;

namespace Btech
{

	public static class BtcIntegrationMappingMacrosHelper
	{
		public static string StripStringOfCharacters(MappingConfigV2 mapping, KeyValuePair<string, ExternalColumnObject> column, string charsToReplace)
		{
			try 
			{
				var inputString = column.Value.Value;
				string[] chars = charsToReplace.ToCharArray().Select(x => x.ToString()).ToArray();
				foreach (var character in chars)
				{
					inputString = inputString.Replace(character, "");
				}
				return inputString;
			}
			catch (Exception ex)
			{
				BtcLogHelperBase.AddRecordLogEx("Error__StripStringOfCharacters", ex, mapping.UserConnection);
				throw;
			}
		}

		public static string CreateImageFromBase64(MappingConfigV2 mapping, KeyValuePair<string, ExternalColumnObject> column, string charsToReplace)
		{
			try 
			{
				var data = column.Value.Value;
				if (string.IsNullOrWhiteSpace(data)) return "";
				var byteArray = Convert.FromBase64String(data);
				Image image;
				using (var ms = new MemoryStream(byteArray))
				{
					image = Image.FromStream(ms);
				}
				var format = image.RawFormat;
				ImageCodecInfo codec = ImageCodecInfo.GetImageDecoders().First(x => x.FormatID == format.Guid);
				var imageEntity = BtcEntityHelperBase.CreateEntity("SysImage", mapping.UserConnection);
				string name = codec.FilenameExtension.Split(';').First().Replace("*", "image");
				imageEntity.SetColumnValue("Name", name);
				imageEntity.SetColumnValue("MimeType", codec.MimeType);
				imageEntity.SetColumnValue("Data", byteArray);
				imageEntity.Save(true);
				return imageEntity.GetTypedColumnValue<string>("Id");
			}
			catch (Exception ex)
			{
				BtcLogHelperBase.AddRecordLogEx("Error__CreateImageFromBase64", ex, mapping.UserConnection);
				throw;
			}
		}
	}

}
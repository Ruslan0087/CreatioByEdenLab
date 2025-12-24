using System;
using System.Data;

using Terrasoft.Core;
using Terrasoft.Core.DB;

using Btech.Base.Log;

namespace Btech
{

	public static class BtcLoadLogHelper1C
	{
		public static int CachedLogCount { get; set; } = 0;
		public static DateTime CachedLogCountDate { get; set; }
		public static bool CachedKeepAllLogs { get; set; } = false;

		public static int AddLoadLogRecord(long elapsedTime, int recordNumber, bool isSending, string Notes = null, UserConnection UserConnection = null)
		{
			if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
			if (Notes == null) Notes = "";
			if (CachedLogCountDate == default(DateTime) || (DateTime.Now - CachedLogCountDate).TotalMinutes > 60)
			{
				CachedKeepAllLogs = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcKeepAllLoadLogs1C", UserConnection);
				var select = new Select(UserConnection).Column(Func.Count(Column.Asterisk())).From("BtcLoadLogRecord1C");
				using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
				{
					using (IDataReader dataReader = select.ExecuteReader(dbExecutor))
					{
						if (dataReader.Read())
						{
							CachedLogCount = dataReader.GetInt32(0);
						}
						else CachedLogCount = 0;
					}
				}
				CachedLogCountDate = DateTime.Now;
			}

			if (CachedLogCount > 100000 && !CachedKeepAllLogs)
			{
				new Delete(UserConnection)
					.From("BtcLoadLogRecord1C")
					.Where("Id").In(new Select(UserConnection).Top(10000).Column("Id").From("BtcLoadLogRecord1C").OrderByAsc("CreatedOn")).Execute();
				CachedLogCount -= 10000;
			}
			CachedLogCount++;

			return new Insert(UserConnection).Into("BtcLoadLogRecord1C")
								.Set("BtcQueryDuration", Column.Parameter(elapsedTime))
								.Set("BtcRecordNumber", Column.Parameter(recordNumber))
								.Set("BtcIsSending", Column.Parameter(isSending))
								.Set("BtcNotes", Column.Parameter(Notes))
								.Execute();
		}
	}

}


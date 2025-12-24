using System;
using System.Net;
using System.Text;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Process;
using Terrasoft.Core.Process.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.IO;

using Logger = Btech.Base.Entities;
using Lookup = Btech.Base.Lookup;

namespace Btech.Base.Log
{
    public static class BtcLogHelperBase
    {

        public static readonly Guid DefaultTypeLog = new Guid("fb18add9-1b1c-42f7-85dc-f27e22198d7e"); // Name: DefaultError
        public static readonly Guid ErrorTypeLog = new Guid("f00e7d25-728c-4cb4-8120-c21e380ae424"); // Name: Error
        public static readonly Guid InfoTypeLog = new Guid("c2adc305-8bda-4045-8da7-6a39282bbe6f"); // Name: Info
        public static readonly Guid WarningTypeLog = new Guid("46311590-e905-4287-86ea-ef72fdfeb95c"); // Name: Warning
        /*
            BtcName
            BtcNotes
            BtcMessage
            BtcStackTrace
            BtcOther
            BtcTypeErrorLog
        */
        public static readonly object Lock = new object();

        private static readonly string entityName = "BtcLogBase";

        private static Boolean CheckToWrite(UserConnection UserConnection)
        {
            Boolean Check = false;
            Check = (Boolean)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcLogUseLogger");
            return Check;
        }

        public static void Log(string name, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Logger.BtcEntityHelperBase.CreateEntity(entityName, UserConnection);
            log.SetColumnValue("BtcName", name);
            log.SetColumnValue("BtcTypeErrorLogId", InfoTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void Log(string name, Exception ex, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Logger.BtcEntityHelperBase.CreateEntity(entityName, UserConnection);

            log.SetColumnValue("BtcName", name);
            log.SetColumnValue("BtcMessage", ex.Message);
            log.SetColumnValue("BtcStackTrace", ex.StackTrace);
            log.SetColumnValue("BtcTypeErrorLogId", ErrorTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void Log(Dictionary<string, object> columns, UserConnection UserConnection)
        {
            /*
                Dictionary<string, object> columns = new Dictionary<string, object>();
                columns.Add("BtcName", "Name");
                columns.Add("BtcNotes", "Notes");
                columns.Add("BtcMessage", ex.Message);
                columns.Add("BtcStackTrace", ex.StackTrace);
                columns.Add("BtcOther", "Other");
            */
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Logger.BtcEntityHelperBase.CreateEntity(entityName, UserConnection);

            foreach (var column in columns)
            {
                log.SetColumnValue(column.Key, column.Value);
            }

			log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void Log(UserConnection UserConnection
            , string name = null
            , string notes = null
            , Exception ex = null
            , string other = null
            , Guid? typeLogId = null)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Logger.BtcEntityHelperBase.CreateEntity(entityName, UserConnection);
            log.UseAdminRights = false;

            log.SetColumnValue("BtcName", (name != null) ? name : null);
            log.SetColumnValue("BtcNotes", (notes != null) ? notes : null);
            log.SetColumnValue("BtcMessage", (ex != null) ? ex.Message : null);
            log.SetColumnValue("BtcStackTrace", (ex != null) ? ex.StackTrace : null);
            log.SetColumnValue("BtcOther", (other != null) ? other : null);
            log.SetColumnValue("BtcTypeErrorLogId", (typeLogId != null) ? typeLogId : DefaultTypeLog);
			log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        //---------------------------------------------------------------------------------------------------------------------

        public static void AddRecordLog(object Text1, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity("BtcLogBase", UserConnection);
            log.SetColumnValue("BtcName", Text1);
            log.SetColumnValue("BtcTypeErrorLogId", InfoTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void AddRecordLog(object Text1, object Text2, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity("BtcLogBase", UserConnection);
            log.SetColumnValue("BtcName", Text1);
            log.SetColumnValue("BtcMessage", Text2);
            log.SetColumnValue("BtcTypeErrorLogId", InfoTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void AddRecordLog(object Text1, object Text2, object Text3, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity("BtcLogBase", UserConnection);
            log.SetColumnValue("BtcName", Text1);
            log.SetColumnValue("BtcMessage", Text2);
            log.SetColumnValue("BtcStackTrace", Text3);
            log.SetColumnValue("BtcTypeErrorLogId", WarningTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void AddRecordLog(object Text1, object Text2, object Text3, object Text4, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity("BtcLogBase", UserConnection);
            log.SetColumnValue("BtcName", Text1);
            log.SetColumnValue("BtcMessage", Text2);
            log.SetColumnValue("BtcStackTrace", Text3);
            log.SetColumnValue("BtcOther", Text4);
            log.SetColumnValue("BtcTypeErrorLogId", WarningTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }

        public static void AddRecordLogEx(object Text, Exception ex, UserConnection UserConnection)
        {
            var log = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity("BtcLogBase", UserConnection);

            log.SetColumnValue("BtcName", Text);
            log.SetColumnValue("BtcMessage", ex.Message);
            log.SetColumnValue("BtcStackTrace", ex.StackTrace);
            log.SetColumnValue("BtcTypeErrorLogId", ErrorTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }
        public static void AddRecordLogEx(object Text, Exception ex, object Text1, UserConnection UserConnection)
        {
            if (!CheckToWrite(UserConnection)) { return; } 
            var log = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity("BtcLogBase", UserConnection);

            log.SetColumnValue("BtcName", Text);
            log.SetColumnValue("BtcMessage", ex.Message);
            log.SetColumnValue("BtcStackTrace", ex.StackTrace);
            log.SetColumnValue("BtcOther", Text1);
            log.SetColumnValue("BtcTypeErrorLogId", ErrorTypeLog);
            log.SetColumnValue("BtcSystemStackTrace", Environment.StackTrace);
            lock(Lock)
            {
            	log.Save(false);
            }
        }
    }
}
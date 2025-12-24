using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

using System.Globalization;
using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;

using System.Reflection;

namespace Btech
{
  		public interface IShapingMaping1C
        {
            Dictionary<string, ShapingMapingConfig> GetMapingShaping(string Table);
            string ShapingRecord(string jsonBPM, string Base1C, UserConnection UserConnection = null);
        }
        
        public class ShapingMapingConfig
        {
            public string NameBPM;
            public string Name1C;
            public string Type;
            public string SourceType;
            public string Source;
            public string Value;
            public Dictionary<string, List<Dictionary<string, ShapingMapingConfig>>> Tables;
        }

        class BtcAddRecordTo1CStructure : IShapingMaping1C
        {


            public Dictionary<string, ShapingMapingConfig> GetMapingShaping(string Table)
            {
                string TableName = "Mapping" + Table;
                Dictionary<string, ShapingMapingConfig> Map = new Dictionary<string, ShapingMapingConfig>();

                Type type = typeof(BtcAddRecordTo1CStructure);
                object o = Activator.CreateInstance(type);
                //MethodInfo info = type.GetMethod(Table);
                MethodInfo info = type.GetMethod(TableName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
                info.Invoke(o, new object[] { Map });
                return Map;
            }
            ////////////////////////////////////////////////For example				
            private static void MappingAccount(Dictionary<string, ShapingMapingConfig> obj)
            {
                obj.Add("Наименование", new ShapingMapingConfig() { NameBPM = "BtcName", Name1C = "Наименование", Type = "String" });
                obj.Add("НаименованиеПолное", new ShapingMapingConfig() { NameBPM = "BtcName", Name1C = "НаименованиеПолное", Type = "String" });
                obj.Add("Код", new ShapingMapingConfig() { NameBPM = "Number", Name1C = "Код", Type = "String" });
   
                //obj.Add("Ответственный", new MapingConfig() { NameBPM = "", Name1C = "Ответственный", Type = "LookUp", Source = "Справочники", SourceType = "Пользователи" });
                //obj.Add("ОсновнойБанковскийСчет", new MapingConfig() { NameBPM = "", Name1C = "ОсновнойБанковскийСчет", Type = "LookUp", Source = "Справочники", SourceType = "БанковскиеСчета" });
                //obj.Add("ТабличныеЧасти", new MapingConfig() { Type = "Detail" });
            }

            public string ShapingRecord(string jsonBPM, string Base1C = "Main", UserConnection UserConnection = null)
            {
                string res = "";
                if (Base1C == "Main")
                {
                    res = SetDate_ToMain(jsonBPM, UserConnection);
                }
                return res;
            }

            private static string SetDate_ToMain(string json, UserConnection UserConnection = null)
            {
                string res = "";
             if (UserConnection == null) { 
					UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
				}
                using (WebReference_Main1C.WebServiceForBPM service = new WebReference_Main1C.WebServiceForBPM(UserConnection))
                {
                    string BtcMain1CLogin = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
                    string BtcMain1CPass = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CPass");

                    service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
                    service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
                    res = service.CallOperation("SetData", json);
                }
                return res;
            }

        }
}

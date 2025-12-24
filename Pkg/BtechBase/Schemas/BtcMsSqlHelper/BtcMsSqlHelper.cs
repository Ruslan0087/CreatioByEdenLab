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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SqlClient;
using Btech;
using Btech.Base;
using Btech.Base.Log;

namespace Btech.MsSql
{
    class BtcMsSqlHelper
    {
    	
    	public static string ReadContactFromMsSql(UserConnection UserConnection)
        {
            string res = "";
            SqlConnection Conn = BtcMsSqlUtils.AddAndOpenConnection(UserConnection);
            var config = new MapingConfigMsSql();
            config.TableBPM = "Contact";
            config.TableMsSQL = "Patient";

            config.MapForDic = new Dictionary<string, string>();
            config.DefaultValueDic = new Dictionary<string, string>();
            config.MapForDB = new Dictionary<string, string>();
            config.WhereParametr = new Dictionary<string, object>();
            config.ValueForBD = new List<Dictionary<string, string>>();

            var Mapp = new BtcMappingForMsSql();
            Dictionary<string, string> Map = Mapp.GetMaping(config);

            config.Column = new List<Object>();

            config.Column.Add("PatientId");
            config.Column.Add("PatientName");
            config.Column.Add("PatientBirthDate");
            config.Column.Add("PatientSexRef");

            config.WhereParametr.Add("Table", config.TableMsSQL);
            config.WhereParametr.Add("Column", config.Column);
            config.WhereParametr.Add("CustomQuery", "where PatientId = 46 or PatientId = 65");
            
            //config.BaseLogic = false;
            //config.InsertMethod.Add(new KeyValuePair<string, string>("Btech.MsSql.BtcProductInServiceSheetHelper", "SetDataFromMsSql"));


            BtcGetFromMsSqlHelper.ReadDate_MsSQL(config, Conn, UserConnection);
            BtcMsSqlUtils.CloseConnection(Conn);
            return res;
        } 
    	
        public static string ShapingContactToMsSql(string Id, UserConnection UserConnection)
        {
            string res = "";
            string jsonBPM = "";
            try
            {
                SqlConnection Conn = BtcMsSqlUtils.AddAndOpenConnection(UserConnection);
                var AddRecord = new BtcSetFromMsSqlHelper();
                Dictionary<string, ShapingMapingConfigMsSql> MainObj = AddRecord.GetMapingShaping("Contact");
				Dictionary<string, object> DicUpdateFindValue = new Dictionary<string, object>();
                Dictionary<string, object> DicForInsert = new Dictionary<string, object>();

                DicForInsert.Add("Table", "Patient");
                DicForInsert.Add("All", MainObj);
				DicForInsert.Add("ForUpdate", DicUpdateFindValue);
				
				//DicUpdateFindValue.Add("Find1", "Key1");
				//DicUpdateFindValue.Add("Find2", "Key2");

                Guid ContactId = new Guid(Id);
                var ContactEnt = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Contact");
                ContactEnt.AddAllSchemaColumns();
                ContactEnt.UseAdminRights = false;
                ContactEnt.Filters.Add(ContactEnt.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", ContactId));
                var ContactCollection = ContactEnt.GetEntityCollection(UserConnection);
                foreach (Entity Contact in ContactCollection)
                {
					
					MainObj["Name"].Value = Contact.GetTypedColumnValue<string>("Name");
                    MainObj["BirthDate"].Value = Contact.GetTypedColumnValue<string>("BirthDate");
                    MainObj["Email"].Value = Contact.GetTypedColumnValue<string>("Email");
                    MainObj["MobilePhone"].Value = Contact.GetTypedColumnValue<string>("MobilePhone");
                    int ResValue = AddRecord.ShapingRecord(Conn, DicForInsert, MainObj, UserConnection);
                    //if (ResValue != 0) {
                    //Contact.SetColumnValue("BtcGuidMsSql", ResValue);
                    //}
                    //Contact.Save();

                }
				BtcMsSqlUtils.CloseConnection(Conn);
                res = "Sent successfully";
            }
            catch (Exception ex)
            {
                BtcLogHelperBase.AddRecordLogEx("ShapingContactToMsSql", ex, UserConnection);
                res = ex.Message + " StackTrace " + ex.StackTrace;
            }

            return res;
        }
    }
}

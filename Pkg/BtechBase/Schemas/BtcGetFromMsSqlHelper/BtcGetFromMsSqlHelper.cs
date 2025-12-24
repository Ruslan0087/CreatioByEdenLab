using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Process;
using Terrasoft.Core.Process.Configuration;
using System.Reflection;

using System.Globalization;

using System.Data.SqlClient;
using System.Data.Common;
using Btech;
using Btech.Base.Entities;

namespace Btech.MsSql
{
    public class MapingConfigMsSql
    {
        public string TableBPM;
        public string TableMsSQL;
        public IMaping1C Map;
        public List<Object> Column;
        public Dictionary<string, Object> WhereParametr;
        public Dictionary<string, string> MapForDB;
        public Dictionary<string, string> MapForDic;
        public Dictionary<string, string> DefaultValueDic;
        public List<KeyValuePair<string, string>> Macros = new List<KeyValuePair<string, string>>();
        public List<Dictionary<string, string>> ValueForBD = new List<Dictionary<string, string>>();
        public string SearchField = "BtcGuid";
        public string CustomSQL = "";
        public UserConnection UserConnection = null;
        public bool BaseLogic = true;
        public List<KeyValuePair<string, string>> InsertMethod = new List<KeyValuePair<string, string>>();
    }    
    
    class BtcGetFromMsSqlHelper
    {

        public static string GenerateSqlQuery(MapingConfigMsSql Config, UserConnection UserConnection)
        {
            string sql = "";
            if (Config.CustomSQL != "")
            {
                sql = Config.CustomSQL;
            }
            else
            {

                string value = "";
                foreach (var item in Config.Column)
                {
                    if ((item != null) && (item.ToString() != ""))
                    {
                        value = value + item + ", ";
                    }
                }

                value = value.Substring(0, value.Length - 2);
                string Where = Config.WhereParametr["CustomQuery"].ToString();

                sql = "Select " + value + " from " + Config.TableMsSQL + " " + Where;
            }
            return sql;
        }

        public static void ReadDate_MsSQL(MapingConfigMsSql Config, SqlConnection Conn, UserConnection UserConnection, Action<Entity> beforeCreateLookup = null)
        {
            string sql = GenerateSqlQuery(Config, UserConnection);
            List<Dictionary<string, string>> Record = new List<Dictionary<string, string>>();
            Config.ValueForBD = Record;
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Conn;
            cmd.CommandText = sql;
            using (DbDataReader reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Dictionary<string, string> RecordColumn = new Dictionary<string, string>();
                        Record.Add(RecordColumn);
                        foreach (var item in Config.Column)
                        {
                            int Index = reader.GetOrdinal(item.ToString());
                            object val = reader.GetValue(Index);
                            RecordColumn.Add(Config.MapForDB[item.ToString()], val.ToString());
                            //Console.WriteLine(item + ": " + val);
                        }
                    }
                }
            }

            AddRecordToBpm(Config, UserConnection, beforeCreateLookup);
        }

        public static void AddRecordToBpm(MapingConfigMsSql Config, UserConnection UserConnection, Action<Entity> beforeCreateLookup = null)
        {
            foreach (var Rec in Config.ValueForBD)
            {
                foreach (var key in Config.MapForDB.Keys)
                {
                    if (Config.MapForDic.ContainsKey(Config.MapForDB[key]))
                    {
                        if (Rec[Config.MapForDB[key]] != null && Rec[Config.MapForDB[key]].ToString() != "")
                        {
                            Dictionary<string, string> Lookup = new Dictionary<string, string>();
                            var entSchem = ((EntitySchemaManager)UserConnection.GetSchemaManager("EntitySchemaManager")).FindInstanceByName(Config.MapForDic[Config.MapForDB[key]]);
                            string DisplayColumn = entSchem.PrimaryDisplayColumn.Name;
                            Lookup.Add(DisplayColumn, "");
                            Lookup.Add(Config.SearchField, Rec[Config.MapForDB[key]].ToString());
                            //BtcLogHelperBase.AddRecordLog(Config.MapForDic[Config.MapForDB[key]], Config.SearchField, Lookup, UserConnection);
                            string GuidDic = BtcEntityHelperBase.FindRecordOrCreateLookup(Config.MapForDic[Config.MapForDB[key]], Config.SearchField, Lookup, UserConnection, beforeCreateLookup);
                            Rec[Config.MapForDB[key]] = GuidDic;
                        }
                    }
                }


                foreach (var DefVal in Config.DefaultValueDic.Keys)
                {
                    if (!Rec.ContainsKey(DefVal))
                    {
                        Rec.Add(DefVal, Config.DefaultValueDic[DefVal].ToString());
                    }
                }
         		string Record = "";
                if (Config.BaseLogic)
                {
                    Record = BtcEntityHelperBase.CreateOrUpdateRecord(Config.TableBPM, Config.SearchField, Rec, UserConnection, beforeCreateLookup);
                }
                else
                {
                    RunWriteMethod(Config, Rec, UserConnection, Record);
                }


                if (Config.Macros.Count != 0)
                {
                    foreach (var element in Config.Macros)
                    {
                        RunMacros(Config, Rec, UserConnection, Record);
                    }
                }
            }
        }

        public static void RunWriteMethod(MapingConfigMsSql Config, Dictionary<string, string> Record, UserConnection UserConnection, string RecordId = null)
        {
            if (Config.InsertMethod.Count != 0)
            {
                foreach (var element in Config.InsertMethod)
                {
                    Type Class = Type.GetType(element.Key);
                    Activator.CreateInstance(Class);
                    MethodInfo info = Class.GetMethod(element.Value,
                        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
                    var q = info.Invoke(Class, new object[] { Config, Record, UserConnection, RecordId });
                }
            }
        }
        
        public static void RunMacros(MapingConfigMsSql Config, Dictionary<string, string> Record, UserConnection UserConnection, string RecordId = null)
        {
            if (Config.Macros.Count != 0)
            {
                foreach (var element in Config.Macros)
                {
                    Type Class = Type.GetType(element.Key);
                    Activator.CreateInstance(Class);
                    MethodInfo info = Class.GetMethod(element.Value,
                        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
                    var q = info.Invoke(Class, new object[] { Config, Record, UserConnection, RecordId });
                }
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;


namespace Btech.MsSql
{
    public interface IMaping1C
    {
        Dictionary<string, string> GetMaping(MapingConfigMsSql Config);

    }
    class BtcMappingForMsSql
    {

        public Dictionary<string, string> GetMaping(MapingConfigMsSql Config)
        {
            Dictionary<string, string> qqq = new Dictionary<string, string>();
            string TableName = "Mapping" + Config.TableBPM;
            Dictionary<string, string> Map = new Dictionary<string, string>();

            Type type = typeof(BtcMappingForMsSql);
            object o = Activator.CreateInstance(type);
            //MethodInfo info = type.GetMethod(Table);
            MethodInfo info = type.GetMethod(TableName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
            var q = info.Invoke(o, new object[] { Config });
            Map = (Dictionary<string, string>)q;
            return Map;
        }


        private static void MappingContact(MapingConfigMsSql Config)
        {
            Config.MapForDB.Add("PatientId", "BtcDrEliksID");
            Config.MapForDB.Add("PatientName", "Name");
            Config.MapForDB.Add("PatientBirthDate", "BirthDate");
            Config.MapForDB.Add("PatientSexRef", "GenderId");

            Config.MapForDic.Add("GenderId", "Gender");

            Config.DefaultValueDic.Add("Val1", "111");
        }



    }
}

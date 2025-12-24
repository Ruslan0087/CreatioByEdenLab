using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Process;
using Terrasoft.Core.Process.Configuration;

using System.Globalization;

namespace Btech.MsSql
{
    

    public class BtcMsSqlUtils
    {
    	public static void CloseConnection(SqlConnection Conn)
        {
			Conn.Close();
			Conn.Dispose();
        }

    	
    	public static SqlConnection AddAndOpenConnection(UserConnection UserConnection)
        {
            SqlConnection sqlConnection = new SqlConnection();

            //string datasource = "REDIS-SERVER201\\BTECHMSSQLMAIN";1
            //string database = "BtechStoreKeeperV3Dev713";
            //string username = "sa";
            //string password = "p@ssw0rd";

            string datasource = Convert.ToString(Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMsSQLServer"));
            string database = Convert.ToString(Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMsSQLDataBase"));
            string username = Convert.ToString(Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMsSQLUser"));
            string password = Convert.ToString(Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMsSQLPassword"));

            sqlConnection = BtcMsSqlUtils.GetDBConnection(datasource, database, username, password);
            sqlConnection.Open();
            return sqlConnection;
        }
        
        
        static public SqlConnection GetDBConnection(string datasource, string database, string username, string password)
        {
            string connString = @"Data Source=" + datasource + ";Initial Catalog="
                                + database + "; Trusted_Connection = no; User ID=" + username + ";Password=" + password;
            SqlConnection conn = new SqlConnection(connString);
            return conn; //Persist Security Info=True
        }



        
    }
}

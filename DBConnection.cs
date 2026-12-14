using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace music_shop
{
    internal class DBConnection
    {
        public static string conStr;
        public static string serverConStr;

        public static void setConnectionStr(
            //string server = "localhost",
            //string user = "root",
            //string password = "root")
            //string server = "10.207.106.12",
            //string user = "user21",
            //string password = "ve38")
            string server = null, string user = null, string password = null)
        {
            //conStr = $@"server={ConfigurationManager.AppSettings["host"]};
            //        uid={ConfigurationManager.AppSettings["uid"]};
            //        pwd={ConfigurationManager.AppSettings["pwd"]};
            //        database=musicshopdb;";
            if (server == null) server = Properties.Settings.Default.Server;
            if (user == null) user = Properties.Settings.Default.Uid;
            if (password == null) password = Properties.Settings.Default.Pwd;

            conStr = $@"server={server};
                    uid={user};
                    pwd={password};
                    database=musicshopdb;";
            serverConStr = $@"server={server};
                            uid={user};
                            pwd={password}";
        }

        public static MySqlConnection con;
        public static MySqlCommand cmd;
        public static MySqlDataAdapter da;
        public static MySqlDataReader rdr;

        public static bool ConnectDB()
        {
            try
            {
                con = new MySqlConnection(conStr);
                con.Open();
                cmd = new MySqlCommand();
                cmd.Connection = con;
                da = new MySqlDataAdapter(cmd);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool TestServerConnection()
        {
            try
            {
                using (MySqlConnection tempCon = new MySqlConnection(serverConStr))
                {
                    tempCon.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool CloseDB()
        {
            try
            {
                con.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace music_shop
{
    internal class DBConnection
    {
        public static string conStr;

        public static void setConnectionStr()
        {
            conStr = $"server={Data.host};uid={Data.uid};pwd={Data.pwd};database={Data.database};";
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

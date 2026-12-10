using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace music_shop
{
    static class Data
    {
        // комментарий
        public static string host = ConfigurationManager.AppSettings["host"];
        public static string database = ConfigurationManager.AppSettings["database"];
        public static string uid = ConfigurationManager.AppSettings["uid"];
        public static string pwd = ConfigurationManager.AppSettings["pwd"];

        static public string login, password;
        static public string id;

        static public Dictionary<string, int> Cart;
    }
}

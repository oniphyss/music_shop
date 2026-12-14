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
        public static string host = Properties.Settings.Default.Server;
        public static string database = "musicshopdb";
        public static string uid = Properties.Settings.Default.Uid;
        public static string pwd = Properties.Settings.Default.Pwd;

        static public string login, password;
        static public string id;

        static public Dictionary<string, int> Cart;
    }
}

using System;
using MySql.Data.MySqlClient;

namespace midproject_winform.DL
{
    public static class DBHelper
    {
        private static string connectionString =
            "server=localhost;port=3306;database=fooddelivery1;uid=root;password=Asma@246;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}

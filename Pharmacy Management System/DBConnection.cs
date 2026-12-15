using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Management_System
{
    internal class DBConnection
    {
        public MySqlConnection GetConnection()
        {
            string connStr = "server=localhost;username=root;password=;database=pharmacydb";
            MySqlConnection conn = new MySqlConnection(connStr);
            return conn;
        }
    }
}

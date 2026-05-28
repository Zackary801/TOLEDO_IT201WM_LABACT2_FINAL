using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOLEDO_IT201WM_LABACT2_FINAL
{
    public class DatabaseConnection
    {
        public static MySqlConnection GetConnection()
        {
            string conn = "server=localhost;port=3307;user=root;password=;database=lostfound_db;";
            return new MySqlConnection(conn);
        }
    }
}

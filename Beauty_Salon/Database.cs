using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beauty_Salon
{
    public class Database
    {
        private string connectionString =
            "server=localhost;database=Beauty;uid=root;pwd=PAROLA_TA;";
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}

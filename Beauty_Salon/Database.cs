using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace Beauty_Salon
{
    public class Database
    {
        // Sirul de conexiune se citeste din conexiune.config (fisier care nu se urca pe GitHub)
        private static string connectionString;

        private static string ConnectionString
        {
            get
            {
                if (connectionString == null)
                {
                    ConnectionStringSettings setare;

                    try
                    {
                        setare = ConfigurationManager.ConnectionStrings["Beauty"];
                    }
                    catch (ConfigurationErrorsException)
                    {
                        setare = null;
                    }

                    if (setare == null)
                    {
                        throw new InvalidOperationException(
                            "Lipseste fisierul conexiune.config. Copiati conexiune.exemplu.config " +
                            "ca conexiune.config si completati parola MySQL.");
                    }

                    connectionString = setare.ConnectionString;
                }

                return connectionString;
            }
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}

using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Laboratorio3Inventario.Data
{
    public static class DbConnectionFactory
    {
        public static SqlConnection CreateConnection()
        {
            var connectionString = ConfigurationManager
                .ConnectionStrings["ConexionInventario"]
                .ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}

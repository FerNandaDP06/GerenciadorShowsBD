using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorShowsBD.Data
{
    public static class ConnectionFactory
    {
        private static string connectionString =
            "Server=127.0.0.1;Port=3307;Database=GerenciadorShowsBD;Uid=root;Pwd=root;";

        public static IDbConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
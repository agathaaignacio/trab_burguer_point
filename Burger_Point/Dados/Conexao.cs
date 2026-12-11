using MySqlConnector;
using System;

namespace Burger_Point.Dados
{
    internal class Conexao
    {
        public static MySqlConnection ObterConexao()
        {
            string servidor = Environment.GetEnvironmentVariable("DB_SERVER") ?? "localhost";
            string porta = Environment.GetEnvironmentVariable("DB_PORT") ?? "3306";
            string banco = Environment.GetEnvironmentVariable("DB_NAME") ?? "BurgerPointDB";
            string usuario = Environment.GetEnvironmentVariable("DB_USER") ?? "root";
            string senha = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";

            string connectionString =
                $"Server={servidor};" +
                $"Port={porta};" +
                $"Database={banco};" +
                $"User ID={usuario};" +
                $"Password={senha};";

            return new MySqlConnection(connectionString);
        }
    }
}

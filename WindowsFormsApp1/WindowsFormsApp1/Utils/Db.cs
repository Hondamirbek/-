using Npgsql;
using System.Configuration;

namespace WindowsFormsApp1.Utils
{
    public static class Db
    {
        private static readonly string connectionString;

        static Db()
        {
            connectionString = ConfigurationManager.ConnectionStrings["PostgresConnection"].ConnectionString;
        }

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(connectionString);
            conn.Open(); // открываем соединение сразу
            return conn;
        }
    }
}

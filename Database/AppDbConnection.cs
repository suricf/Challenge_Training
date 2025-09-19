using System.Data;
using MySql.Data.MySqlClient;

namespace DotNetTraining.Database
{
    public class AppDbConnection
    {
        private readonly string _connectionString;

        public AppDbConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IDbConnection CreateConnection()
            => new MySqlConnection(_connectionString);
    }
}

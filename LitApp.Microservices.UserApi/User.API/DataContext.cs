using Npgsql;
using Dapper;
using System.Data;

namespace User.API
{
    public class DataContext
    {
        private readonly IConfiguration _configuration;

        public DataContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection CreateConnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task Init()
        {
            await InitDatabase();
            await InitTables();
        }

        private async Task InitDatabase()
        {
            using var connection = new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            var sqlDbCount = $"SELECT COUNT(*) FROM pg_database WHERE datname = '{_configuration["DbSettings:Database"]}' ";
            var dbCount = await connection.ExecuteScalarAsync<int>(sqlDbCount);
            if (dbCount == 0)
            {
                var createDbSQL = $"CREATE DATABASE \"{_configuration["DbSettings:Database"]}\"";
                await connection.ExecuteAsync(createDbSQL);
            }
        }

        private async Task InitTables()
        {
            // create tables if they don't exist
            using var connection = CreateConnection();
            var createUserTabelSQL = $"CREATE TABLE IF NOT EXISTS {_configuration["DbSettings:Database"]}(Id UUID PRIMARY KEY, AccountId UUID, FirstName VARCHAR, LastName VARCHAR, Phone VARCHAR, Description VARCHAR);";
            await connection.ExecuteAsync(createUserTabelSQL);

        }
    }
}

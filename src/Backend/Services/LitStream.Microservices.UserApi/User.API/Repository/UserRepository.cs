using Dapper;
using User.API.Models;

namespace User.API.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserModelBase>> GetAll();
        Task<UserModelBase> GetById(Guid id);
        Task<UserModelBase> GetByAccountId(Guid id);
        Task CreateUser(UserModelBase model);
        Task UpdateUser(UserModelBase model);
        Task DeleteUser(Guid id);
    }

    public class UserRepository : IUserRepository
    {
        private readonly DataContext _dataContext;
        private readonly IConfiguration _configuration;
        public UserRepository(
            DataContext dataContext,
            IConfiguration configuration)
        {
            _dataContext = dataContext;
            _configuration = configuration;
        }

        public async Task CreateUser(UserModelBase model)
        {
            using var connection = _dataContext.CreateConnection();
            model.Id = Guid.NewGuid();
            var createUserSQL = $"INSERT INTO {_configuration["DbSettings:Database"]}(Id, AccountId, FirstName, LastName, Phone, Description) VALUES (@Id, @AccountId, @FirstName, @LastName, @Phone, @Description)";
            await connection.ExecuteAsync(createUserSQL, model);
        }

        public async Task DeleteUser(Guid id)
        {
            using var connection = _dataContext.CreateConnection();
            var deleteUserByIdSQL = $"DELETE FROM {_configuration["DbSettings:Database"]} WHERE Id = @id";
            await connection.ExecuteAsync(deleteUserByIdSQL, new { id });
        }

        public async Task<IEnumerable<UserModelBase>> GetAll()
        {
            using var connection = _dataContext.CreateConnection();
            var getAllUsersSQL = $"SELECT*FROM {_configuration["DbSettings:Database"]};";
            return await connection.QueryAsync<UserModelBase>(getAllUsersSQL);
        }

        public async Task<UserModelBase> GetByAccountId(Guid accountId)
        {
            using var connection = _dataContext.CreateConnection();
            var getUserByIdSQL = $"SELECT*FROM {_configuration["DbSettings:Database"]} WHERE AccountId = @accountId";
            return await connection.QuerySingleOrDefaultAsync<UserModelBase>(getUserByIdSQL, new { accountId });
        }

        public async Task<UserModelBase> GetById(Guid id)
        {
            using var connection = _dataContext.CreateConnection();
            var getUserByIdSQL = $"SELECT*FROM {_configuration["DbSettings:Database"]} WHERE Id = @id";
            return await connection.QuerySingleOrDefaultAsync<UserModelBase>(getUserByIdSQL, new { id });
        }

        public async Task UpdateUser(UserModelBase model)
        {
            using var connection = _dataContext.CreateConnection();
            var updateUserSQL = $"UPDATE {_configuration["DbSettings:Database"]} SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, Description = @Description WHERE AccountId = @AccountId";
            var queryArgs = new {AccountId = model.AccountId, FirstName = model.FirstName, LastName = model.LastName, Phone = model.Phone, Description = model.Description };
            var res = await connection.ExecuteAsync(updateUserSQL, queryArgs);
            Console.WriteLine(res > 0 ? "Update successfully!" : "Update failure");
        }
    }
}

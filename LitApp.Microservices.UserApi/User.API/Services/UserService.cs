using User.API.Exceptions;
using User.API.Models;
using User.API.Repository;

namespace User.API.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsers();
        Task<UserDto> GetUserById(Guid id);
        Task<UserDto> GetUserByAccountId(Guid id);
        Task CreateUser(UserDto model);
        Task UpdateUser(UpdateUserDto model);
        Task DeleteUser(Guid id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task CreateUser(UserDto model)
        {
            var user = await _userRepository.GetByAccountId(model.AccountId);
            if (user != null)
            {
                throw new ApiException("This account already has a user");
            }
            var userModelBase = new UserModelBase()
            {
                AccountId = model.AccountId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Phone = model.Phone,
                Description = model.Description,
            };
            await _userRepository.CreateUser(userModelBase);
        }

        public async Task DeleteUser(Guid id)
        {
            var user = await _userRepository.GetByAccountId(id) ?? throw new ApiException("User does not exist");
            await _userRepository.DeleteUser(user.Id);
        }

        public async Task<IEnumerable<UserDto>> GetAllUsers()
        {
            var users = await _userRepository.GetAll() ?? throw new ApiException("No one user has been created");
            var userDto = users.Select(user => new UserDto(user.AccountId, user.FirstName, user.LastName, user.Phone, user.Description) { Id = user.Id });
            return userDto;
        }

        public async Task<UserDto> GetUserByAccountId(Guid id)
        {
            var user = await _userRepository.GetByAccountId(id) ?? throw new ApiException("User does not exist");
            var userDto = new UserDto(user.AccountId, user.FirstName, user.LastName, user.Phone, user.Description) { Id = user.Id };
            return userDto;
        }

        public async Task<UserDto> GetUserById(Guid id)
        {
            var user = await _userRepository.GetById(id) ?? throw new ApiException("User does not exist");
            var userDto = new UserDto(user.AccountId, user.FirstName, user.LastName, user.Phone, user.Description) { Id = user.Id };
            return userDto;
        }

        public async Task UpdateUser(UpdateUserDto model)
        {
            var user = await _userRepository.GetByAccountId(model.AccountId) ?? throw new ApiException("User does not exist");
            user.AccountId = model.AccountId;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Phone = model.Phone;   
            user.Description = model.Description;
            await _userRepository.UpdateUser(user);
        }
    }
}

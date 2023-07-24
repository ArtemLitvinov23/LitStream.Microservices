using AutoMapper;
using HttpService;
using LitApp.Account.BLL.Commands;
using LitApp.Account.BLL.ModelsDto;
using LitApp.Account.DAL.Models.Entity;
using LitApp.Account.DAL.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Domain.Core.Bus;

namespace LitApp.Account.BLL.Services
{
    public class AccountService : IAccountService
    {
        private readonly IGenericRepository<AccountEntity> _accountRepository;
        private readonly IMapper _mapper;
        private readonly IHttpService _httpService;
        private readonly ITokenSaverService _tokenSaverService;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IEventBus _eventBus;

        public string UserApiUri { get; private set; }
        public string AuthApiUri { get; private set; }

        public AccountService(
            IGenericRepository<AccountEntity> accountRepository,
            IMapper mapper,
            IHttpService httpService,
            ITokenSaverService tokenSaverService,
            IConfiguration configuration,
            IPasswordHasher passwordHasher,
            IEventBus eventBus)
        {
            _tokenSaverService = tokenSaverService;
            _accountRepository = accountRepository;
            _mapper = mapper;
            _httpService = httpService;
            _configuration = configuration;
            UserApiUri = _configuration["ApiUrl:UserApi"] ?? string.Empty;
            AuthApiUri = _configuration["ApiUrl:AuthApi"] + "token";
            _passwordHasher = passwordHasher;
            _eventBus = eventBus;
        }

        public async Task<string> CreateAsync(AccountRegistrationDto model)
        {
            var token = string.Empty;

            if (model != null)
            {
                var account = _mapper.Map<AccountEntity>(model);

                var existAccount = await _accountRepository.GetAll();
                
                if (existAccount.Any(x => x.Email == model.Email))
                {
                    throw new ApplicationException($"Current email - {model.Email} already exsist");
                }

                if (model.User is not null)
                {
                    //create add user command
                    var createAddUserCommand = new CreateAddUserCommand(account.Id, model.User);
                    await _eventBus.SendCommand(createAddUserCommand);
                }

                account.PasswordHash = _passwordHasher.HashPassword(model.Password);
                await _accountRepository.CreateAsync(account);

                //make request to Auth API for generating JWT token
                token = await GenerateJwtToken(account);
            }
            return token;
        }

        public async Task<TokenResponseDto> AuthenticateAsync(AuthDto model)
        {
            var accounts = await _accountRepository.GetAll();

            var account = accounts.FirstOrDefault(x => x.Email == model.Email);

            if (account != null)
            {
                if (_passwordHasher.Verify(model.Password, account.PasswordHash))
                {
                    //check for local token storage
                    if (_tokenSaverService.GetToken() is not null)
                    {
                        return new TokenResponseDto(_tokenSaverService.GetToken());
                    }
                    //make request to Auth API for generating JWT token
                    return new TokenResponseDto(await GenerateJwtToken(account));
                }
                throw new ApplicationException("Invalid password");
            }

            return new TokenResponseDto(_tokenSaverService.GetToken());

        }

        public async Task<AccountResponseDto> GetAccountByIdAsync(Guid accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);

            var accountResponseDto = _mapper.Map<AccountResponseDto>(account);

            if (accountResponseDto != null)
            {
                //Get user from User Api 
                var getUserUri = UserApiUri + $"{accountResponseDto.Id}";
                var user = await _httpService.Get<UserDto>(getUserUri, _tokenSaverService.GetToken());
                if (user != null)
                {
                    accountResponseDto.User = user;
                }

                return accountResponseDto;
            }

            return new AccountResponseDto();
        }

        public async Task<List<AccountResponseDto>> GetAllAccountsAsync()
        {
            var account = await _accountRepository.GetAll();

            var accountResponseDto = _mapper.Map<List<AccountResponseDto>>(account);

            if (accountResponseDto != null)
            {
                foreach (var accountResponse in accountResponseDto)
                {
                    //URI - api/{userId}
                    //Get user from User Api 
                    var getUsersUri = UserApiUri + "users";
                    var userApiUri = string.Format(getUsersUri, accountResponse.Id);
                    var users = await _httpService.Get<List<UserDto>>(userApiUri, _tokenSaverService.GetToken());
                    if (users != null)
                    {
                        accountResponse.User = users.FirstOrDefault(x => x.AccountId == accountResponse.Id);
                    }
                }

                return accountResponseDto;
            }

            return new List<AccountResponseDto>();
        }

        public async Task TestForPolly()
        {
            var getUserUri = UserApiUri + $"users/internalServerException";
            await _httpService.Get<UserDto>(getUserUri, null);
        }

        public async Task TestForPolly2()
        {
            var getUserUri = UserApiUri + $"users/notFound";
            await _httpService.Get<UserDto>(getUserUri, null);
        }

        public async Task UpdateAccountAsync(UpdateUserDto model)
        {
            var updateUserCommand = new CreateUpdateUserCommand(model);
            await _eventBus.SendCommand(updateUserCommand);

            var accounts = await _accountRepository.GetAll();
            var account = accounts.FirstOrDefault(x => x.Id == model.AccountId);
            if (account != null)
            {
                account.Updated = DateTime.UtcNow;
                await _accountRepository.UpdateAsync(account);
            }
        }

        public async Task DeleteAccountAsync(Guid id)
        {
            var deleteUserCommand = new CreateDeleteUserCommand(id);
            await _eventBus.SendCommand(deleteUserCommand);

            await _accountRepository.DeleteAsync(id);
        }

        private async Task<string> GenerateJwtToken(AccountEntity account)
        {
            var generatedToken = await _httpService.Post<TokenResponseDto>(AuthApiUri, account, string.Empty);
            if (generatedToken != null)
            {
                _tokenSaverService.SetToken(generatedToken.Token);

                return generatedToken.Token;
            }

            return new TokenResponseDto(Token: string.Empty).Token;
        }

    }
}

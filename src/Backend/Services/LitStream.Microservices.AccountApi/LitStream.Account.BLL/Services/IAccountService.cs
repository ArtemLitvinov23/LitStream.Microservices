using LitApp.Account.BLL.ModelsDto;

namespace LitApp.Account.BLL.Services
{
    public interface IAccountService
    {
        Task<string> CreateAsync(AccountRegistrationDto model);
        Task<TokenResponseDto> AuthenticateAsync(AuthDto model);
        Task<List<AccountResponseDto>> GetAllAccountsAsync();
        Task<AccountResponseDto> GetAccountByIdAsync(Guid accountId);
        Task UpdateAccountAsync(UpdateUserDto model);
        Task DeleteAccountAsync(Guid id);




        Task TestForPolly();
        Task TestForPolly2();
    }
}

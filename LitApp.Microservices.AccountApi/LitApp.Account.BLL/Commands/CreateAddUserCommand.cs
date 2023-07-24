
using LitApp.Account.BLL.ModelsDto;

namespace LitApp.Account.BLL.Commands
{
    public class CreateAddUserCommand : AddUserCommand
    {
        public CreateAddUserCommand(Guid accountId, UserRegistrationDto user)
        {
            user.AccountId = accountId;
            User = user;
        }
    }
}

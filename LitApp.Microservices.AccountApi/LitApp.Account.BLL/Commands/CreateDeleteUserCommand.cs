
namespace LitApp.Account.BLL.Commands
{
    public class CreateDeleteUserCommand : DeleteUserCommand
    {
        public CreateDeleteUserCommand(Guid accountId)
        {
            AccountId = accountId;
        }
    }
}

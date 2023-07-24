using LitApp.Account.BLL.ModelsDto;

namespace LitApp.Account.BLL.Commands
{
    public class CreateUpdateUserCommand : UpdateUserCommand
    {
        public CreateUpdateUserCommand(UpdateUserDto userRegistrationDto)
        {
            User = userRegistrationDto;
        }
    }
}

using LitApp.Account.BLL.ModelsDto;
using RabbitMQ.Domain.Core.Commands;

namespace LitApp.Account.BLL.Commands
{
    public class AddUserCommand : Command
    {
        public UserRegistrationDto? User { get; protected set; }
    }
}

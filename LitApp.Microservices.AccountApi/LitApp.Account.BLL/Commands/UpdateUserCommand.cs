using LitApp.Account.BLL.ModelsDto;
using RabbitMQ.Domain.Core.Commands;

namespace LitApp.Account.BLL.Commands
{
    public class UpdateUserCommand : Command
    {
        public UpdateUserDto? User { get; protected set; }
    }
}

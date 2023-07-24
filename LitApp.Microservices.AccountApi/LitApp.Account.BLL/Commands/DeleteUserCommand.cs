using RabbitMQ.Domain.Core.Commands;

namespace LitApp.Account.BLL.Commands
{
    public class DeleteUserCommand : Command
    {
        public Guid AccountId { get; protected set; }
    }
}

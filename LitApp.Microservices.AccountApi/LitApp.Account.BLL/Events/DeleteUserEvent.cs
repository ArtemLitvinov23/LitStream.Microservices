using RabbitMQ.Domain.Core.Events;

namespace LitApp.Account.BLL.Events
{
    public class DeleteUserEvent : Event
    {
        public Guid AccountId { get; protected set; }

        public DeleteUserEvent(Guid accountId)
        {
            AccountId = accountId; 
        }
    }
}

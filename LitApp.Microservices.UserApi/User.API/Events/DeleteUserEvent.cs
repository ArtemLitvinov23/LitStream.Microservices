using RabbitMQ.Domain.Core.Events;

namespace User.API.Events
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

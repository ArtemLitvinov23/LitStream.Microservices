
using RabbitMQ.Domain.Core.Events;
using User.API.Models;

namespace User.API.Events
{
    public class UpdateUserEvent : Event
    {
        public UpdateUserDto User { get; protected set; }
        public UpdateUserEvent(UpdateUserDto user)
        {
            User = user;
        }
    }
}

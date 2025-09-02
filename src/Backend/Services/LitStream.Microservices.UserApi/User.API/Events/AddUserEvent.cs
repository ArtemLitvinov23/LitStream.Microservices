using RabbitMQ.Domain.Core.Events;
using User.API.Models;

namespace User.API.Events
{
    public class AddUserEvent : Event
    {
        public UserDto User { get; protected set; }

        public AddUserEvent(UserDto user)
        {
            User = user;
        }
    }
}

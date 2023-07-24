using LitApp.Account.BLL.ModelsDto;
using RabbitMQ.Domain.Core.Events;

namespace LitApp.Account.BLL.Events
{
    public class AddUserEvent : Event
    {
        public UserRegistrationDto User { get; protected set; }

        public AddUserEvent(UserRegistrationDto user)
        {
            User = user;
        }
    }
}

using LitApp.Account.BLL.ModelsDto;
using RabbitMQ.Domain.Core.Events;

namespace LitApp.Account.BLL.Events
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

using RabbitMQ.Domain.Core.Bus;
using User.API.Events;
using User.API.Services;

namespace User.API.EventHandlers
{
    public class AddUserEventHandler : IEventHandler<AddUserEvent>
    {
        private readonly IUserService _userService;

        public AddUserEventHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task Handle(AddUserEvent @event)
        {
            await _userService.CreateUser(@event.User);
            await Console.Out.WriteLineAsync("User was created");
        }
    }
}

using RabbitMQ.Domain.Core.Bus;
using User.API.Events;
using User.API.Services;

namespace User.API.EventHandlers
{
    public class UpdateUserEventHandler : IEventHandler<UpdateUserEvent>
    {
        private readonly IUserService _userService;

        public UpdateUserEventHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task Handle(UpdateUserEvent @event)
        {
            await _userService.UpdateUser(@event.User);
            await Console.Out.WriteLineAsync("User was deleted");
        }
    }
}

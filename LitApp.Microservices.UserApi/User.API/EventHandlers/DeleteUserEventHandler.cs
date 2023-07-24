using RabbitMQ.Domain.Core.Bus;
using User.API.Events;
using User.API.Services;

namespace User.API.EventHandlers
{
    public class DeleteUserEventHandler : IEventHandler<DeleteUserEvent>
    {
        private readonly IUserService _userService;
        public DeleteUserEventHandler(IUserService userService)
        {
            _userService = userService;
        }
        public async Task Handle(DeleteUserEvent @event)
        {
            await _userService.DeleteUser(@event.AccountId);
        }
    }
}

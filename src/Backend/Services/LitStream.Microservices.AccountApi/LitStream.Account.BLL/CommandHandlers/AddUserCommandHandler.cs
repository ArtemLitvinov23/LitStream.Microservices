using LitApp.Account.BLL.Commands;
using LitApp.Account.BLL.Events;
using MediatR;
using RabbitMQ.Domain.Core.Bus;

namespace LitApp.Account.BLL.CommandHandlers
{
    public class AddUserCommandHandler : IRequestHandler<CreateAddUserCommand, bool>
    {
        private readonly IEventBus _bus;

        public AddUserCommandHandler(IEventBus bus)
        {
            _bus = bus;
        }

        public Task<bool> Handle(CreateAddUserCommand request, CancellationToken cancellationToken)
        {
            //publish event to RabbitMQ queue

            _bus.Publish(new AddUserEvent(request.User));
            return Task.FromResult(true);
        }
    }
}

using LitApp.Account.BLL.Commands;
using LitApp.Account.BLL.Events;
using MediatR;
using RabbitMQ.Domain.Core.Bus;

namespace LitApp.Account.BLL.CommandHandlers
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IEventBus _eventBus;

        public UpdateUserCommandHandler(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            _eventBus.Publish(new UpdateUserEvent(request.User));
            return Task.FromResult(true);
        }
    }
}

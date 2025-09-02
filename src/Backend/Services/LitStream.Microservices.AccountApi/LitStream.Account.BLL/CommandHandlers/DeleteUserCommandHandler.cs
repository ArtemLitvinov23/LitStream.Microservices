using LitApp.Account.BLL.Commands;
using LitApp.Account.BLL.Events;
using MediatR;
using RabbitMQ.Domain.Core.Bus;

namespace LitApp.Account.BLL.CommandHandlers
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IEventBus _eventBus;

        public DeleteUserCommandHandler(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            _eventBus.Publish(new DeleteUserEvent(request.AccountId));
            return Task.FromResult(true);
        }
    }
}

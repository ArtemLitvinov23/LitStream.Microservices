using RabbitMQ.Core.Commands;
using RabbitMQ.Core.Events;

namespace RabbitMQ.Core.Bus
{
    public interface IEventBus
    {
        Task SendCommand<T>(T command) where T: Command;

        void Publish<T>(T @event) where T : Event;

        void Susbcribe<T, TH>() where T : Event
                                 where TH : IEventHandler<T>;
    }
}

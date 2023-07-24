using RabbitMQ.Core.Events;

namespace RabbitMQ.Core.Commands
{
    public abstract class Command : Message
    {
        public DateTime Timestamp { get; protected set; }

        public Command() 
        {
            Timestamp = DateTime.Now;
        }
    }
}

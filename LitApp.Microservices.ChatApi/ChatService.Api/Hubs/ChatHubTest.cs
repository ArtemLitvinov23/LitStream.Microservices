using Microsoft.AspNetCore.SignalR;

namespace ChatService.API.Hubs
{
    public class ChatHubTest : Hub
    {
        public async Task SendPrivateMessage(string clientId, string message)
        {
          await Clients.Client(clientId).SendAsync("RecieveMessage", message);
        }

        public async Task SendPublicMessage(string message)
        {
            await Clients.All.SendAsync("RecievePublicMessage", message);
        }

        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"New user {Context.User?.Identity?.Name} - {Context.ConnectionId} connected");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (Context == null) return;

            Console.WriteLine($"User {Context.User?.Identity?.Name} - {Context.ConnectionId} disconnected");
            await base.OnDisconnectedAsync(exception);
        }
    }
}

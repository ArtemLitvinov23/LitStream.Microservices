using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ChatService.API.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        public static Dictionary<string, string> ConnectedUsers { get; private set; }

        public async Task SendPrivateMessage(string receiverEmail, string message)
        {
            var to = ConnectedUsers.SingleOrDefault(x => x.Key == receiverEmail);

            if (to.Key != null)
            {
                await Clients.Client(to.Value).SendAsync("RecieveMessage", message);
            }
        }

        public override async Task OnConnectedAsync()
        {
            ConnectedUsers ??= new Dictionary<string, string>();

            if (Context == null || Context.User == null) return;

            var userEmail = Context.User.FindFirst(ClaimTypes.Email)?.Value;

            if (userEmail == null) return;

            ConnectedUsers[userEmail] = Context.ConnectionId;

            Console.WriteLine($"New user {userEmail} - {Context.ConnectionId} connected");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (Context == null) return;

            var userEmail = ConnectedUsers?.SingleOrDefault(x => x.Value == Context.ConnectionId).Key;

            if (userEmail != null)
            {
                ConnectedUsers?.Remove(userEmail);
            }

            Console.WriteLine($"User {userEmail} - {Context.ConnectionId} disconnected");
            await base.OnDisconnectedAsync(exception);
        }
    }
}

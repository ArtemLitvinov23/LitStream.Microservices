using Microsoft.AspNetCore.SignalR.Client;

namespace SignalR.ConsoleClient._2
{
    internal class Program
    {

        private static HubConnection hubConnection;
        private static string userId;
        private async static Task Main(string[] args)
        {
            Console.WriteLine("Please, input your JWT Token");
            var token = Console.ReadLine();

            hubConnection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7101/chat", options =>
                {
                    options.AccessTokenProvider = () => Task.FromResult(token);
                })
                .WithAutomaticReconnect()
                .Build();

            hubConnection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7101/chatTest")
                .WithAutomaticReconnect()
                .Build();

            hubConnection.On<string>("RecieveMessage", (message) =>
            {
                var newMessage = $"{DateTime.Now.ToShortTimeString()} New message recieved - {message}";

                Console.WriteLine(newMessage);
            });

            try
            {
                await hubConnection.StartAsync();
                Console.WriteLine("User 2 - Connection started");
                Console.WriteLine("Write a user connectionId");
                userId = Console.ReadLine() ?? string.Empty;

                await WaitForMessages();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private async static Task WaitForMessages()
        {
            while (true)
            {
                Console.WriteLine("Write a message");
                var message = Console.ReadLine();

                await hubConnection.InvokeAsync("SendPrivateMessage", userId, message);

                await Console.Out.WriteLineAsync($"USER2 say: {message}");
            }
        }
    }
}
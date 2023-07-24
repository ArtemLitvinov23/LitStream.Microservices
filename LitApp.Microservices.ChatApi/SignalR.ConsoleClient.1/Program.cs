// See https://aka.ms/new-console-template for more information


using Microsoft.AspNetCore.SignalR.Client;

internal class Program
{

    private static HubConnection hubConnection;
    private static string userId = string.Empty;
    private static string userName = string.Empty;

    private async static Task Main(string[] args)
    {
        //Console.WriteLine("Please, input your JWT Token");
        //var token = Console.ReadLine();

        //hubConnection = new HubConnectionBuilder()
        //    .WithUrl("https://localhost:7101/chat", options =>
        //    {
        //        options.AccessTokenProvider = () => Task.FromResult(token);
        //    })
        //    .WithAutomaticReconnect()
        //    .Build();

        Console.WriteLine("Please, input your name");
        userName = Console.ReadLine();
        hubConnection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7101/chatTest")
            .WithAutomaticReconnect()
            .Build();

        hubConnection.On<string>("RecieveMessage", (message) =>
        {
            var newMessage = $"{DateTime.Now.ToShortTimeString()} New privat message recieved - {message}";

            Console.WriteLine(newMessage);
        });

        hubConnection.On<string>("RecievePublicMessage", (message) =>
        {
            var newMessage = $"{DateTime.Now.ToShortTimeString()} New public message recieved - {message}";

            Console.WriteLine(newMessage);
        });

        try
        {
            await hubConnection.StartAsync();
            Console.WriteLine($"{userName} - Connection started");

            Console.WriteLine($"Please select a message type - /pr - private message, /pb - public message");
            string inputCommand = Console.ReadLine();

            switch (inputCommand)
            {
                case "/pr":
                    Console.WriteLine("Enter the recipient's connection id");
                    //Console.WriteLine("Enter the recipient's email");
                    userId = Console.ReadLine() ?? string.Empty;
                    await WaitForPrivateMessages();
                    break;

                case "/pb":
                    await WaitForPublicMessages();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private async static Task WaitForPrivateMessages()
    {
        while (true)
        {
            Console.WriteLine("Write a message");
            var text = Console.ReadLine();

            var message = string.Concat(text, $": from {userName}");

            await hubConnection.InvokeAsync("SendPrivateMessage", userId, message);

            await Console.Out.WriteLineAsync($"{userName} say: {text}");
        }
    }

    private async static Task WaitForPublicMessages()
    {
        while (true)
        {
            Console.WriteLine("Write a message");
            var text = Console.ReadLine();

            var message = string.Concat(text, $": from {userName}");
            await hubConnection.InvokeAsync("SendPublicMessage", message);

            await Console.Out.WriteLineAsync($"{userName} say: {text}");
        }
    }
}

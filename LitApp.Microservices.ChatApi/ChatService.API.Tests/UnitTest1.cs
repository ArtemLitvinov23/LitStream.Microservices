using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using Moq;

namespace ChatService.API.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task SendPrivateMessage_WhenReceiverExists_ShouldCallSendAsyncOnClient()
        {
            // Arrange
            var receiverEmail = "receiver@example.com";
            var message = "Hello, world!";
            var connectionId = "connectionId";

            var connectedUsers = new Dictionary<string, string>
        {
            { receiverEmail, connectionId }
        };

            var clientsMock = new Mock<IClientProxy>();

            var hubContextMock = new Mock<IHubContext<ChatHub>>();
            hubContextMock.SetupGet(context => context.Clients).Returns(clientsMock.Object);

            var hub = new MyHub(hubContextMock.Object);
            hub.ConnectedUsers = connectedUsers;

            // Act
            await hub.SendPrivateMessage(receiverEmail, message);

            // Assert
            clientsMock.Verify(
                clients => clients.Client(connectionId).SendAsync(message),
                Times.Once);
        }
    }
}
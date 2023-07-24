using Microsoft.IdentityModel.Tokens;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthApi.Tests
{
    public class TokenGenerationTests
    {
        [Fact]
        public void GenerateToken_WhenCalled_ShouldReturnValidToken()
        {
            // Arrange
            var model = new RequestModel(new Guid(), "test@example.com");

            const string secret = "HejEKmxMAkLcnKs";
            const double tokenLifeTime = 1;

            var tokenHandlerMock = new Mock<JwtSecurityTokenHandler>();
            var key = Encoding.ASCII.GetBytes(secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("id", model.Id.ToString()),
                                                 new Claim(ClaimTypes.Email, model.Email)}),

                Expires = DateTime.Now.AddDays(tokenLifeTime),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };

            tokenHandlerMock.Setup(handler => handler.CreateToken(tokenDescriptor)).Returns(new JwtSecurityToken());

            // Act
            var token = tokenHandlerMock.Object.CreateToken(tokenDescriptor);

            // Assert
            Assert.NotNull(token);
            Assert.IsType<JwtSecurityToken>(token);
        }
    }
}
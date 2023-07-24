using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/token", (RequestModel model) =>
{
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.ASCII.GetBytes(builder.Configuration["JwtConfig:Secret"]);
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[] { new Claim("id",model.Id.ToString()),
                                                     new Claim(ClaimTypes.Email, model.Email)}),

        Expires = DateTime.Now.AddDays(double.Parse(builder.Configuration["JwtConfig:TokenLifeTime"])),
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
    };
    var token = tokenHandler.CreateToken(tokenDescriptor);
    if (token != null)
    {
        var response = new TokenResponseModel(tokenHandler.WriteToken(token));
        return Results.Ok(response);
    }

    return Results.BadRequest();
});

app.Run();

public record TokenResponseModel(string Token);
public record RequestModel(Guid Id, string Email);


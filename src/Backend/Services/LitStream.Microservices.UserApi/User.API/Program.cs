using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RabbitMQ.Bus;
using RabbitMQ.Domain.Core.Bus;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.NetworkInformation;
using System.Text;
using User.API;
using User.API.EventHandlers;
using User.API.Events;
using User.API.Middleware;
using User.API.Models;
using User.API.Repository;
using User.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DataContext>()
                .AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Ping).Assembly))
                .AddTransient<IEventBus, RabbitMqBus>()
                .AddScoped<IUserRepository, UserRepository>()
                .AddTransient<AddUserEventHandler>()
                .AddTransient<UpdateUserEventHandler>()
                .AddTransient<DeleteUserEventHandler>()
                .AddTransient<IEventHandler<AddUserEvent>, AddUserEventHandler>()
                .AddTransient<IEventHandler<UpdateUserEvent>, UpdateUserEventHandler>()
                .AddTransient<IEventHandler<DeleteUserEvent>, DeleteUserEventHandler>()
                .AddScoped<IUserService, UserService>();

builder.Services.AddLogging(config =>
{
    config.AddDebug();
    config.AddConsole();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(x => x.EnableAnnotations());

var jwtSecret = builder.Configuration["JwtConfig:Secret"] ?? string.Empty;

builder.Services.AddSwaggerGen(config =>
{
    config.SwaggerDoc("v1", new OpenApiInfo { Title = "User API", Version = "v1" });

    config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 1safsfsdfdfd\"",
    });
    config.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false,
    };
});


builder.Services.AddSingleton(typeof(ILogger), sp => sp.GetRequiredService<ILogger<ErrorHandlerMiddleware>>());
builder.Services.AddAuthorization();

var app = builder.Build();

// ensure database and tables exist
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
    await context.Init();
}

app.UseMiddleware<ErrorHandlerMiddleware>();

app.MapPost("/createUser", async ([FromBody] UserRequest model, [FromServices] IUserService userService) =>
{
    var userModel = new UserDto(model.AccountId, model.FirstName, model.LastName, model.Phone, model.Description);

    await userService.CreateUser(userModel);

}).WithMetadata(new SwaggerOperationAttribute("api/Users/createUser", "create"));

app.MapPut("/updateUser", async ([FromBody] UserRequest model, [FromServices] IUserService userService) =>
{
    var userModel = new UpdateUserDto(model.AccountId, model.FirstName, model.LastName, model.Phone, model.Description);

    await userService.UpdateUser(userModel);

}).RequireAuthorization().WithMetadata(new SwaggerOperationAttribute("api/user/UpdateUser", "update"));

app.MapGet("/{id}", async Task<Results<Ok<UserResponseModel>, NotFound>> ([FromRoute] Guid id, [FromServices] IUserService userService) =>
{
    var user = await userService.GetUserByAccountId(id);
    if (user != null)
    {
        var response = new UserResponseModel() { Id = user.Id, AccountId = user.AccountId, FirstName = user.FirstName, LastName = user.LastName, Phone = user.Phone, Description = user.Description };
        return TypedResults.Ok(response);
    }
    return TypedResults.NotFound();

}).RequireAuthorization().WithMetadata(new SwaggerOperationAttribute("api/users/getById", "get user by id"));

app.MapGet("/users", async Task<Results<Ok<IEnumerable<UserResponseModel>>, NotFound>> ([FromServices] IUserService userService) =>
{
    var users = await userService.GetAllUsers();
    if (users != null)
    {
        return TypedResults.Ok(users.Select(user => new UserResponseModel()
        {
            Id = user.Id,
            AccountId = user.AccountId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Phone = user.Phone,
            Description = user.Description
        }));
    }
    return TypedResults.NotFound();

}).RequireAuthorization().WithMetadata(new SwaggerOperationAttribute("api/users/getAll", "get all users from DB"));

app.MapDelete("/users/{id}", async ([FromRoute] Guid Id, [FromServices] IUserService userService) =>
{
    await userService.DeleteUser(Id);
}).RequireAuthorization().WithMetadata(new SwaggerOperationAttribute("api/users/delete", "delete user"));

app.MapGet("/users/internalServerException", () =>
{
    return TypedResults.StatusCode(500);
});

app.MapGet("/users/notFound", () =>
{
    return TypedResults.StatusCode(404);
});

ConfigureEventBus(app);

app.UseSwagger();
app.UseSwaggerUI(x => x.SwaggerEndpoint("/swagger/v1/swagger.json", "User API"));
app.Run();


void ConfigureEventBus(IApplicationBuilder app)
{
    var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();
    eventBus.Subscribe<AddUserEvent, AddUserEventHandler>();
    eventBus.Subscribe<DeleteUserEvent, DeleteUserEventHandler>();
    eventBus.Subscribe<UpdateUserEvent, UpdateUserEventHandler>();
}

record UserRequest(Guid AccountId, string? FirstName, string? LastName, string? Phone, string? Description);
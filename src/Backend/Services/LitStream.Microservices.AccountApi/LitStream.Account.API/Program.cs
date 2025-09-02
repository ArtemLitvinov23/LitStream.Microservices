using Account.API.Mapper;
using Account.API.Middleware;
using AutoMapper;
using HttpService;
using LitApp.Account.BLL.CommandHandlers;
using LitApp.Account.BLL.Commands;
using LitApp.Account.BLL.Services;
using LitApp.Account.DAL;
using LitApp.Account.DAL.Models.Entity;
using LitApp.Account.DAL.Repositories;
using LitApp.Account.DAL.Repositories.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using RabbitMQ.Bus;
using RabbitMQ.Domain.Core.Bus;
using System.Net.NetworkInformation;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//EF config
builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    sqlServerOptionsAction: sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null);
    });
});

//Mapper
IMapper mapper = ApiMapperProfile.RegisterMaps().CreateMapper();

//HttpService config
builder.Services.AddHttpClient<IHttpService, HttpGenericService>()
    .AddPolicyHandler(GetRetryPolicy())
    .AddPolicyHandler(GetCircuitBreakerPolicy());

//IoC
builder.Services
    .AddSingleton(mapper)
    .AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())
    .AddScoped<IGenericRepository<AccountEntity>, AccountRepository>()
    .AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Ping).Assembly))
    .AddTransient<IPasswordHasher, PasswordHasher>()
    .AddSingleton<ITokenSaverService, TokenSaverService>()
    .AddTransient<IEventBus, RabbitMqBus>(sp =>
    {
        var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
        return new RabbitMqBus(sp.GetService<IMediator>(), scopeFactory);
    })
    .AddTransient<IRequestHandler<CreateAddUserCommand, bool>, AddUserCommandHandler>()
    .AddTransient<IRequestHandler<CreateUpdateUserCommand, bool>, UpdateUserCommandHandler>()
    .AddTransient<IRequestHandler<CreateDeleteUserCommand, bool>, DeleteUserCommandHandler>()
    .AddScoped<IAccountService, AccountService>()
    .AddHttpContextAccessor();

//logger
builder.Services.AddSingleton(typeof(ILogger), sp => sp.GetRequiredService<ILogger<ErrorHandlerMiddleware>>());
builder.Services.AddControllers();


//Swagger
builder.Services.AddSwaggerGen(config =>
{
    config.SwaggerDoc("v1", new OpenApiInfo { Title = "Account API", Version = "v1" });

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

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
        {
            x.RequireHttpsMetadata = false;
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration["JwtConfig:Secret"])),
                ValidateIssuer = false,
                ValidateAudience = false,
            };
        });

var serviceBuilder = builder.Services.BuildServiceProvider();

var tokenSaverService = serviceBuilder.GetService<ITokenSaverService>();

tokenSaverService.GetToken();

var app = builder.Build();

app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseSwagger();

app.UseSwaggerUI(x => x.SwaggerEndpoint("/swagger/v1/swagger.json", "Account API"));

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
        .WaitAndRetryAsync(retryCount: 3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), onRetry: (response , delay, retryCount, context) =>
        {
            context["retryCount"] = retryCount;
            if (retryCount > 3)
            {
                throw new ApplicationException("Retry numbers > 3");
            }
            Console.WriteLine(retryCount.ToString());
        });
}

static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(3, TimeSpan.FromSeconds(10));
}

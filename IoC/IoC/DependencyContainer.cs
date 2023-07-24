using LitApp.Account.BLL.CommandHandlers;
using LitApp.Account.BLL.Commands;
using LitApp.Account.BLL.Events;
using LitApp.Account.BLL.Services;
using LitApp.Account.DAL;
using LitApp.Account.DAL.Models.Entity;
using LitApp.Account.DAL.Repositories;
using LitApp.Account.DAL.Repositories.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Bus;
using RabbitMQ.Domain.Core.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using User.API.EventHandlers;
using User.API.Repository;
using User.API.Services;

namespace LitApp.Microservices.IoC
{
    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //Domain Bus
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Ping).Assembly));
            services.AddTransient<IEventBus, RabbitMqBus>(sp =>
              {
                  var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
                  return new RabbitMqBus(sp.GetService<IMediator>(), scopeFactory);
              });

            // Account command handlers
            services.AddTransient<IRequestHandler<CreateAddUserCommand, bool>, AddUserCommandHandler>();
            services.AddTransient<IRequestHandler<CreateUpdateUserCommand, bool>, UpdateUserCommandHandler>();
            services.AddTransient<IRequestHandler<CreateDeleteUserCommand, bool>, DeleteUserCommandHandler>();


            //Account Microservice dependencies
            services.AddScoped<IGenericRepository<AccountEntity>, AccountRepository>();
            services.AddTransient<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<ITokenSaverService, TokenSaverService>();
            services.AddScoped<IAccountService, AccountService>();


            //User Microservice subscribes 
            services.AddTransient<AddUserEventHandler>();
            //services.AddTransient<IEventHandler<AddUserEvent>, AddUserEventHandler>();
            //services.AddTransient<IEventHandler<DeleteUserEvent>, DeleteUserEventHandler>();
            //services.AddTransient<IEventHandler<UpdateUserEvent>, UpdateUserEventHandler>();


            //User Microservice dependencies 
            services.AddSingleton<DataContext>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>(); ;
        }

    }
}

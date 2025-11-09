using Innovation_Research_Ecosystem.API;
using Innovation_Research_Ecosystem.Core.Interfaces;
using Innovation_Research_Ecosystem.Data.Providers;
using Innovation_Research_Ecosystem.Data.Repositories;
using Innovation_Research_Ecosystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem
{
    internal class Build
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuration
            builder.Configuration
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables();

            // Database Configuration
            var databaseConfig = builder.Configuration.GetSection("Database").Get<DatabaseConfig>();
            builder.Services.AddSingleton(databaseConfig);

            // Database Provider
            builder.Services.AddSingleton<IDatabaseProviderFactory, DatabaseProviderFactory>();
            builder.Services.AddScoped(provider =>
            {
                var factory = provider.GetRequiredService<IDatabaseProviderFactory>();
                return factory.CreateProvider(databaseConfig.Type, databaseConfig.ConnectionString);
            });

            // Generic Repository
            builder.Services.AddScoped(typeof(IRepository<,>), typeof(GenericRepository<,>));

            // Protocol Handlers
            builder.Services.AddSingleton<IProtocolHandler, RestProtocolHandler>();
            builder.Services.AddSingleton<IProtocolHandler, WebSocketProtocolHandler>();

            // Request Handling
            builder.Services.AddScoped<IRequestHandler, GenericRequestHandler>();

            // Business Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ICompetitionService, CompetitionService>();
            builder.Services.AddScoped<IHealthService, HealthService>();

            // Health Checks
            builder.Services.AddHealthChecks()
                .AddCheck<DatabaseHealthCheck>("database");

            var app = builder.Build();

            // Start all protocol handlers
            var protocolHandlers = app.Services.GetServices<IProtocolHandler>();
            foreach (var handler in protocolHandlers)
            {
                await handler.StartAsync();
            }

            // Health check endpoint
            app.MapHealthChecks("/health");

            // Graceful shutdown
            var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
            lifetime.ApplicationStopping.Register(() =>
            {
                foreach (var handler in protocolHandlers)
                {
                    handler.StopAsync().Wait();
                }
            });

            await app.RunAsync();
        }
    }
}

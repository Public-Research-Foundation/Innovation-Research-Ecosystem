using Innovation_Research_Ecosystem.API.Protocols;
using Innovation_Research_Ecosystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.API
{
    /// <summary>
    /// REST API protocol handler
    /// </summary>
    public class RestProtocolHandler : BaseProtocolHandler
    {
        public override ProtocolType SupportedProtocol => ProtocolType.REST;
        private WebApplication _app;

        public RestProtocolHandler(ILogger<RestProtocolHandler> logger, IRequestHandler requestHandler)
            : base(logger, requestHandler) { }

        public override async Task StartAsync()
        {
            var builder = WebApplication.CreateBuilder();

            // Configure services
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            _app = builder.Build();

            // Configure pipeline
            if (_app.Environment.IsDevelopment())
            {
                _app.UseSwagger();
                _app.UseSwaggerUI();
            }

            _app.UseHttpsRedirection();
            _app.UseAuthorization();
            _app.MapControllers();

            await _app.StartAsync();
            _logger.LogInformation("REST API handler started");
        }

        public override async Task StopAsync()
        {
            if (_app != null)
            {
                await _app.StopAsync();
                await _app.DisposeAsync();
            }
            _logger.LogInformation("REST API handler stopped");
        }
    }

}

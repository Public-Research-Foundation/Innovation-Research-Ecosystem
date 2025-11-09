using Innovation_Research_Ecosystem.API.Protocols;
using Innovation_Research_Ecosystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.API
{

    /// <summary>
    /// WebSocket protocol handler
    /// </summary>
    public class WebSocketProtocolHandler : BaseProtocolHandler
    {
        public override ProtocolType SupportedProtocol => ProtocolType.WebSocket;
        private WebApplication _app;

        public WebSocketProtocolHandler(ILogger<WebSocketProtocolHandler> logger, IRequestHandler requestHandler)
            : base(logger, requestHandler) { }

        public override async Task StartAsync()
        {
            var builder = WebApplication.CreateBuilder();
            _app = builder.Build();

            _app.UseWebSockets();
            _app.Map("/ws", async context =>
            {
                if (context.WebSockets.IsWebSocketRequest)
                {
                    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                    await HandleWebSocketConnection(webSocket);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                }
            });

            await _app.StartAsync();
            _logger.LogInformation("WebSocket handler started");
        }

        private async Task HandleWebSocketConnection(WebSocket webSocket)
        {
            var buffer = new byte[1024 * 4];
            var receiveResult = await webSocket.ReceiveAsync(
                new ArraySegment<byte>(buffer), CancellationToken.None);

            while (!receiveResult.CloseStatus.HasValue)
            {
                var message = Encoding.UTF8.GetString(buffer, 0, receiveResult.Count);

                var context = new RequestContext
                {
                    Protocol = ProtocolType.WebSocket,
                    Endpoint = "/ws",
                    Method = "MESSAGE",
                    Payload = message
                };

                var result = await ProcessRequestAsync(context);
                var response = JsonSerializer.Serialize(result);

                await webSocket.SendAsync(
                    Encoding.UTF8.GetBytes(response),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);

                receiveResult = await webSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer), CancellationToken.None);
            }

            await webSocket.CloseAsync(
                receiveResult.CloseStatus.Value,
                receiveResult.CloseStatusDescription,
                CancellationToken.None);
        }

        public override async Task StopAsync()
        {
            if (_app != null)
            {
                await _app.StopAsync();
                await _app.DisposeAsync();
            }
            _logger.LogInformation("WebSocket handler stopped");
        }
    }
}

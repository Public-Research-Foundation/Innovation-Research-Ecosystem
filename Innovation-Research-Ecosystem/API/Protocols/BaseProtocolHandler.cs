using Innovation_Research_Ecosystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.API.Protocols
{
    /// <summary>
    /// Base protocol handler
    /// </summary>
    public abstract class BaseProtocolHandler : IProtocolHandler
    {
        public abstract ProtocolType SupportedProtocol { get; }

        System.Net.Sockets.ProtocolType IProtocolHandler.SupportedProtocol => throw new NotImplementedException();

        protected readonly ILogger<BaseProtocolHandler> _logger;
        protected readonly IRequestHandler _requestHandler;

        protected BaseProtocolHandler(ILogger<BaseProtocolHandler> logger, IRequestHandler requestHandler)
        {
            _logger = logger;
            _requestHandler = requestHandler;
        }

        public abstract Task StartAsync();
        public abstract Task StopAsync();

        public virtual async Task<bool> IsHealthyAsync()
        {
            try
            {
                // Basic health check - can be overridden by specific handlers
                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed for {Protocol}", SupportedProtocol);
                return false;
            }
        }

        protected virtual async Task<HandlerResult> ProcessRequestAsync(RequestContext context)
        {
            try
            {
                _logger.LogInformation("Processing {Protocol} request: {Endpoint}", SupportedProtocol, context.Endpoint);
                return await _requestHandler.HandleRequestAsync(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing request: {RequestId}", context.RequestId);
                return new HandlerResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    StatusCode = 500
                };
            }
        }


    }

}

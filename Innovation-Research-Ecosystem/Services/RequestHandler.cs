using Innovation_Research_Ecosystem.API.Protocols;
using Innovation_Research_Ecosystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.Services
{
    /// <summary>
    /// Main request handler that routes requests to appropriate services
    /// </summary>
    public class GenericRequestHandler : IRequestHandler
    {
        private readonly ILogger<GenericRequestHandler> _logger;
        private readonly IServiceProvider _serviceProvider;

        public GenericRequestHandler(ILogger<GenericRequestHandler> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task<HandlerResult> HandleRequestAsync(RequestContext context)
        {
            try
            {
                // Route based on endpoint and method
                var (serviceType, methodName) = RouteRequest(context.Endpoint, context.Method);

                if (serviceType == null)
                {
                    return new HandlerResult
                    {
                        Success = false,
                        ErrorMessage = $"No handler found for endpoint: {context.Endpoint}",
                        StatusCode = 404
                    };
                }

                var service = _serviceProvider.GetService(serviceType);
                if (service == null)
                {
                    return new HandlerResult
                    {
                        Success = false,
                        ErrorMessage = $"Service not registered: {serviceType.Name}",
                        StatusCode = 500
                    };
                }

                var result = await InvokeServiceMethodAsync(service, methodName, context.Payload);

                return new HandlerResult
                {
                    Success = true,
                    Data = result,
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling request: {RequestId}", context.RequestId);
                return new HandlerResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    StatusCode = 500
                };
            }
        }

        private (Type serviceType, string methodName) RouteRequest(string endpoint, string method)
        {
            // Simple routing logic - can be extended with more complex routing
            var route = endpoint.ToLowerInvariant().Trim('/');

            return route switch
            {
                "users" => (typeof(IUserService), method.ToLowerInvariant()),
                "competitions" => (typeof(ICompetitionService), method.ToLowerInvariant()),
                "health" => (typeof(IHealthService), "check"),
                _ => (null, null)
            };
        }

        private async Task<object> InvokeServiceMethodAsync(object service, string methodName, object payload)
        {
            var method = service.GetType().GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
            if (method == null)
            {
                throw new InvalidOperationException($"Method {methodName} not found on service {service.GetType().Name}");
            }

            var parameters = method.GetParameters();
            object[] methodParams;

            if (parameters.Length == 0)
            {
                methodParams = Array.Empty<object>();
            }
            else if (parameters.Length == 1 && payload != null)
            {
                var paramType = parameters[0].ParameterType;
                var typedPayload = JsonSerializer.Deserialize(JsonSerializer.Serialize(payload), paramType);
                methodParams = new[] { typedPayload };
            }
            else
            {
                throw new InvalidOperationException($"Unable to map parameters for method {methodName}");
            }

            var result = method.Invoke(service, methodParams);

            if (result is Task task)
            {
                await task;

                if (task.GetType().IsGenericType)
                {
                    return task.GetType().GetProperty("Result")?.GetValue(task);
                }

                return null;
            }

            return result;
        }

    }
}

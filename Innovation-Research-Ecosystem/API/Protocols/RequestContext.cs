using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.API.Protocols
{
    /// <summary>
    /// Generic request context for protocol-agnostic handling
    /// </summary>
    public class RequestContext
    {
        public string RequestId { get; set; } = Guid.NewGuid().ToString();
        public ProtocolType Protocol { get; set; }
        public string Endpoint { get; set; }
        public string Method { get; set; }
        public object Payload { get; set; }
        public Dictionary<string, string> Headers { get; set; } = new();
        public string ClientIP { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.API.Protocols
{
    /// <summary>
    /// Supported protocol types
    /// </summary>
    public enum ProtocolType
    {
        REST = 1,
        WebSocket = 2,
        MCP = 3,  // Model Context Protocol
        gRPC = 4,
        SignalR = 5
    }


}

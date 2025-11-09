using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovation_Research_Ecosystem.API.Protocols
{
    /// <summary>
    /// Generic handler result
    /// </summary>
    public class HandlerResult
    {
        public bool Success { get; set; }
        public object Data { get; set; }
        public string ErrorMessage { get; set; }
        public int StatusCode { get; set; } = 200;
        public Dictionary<string, object> Metadata { get; set; } = new();
    }
}

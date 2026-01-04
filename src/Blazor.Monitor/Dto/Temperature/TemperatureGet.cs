using Grpc.Core.Models;

namespace Blazor.Monitor.Models.Temperature
{
    public class TemperatureGet
    {
        public class TemperatureResponse200
        {
            public required TemperatureModel TemperatureModel { get; set; }
            public required string ServerName { get; set; }
        }
    }
}

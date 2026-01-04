namespace Blazor.Monitor.Models.Temperature
{
    public class TemperatureModel
    {
        public required string ServerName { get; set; }
        public required string Sign { get; set; }
        public float Value
        {
            get => field;
            set
            {
                Delta = Value - value;
                field = value;
            }
        }

        public float Delta { get; set; }
    }
}

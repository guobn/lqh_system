namespace BridgeVibrateDataSystem.Models.Simulation
{
    public class EnvironmentState
    {
        public double Temperature { get; set; } = 20;
        public double Humidity { get; set; } = 60;
        public double WindSpeed { get; set; } = 5;
        public double Pressure { get; set; } = 1013;
        public bool IsRaining { get; set; } = false;
        public double RainIntensity { get; set; } = 0;
    }
}

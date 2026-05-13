using BridgeVibrateDataSystem.Models.Enum;

namespace BridgeVibrateDataSystem.Models.Simulation
{
    /// <summary>
    /// 车辆数据模型
    /// 
    /// </summary>
    public class Vehicle
    {
        public VehicleType Type { get; set; }
        public double Weight { get; set; }          // 吨
        public double Speed { get; set; }           // m/s
        public double Position { get; set; }        // m
        public double DynamicLoadFactor { get; set; } = 1.0;
    }
}

namespace BridgeVibrateDataSystem.Models.Simulation
{
    /// <summary>
    /// 桥梁数据模型
    /// </summary>
    public class BridgeParameters
    {
        public double Length { get; set; } = 200;           // 桥长 (m)
        public double Width { get; set; } = 15;             // 桥宽 (m)
        public double NaturalFrequency { get; set; } = 2.5; // 自振频率 (Hz)
        public double DampingRatio { get; set; } = 0.02;    // 阻尼比
        public double ThermalExpansion { get; set; } = 1.2e-5; // 热膨胀系数
        public double RoughnessCoeff { get; set; } = 0.5;   // 路面粗糙度
    }
}

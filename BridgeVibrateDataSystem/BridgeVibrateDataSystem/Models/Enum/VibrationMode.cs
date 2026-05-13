namespace BridgeVibrateDataSystem.Models.Enum
{
    /// <summary>
    /// 传感器模拟场景
    /// </summary>
    public enum VibrationMode
    {
        Sinusoidal,     // 正弦波
        Random,         // 随机振动
        Impulse,        // 脉冲振动
        Harmonic,       // 谐波振动
        Traffic         // 交通荷载模拟
    }

}

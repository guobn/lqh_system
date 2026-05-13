namespace BridgeVibrateDataSystem.Models.Sensor
{
    /// <summary>
    /// 传感器数据模型
    /// </summary>
    public class VibrationData
    {
        /// <summary>
        /// 数据采集时间戳（UTC或本地时间）
        /// 记录传感器数据采集的具体时间，用于时间序列分析和数据同步
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// X轴加速度值（单位：m/s² 或 g）
        /// 表示在X轴方向上的振动加速度，正值通常表示正向加速度
        /// 用于分析横向振动特征
        /// </summary>
        public double AccelerationX { get; set; }

        /// <summary>
        /// Y轴加速度值（单位：m/s² 或 g）
        /// 表示在Y轴方向上的振动加速度，通常用于结构监测的垂直方向
        /// 用于分析垂直振动特征
        /// </summary>
        public double AccelerationY { get; set; }

        /// <summary>
        /// Z轴加速度值（单位：m/s² 或 g）
        /// 表示在Z轴方向上的振动加速度，与XY轴构成三维振动数据
        /// 用于分析纵向振动特征
        /// </summary>
        public double AccelerationZ { get; set; }

        /// <summary>
        /// 位移振幅（单位：mm 或 μm）
        /// 表示振动产生的最大位移量，反映结构的绝对变形程度
        /// 常用于评估结构安全性和疲劳分析
        /// </summary>
        public double Displacement { get; set; }

        /// <summary>
        /// 应变值（单位：με 或 无量纲）
        /// 表示结构局部变形程度，即单位长度的变形量
        /// 用于评估材料应力状态和结构健康度
        /// </summary>
        public double Strain { get; set; }

        /// <summary>
        /// 主导振动频率（单位：Hz）
        /// 表示振动信号中能量最集中的频率成分
        /// 用于识别振动源（如机械旋转频率、共振频率等）
        /// </summary>
        public double Frequency { get; set; }

        /// <summary>
        /// 环境温度（单位：°C）
        /// 传感器所处环境的温度值
        /// 温度变化可能影响传感器精度和结构振动特性
        /// </summary>
        public double Temperature { get; set; }

        /// <summary>
        /// 环境湿度（单位：%RH）
        /// 传感器所处环境的相对湿度值
        /// 高湿度可能影响电子设备和结构材料性能
        /// </summary>
        public double Humidity { get; set; }

        /// <summary>
        /// 风速（单位：m/s）
        /// 结构所处环境的风速值，特别对于桥梁、高层建筑等风敏感结构
        /// 用于分析风致振动和载荷评估
        /// </summary>
        public double WindSpeed { get; set; }

        /// <summary>
        /// 车辆通过数量（单位：辆）
        /// 在一定时间间隔内通过监测点的车辆数量
        /// 用于交通载荷统计和车致振动分析
        /// </summary>
        public int VehicleCount { get; set; }

        /// <summary>
        /// 传感器工作状态  
        /// 表示传感器的运行状态，可能值包括：
        /// "NORMAL" - 正常工作
        /// "ERROR" - 传感器故障
        /// "CALIBRATING" - 校准中
        /// "OFFLINE" - 离线状态
        /// 用于设备健康监测和数据可靠性评估
        /// </summary>
        public string SensorStatus { get; set; } = "NORMAL";

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss.fff}] {SensorStatus} | " +
                   $"Acc: ({AccelerationX:F4}, {AccelerationY:F4}, {AccelerationZ:F4}) m/s² | " +
                   $"Disp: {Displacement:F3} mm | Strain: {Strain:F1} με | " +
                   $"Freq: {Frequency:F2} Hz | Temp: {Temperature:F1}°C | " +
                   $"Vehicles: {VehicleCount} | Wind: {WindSpeed:F1} m/s";
        }
    }
}

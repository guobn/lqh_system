namespace BridgeVibrationDataSystem.Models.BridgeHealth
{
    /// <summary>
    /// 传感器阈值配置
    /// </summary>
    public class SensorThreshold
    {
        /// <summary>
        /// 传感器类型
        /// </summary>
        public SensorCategory Category { get; set; }

        /// <summary>
        /// 传感器名称
        /// </summary>
        public string SensorName { get; set; } = string.Empty;

        /// <summary>
        /// 正常范围上限
        /// </summary>
        public double NormalUpper { get; set; }

        /// <summary>
        /// 正常范围下限
        /// </summary>
        public double NormalLower { get; set; }

        /// <summary>
        /// 蓝色预警阈值
        /// </summary>
        public double BlueAlertThreshold { get; set; }

        /// <summary>
        /// 黄色预警阈值
        /// </summary>
        public double YellowAlertThreshold { get; set; }

        /// <summary>
        /// 橙色预警阈值
        /// </summary>
        public double OrangeAlertThreshold { get; set; }

        /// <summary>
        /// 红色预警阈值
        /// </summary>
        public double RedAlertThreshold { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// 判断数值对应的预警等级
        /// </summary>
        public AlertLevel GetAlertLevel(double value)
        {
            // 检查是否在正常范围内
            if (value >= NormalLower && value <= NormalUpper)
            {
                return AlertLevel.Normal;
            }

            // 取绝对值进行判断（适用于正负值）
            double absValue = Math.Abs(value);

            if (absValue >= RedAlertThreshold)
                return AlertLevel.Red;
            if (absValue >= OrangeAlertThreshold)
                return AlertLevel.Orange;
            if (absValue >= YellowAlertThreshold)
                return AlertLevel.Yellow;
            if (absValue >= BlueAlertThreshold)
                return AlertLevel.Blue;

            return AlertLevel.Normal;
        }
    }

    /// <summary>
    /// 阈值配置管理器
    /// </summary>
    public static class ThresholdConfig
    {
        /// <summary>
        /// 振动传感器阈值 (加速度 m/s²)
        /// </summary>
        public static SensorThreshold VibrationThreshold => new()
        {
            Category = SensorCategory.Vibration,
            SensorName = "振动传感器",
            NormalLower = -0.5,
            NormalUpper = 0.5,
            BlueAlertThreshold = 0.5,
            YellowAlertThreshold = 1.0,
            OrangeAlertThreshold = 2.0,
            RedAlertThreshold = 5.0,
            Unit = "m/s²"
        };

        /// <summary>
        /// 位移传感器阈值 (mm)
        /// </summary>
        public static SensorThreshold DisplacementThreshold => new()
        {
            Category = SensorCategory.Displacement,
            SensorName = "位移传感器",
            NormalLower = -10,
            NormalUpper = 10,
            BlueAlertThreshold = 10,
            YellowAlertThreshold = 20,
            OrangeAlertThreshold = 50,
            RedAlertThreshold = 100,
            Unit = "mm"
        };

        /// <summary>
        /// 应变传感器阈值 (με)
        /// </summary>
        public static SensorThreshold StrainThreshold => new()
        {
            Category = SensorCategory.Strain,
            SensorName = "应变传感器",
            NormalLower = -500,
            NormalUpper = 500,
            BlueAlertThreshold = 500,
            YellowAlertThreshold = 1000,
            OrangeAlertThreshold = 2000,
            RedAlertThreshold = 5000,
            Unit = "με"
        };

        /// <summary>
        /// 温度传感器阈值 (°C)
        /// </summary>
        public static SensorThreshold TemperatureThreshold => new()
        {
            Category = SensorCategory.Temperature,
            SensorName = "温度传感器",
            NormalLower = -20,
            NormalUpper = 50,
            BlueAlertThreshold = 50,
            YellowAlertThreshold = 60,
            OrangeAlertThreshold = 70,
            RedAlertThreshold = 80,
            Unit = "°C"
        };

        /// <summary>
        /// 湿度传感器阈值 (%RH)
        /// </summary>
        public static SensorThreshold HumidityThreshold => new()
        {
            Category = SensorCategory.Humidity,
            SensorName = "湿度传感器",
            NormalLower = 0,
            NormalUpper = 85,
            BlueAlertThreshold = 85,
            YellowAlertThreshold = 90,
            OrangeAlertThreshold = 95,
            RedAlertThreshold = 98,
            Unit = "%RH"
        };

        /// <summary>
        /// 风速传感器阈值 (m/s)
        /// </summary>
        public static SensorThreshold WindSpeedThreshold => new()
        {
            Category = SensorCategory.WindSpeed,
            SensorName = "风速传感器",
            NormalLower = 0,
            NormalUpper = 15,
            BlueAlertThreshold = 15,
            YellowAlertThreshold = 20,
            OrangeAlertThreshold = 30,
            RedAlertThreshold = 40,
            Unit = "m/s"
        };

        /// <summary>
        /// 压力传感器阈值 (hPa)
        /// </summary>
        public static SensorThreshold PressureThreshold => new()
        {
            Category = SensorCategory.Pressure,
            SensorName = "压力传感器",
            NormalLower = 980,
            NormalUpper = 1050,
            BlueAlertThreshold = 20,
            YellowAlertThreshold = 30,
            OrangeAlertThreshold = 40,
            RedAlertThreshold = 50,
            Unit = "hPa"
        };

        /// <summary>
        /// 获取所有阈值配置
        /// </summary>
        public static Dictionary<SensorCategory, SensorThreshold> GetAllThresholds()
        {
            return new Dictionary<SensorCategory, SensorThreshold>
            {
                { SensorCategory.Vibration, VibrationThreshold },
                { SensorCategory.Displacement, DisplacementThreshold },
                { SensorCategory.Strain, StrainThreshold },
                { SensorCategory.Temperature, TemperatureThreshold },
                { SensorCategory.Humidity, HumidityThreshold },
                { SensorCategory.WindSpeed, WindSpeedThreshold },
                { SensorCategory.Pressure, PressureThreshold }
            };
        }
    }
}

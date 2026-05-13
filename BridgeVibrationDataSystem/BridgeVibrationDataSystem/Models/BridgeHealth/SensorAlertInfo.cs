namespace BridgeVibrationDataSystem.Models.BridgeHealth
{
    /// <summary>
    /// 传感器预警信息
    /// </summary>
    public class SensorAlertInfo
    {
        /// <summary>
        /// 传感器ID
        /// </summary>
        public string SensorId { get; set; } = string.Empty;

        /// <summary>
        /// 传感器类型
        /// </summary>
        public string SensorType { get; set; } = string.Empty;

        /// <summary>
        /// 传感器类别
        /// </summary>
        public SensorCategory Category { get; set; }

        /// <summary>
        /// 监测值
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// 预警等级
        /// </summary>
        public AlertLevel AlertLevel { get; set; }

        /// <summary>
        /// 预警描述
        /// </summary>
        public string AlertDescription { get; set; } = string.Empty;

        /// <summary>
        /// 监测时间
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 建议措施
        /// </summary>
        public string SuggestedAction { get; set; } = string.Empty;
    }

    /// <summary>
    /// 桥梁健康评估结果
    /// </summary>
    public class BridgeHealthAssessment
    {
        /// <summary>
        /// 评估时间
        /// </summary>
        public DateTime AssessmentTime { get; set; }

        /// <summary>
        /// 桥梁整体健康状态
        /// </summary>
        public BridgeHealthStatus OverallStatus { get; set; }

        /// <summary>
        /// 健康评分 (0-100)
        /// </summary>
        public double HealthScore { get; set; }

        /// <summary>
        /// 最高预警等级
        /// </summary>
        public AlertLevel MaxAlertLevel { get; set; }

        /// <summary>
        /// 预警传感器列表
        /// </summary>
        public List<SensorAlertInfo> AlertSensors { get; set; } = new();

        /// <summary>
        /// 正常传感器数量
        /// </summary>
        public int NormalSensorCount { get; set; }

        /// <summary>
        /// 异常传感器数量
        /// </summary>
        public int AlertSensorCount { get; set; }

        /// <summary>
        /// 评估结论
        /// </summary>
        public string Conclusion { get; set; } = string.Empty;

        /// <summary>
        /// 建议措施
        /// </summary>
        public List<string> Recommendations { get; set; } = new();

        /// <summary>
        /// 各类型传感器状态摘要
        /// </summary>
        public Dictionary<SensorCategory, CategoryStatus> CategoryStatusMap { get; set; } = new();
    }

    /// <summary>
    /// 传感器类别状态
    /// </summary>
    public class CategoryStatus
    {
        /// <summary>
        /// 传感器类别
        /// </summary>
        public SensorCategory Category { get; set; }

        /// <summary>
        /// 类别名称
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// 该类别传感器数量
        /// </summary>
        public int SensorCount { get; set; }

        /// <summary>
        /// 正常数量
        /// </summary>
        public int NormalCount { get; set; }

        /// <summary>
        /// 预警数量
        /// </summary>
        public int AlertCount { get; set; }

        /// <summary>
        /// 最高预警等级
        /// </summary>
        public AlertLevel MaxAlertLevel { get; set; }

        /// <summary>
        /// 平均数值
        /// </summary>
        public double AverageValue { get; set; }
    }
}

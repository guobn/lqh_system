namespace System.Entity.Models
{
    /// <summary>
    /// 桥梁表 - 存储桥梁的基本信息、几何参数、动力参数及各类监测阈值
    /// </summary>
    public class Bridge
    {
        /// <summary>
        /// 桥梁ID - 主键，自增
        /// </summary>
        public int BridgeId { get; set; }

        /// <summary>
        /// 桥梁名称
        /// </summary>
        public string BridgeName { get; set; } = string.Empty;

        /// <summary>
        /// 桥梁位置
        /// </summary>
        public string? Location { get; set; }

        /// <summary>
        /// 桥梁类型 - 如：梁桥、拱桥、斜拉桥、悬索桥等
        /// </summary>
        public string? BridgeType { get; set; }

        /// <summary>
        /// 建造年份
        /// </summary>
        public int? ConstructionYear { get; set; }

        /// <summary>
        /// 桥梁描述
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        // ========== 基本几何与动力参数 ==========

        /// <summary>
        /// 桥长 - 单位：米(m)
        /// </summary>
        public decimal Length { get; set; }

        /// <summary>
        /// 桥宽 - 单位：米(m)
        /// </summary>
        public decimal Width { get; set; }

        /// <summary>
        /// 自振频率 - 单位：赫兹(Hz)
        /// </summary>
        public decimal NaturalFrequency { get; set; }

        /// <summary>
        /// 阻尼比 - 无量纲
        /// </summary>
        public decimal DampingRatio { get; set; }

        /// <summary>
        /// 热膨胀系数
        /// </summary>
        public decimal ThermalExpansion { get; set; }

        /// <summary>
        /// 路面粗糙度
        /// </summary>
        public decimal RoughnessCoeff { get; set; }

        // ========== 振动相关阈值 ==========

        /// <summary>
        /// 最大允许位移 - 单位：毫米(mm)
        /// </summary>
        public decimal MaxDisplacement { get; set; }

        /// <summary>
        /// 最大允许应变 - 单位：微应变(µε)
        /// </summary>
        public decimal MaxStrain { get; set; }

        /// <summary>
        /// 频率下限 - 单位：赫兹(Hz)
        /// </summary>
        public decimal FrequencyLowerBound { get; set; }

        /// <summary>
        /// 频率上限 - 单位：赫兹(Hz)
        /// </summary>
        public decimal FrequencyUpperBound { get; set; }

        /// <summary>
        /// 最大允许加速度 - 单位：重力加速度(g)
        /// </summary>
        public decimal MaxAcceleration { get; set; }

        // ========== 环境相关阈值 ==========

        /// <summary>
        /// 最低允许温度 - 单位：摄氏度(°C)
        /// </summary>
        public decimal MinTemperature { get; set; }

        /// <summary>
        /// 最高允许温度 - 单位：摄氏度(°C)
        /// </summary>
        public decimal MaxTemperature { get; set; }

        /// <summary>
        /// 最低允许湿度 - 单位：相对湿度(%RH)
        /// </summary>
        public decimal MinHumidity { get; set; }

        /// <summary>
        /// 最高允许湿度 - 单位：相对湿度(%RH)
        /// </summary>
        public decimal MaxHumidity { get; set; }

        /// <summary>
        /// 最大允许风速 - 单位：米/秒(m/s)
        /// </summary>
        public decimal MaxWindSpeed { get; set; }

        // ========== 交通相关阈值 ==========

        /// <summary>
        /// 最大车流量
        /// </summary>
        public int MaxVehicleCount { get; set; }

        /// <summary>
        /// 最大平均车速 - 单位：千米/小时(km/h)
        /// </summary>
        public decimal MaxAvgSpeed { get; set; }

        /// <summary>
        /// 最大交通强度
        /// </summary>
        public int MaxTrafficIntensity { get; set; }

        // ========== 导航属性 ==========

        /// <summary>
        /// 传感器列表 - 该桥梁安装的所有传感器
        /// </summary>
        public ICollection<Sensor> Sensors { get; set; } = new List<Sensor>();

        /// <summary>
        /// 分析数据列表 - 该桥梁的历史分析数据
        /// </summary>
        public ICollection<BridgeAnalysisData> AnalysisData { get; set; } = new List<BridgeAnalysisData>();

        /// <summary>
        /// 报警记录列表 - 该桥梁的报警历史
        /// </summary>
        public ICollection<AlarmRecord> AlarmRecords { get; set; } = new List<AlarmRecord>();

        /// <summary>
        /// 养护任务列表 - 该桥梁的养护任务
        /// </summary>
        public ICollection<MaintenanceTask> MaintenanceTasks { get; set; } = new List<MaintenanceTask>();

        /// <summary>
        /// 维修记录列表 - 该桥梁的维修历史
        /// </summary>
        public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    }
}

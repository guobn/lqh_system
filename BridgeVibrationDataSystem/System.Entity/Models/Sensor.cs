namespace System.Entity.Models
{
    /// <summary>
    /// 传感器表 - 存储桥梁上安装的所有传感器信息
    /// </summary>
    public class Sensor
    {
        /// <summary>
        /// 传感器ID - 主键，自增
        /// </summary>
        public int SensorId { get; set; }

        /// <summary>
        /// 传感器编码 - 唯一标识，如：VIB-001、TEMP-001等
        /// </summary>
        public string SensorCode { get; set; } = string.Empty;

        /// <summary>
        /// 传感器类型ID - 外键关联传感器类型表
        /// </summary>
        public int SensorTypeId { get; set; }

        /// <summary>
        /// 所属桥梁ID - 外键关联桥梁表
        /// </summary>
        public int BridgeId { get; set; }

        /// <summary>
        /// 安装位置 - 传感器在桥梁上的具体位置
        /// </summary>
        public string? Location { get; set; }

        /// <summary>
        /// 安装日期
        /// </summary>
        public DateTime? InstallationDate { get; set; }

        /// <summary>
        /// 传感器状态 - Active(正常)、Inactive(停用)、Fault(故障)
        /// </summary>
        public string Status { get; set; } = "Active";

        /// <summary>
        /// 最小量程 - 传感器测量范围下限
        /// </summary>
        public decimal? MinRange { get; set; }

        /// <summary>
        /// 最大量程 - 传感器测量范围上限
        /// </summary>
        public decimal? MaxRange { get; set; }

        /// <summary>
        /// 采样频率 - 单位：赫兹(Hz)
        /// </summary>
        public int? SampleRate { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        public string? Remarks { get; set; }

        /// <summary>
        /// 关联的传感器类型实体
        /// </summary>
        public SensorType SensorType { get; set; } = null!;

        /// <summary>
        /// 关联的桥梁实体
        /// </summary>
        public Bridge Bridge { get; set; } = null!;

        /// <summary>
        /// 传感器数据列表 - 该传感器采集的所有历史数据
        /// </summary>
        public ICollection<SensorData> SensorData { get; set; } = new List<SensorData>();

        /// <summary>
        /// 报警记录列表 - 该传感器触发的报警
        /// </summary>
        public ICollection<AlarmRecord> AlarmRecords { get; set; } = new List<AlarmRecord>();
    }
}

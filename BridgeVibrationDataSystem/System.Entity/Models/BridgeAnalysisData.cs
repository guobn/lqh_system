namespace System.Entity.Models
{
    /// <summary>
    /// 桥梁数据分析表 - 存储桥梁健康分析的结果数据
    /// </summary>
    public class BridgeAnalysisData
    {
        /// <summary>
        /// 分析ID - 主键，自增
        /// </summary>
        public int AnalysisId { get; set; }

        /// <summary>
        /// 桥梁ID - 外键关联桥梁表
        /// </summary>
        public int BridgeId { get; set; }

        /// <summary>
        /// 分析类型ID - 外键关联分析类型表
        /// </summary>
        public int AnalysisTypeId { get; set; }

        /// <summary>
        /// 分析时间 - 报告生成时间
        /// </summary>
        public DateTime AnalysisTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 数据开始时间 - 分析数据的起始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 数据结束时间 - 分析数据的结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        // ========== 各项评分（0-100分） ==========

        /// <summary>
        /// 综合健康指数 - 0-100分
        /// </summary>
        public decimal? HealthIndex { get; set; }

        /// <summary>
        /// 频率评分 - 基于振动频率分析的评分
        /// </summary>
        public decimal? FrequencyScore { get; set; }

        /// <summary>
        /// 应变评分 - 基于应变监测的评分
        /// </summary>
        public decimal? StrainScore { get; set; }

        /// <summary>
        /// 位移评分 - 基于位移监测的评分
        /// </summary>
        public decimal? DisplacementScore { get; set; }

        /// <summary>
        /// 加速度评分 - 基于加速度监测的评分
        /// </summary>
        public decimal? AccelerationScore { get; set; }

        /// <summary>
        /// 风速评分 - 基于风荷载影响的评分
        /// </summary>
        public decimal? WindScore { get; set; }

        /// <summary>
        /// 交通评分 - 基于交通荷载的评分
        /// </summary>
        public decimal? TrafficScore { get; set; }

        /// <summary>
        /// 额外细节 - JSON格式存储详细分析数据
        /// </summary>
        public string? DetailsJson { get; set; }

        /// <summary>
        /// 创建人ID - 外键关联用户表
        /// </summary>
        public int? CreatedBy { get; set; }

        /// <summary>
        /// 关联的桥梁实体
        /// </summary>
        public Bridge Bridge { get; set; } = null!;

        /// <summary>
        /// 关联的分析类型实体
        /// </summary>
        public AnalysisType AnalysisType { get; set; } = null!;

        /// <summary>
        /// 关联的创建人实体
        /// </summary>
        public User? Creator { get; set; }
    }
}

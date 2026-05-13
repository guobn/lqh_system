namespace System.Entity.Models
{
    /// <summary>
    /// 分析类型表 - 存储数据分析报告的类型定义
    /// </summary>
    public class AnalysisType
    {
        /// <summary>
        /// 分析类型ID - 主键，自增
        /// </summary>
        public int AnalysisTypeId { get; set; }

        /// <summary>
        /// 类型名称 - 如：日报、周报、月报等
        /// </summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// 类型描述 - 说明该类型报告的内容
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 生成周期 - 单位：天，如日报为1，周报为7
        /// </summary>
        public int? IntervalDays { get; set; }

        /// <summary>
        /// 桥梁分析数据列表 - 该类型的所有分析报告
        /// </summary>
        public ICollection<BridgeAnalysisData> BridgeAnalysisData { get; set; } = new List<BridgeAnalysisData>();
    }
}

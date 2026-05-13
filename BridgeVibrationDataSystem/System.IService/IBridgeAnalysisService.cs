namespace System.IService
{
    public interface IBridgeAnalysisService
    {
        Task<IEnumerable<BridgeAnalysisTypeOptionDto>> GetAnalysisTypeOptionsAsync();

        Task<IEnumerable<BridgeAnalysisListItemDto>> GetListAsync(
            BridgeAnalysisQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<BridgeAnalysisDetailDto?> GetByIdAsync(
            int analysisId,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<IEnumerable<BridgeAnalysisListItemDto>> GetByBridgeIdAsync(
            int bridgeId,
            BridgeAnalysisQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<BridgeAnalysisDetailDto> CreateAsync(
            BridgeAnalysisCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<BridgeAnalysisDetailDto> UpdateAsync(
            int analysisId,
            BridgeAnalysisUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task DeleteAsync(
            int analysisId,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<BridgeAnalysisExportResult> ExportAsync(
            int analysisId,
            int currentUserId,
            IEnumerable<string> currentRoles);
    }

    public class BridgeAnalysisQueryRequest
    {
        public int? BridgeId { get; set; }
        public int? AnalysisTypeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Keyword { get; set; }
        public int? CreatedBy { get; set; }
        public string? SourceType { get; set; }
    }

    public class BridgeAnalysisCreateRequest
    {
        public int BridgeId { get; set; }
        public int AnalysisTypeId { get; set; }
        public DateTime AnalysisTime { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal? HealthIndex { get; set; }
        public decimal? FrequencyScore { get; set; }
        public decimal? StrainScore { get; set; }
        public decimal? DisplacementScore { get; set; }
        public decimal? AccelerationScore { get; set; }
        public decimal? WindScore { get; set; }
        public decimal? TrafficScore { get; set; }
        public string? DetailsJson { get; set; }
    }

    public class BridgeAnalysisUpdateRequest : BridgeAnalysisCreateRequest
    {
    }

    public class BridgeAnalysisTypeOptionDto
    {
        public int AnalysisTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? IntervalDays { get; set; }
    }

    public class BridgeAnalysisListItemDto
    {
        public int AnalysisId { get; set; }
        public int BridgeId { get; set; }
        public string BridgeName { get; set; } = string.Empty;
        public int AnalysisTypeId { get; set; }
        public string AnalysisTypeName { get; set; } = string.Empty;
        public DateTime AnalysisTime { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal? HealthIndex { get; set; }
        public decimal? FrequencyScore { get; set; }
        public decimal? StrainScore { get; set; }
        public decimal? DisplacementScore { get; set; }
        public decimal? AccelerationScore { get; set; }
        public decimal? WindScore { get; set; }
        public decimal? TrafficScore { get; set; }
        public string? DetailsJson { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string SourceType { get; set; } = "manual";
        public string? RiskLevel { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    public class BridgeAnalysisDetailDto : BridgeAnalysisListItemDto
    {
        public BridgeAnalysisParsedDetailsDto? ParsedDetails { get; set; }
    }

    public class BridgeAnalysisParsedDetailsDto
    {
        public string? ReportTitle { get; set; }
        public string? Summary { get; set; }
        public string? OverallConclusion { get; set; }
        public string? RiskLevel { get; set; }
        public string? ConfidenceNotes { get; set; }
        public string? Model { get; set; }
        public string? AnalysisScope { get; set; }
        public DateTime? QueryStartTime { get; set; }
        public DateTime? QueryEndTime { get; set; }
        public DateTime? GeneratedAt { get; set; }
        public List<string> Notices { get; set; } = new();
        public List<string> AbnormalFindings { get; set; } = new();
        public List<string> SensorInsights { get; set; } = new();
        public List<string> TrendAnalysis { get; set; } = new();
        public List<string> MaintenanceSuggestions { get; set; } = new();
        public List<string> InspectionSuggestions { get; set; } = new();
        public List<string> RecommendedActions { get; set; } = new();
        public List<BridgeAnalysisSensorDto> ActualSensors { get; set; } = new();
    }

    public class BridgeAnalysisSensorDto
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? Unit { get; set; }
        public decimal? Threshold { get; set; }
    }

    public class BridgeAnalysisExportResult
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text/markdown; charset=utf-8";
        public byte[] Content { get; set; } = Array.Empty<byte>();
    }
}

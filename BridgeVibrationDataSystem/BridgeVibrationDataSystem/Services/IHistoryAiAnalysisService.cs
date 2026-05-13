using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Services
{
    public interface IHistoryAiAnalysisService
    {
        Task<HistoryAiAnalyzeResponse> AnalyzeAsync(
            HistoryAiAnalyzeRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<HistoryAiFollowUpResponse> FollowUpAsync(
            HistoryAiFollowUpRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<HistoryAiSessionDto?> GetSessionAsync(
            string sessionId,
            int currentUserId,
            IEnumerable<string> currentRoles);

        Task<HistoryAiExportResult> ExportAsync(
            string sessionId,
            int currentUserId,
            IEnumerable<string> currentRoles);
    }

    public class HistoryAiAnalyzeRequest
    {
        public int BridgeId { get; set; }
        public List<int> SensorIds { get; set; } = new();
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string AnalysisScope { get; set; } = HistoryAiAnalysisScopes.SameType;
    }

    public class HistoryAiFollowUpRequest
    {
        public string SessionId { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
    }

    public static class HistoryAiAnalysisScopes
    {
        public const string Selected = "selected";
        public const string SameType = "sameType";
        public const string AllBridge = "allBridge";
    }

    public class HistoryAiAnalyzeResponse
    {
        public string SessionId { get; set; } = string.Empty;
        public int? AnalysisRecordId { get; set; }
        public string AnalysisScope { get; set; } = HistoryAiAnalysisScopes.SameType;
        public List<HistoryAiTargetSensorDto> RequestedSensors { get; set; } = new();
        public List<HistoryAiTargetSensorDto> ActualSensors { get; set; } = new();
        public List<string> Notices { get; set; } = new();
        public HistoryAiAnalysisResultDto Result { get; set; } = new();
    }

    public class HistoryAiFollowUpResponse
    {
        public string SessionId { get; set; } = string.Empty;
        public List<HistoryAiChatMessageDto> Messages { get; set; } = new();
        public string Answer { get; set; } = string.Empty;
    }

    public class HistoryAiSessionDto
    {
        public string SessionId { get; set; } = string.Empty;
        public int BridgeId { get; set; }
        public string AnalysisScope { get; set; } = HistoryAiAnalysisScopes.SameType;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int? AnalysisRecordId { get; set; }
        public List<HistoryAiTargetSensorDto> Sensors { get; set; } = new();
        public List<string> Notices { get; set; } = new();
        public HistoryAiAnalysisResultDto InitialAnalysis { get; set; } = new();
        public List<HistoryAiChatMessageDto> Messages { get; set; } = new();
    }

    public class HistoryAiTargetSensorDto
    {
        public int SensorId { get; set; }
        public string SensorCode { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string? Unit { get; set; }
        public decimal? Threshold { get; set; }
    }

    public class HistoryAiChatMessageDto
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class HistoryAiAnalysisResultDto
    {
        public string Summary { get; set; } = string.Empty;
        public string RiskLevel { get; set; } = string.Empty;
        public string OverallConclusion { get; set; } = string.Empty;
        public List<string> AbnormalFindings { get; set; } = new();
        public List<string> SensorInsights { get; set; } = new();
        public List<string> TrendAnalysis { get; set; } = new();
        public List<string> MaintenanceSuggestions { get; set; } = new();
        public List<string> InspectionSuggestions { get; set; } = new();
        public List<string> RecommendedActions { get; set; } = new();
        public string ConfidenceNotes { get; set; } = string.Empty;
        public HistoryAiScoresDto Scores { get; set; } = new();
        public string ReportTitle { get; set; } = string.Empty;
        public string ReportBody { get; set; } = string.Empty;
    }

    public class HistoryAiScoresDto
    {
        public decimal? HealthIndex { get; set; }
        public decimal? FrequencyScore { get; set; }
        public decimal? StrainScore { get; set; }
        public decimal? DisplacementScore { get; set; }
        public decimal? AccelerationScore { get; set; }
        public decimal? WindScore { get; set; }
        public decimal? TrafficScore { get; set; }
    }

    public class HistoryAiExportResult
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "text/markdown; charset=utf-8";
        public byte[] Content { get; set; } = Array.Empty<byte>();
    }

    public class HistoryAiOptions
    {
        public string BaseUrl { get; set; } = "https://api.siliconflow.cn/v1";
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "deepseek-ai/DeepSeek-V4-Flash";
        public int TimeoutSeconds { get; set; } = 180;
        public int MaxInputPointsPerSensor { get; set; } = 120;
        public int MaxSensorsForGroupedAnalysis { get; set; } = 10;
        public int MaxFollowUpRounds { get; set; } = 6;
        public int SessionExpirationMinutes { get; set; } = 30;
        public int MaxOutputTokens { get; set; } = 1400;
    }

    internal class HistoryAiModelResponse
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = string.Empty;

        [JsonPropertyName("riskLevel")]
        public string RiskLevel { get; set; } = string.Empty;

        [JsonPropertyName("overallConclusion")]
        public string OverallConclusion { get; set; } = string.Empty;

        [JsonPropertyName("abnormalFindings")]
        public List<string>? AbnormalFindings { get; set; }

        [JsonPropertyName("sensorInsights")]
        public List<string>? SensorInsights { get; set; }

        [JsonPropertyName("trendAnalysis")]
        public List<string>? TrendAnalysis { get; set; }

        [JsonPropertyName("maintenanceSuggestions")]
        public List<string>? MaintenanceSuggestions { get; set; }

        [JsonPropertyName("inspectionSuggestions")]
        public List<string>? InspectionSuggestions { get; set; }

        [JsonPropertyName("recommendedActions")]
        public List<string>? RecommendedActions { get; set; }

        [JsonPropertyName("confidenceNotes")]
        public string ConfidenceNotes { get; set; } = string.Empty;

        [JsonPropertyName("scores")]
        public HistoryAiScoresDto? Scores { get; set; }

        [JsonPropertyName("reportTitle")]
        public string ReportTitle { get; set; } = string.Empty;

        [JsonPropertyName("reportBody")]
        public string ReportBody { get; set; } = string.Empty;
    }
}

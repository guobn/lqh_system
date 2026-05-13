using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;

namespace System.Service
{
    public class BridgeAnalysisService : IBridgeAnalysisService
    {
        private const string AiHistoryAnalysisTypeName = "AI历史分析";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly HashSet<string> ManageRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "系统管理员",
            "数据监测工程师",
            "Administrator",
            "SystemAdmin",
            "Engineer"
        };

        private readonly IRepository<BridgeAnalysisData> _analysisRepository;
        private readonly IRepository<Bridge> _bridgeRepository;
        private readonly IRepository<AnalysisType> _analysisTypeRepository;
        private readonly IRepository<User> _userRepository;
        private readonly BridgeDbContext _dbContext;

        public BridgeAnalysisService(
            IRepository<BridgeAnalysisData> analysisRepository,
            IRepository<Bridge> bridgeRepository,
            IRepository<AnalysisType> analysisTypeRepository,
            IRepository<User> userRepository,
            BridgeDbContext dbContext)
        {
            _analysisRepository = analysisRepository;
            _bridgeRepository = bridgeRepository;
            _analysisTypeRepository = analysisTypeRepository;
            _userRepository = userRepository;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<BridgeAnalysisTypeOptionDto>> GetAnalysisTypeOptionsAsync()
        {
            var types = await _dbContext.Set<AnalysisType>()
                .OrderBy(item => item.TypeName)
                .ToListAsync();

            return types.Select(item => new BridgeAnalysisTypeOptionDto
            {
                AnalysisTypeId = item.AnalysisTypeId,
                TypeName = item.TypeName,
                Description = item.Description,
                IntervalDays = item.IntervalDays
            });
        }

        public async Task<IEnumerable<BridgeAnalysisListItemDto>> GetListAsync(
            BridgeAnalysisQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureViewPermission(currentUserId);
            return await QueryAnalysisAsync(request, currentUserId, currentRoles);
        }

        public async Task<BridgeAnalysisDetailDto?> GetByIdAsync(
            int analysisId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureViewPermission(currentUserId);

            var analysis = await BuildQuery().FirstOrDefaultAsync(item => item.AnalysisId == analysisId);
            return analysis == null ? null : ToDetailDto(analysis, currentUserId, currentRoles);
        }

        public async Task<IEnumerable<BridgeAnalysisListItemDto>> GetByBridgeIdAsync(
            int bridgeId,
            BridgeAnalysisQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureViewPermission(currentUserId);
            request.BridgeId = bridgeId;
            return await QueryAnalysisAsync(request, currentUserId, currentRoles);
        }

        public async Task<BridgeAnalysisDetailDto> CreateAsync(
            BridgeAnalysisCreateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureEditPermission(currentUserId, currentRoles, createdBy: currentUserId);
            await ValidateInputAsync(request, currentUserId);

            var entity = new BridgeAnalysisData
            {
                BridgeId = request.BridgeId,
                AnalysisTypeId = request.AnalysisTypeId,
                AnalysisTime = request.AnalysisTime,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                HealthIndex = request.HealthIndex,
                FrequencyScore = request.FrequencyScore,
                StrainScore = request.StrainScore,
                DisplacementScore = request.DisplacementScore,
                AccelerationScore = request.AccelerationScore,
                WindScore = request.WindScore,
                TrafficScore = request.TrafficScore,
                DetailsJson = string.IsNullOrWhiteSpace(request.DetailsJson) ? null : request.DetailsJson.Trim(),
                CreatedBy = currentUserId
            };

            await _analysisRepository.AddAsync(entity);
            var created = await BuildQuery().FirstAsync(item => item.AnalysisId == entity.AnalysisId);
            return ToDetailDto(created, currentUserId, currentRoles);
        }

        public async Task<BridgeAnalysisDetailDto> UpdateAsync(
            int analysisId,
            BridgeAnalysisUpdateRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var entity = await _analysisRepository.GetByIdAsync(analysisId);
            if (entity == null)
            {
                throw new KeyNotFoundException("分析记录不存在。");
            }

            EnsureEditPermission(currentUserId, currentRoles, entity.CreatedBy);
            await ValidateInputAsync(request, currentUserId);

            entity.BridgeId = request.BridgeId;
            entity.AnalysisTypeId = request.AnalysisTypeId;
            entity.AnalysisTime = request.AnalysisTime;
            entity.StartTime = request.StartTime;
            entity.EndTime = request.EndTime;
            entity.HealthIndex = request.HealthIndex;
            entity.FrequencyScore = request.FrequencyScore;
            entity.StrainScore = request.StrainScore;
            entity.DisplacementScore = request.DisplacementScore;
            entity.AccelerationScore = request.AccelerationScore;
            entity.WindScore = request.WindScore;
            entity.TrafficScore = request.TrafficScore;
            entity.DetailsJson = string.IsNullOrWhiteSpace(request.DetailsJson) ? null : request.DetailsJson.Trim();

            await _analysisRepository.UpdateAsync(entity);
            var updated = await BuildQuery().FirstAsync(item => item.AnalysisId == analysisId);
            return ToDetailDto(updated, currentUserId, currentRoles);
        }

        public async Task DeleteAsync(
            int analysisId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var entity = await _analysisRepository.GetByIdAsync(analysisId);
            if (entity == null)
            {
                throw new KeyNotFoundException("分析记录不存在。");
            }

            EnsureDeletePermission(currentUserId, currentRoles, entity.CreatedBy);
            await _analysisRepository.DeleteByIdAsync(analysisId);
        }

        public async Task<BridgeAnalysisExportResult> ExportAsync(
            int analysisId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureViewPermission(currentUserId);

            var analysis = await BuildQuery().FirstOrDefaultAsync(item => item.AnalysisId == analysisId);
            if (analysis == null)
            {
                throw new KeyNotFoundException("分析记录不存在。");
            }

            var detail = ToDetailDto(analysis, currentUserId, currentRoles);
            var markdown = BuildMarkdown(detail);
            var safeBridgeName = string.IsNullOrWhiteSpace(detail.BridgeName) ? $"Bridge-{detail.BridgeId}" : detail.BridgeName;

            return new BridgeAnalysisExportResult
            {
                FileName = $"{safeBridgeName}_分析报告_{detail.AnalysisId}_{DateTime.Now:yyyyMMddHHmmss}.md",
                Content = Encoding.UTF8.GetBytes(markdown)
            };
        }

        private async Task<IEnumerable<BridgeAnalysisListItemDto>> QueryAnalysisAsync(
            BridgeAnalysisQueryRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            if (request.StartDate.HasValue && request.EndDate.HasValue && request.StartDate.Value.Date > request.EndDate.Value.Date)
            {
                throw new InvalidOperationException("开始时间不能晚于结束时间。");
            }

            var query = BuildQuery();

            if (request.BridgeId.HasValue)
            {
                var bridgeExists = await _bridgeRepository.GetByIdAsync(request.BridgeId.Value);
                if (bridgeExists == null)
                {
                    throw new KeyNotFoundException("桥梁不存在。");
                }

                query = query.Where(item => item.BridgeId == request.BridgeId.Value);
            }

            if (request.AnalysisTypeId.HasValue)
            {
                var typeExists = await _analysisTypeRepository.GetByIdAsync(request.AnalysisTypeId.Value);
                if (typeExists == null)
                {
                    throw new KeyNotFoundException("分析类型不存在。");
                }

                query = query.Where(item => item.AnalysisTypeId == request.AnalysisTypeId.Value);
            }

            if (request.CreatedBy.HasValue)
            {
                query = query.Where(item => item.CreatedBy == request.CreatedBy.Value);
            }

            if (request.StartDate.HasValue)
            {
                var startDate = request.StartDate.Value.Date;
                query = query.Where(item => item.AnalysisTime >= startDate);
            }

            if (request.EndDate.HasValue)
            {
                var endDate = request.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(item => item.AnalysisTime <= endDate);
            }

            if (!string.IsNullOrWhiteSpace(request.SourceType))
            {
                var sourceType = request.SourceType.Trim().ToLowerInvariant();
                if (sourceType == "ai")
                {
                    query = query.Where(item => item.AnalysisType.TypeName == AiHistoryAnalysisTypeName);
                }
                else if (sourceType == "manual")
                {
                    query = query.Where(item => item.AnalysisType.TypeName != AiHistoryAnalysisTypeName);
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                query = query.Where(item =>
                    item.Bridge.BridgeName.Contains(keyword) ||
                    item.AnalysisType.TypeName.Contains(keyword) ||
                    (item.Creator != null && (
                        (item.Creator.FullName != null && item.Creator.FullName.Contains(keyword)) ||
                        item.Creator.Username.Contains(keyword))) ||
                    (item.DetailsJson != null && item.DetailsJson.Contains(keyword)));
            }

            var list = await query
                .OrderByDescending(item => item.AnalysisTime)
                .ThenByDescending(item => item.AnalysisId)
                .ToListAsync();

            return list.Select(item => ToListDto(item, currentUserId, currentRoles));
        }

        private IQueryable<BridgeAnalysisData> BuildQuery()
        {
            return _dbContext.Set<BridgeAnalysisData>()
                .Include(item => item.Bridge)
                .Include(item => item.AnalysisType)
                .Include(item => item.Creator);
        }

        private async Task ValidateInputAsync(BridgeAnalysisCreateRequest request, int currentUserId)
        {
            var bridge = await _bridgeRepository.GetByIdAsync(request.BridgeId);
            if (bridge == null)
            {
                throw new KeyNotFoundException("桥梁不存在。");
            }

            var analysisType = await _analysisTypeRepository.GetByIdAsync(request.AnalysisTypeId);
            if (analysisType == null)
            {
                throw new KeyNotFoundException("分析类型不存在。");
            }

            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("当前登录状态无效，请重新登录。");
            }

            if (request.StartTime > request.EndTime)
            {
                throw new InvalidOperationException("开始时间不能晚于结束时间。");
            }

            if (request.AnalysisTime < request.StartTime)
            {
                throw new InvalidOperationException("分析时间不能早于数据开始时间。");
            }

            ValidateScoreRange(request.HealthIndex, "健康指数");
            ValidateScoreRange(request.FrequencyScore, "频率评分");
            ValidateScoreRange(request.StrainScore, "应变评分");
            ValidateScoreRange(request.DisplacementScore, "位移评分");
            ValidateScoreRange(request.AccelerationScore, "加速度评分");
            ValidateScoreRange(request.WindScore, "风速评分");
            ValidateScoreRange(request.TrafficScore, "交通评分");
        }

        private static void ValidateScoreRange(decimal? value, string fieldName)
        {
            if (!value.HasValue)
            {
                return;
            }

            if (value.Value < 0 || value.Value > 100)
            {
                throw new InvalidOperationException($"{fieldName}必须在 0 到 100 之间。");
            }
        }

        private static void EnsureViewPermission(int currentUserId)
        {
            if (currentUserId <= 0)
            {
                throw new UnauthorizedAccessException("当前登录状态无效，请重新登录。");
            }
        }

        private static void EnsureEditPermission(int currentUserId, IEnumerable<string> currentRoles, int? createdBy)
        {
            if (currentUserId <= 0)
            {
                throw new UnauthorizedAccessException("当前登录状态无效，请重新登录。");
            }

            if (HasManagePermission(currentRoles) || (createdBy.HasValue && createdBy.Value == currentUserId))
            {
                return;
            }

            throw new UnauthorizedAccessException("当前账号没有编辑该分析记录的权限。");
        }

        private static void EnsureDeletePermission(int currentUserId, IEnumerable<string> currentRoles, int? createdBy)
        {
            if (currentUserId <= 0)
            {
                throw new UnauthorizedAccessException("当前登录状态无效，请重新登录。");
            }

            if (HasManagePermission(currentRoles) || (createdBy.HasValue && createdBy.Value == currentUserId))
            {
                return;
            }

            throw new UnauthorizedAccessException("当前账号没有删除该分析记录的权限。");
        }

        private static bool HasManagePermission(IEnumerable<string> currentRoles)
        {
            var roles = currentRoles
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => item.Trim());

            return roles.Any(item => ManageRoles.Contains(item));
        }

        private static BridgeAnalysisListItemDto ToListDto(
            BridgeAnalysisData item,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var parsed = ParseDetails(item.DetailsJson);
            return new BridgeAnalysisListItemDto
            {
                AnalysisId = item.AnalysisId,
                BridgeId = item.BridgeId,
                BridgeName = item.Bridge.BridgeName,
                AnalysisTypeId = item.AnalysisTypeId,
                AnalysisTypeName = item.AnalysisType.TypeName,
                AnalysisTime = item.AnalysisTime,
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                HealthIndex = item.HealthIndex,
                FrequencyScore = item.FrequencyScore,
                StrainScore = item.StrainScore,
                DisplacementScore = item.DisplacementScore,
                AccelerationScore = item.AccelerationScore,
                WindScore = item.WindScore,
                TrafficScore = item.TrafficScore,
                DetailsJson = item.DetailsJson,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.Creator?.FullName ?? item.Creator?.Username,
                SourceType = ResolveSourceType(item.AnalysisType.TypeName),
                RiskLevel = parsed?.RiskLevel,
                CanEdit = HasManagePermission(currentRoles) || (item.CreatedBy.HasValue && item.CreatedBy.Value == currentUserId),
                CanDelete = HasManagePermission(currentRoles) || (item.CreatedBy.HasValue && item.CreatedBy.Value == currentUserId)
            };
        }

        private static BridgeAnalysisDetailDto ToDetailDto(
            BridgeAnalysisData item,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            var listItem = ToListDto(item, currentUserId, currentRoles);
            return new BridgeAnalysisDetailDto
            {
                AnalysisId = listItem.AnalysisId,
                BridgeId = listItem.BridgeId,
                BridgeName = listItem.BridgeName,
                AnalysisTypeId = listItem.AnalysisTypeId,
                AnalysisTypeName = listItem.AnalysisTypeName,
                AnalysisTime = listItem.AnalysisTime,
                StartTime = listItem.StartTime,
                EndTime = listItem.EndTime,
                HealthIndex = listItem.HealthIndex,
                FrequencyScore = listItem.FrequencyScore,
                StrainScore = listItem.StrainScore,
                DisplacementScore = listItem.DisplacementScore,
                AccelerationScore = listItem.AccelerationScore,
                WindScore = listItem.WindScore,
                TrafficScore = listItem.TrafficScore,
                DetailsJson = listItem.DetailsJson,
                CreatedBy = listItem.CreatedBy,
                CreatedByName = listItem.CreatedByName,
                SourceType = listItem.SourceType,
                RiskLevel = listItem.RiskLevel,
                CanEdit = listItem.CanEdit,
                CanDelete = listItem.CanDelete,
                ParsedDetails = ParseDetails(item.DetailsJson)
            };
        }

        private static string ResolveSourceType(string analysisTypeName)
        {
            return string.Equals(analysisTypeName, AiHistoryAnalysisTypeName, StringComparison.OrdinalIgnoreCase) ? "ai" : "manual";
        }

        private static BridgeAnalysisParsedDetailsDto? ParseDetails(string? detailsJson)
        {
            if (string.IsNullOrWhiteSpace(detailsJson))
            {
                return null;
            }

            try
            {
                using var document = JsonDocument.Parse(detailsJson);
                var root = document.RootElement;
                var result = new BridgeAnalysisParsedDetailsDto
                {
                    ReportTitle = GetString(root, "reportTitle"),
                    Summary = GetString(root, "summary"),
                    OverallConclusion = GetString(root, "overallConclusion"),
                    RiskLevel = GetString(root, "riskLevel"),
                    ConfidenceNotes = GetString(root, "confidenceNotes"),
                    Model = GetString(root, "model"),
                    AnalysisScope = GetString(root, "analysisScope"),
                    QueryStartTime = GetDateTime(root, "startTime"),
                    QueryEndTime = GetDateTime(root, "endTime"),
                    GeneratedAt = GetDateTime(root, "generatedAt"),
                    Notices = GetStringList(root, "notices"),
                    AbnormalFindings = GetStringList(root, "abnormalFindings"),
                    SensorInsights = GetStringList(root, "sensorInsights"),
                    TrendAnalysis = GetStringList(root, "trendAnalysis"),
                    MaintenanceSuggestions = GetStringList(root, "maintenanceSuggestions"),
                    InspectionSuggestions = GetStringList(root, "inspectionSuggestions"),
                    RecommendedActions = GetStringList(root, "recommendedActions")
                };

                if (root.TryGetProperty("actualSensors", out var sensorsElement) && sensorsElement.ValueKind == JsonValueKind.Array)
                {
                    result.ActualSensors = sensorsElement.EnumerateArray()
                        .Select(ToSensorDto)
                        .Where(item => item != null)
                        .Cast<BridgeAnalysisSensorDto>()
                        .ToList();
                }

                if (string.IsNullOrWhiteSpace(result.RiskLevel))
                {
                    result.RiskLevel = GetString(root, "risk_level");
                }

                if (result.QueryStartTime == null)
                {
                    result.QueryStartTime = GetDateTime(root, "queryStartTime");
                }

                if (result.QueryEndTime == null)
                {
                    result.QueryEndTime = GetDateTime(root, "queryEndTime");
                }

                return result;
            }
            catch
            {
                return null;
            }
        }

        private static BridgeAnalysisSensorDto? ToSensorDto(JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            return new BridgeAnalysisSensorDto
            {
                SensorId = GetInt(element, "sensorId") ?? 0,
                SensorCode = GetString(element, "sensorCode"),
                SensorName = GetString(element, "sensorName"),
                SensorType = GetString(element, "sensorType"),
                Location = GetString(element, "location"),
                Unit = GetString(element, "unit"),
                Threshold = GetDecimal(element, "threshold")
            };
        }

        private static string GetString(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return string.Empty;
            }

            return value.ValueKind switch
            {
                JsonValueKind.String => value.GetString()?.Trim() ?? string.Empty,
                JsonValueKind.Array => string.Join("；", value.EnumerateArray().Select(item => item.ToString())),
                JsonValueKind.Object => string.Join("；", value.EnumerateObject().Select(item => $"{item.Name}:{item.Value}")),
                JsonValueKind.Null => string.Empty,
                _ => value.ToString()
            };
        }

        private static List<string> GetStringList(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return new List<string>();
            }

            if (value.ValueKind == JsonValueKind.Array)
            {
                return value.EnumerateArray()
                    .Select(item => item.ValueKind == JsonValueKind.String ? item.GetString() : item.ToString())
                    .Where(item => !string.IsNullOrWhiteSpace(item))
                    .Select(item => item!.Trim())
                    .ToList();
            }

            var single = GetString(root, propertyName);
            return string.IsNullOrWhiteSpace(single) ? new List<string>() : new List<string> { single };
        }

        private static DateTime? GetDateTime(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            if (value.ValueKind == JsonValueKind.String && DateTime.TryParse(value.GetString(), out var parsed))
            {
                return parsed;
            }

            return null;
        }

        private static int? GetInt(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var intValue))
            {
                return intValue;
            }

            if (value.ValueKind == JsonValueKind.String && int.TryParse(value.GetString(), out var parsed))
            {
                return parsed;
            }

            return null;
        }

        private static decimal? GetDecimal(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var value))
            {
                return null;
            }

            if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var decimalValue))
            {
                return decimalValue;
            }

            if (value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), out var parsed))
            {
                return parsed;
            }

            return null;
        }

        private static string BuildMarkdown(BridgeAnalysisDetailDto detail)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"# {detail.ParsedDetails?.ReportTitle ?? "桥梁分析报告"}");
            builder.AppendLine();
            builder.AppendLine("## 基本信息");
            builder.AppendLine($"- 桥梁：{detail.BridgeName}");
            builder.AppendLine($"- 报告编号：{detail.AnalysisId}");
            builder.AppendLine($"- 分析类型：{detail.AnalysisTypeName}");
            builder.AppendLine($"- 报告来源：{detail.SourceType}");
            builder.AppendLine($"- 分析时间：{detail.AnalysisTime:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"- 数据时间范围：{detail.StartTime:yyyy-MM-dd HH:mm:ss} 至 {detail.EndTime:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"- 创建人：{detail.CreatedByName ?? "-"}");
            builder.AppendLine();

            builder.AppendLine("## 评分");
            builder.AppendLine($"- 健康指数：{FormatScore(detail.HealthIndex)}");
            builder.AppendLine($"- 频率评分：{FormatScore(detail.FrequencyScore)}");
            builder.AppendLine($"- 应变评分：{FormatScore(detail.StrainScore)}");
            builder.AppendLine($"- 位移评分：{FormatScore(detail.DisplacementScore)}");
            builder.AppendLine($"- 加速度评分：{FormatScore(detail.AccelerationScore)}");
            builder.AppendLine($"- 风速评分：{FormatScore(detail.WindScore)}");
            builder.AppendLine($"- 交通评分：{FormatScore(detail.TrafficScore)}");
            builder.AppendLine();

            if (detail.ParsedDetails != null)
            {
                AppendSection(builder, "摘要", detail.ParsedDetails.Summary);
                AppendSection(builder, "总体结论", detail.ParsedDetails.OverallConclusion);
                AppendList(builder, "异常发现", detail.ParsedDetails.AbnormalFindings);
                AppendList(builder, "趋势分析", detail.ParsedDetails.TrendAnalysis);
                AppendList(builder, "传感器洞察", detail.ParsedDetails.SensorInsights);
                AppendList(builder, "运维建议", detail.ParsedDetails.MaintenanceSuggestions);
                AppendList(builder, "巡检建议", detail.ParsedDetails.InspectionSuggestions);
                AppendList(builder, "推荐动作", detail.ParsedDetails.RecommendedActions);
            }

            AppendSection(builder, "原始详情", detail.DetailsJson);
            return builder.ToString();
        }

        private static void AppendSection(StringBuilder builder, string title, string? content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return;
            }

            builder.AppendLine($"## {title}");
            builder.AppendLine(content);
            builder.AppendLine();
        }

        private static void AppendList(StringBuilder builder, string title, IEnumerable<string> items)
        {
            var list = items?.Where(item => !string.IsNullOrWhiteSpace(item)).ToList() ?? new List<string>();
            if (list.Count == 0)
            {
                return;
            }

            builder.AppendLine($"## {title}");
            foreach (var item in list)
            {
                builder.AppendLine($"- {item}");
            }

            builder.AppendLine();
        }

        private static string FormatScore(decimal? value)
        {
            return value.HasValue ? value.Value.ToString("0.##") : "-";
        }
    }
}

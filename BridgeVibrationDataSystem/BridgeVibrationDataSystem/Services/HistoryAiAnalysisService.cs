using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;
using System.IService;

namespace BridgeVibrationDataSystem.Services
{
    public class HistoryAiAnalysisService : IHistoryAiAnalysisService
    {
        private const string AnalysisTypeName = "AI历史分析";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _memoryCache;
        private readonly IOptions<HistoryAiOptions> _options;
        private readonly ISensorService _sensorService;
        private readonly IRepository<Bridge> _bridgeRepository;
        private readonly IRepository<AnalysisType> _analysisTypeRepository;
        private readonly IRepository<BridgeAnalysisData> _analysisRepository;
        private readonly BridgeDbContext _dbContext;
        private readonly ILogger<HistoryAiAnalysisService> _logger;

        public HistoryAiAnalysisService(
            IHttpClientFactory httpClientFactory,
            IMemoryCache memoryCache,
            IOptions<HistoryAiOptions> options,
            ISensorService sensorService,
            IRepository<Bridge> bridgeRepository,
            IRepository<AnalysisType> analysisTypeRepository,
            IRepository<BridgeAnalysisData> analysisRepository,
            BridgeDbContext dbContext,
            ILogger<HistoryAiAnalysisService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _memoryCache = memoryCache;
            _options = options;
            _sensorService = sensorService;
            _bridgeRepository = bridgeRepository;
            _analysisTypeRepository = analysisTypeRepository;
            _analysisRepository = analysisRepository;
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<HistoryAiAnalyzeResponse> AnalyzeAsync(
            HistoryAiAnalyzeRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureAuthenticated(currentUserId);
            ValidateAnalyzeRequest(request);

            var bridge = await _bridgeRepository.GetByIdAsync(request.BridgeId)
                ?? throw new KeyNotFoundException("桥梁不存在。");

            var bridgeSensors = (await _sensorService.GetSensorsByBridgeIdAsync(request.BridgeId)).ToList();
            if (bridgeSensors.Count == 0)
            {
                throw new InvalidOperationException("当前桥梁下没有可分析的传感器。");
            }

            var requestedSensorIds = request.SensorIds
                .Where(id => id > 0)
                .Distinct()
                .ToHashSet();

            var selectedSensors = bridgeSensors
                .Where(sensor => requestedSensorIds.Contains(sensor.SensorId))
                .ToList();

            if (selectedSensors.Count == 0)
            {
                throw new InvalidOperationException("请至少选择一个有效传感器。");
            }

            var scope = NormalizeScope(request.AnalysisScope);
            var requestedSensors = selectedSensors.Select(ToTargetSensorDto).ToList();
            var scopeSensors = ResolveScopeSensors(scope, selectedSensors, bridgeSensors);

            var summaries = new List<HistoryAiSensorSummary>();
            foreach (var sensor in scopeSensors)
            {
                var summary = await BuildSensorSummaryAsync(sensor, request.StartTime, request.EndTime);
                if (summary.SampleCount > 0)
                {
                    summaries.Add(summary);
                }
            }

            if (summaries.Count == 0)
            {
                throw new InvalidOperationException("当前时间范围内没有可用于 AI 分析的真实历史数据。");
            }

            var notices = new List<string>();
            var actualSummaries = LimitSummariesByScope(scope, selectedSensors, summaries, notices);
            var actualSensors = actualSummaries.Select(item => item.Target).ToList();

            var promptPayload = BuildPromptPayload(bridge, request, scope, actualSummaries);
            var aiResult = await GenerateInitialAnalysisAsync(promptPayload);
            var analysisTypeId = await EnsureAnalysisTypeAsync();
            var analysisRecord = await SaveAnalysisRecordAsync(
                bridge,
                request,
                scope,
                actualSensors,
                notices,
                aiResult,
                analysisTypeId,
                currentUserId);

            var sessionId = Guid.NewGuid().ToString("N");
            var session = new HistoryAiSessionState
            {
                SessionId = sessionId,
                BridgeId = request.BridgeId,
                AnalysisScope = scope,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                CreatedAt = DateTime.Now,
                CreatedBy = currentUserId,
                AnalysisRecordId = analysisRecord.AnalysisId,
                RequestedSensors = requestedSensors,
                Sensors = actualSensors,
                Notices = notices,
                InitialAnalysis = aiResult,
                DatasetSummaryJson = JsonSerializer.Serialize(promptPayload, JsonOptions)
            };

            SetSession(sessionId, session);

            return new HistoryAiAnalyzeResponse
            {
                SessionId = sessionId,
                AnalysisRecordId = analysisRecord.AnalysisId,
                AnalysisScope = scope,
                RequestedSensors = requestedSensors,
                ActualSensors = actualSensors,
                Notices = notices,
                Result = aiResult
            };
        }

        public async Task<HistoryAiFollowUpResponse> FollowUpAsync(
            HistoryAiFollowUpRequest request,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureAuthenticated(currentUserId);

            if (string.IsNullOrWhiteSpace(request.SessionId))
            {
                throw new InvalidOperationException("缺少分析会话标识。");
            }

            if (string.IsNullOrWhiteSpace(request.Question))
            {
                throw new InvalidOperationException("追问内容不能为空。");
            }

            var session = GetSessionState(request.SessionId)
                ?? throw new KeyNotFoundException("分析会话不存在或已过期。");

            if (session.CreatedBy != currentUserId)
            {
                throw new UnauthorizedAccessException("无权访问该分析会话。");
            }

            var userRounds = session.Messages.Count(item => string.Equals(item.Role, "user", StringComparison.OrdinalIgnoreCase));
            if (userRounds >= _options.Value.MaxFollowUpRounds)
            {
                throw new InvalidOperationException("已达到当前会话允许的最大追问轮次，请重新生成分析。");
            }

            var question = request.Question.Trim();
            session.Messages.Add(new HistoryAiChatMessageDto
            {
                Role = "user",
                Content = question,
                Timestamp = DateTime.Now
            });

            var answer = await GenerateFollowUpAnswerAsync(session, question);

            session.Messages.Add(new HistoryAiChatMessageDto
            {
                Role = "assistant",
                Content = answer,
                Timestamp = DateTime.Now
            });

            SetSession(session.SessionId, session);

            return new HistoryAiFollowUpResponse
            {
                SessionId = session.SessionId,
                Messages = session.Messages,
                Answer = answer
            };
        }

        public Task<HistoryAiSessionDto?> GetSessionAsync(
            string sessionId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureAuthenticated(currentUserId);
            var session = GetSessionState(sessionId);
            if (session == null || session.CreatedBy != currentUserId)
            {
                return Task.FromResult<HistoryAiSessionDto?>(null);
            }

            return Task.FromResult<HistoryAiSessionDto?>(ToSessionDto(session));
        }

        public async Task<HistoryAiExportResult> ExportAsync(
            string sessionId,
            int currentUserId,
            IEnumerable<string> currentRoles)
        {
            EnsureAuthenticated(currentUserId);
            var session = GetSessionState(sessionId)
                ?? throw new KeyNotFoundException("分析会话不存在或已过期。");

            if (session.CreatedBy != currentUserId)
            {
                throw new UnauthorizedAccessException("无权导出该分析会话。");
            }

            var bridge = await _bridgeRepository.GetByIdAsync(session.BridgeId)
                ?? throw new KeyNotFoundException("桥梁不存在。");

            var markdown = BuildMarkdownReport(session, bridge);
            var safeBridgeName = string.IsNullOrWhiteSpace(bridge.BridgeName) ? $"Bridge-{bridge.BridgeId}" : bridge.BridgeName;
            var fileName = $"{safeBridgeName}_AI历史分析_{DateTime.Now:yyyyMMddHHmmss}.md";

            return new HistoryAiExportResult
            {
                FileName = fileName,
                Content = Encoding.UTF8.GetBytes(markdown)
            };
        }

        private static void EnsureAuthenticated(int currentUserId)
        {
            if (currentUserId <= 0)
            {
                throw new UnauthorizedAccessException("当前登录状态无效，请重新登录。");
            }
        }

        private static void ValidateAnalyzeRequest(HistoryAiAnalyzeRequest request)
        {
            if (request.BridgeId <= 0)
            {
                throw new InvalidOperationException("桥梁参数无效。");
            }

            if (request.SensorIds == null || request.SensorIds.Count == 0)
            {
                throw new InvalidOperationException("请至少选择一个传感器。");
            }

            if (request.StartTime >= request.EndTime)
            {
                throw new InvalidOperationException("开始时间必须早于结束时间。");
            }
        }

        private static string NormalizeScope(string? scope)
        {
            return scope switch
            {
                HistoryAiAnalysisScopes.Selected => HistoryAiAnalysisScopes.Selected,
                HistoryAiAnalysisScopes.AllBridge => HistoryAiAnalysisScopes.AllBridge,
                _ => HistoryAiAnalysisScopes.SameType
            };
        }

        private static List<Sensor> ResolveScopeSensors(string scope, List<Sensor> selectedSensors, List<Sensor> bridgeSensors)
        {
            return scope switch
            {
                HistoryAiAnalysisScopes.Selected => selectedSensors,
                HistoryAiAnalysisScopes.AllBridge => bridgeSensors,
                _ => ResolveSameTypeSensors(selectedSensors, bridgeSensors)
            };
        }

        private static List<Sensor> ResolveSameTypeSensors(List<Sensor> selectedSensors, List<Sensor> bridgeSensors)
        {
            var selectedTypes = selectedSensors
                .Select(item => item.SensorType?.TypeName)
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return bridgeSensors
                .Where(item => item.SensorType != null && selectedTypes.Contains(item.SensorType.TypeName))
                .ToList();
        }

        private async Task<HistoryAiSensorSummary> BuildSensorSummaryAsync(Sensor sensor, DateTime startTime, DateTime endTime)
        {
            var history = await _dbContext.Set<SensorData>()
                .Where(item => item.SensorId == sensor.SensorId && item.RecordTime >= startTime && item.RecordTime <= endTime)
                .OrderBy(item => item.RecordTime)
                .ToListAsync();

            var points = history
                .Select(item => new HistoryAiDataPoint
                {
                    Timestamp = item.RecordTime,
                    Value = ExtractValue(item, sensor.SensorType?.TypeName),
                    Status = item.Status ?? string.Empty,
                    Frequency = item.ValueFloat4
                })
                .Where(item => item.Value.HasValue)
                .ToList();

            var values = points.Select(item => item.Value!.Value).ToList();
            if (values.Count == 0)
            {
                return new HistoryAiSensorSummary { Sensor = sensor };
            }

            var latest = points.Last();
            var maxPoint = points.OrderByDescending(item => item.Value!.Value).First();
            var minPoint = points.OrderBy(item => item.Value!.Value).First();
            var average = values.Average();
            var stdDev = values.Count > 1
                ? Math.Sqrt(values.Select(item => Math.Pow((double)(item - average), 2)).Average())
                : 0d;

            var alarmPoints = points
                .Where(item => !string.Equals(item.Status, "NORMAL", StringComparison.OrdinalIgnoreCase))
                .ToList();

            decimal? dominantFrequency = null;
            decimal? peakAmplitude = null;

            if (IsVibrationLike(sensor.SensorType?.TypeName))
            {
                var frequencyValues = points
                    .Where(item => item.Frequency.HasValue)
                    .Select(item => item.Frequency!.Value)
                    .ToList();

                if (frequencyValues.Count > 0)
                {
                    dominantFrequency = frequencyValues.Average();
                }

                peakAmplitude = values.Count > 0
                    ? values.Select(item => Math.Abs(item)).Max()
                    : null;
            }

            return new HistoryAiSensorSummary
            {
                Sensor = sensor,
                SampleCount = values.Count,
                MaxValue = maxPoint.Value,
                MaxValueTime = maxPoint.Timestamp,
                MinValue = minPoint.Value,
                MinValueTime = minPoint.Timestamp,
                AvgValue = average,
                StdDev = Convert.ToDecimal(stdDev),
                AlarmCount = alarmPoints.Count,
                LatestValue = latest.Value,
                LatestRecordTime = latest.Timestamp,
                TrendDirection = ResolveTrendDirection(values),
                NotableTimeWindows = ResolveNotableWindows(points, sensor.MaxRange),
                DominantFrequency = dominantFrequency,
                PeakAmplitude = peakAmplitude,
                FrequencyBandSummary = BuildFrequencyBandSummary(sensor.SensorType?.TypeName, dominantFrequency, peakAmplitude),
                Target = ToTargetSensorDto(sensor)
            };
        }

        private List<HistoryAiSensorSummary> LimitSummariesByScope(
            string scope,
            List<Sensor> selectedSensors,
            List<HistoryAiSensorSummary> summaries,
            List<string> notices)
        {
            var maxCount = scope switch
            {
                HistoryAiAnalysisScopes.Selected => 3,
                HistoryAiAnalysisScopes.AllBridge => 12,
                _ => Math.Max(1, _options.Value.MaxSensorsForGroupedAnalysis)
            };

            var selectedSet = selectedSensors.Select(item => item.SensorId).ToHashSet();

            var ordered = summaries
                .OrderByDescending(item => selectedSet.Contains(item.Sensor.SensorId))
                .ThenByDescending(item => item.AlarmCount)
                .ThenByDescending(item => item.LatestRecordTime ?? DateTime.MinValue)
                .ThenByDescending(item => item.SampleCount)
                .ToList();

            if (ordered.Count > maxCount)
            {
                notices.Add($"本次分析范围较大，系统已自动选择最相关的 {maxCount} 个传感器参与分析。");
                ordered = ordered.Take(maxCount).ToList();
            }

            return ordered;
        }

        private static object BuildPromptPayload(
            Bridge bridge,
            HistoryAiAnalyzeRequest request,
            string scope,
            List<HistoryAiSensorSummary> summaries)
        {
            return new
            {
                bridge = new
                {
                    bridge.BridgeId,
                    bridge.BridgeName,
                    bridge.BridgeType,
                    bridge.Location
                },
                analysisScope = scope,
                timeRange = new
                {
                    request.StartTime,
                    request.EndTime
                },
                sensorCount = summaries.Count,
                sensors = summaries.Select(item => item.PromptPayload).ToList(),
                groupSummary = new
                {
                    totalSensors = summaries.Count,
                    totalSamples = summaries.Sum(item => item.SampleCount),
                    totalAlarmPoints = summaries.Sum(item => item.AlarmCount),
                    sensorTypeDistribution = summaries
                        .GroupBy(item => item.Sensor.SensorType?.TypeName ?? "Unknown")
                        .Select(group => new
                        {
                            sensorType = group.Key,
                            count = group.Count()
                        })
                        .ToList(),
                    topRiskSensors = summaries
                        .OrderByDescending(item => item.AlarmCount)
                        .ThenByDescending(item => item.PeakAmplitude ?? 0m)
                        .Take(5)
                        .Select(item => new
                        {
                            item.Sensor.SensorId,
                            item.Sensor.SensorCode,
                            sensorType = item.Sensor.SensorType?.TypeName ?? "Unknown",
                            item.AlarmCount,
                            item.PeakAmplitude,
                            item.LatestValue,
                            item.TrendDirection
                        })
                        .ToList()
                }
            };
        }

        private async Task<HistoryAiAnalysisResultDto> GenerateInitialAnalysisAsync(object payload)
        {
            var content = await SendModelRequestAsync(new[]
            {
                new ChatMessage("system", BuildSystemPrompt()),
                new ChatMessage("user", BuildInitialPrompt(payload))
            });

            return ParseAnalysisResult(content);
        }

        private async Task<string> GenerateFollowUpAnswerAsync(HistoryAiSessionState session, string question)
        {
            var systemPrompt =
                "你是桥梁历史监测数据分析助手。回答必须严格基于已有分析结果、传感器摘要和追问上下文，不要臆造数据库中不存在的数据。输出使用简洁中文，重点解释异常原因、影响范围、巡检优先级和是否建议创建养护任务。";

            var messages = new List<ChatMessage>
            {
                new("system", systemPrompt),
                new("user", BuildFollowUpContext(session, question))
            };

            var content = await SendModelRequestAsync(messages);
            return content.Trim();
        }

        private async Task<string> SendModelRequestAsync(IEnumerable<ChatMessage> messages)
        {
            var options = _options.Value;
            if (string.IsNullOrWhiteSpace(options.ApiKey))
            {
                throw new InvalidOperationException("AI 分析尚未配置有效的 API Key。");
            }

            var client = _httpClientFactory.CreateClient("HistoryAi");
            client.Timeout = TimeSpan.FromSeconds(Math.Max(5, options.TimeoutSeconds));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

            var payload = new
            {
                model = options.Model,
                temperature = 0.2,
                max_tokens = Math.Max(512, options.MaxOutputTokens),
                stream = false,
                response_format = new { type = "json_object" },
                messages = messages.Select(item => new
                {
                    role = item.Role,
                    content = item.Content
                })
            };

            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync(
                    "chat/completions",
                    new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json"));
            }
            catch (TaskCanceledException ex) when (!ex.CancellationToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "History AI request timed out after {TimeoutSeconds} seconds.", options.TimeoutSeconds);
                throw new InvalidOperationException($"AI 分析服务在 {options.TimeoutSeconds} 秒内未返回结果，请缩小分析范围或稍后重试。");
            }

            using (response)
            {
                var responseText = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("History AI request failed: {StatusCode} {Response}", (int)response.StatusCode, responseText);
                    throw new InvalidOperationException("AI 分析服务调用失败，请稍后重试。");
                }

                using var document = JsonDocument.Parse(responseText);
                var choices = document.RootElement.GetProperty("choices");
                if (choices.GetArrayLength() == 0)
                {
                    throw new InvalidOperationException("AI 分析服务未返回有效结果。");
                }

                var messageContent = choices[0].GetProperty("message").GetProperty("content").GetString();
                if (string.IsNullOrWhiteSpace(messageContent))
                {
                    throw new InvalidOperationException("AI 分析结果为空。");
                }

                return messageContent;
            }
        }

        private async Task<int> EnsureAnalysisTypeAsync()
        {
            var existing = await _analysisTypeRepository.FirstOrDefaultAsync(item => item.TypeName == AnalysisTypeName);
            if (existing != null)
            {
                return existing.AnalysisTypeId;
            }

            var created = await _analysisTypeRepository.AddAsync(new AnalysisType
            {
                TypeName = AnalysisTypeName,
                Description = "历史分析页 AI 智能分析结果",
                IntervalDays = null
            });

            return created.AnalysisTypeId;
        }

        private async Task<BridgeAnalysisData> SaveAnalysisRecordAsync(
            Bridge bridge,
            HistoryAiAnalyzeRequest request,
            string scope,
            List<HistoryAiTargetSensorDto> actualSensors,
            List<string> notices,
            HistoryAiAnalysisResultDto result,
            int analysisTypeId,
            int currentUserId)
        {
            var details = new
            {
                analysisScope = scope,
                actualSensors,
                startTime = request.StartTime,
                endTime = request.EndTime,
                riskLevel = result.RiskLevel,
                summary = result.Summary,
                abnormalFindings = result.AbnormalFindings,
                maintenanceSuggestions = result.MaintenanceSuggestions,
                inspectionSuggestions = result.InspectionSuggestions,
                recommendedActions = result.RecommendedActions,
                notices,
                model = _options.Value.Model,
                generatedAt = DateTime.Now
            };

            var entity = new BridgeAnalysisData
            {
                BridgeId = bridge.BridgeId,
                AnalysisTypeId = analysisTypeId,
                AnalysisTime = DateTime.Now,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                HealthIndex = result.Scores.HealthIndex,
                FrequencyScore = result.Scores.FrequencyScore,
                StrainScore = result.Scores.StrainScore,
                DisplacementScore = result.Scores.DisplacementScore,
                AccelerationScore = result.Scores.AccelerationScore,
                WindScore = result.Scores.WindScore,
                TrafficScore = result.Scores.TrafficScore,
                DetailsJson = JsonSerializer.Serialize(details, JsonOptions),
                CreatedBy = currentUserId
            };

            return await _analysisRepository.AddAsync(entity);
        }

        private static HistoryAiAnalysisResultDto ParseAnalysisResult(string content)
        {
            var json = ExtractJson(content);
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            return new HistoryAiAnalysisResultDto
            {
                Summary = GetStringProperty(root, "summary"),
                RiskLevel = GetStringProperty(root, "riskLevel"),
                OverallConclusion = GetStringProperty(root, "overallConclusion"),
                AbnormalFindings = GetStringListProperty(root, "abnormalFindings"),
                SensorInsights = GetStringListProperty(root, "sensorInsights"),
                TrendAnalysis = GetStringListProperty(root, "trendAnalysis"),
                MaintenanceSuggestions = GetStringListProperty(root, "maintenanceSuggestions"),
                InspectionSuggestions = GetStringListProperty(root, "inspectionSuggestions"),
                RecommendedActions = GetStringListProperty(root, "recommendedActions"),
                ConfidenceNotes = GetStringProperty(root, "confidenceNotes"),
                Scores = GetScores(root),
                ReportTitle = GetReportTitle(root),
                ReportBody = GetStringProperty(root, "reportBody")
            };
        }

        private static string ExtractJson(string content)
        {
            var trimmed = content.Trim();
            if (trimmed.StartsWith("```", StringComparison.Ordinal))
            {
                var firstLineEnd = trimmed.IndexOf('\n');
                if (firstLineEnd >= 0)
                {
                    trimmed = trimmed[(firstLineEnd + 1)..];
                }

                var lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
                if (lastFence >= 0)
                {
                    trimmed = trimmed[..lastFence];
                }
            }

            var start = trimmed.IndexOf('{');
            var end = trimmed.LastIndexOf('}');
            if (start < 0 || end <= start)
            {
                throw new InvalidOperationException("AI 返回内容中未找到有效 JSON。");
            }

            return trimmed[start..(end + 1)];
        }

        private static string BuildSystemPrompt()
        {
            return """
你是一名桥梁监测历史数据分析助手。
请严格基于输入的桥梁信息、时间范围和传感器统计摘要完成分析，不要虚构不存在的数据点。
请输出合法 JSON，不要输出 Markdown 代码块，不要添加额外解释。
请尽量精炼，避免冗长展开，整份结果控制在较短篇幅内。
除 scores 外，其余列表字段统一输出字符串数组，不要输出对象数组。
JSON 字段必须包含：
summary
riskLevel
overallConclusion
abnormalFindings
sensorInsights
trendAnalysis
maintenanceSuggestions
inspectionSuggestions
recommendedActions
confidenceNotes
scores
reportTitle
reportBody
其中 scores 需包含：
healthIndex
frequencyScore
strainScore
displacementScore
accelerationScore
windScore
trafficScore
评分范围统一为 0 到 100，可以为 null。
""";
        }

        private static string BuildInitialPrompt(object payload)
        {
            return "请根据以下桥梁历史监测摘要生成结构化分析结果，重点给出风险判断、异常发现和运维建议，保持简洁。注意 abnormalFindings、sensorInsights、trendAnalysis、maintenanceSuggestions、inspectionSuggestions、recommendedActions 必须是字符串数组：" + Environment.NewLine +
                   JsonSerializer.Serialize(payload, JsonOptions);
        }

        private static string GetReportTitle(JsonElement root)
        {
            var title = GetStringProperty(root, "reportTitle");
            return string.IsNullOrWhiteSpace(title) ? "桥梁历史监测 AI 分析报告" : title;
        }

        private static HistoryAiScoresDto GetScores(JsonElement root)
        {
            if (!root.TryGetProperty("scores", out var scoresElement) || scoresElement.ValueKind != JsonValueKind.Object)
            {
                return new HistoryAiScoresDto();
            }

            return new HistoryAiScoresDto
            {
                HealthIndex = GetNullableDecimalProperty(scoresElement, "healthIndex"),
                FrequencyScore = GetNullableDecimalProperty(scoresElement, "frequencyScore"),
                StrainScore = GetNullableDecimalProperty(scoresElement, "strainScore"),
                DisplacementScore = GetNullableDecimalProperty(scoresElement, "displacementScore"),
                AccelerationScore = GetNullableDecimalProperty(scoresElement, "accelerationScore"),
                WindScore = GetNullableDecimalProperty(scoresElement, "windScore"),
                TrafficScore = GetNullableDecimalProperty(scoresElement, "trafficScore")
            };
        }

        private static decimal? GetNullableDecimalProperty(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var element))
            {
                return null;
            }

            return element.ValueKind switch
            {
                JsonValueKind.Number when element.TryGetDecimal(out var value) => value,
                JsonValueKind.String when decimal.TryParse(element.GetString(), out var value) => value,
                _ => null
            };
        }

        private static string GetStringProperty(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var element))
            {
                return string.Empty;
            }

            return NormalizeElementToSingleLine(element);
        }

        private static List<string> GetStringListProperty(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var element))
            {
                return new List<string>();
            }

            if (element.ValueKind == JsonValueKind.Array)
            {
                return element.EnumerateArray()
                    .Select(NormalizeElementToSingleLine)
                    .Where(item => !string.IsNullOrWhiteSpace(item))
                    .ToList();
            }

            var single = NormalizeElementToSingleLine(element);
            return string.IsNullOrWhiteSpace(single) ? new List<string>() : new List<string> { single };
        }

        private static string NormalizeElementToSingleLine(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString()?.Trim() ?? string.Empty,
                JsonValueKind.Number => element.ToString(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => string.Empty,
                JsonValueKind.Object => NormalizeObjectElement(element),
                JsonValueKind.Array => string.Join("；", element.EnumerateArray()
                    .Select(NormalizeElementToSingleLine)
                    .Where(item => !string.IsNullOrWhiteSpace(item))),
                _ => element.ToString()
            };
        }

        private static string NormalizeObjectElement(JsonElement element)
        {
            string[] preferredKeys = ["summary", "conclusion", "finding", "insight", "message", "title", "sensorCode", "sensorName", "content", "text"];
            foreach (var key in preferredKeys)
            {
                if (element.TryGetProperty(key, out var preferredValue))
                {
                    var normalized = NormalizeElementToSingleLine(preferredValue);
                    if (!string.IsNullOrWhiteSpace(normalized))
                    {
                        return normalized;
                    }
                }
            }

            var pairs = new List<string>();
            foreach (var property in element.EnumerateObject())
            {
                var value = NormalizeElementToSingleLine(property.Value);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    pairs.Add($"{property.Name}:{value}");
                }
            }

            return string.Join("；", pairs);
        }

        private static string BuildFollowUpContext(HistoryAiSessionState session, string question)
        {
            var context = new
            {
                session.BridgeId,
                session.AnalysisScope,
                session.StartTime,
                session.EndTime,
                sensors = session.Sensors,
                notices = session.Notices,
                initialAnalysis = session.InitialAnalysis,
                priorMessages = session.Messages.Select(item => new
                {
                    item.Role,
                    item.Content,
                    item.Timestamp
                }).ToList(),
                question
            };

            return "以下是当前历史分析会话上下文，请回答用户追问：" + Environment.NewLine +
                   JsonSerializer.Serialize(context, JsonOptions);
        }

        private static HistoryAiTargetSensorDto ToTargetSensorDto(Sensor sensor)
        {
            var typeName = sensor.SensorType?.TypeName ?? "Unknown";
            return new HistoryAiTargetSensorDto
            {
                SensorId = sensor.SensorId,
                SensorCode = sensor.SensorCode,
                SensorName = $"{typeName}-{sensor.SensorCode}",
                SensorType = typeName,
                Location = sensor.Location,
                Unit = sensor.SensorType?.Unit,
                Threshold = sensor.MaxRange
            };
        }

        private static decimal? ExtractValue(SensorData data, string? sensorType)
        {
            return sensorType switch
            {
                "Temperature" => data.ValueFloat1,
                "Humidity" => data.ValueFloat1,
                "WindSpeed" => data.ValueFloat1,
                "WindDirection" => data.ValueFloat2 ?? data.ValueFloat1,
                "AirPressure" => data.ValueFloat1,
                "Rainfall" => data.ValueFloat1,
                "Vibration" => data.ValueFloat1,
                "Acceleration" => data.ValueFloat1,
                "Displacement" => data.ValueFloat5 ?? data.ValueFloat1,
                "Strain" => data.ValueFloat6 ?? data.ValueFloat1,
                "Traffic" => data.ValueInt1.HasValue ? data.ValueInt1.Value : data.ValueFloat1,
                "TrafficFlow" => data.ValueInt1.HasValue ? data.ValueInt1.Value : data.ValueFloat1,
                "VehicleSpeed" => data.ValueFloat1,
                "TrafficIntensity" => data.ValueFloat2 ?? (data.ValueInt1.HasValue ? data.ValueInt1.Value : data.ValueFloat1),
                _ => data.ValueFloat1 ?? data.ValueFloat2 ?? (data.ValueInt1.HasValue ? data.ValueInt1.Value : null)
            };
        }

        private static string ResolveTrendDirection(List<decimal> values)
        {
            if (values.Count < 2)
            {
                return "数据不足";
            }

            var first = values.First();
            var last = values.Last();
            var delta = last - first;
            var absDelta = Math.Abs(delta);
            var baseline = Math.Max(Math.Abs(first), 1m);

            if (absDelta / baseline < 0.05m)
            {
                return "基本平稳";
            }

            return delta > 0 ? "整体上升" : "整体下降";
        }

        private static List<string> ResolveNotableWindows(List<HistoryAiDataPoint> points, decimal? threshold)
        {
            return points
                .Where(item =>
                    !string.Equals(item.Status, "NORMAL", StringComparison.OrdinalIgnoreCase) ||
                    (threshold.HasValue && item.Value.HasValue && Math.Abs(item.Value.Value) >= threshold.Value * 0.85m))
                .OrderByDescending(item => Math.Abs(item.Value ?? 0m))
                .Take(3)
                .Select(item => $"{item.Timestamp:yyyy-MM-dd HH:mm:ss} 值={item.Value:0.###} 状态={item.Status}")
                .ToList();
        }

        private static string BuildFrequencyBandSummary(string? sensorType, decimal? dominantFrequency, decimal? peakAmplitude)
        {
            if (!IsVibrationLike(sensorType))
            {
                return "非振动类传感器，不适用频域摘要。";
            }

            return $"主频约 {dominantFrequency:0.###} Hz，峰值幅值约 {peakAmplitude:0.###}。";
        }

        private static bool IsVibrationLike(string? sensorType)
        {
            return sensorType is "Vibration" or "Acceleration";
        }

        private static string BuildMarkdownReport(HistoryAiSessionState session, Bridge bridge)
        {
            var result = session.InitialAnalysis;
            var builder = new StringBuilder();

            builder.AppendLine($"# {result.ReportTitle}");
            builder.AppendLine();
            builder.AppendLine("## 基本信息");
            builder.AppendLine($"- 桥梁名称：{bridge.BridgeName}");
            builder.AppendLine($"- 桥梁类型：{bridge.BridgeType ?? "未填写"}");
            builder.AppendLine($"- 分析时间：{session.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"- 数据范围：{session.StartTime:yyyy-MM-dd HH:mm:ss} 至 {session.EndTime:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"- 分析范围：{session.AnalysisScope}");
            builder.AppendLine($"- 纳入分析传感器数量：{session.Sensors.Count}");
            builder.AppendLine();

            builder.AppendLine("## 传感器范围");
            foreach (var sensor in session.Sensors)
            {
                builder.AppendLine($"- {sensor.SensorName}（{sensor.SensorCode}，{sensor.SensorType}，{sensor.Location ?? "未标注位置"}）");
            }
            builder.AppendLine();

            if (session.Notices.Count > 0)
            {
                builder.AppendLine("## 系统提示");
                foreach (var notice in session.Notices)
                {
                    builder.AppendLine($"- {notice}");
                }
                builder.AppendLine();
            }

            builder.AppendLine("## 总体结论");
            builder.AppendLine(result.OverallConclusion);
            builder.AppendLine();
            builder.AppendLine($"- 风险等级：{result.RiskLevel}");
            builder.AppendLine($"- 摘要：{result.Summary}");
            builder.AppendLine();

            AppendSection(builder, "异常发现", result.AbnormalFindings);
            AppendSection(builder, "趋势分析", result.TrendAnalysis);
            AppendSection(builder, "传感器洞察", result.SensorInsights);
            AppendSection(builder, "养护建议", result.MaintenanceSuggestions);
            AppendSection(builder, "巡检建议", result.InspectionSuggestions);
            AppendSection(builder, "推荐动作", result.RecommendedActions);

            builder.AppendLine("## 评分");
            builder.AppendLine($"- 健康指数：{FormatScore(result.Scores.HealthIndex)}");
            builder.AppendLine($"- 频率评分：{FormatScore(result.Scores.FrequencyScore)}");
            builder.AppendLine($"- 应变评分：{FormatScore(result.Scores.StrainScore)}");
            builder.AppendLine($"- 位移评分：{FormatScore(result.Scores.DisplacementScore)}");
            builder.AppendLine($"- 加速度评分：{FormatScore(result.Scores.AccelerationScore)}");
            builder.AppendLine($"- 风荷载评分：{FormatScore(result.Scores.WindScore)}");
            builder.AppendLine($"- 交通荷载评分：{FormatScore(result.Scores.TrafficScore)}");
            builder.AppendLine();

            builder.AppendLine("## 报告正文");
            builder.AppendLine(result.ReportBody);
            builder.AppendLine();

            builder.AppendLine("## 置信说明");
            builder.AppendLine(string.IsNullOrWhiteSpace(result.ConfidenceNotes)
                ? "本结果基于当前时间范围内的历史监测摘要生成，建议结合现场巡检、报警记录和桥梁运行背景综合判断。"
                : result.ConfidenceNotes);

            if (session.Messages.Count > 0)
            {
                builder.AppendLine();
                builder.AppendLine("## 追问记录");
                foreach (var message in session.Messages)
                {
                    builder.AppendLine($"- [{message.Timestamp:yyyy-MM-dd HH:mm:ss}] {message.Role}: {message.Content}");
                }
            }

            return builder.ToString();
        }

        private static void AppendSection(StringBuilder builder, string title, IEnumerable<string> items)
        {
            builder.AppendLine($"## {title}");
            var list = items?.Where(item => !string.IsNullOrWhiteSpace(item)).ToList() ?? new List<string>();
            if (list.Count == 0)
            {
                builder.AppendLine("- 无");
            }
            else
            {
                foreach (var item in list)
                {
                    builder.AppendLine($"- {item}");
                }
            }

            builder.AppendLine();
        }

        private static string FormatScore(decimal? value)
        {
            return value.HasValue ? value.Value.ToString("0.##") : "无";
        }

        private void SetSession(string sessionId, HistoryAiSessionState session)
        {
            _memoryCache.Set(GetSessionCacheKey(sessionId), session, TimeSpan.FromMinutes(_options.Value.SessionExpirationMinutes));
        }

        private HistoryAiSessionState? GetSessionState(string sessionId)
        {
            _memoryCache.TryGetValue(GetSessionCacheKey(sessionId), out HistoryAiSessionState? session);
            return session;
        }

        private static string GetSessionCacheKey(string sessionId) => $"history-ai-session:{sessionId}";

        private static HistoryAiSessionDto ToSessionDto(HistoryAiSessionState session)
        {
            return new HistoryAiSessionDto
            {
                SessionId = session.SessionId,
                BridgeId = session.BridgeId,
                AnalysisScope = session.AnalysisScope,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                CreatedAt = session.CreatedAt,
                CreatedBy = session.CreatedBy,
                AnalysisRecordId = session.AnalysisRecordId,
                Sensors = session.Sensors,
                Notices = session.Notices,
                InitialAnalysis = session.InitialAnalysis,
                Messages = session.Messages
            };
        }

        private sealed record ChatMessage(string Role, string Content);

        private class HistoryAiSessionState
        {
            public string SessionId { get; set; } = string.Empty;
            public int BridgeId { get; set; }
            public string AnalysisScope { get; set; } = HistoryAiAnalysisScopes.SameType;
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public DateTime CreatedAt { get; set; }
            public int CreatedBy { get; set; }
            public int? AnalysisRecordId { get; set; }
            public List<HistoryAiTargetSensorDto> RequestedSensors { get; set; } = new();
            public List<HistoryAiTargetSensorDto> Sensors { get; set; } = new();
            public List<string> Notices { get; set; } = new();
            public HistoryAiAnalysisResultDto InitialAnalysis { get; set; } = new();
            public string DatasetSummaryJson { get; set; } = string.Empty;
            public List<HistoryAiChatMessageDto> Messages { get; set; } = new();
        }

        private class HistoryAiSensorSummary
        {
            public Sensor Sensor { get; set; } = null!;
            public int SampleCount { get; set; }
            public decimal? MaxValue { get; set; }
            public DateTime? MaxValueTime { get; set; }
            public decimal? MinValue { get; set; }
            public DateTime? MinValueTime { get; set; }
            public decimal AvgValue { get; set; }
            public decimal StdDev { get; set; }
            public int AlarmCount { get; set; }
            public decimal? LatestValue { get; set; }
            public DateTime? LatestRecordTime { get; set; }
            public string TrendDirection { get; set; } = string.Empty;
            public List<string> NotableTimeWindows { get; set; } = new();
            public decimal? DominantFrequency { get; set; }
            public decimal? PeakAmplitude { get; set; }
            public string FrequencyBandSummary { get; set; } = string.Empty;
            public HistoryAiTargetSensorDto Target { get; set; } = new();

            public object PromptPayload => new
            {
                sensorId = Sensor.SensorId,
                sensorCode = Sensor.SensorCode,
                sensorType = Sensor.SensorType?.TypeName ?? "Unknown",
                location = Sensor.Location,
                unit = Sensor.SensorType?.Unit,
                threshold = Sensor.MaxRange,
                sampleCount = SampleCount,
                max = MaxValue,
                maxTime = MaxValueTime,
                min = MinValue,
                minTime = MinValueTime,
                avg = AvgValue,
                stdDev = StdDev,
                alarmCount = AlarmCount,
                latestValue = LatestValue,
                latestRecordTime = LatestRecordTime,
                trendDirection = TrendDirection,
                notableTimeWindows = NotableTimeWindows,
                dominantFrequency = DominantFrequency,
                peakAmplitude = PeakAmplitude,
                frequencyBandSummary = FrequencyBandSummary
            };
        }

        private class HistoryAiDataPoint
        {
            public DateTime Timestamp { get; set; }
            public decimal? Value { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal? Frequency { get; set; }
        }
    }
}

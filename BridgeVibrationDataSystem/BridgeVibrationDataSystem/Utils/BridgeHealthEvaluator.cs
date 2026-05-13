using BridgeVibrationDataSystem.Models.BridgeHealth;
using BridgeVibrationDataSystem.Models.SensorData;

namespace BridgeVibrationDataSystem.Utils
{
    /// <summary>
    /// 桥梁健康状态评估工具类
    /// </summary>
    public static class BridgeHealthEvaluator
    {
        // 各传感器类别权重（基于层次分析法）
        private static readonly Dictionary<SensorCategory, double> CategoryWeights = new()
        {
            { SensorCategory.Vibration, 0.30 },    // 振动最重要
            { SensorCategory.Strain, 0.25 },       // 应变次之
            { SensorCategory.Displacement, 0.20 }, // 位移重要
            { SensorCategory.WindSpeed, 0.10 },    // 环境影响
            { SensorCategory.Temperature, 0.08 },  // 温度影响
            { SensorCategory.Humidity, 0.04 },     // 湿度影响
            { SensorCategory.Pressure, 0.03 }      // 压力影响较小
        };

        // 预警等级扣分系数
        private static readonly Dictionary<AlertLevel, double> AlertLevelScores = new()
        {
            { AlertLevel.Normal, 100 },   // 正常得满分
            { AlertLevel.Blue, 85 },      // 蓝色预警扣15分
            { AlertLevel.Yellow, 65 },    // 黄色预警扣35分
            { AlertLevel.Orange, 40 },    // 橙色预警扣60分
            { AlertLevel.Red, 15 }        // 红色预警扣85分
        };
         
        /// <summary>
        /// 评估桥梁健康状态
        /// </summary>
        public static BridgeHealthAssessment AssessBridgeHealth(List<SensorDataBase> sensorDataList)
        {
            var assessment = new BridgeHealthAssessment
            {
                AssessmentTime = DateTime.Now,
                AlertSensors = new List<SensorAlertInfo>(),
                Recommendations = new List<string>(),
                CategoryStatusMap = new Dictionary<SensorCategory, CategoryStatus>()
            };

            if (sensorDataList == null || sensorDataList.Count == 0)
            {
                assessment.OverallStatus = BridgeHealthStatus.Healthy;
                assessment.HealthScore = 100;
                assessment.Conclusion = "暂无传感器数据";
                return assessment;
            }

            // 分析每个传感器
            var categoryGroups = sensorDataList.GroupBy(s => GetSensorCategory(s.SensorType)).ToList();
            double totalWeightedScore = 0;
            double totalWeight = 0;

            foreach (var group in categoryGroups)
            {
                var category = group.Key;
                var categoryStatus = AnalyzeCategory(category, group.ToList());
                assessment.CategoryStatusMap[category] = categoryStatus;

                // 计算加权得分
                double weight = CategoryWeights.GetValueOrDefault(category, 0.05);
                double categoryScore = CalculateCategoryScore(categoryStatus);
                totalWeightedScore += categoryScore * weight;
                totalWeight += weight;

                // 收集预警信息
                foreach (var sensor in group)
                {
                    var alertInfo = AnalyzeSensor(sensor, category);
                    if (alertInfo.AlertLevel != AlertLevel.Normal)
                    {
                        assessment.AlertSensors.Add(alertInfo);
                    }
                }
            }

            // 计算最终健康评分
            assessment.HealthScore = totalWeight > 0 ? totalWeightedScore / totalWeight : 100;
            assessment.HealthScore = Math.Max(0, Math.Min(100, assessment.HealthScore));

            // 确定整体状态
            assessment.OverallStatus = DetermineHealthStatus(assessment.HealthScore, assessment.AlertSensors);
            assessment.MaxAlertLevel = assessment.AlertSensors.Count > 0
                ? assessment.AlertSensors.Max(a => a.AlertLevel)
                : AlertLevel.Normal;

            assessment.NormalSensorCount = sensorDataList.Count - assessment.AlertSensors.Count;
            assessment.AlertSensorCount = assessment.AlertSensors.Count;

            // 生成评估结论和建议
            GenerateConclusionAndRecommendations(assessment);

            return assessment;
        }

        /// <summary>
        /// 分析传感器类别状态
        /// </summary>
        private static CategoryStatus AnalyzeCategory(SensorCategory category, List<SensorDataBase> sensors)
        {
            var status = new CategoryStatus
            {
                Category = category,
                CategoryName = GetCategoryName(category),
                SensorCount = sensors.Count,
                NormalCount = 0,
                AlertCount = 0,
                MaxAlertLevel = AlertLevel.Normal
            };

            double sumValue = 0;
            int valueCount = 0;

            foreach (var sensor in sensors)
            {
                var alertLevel = GetSensorAlertLevel(sensor, category);
                if (alertLevel == AlertLevel.Normal)
                {
                    status.NormalCount++;
                }
                else
                {
                    status.AlertCount++;
                    if (alertLevel > status.MaxAlertLevel)
                    {
                        status.MaxAlertLevel = alertLevel;
                    }
                }

                // 计算平均值
                double? value = GetSensorValue(sensor);
                if (value.HasValue)
                {
                    sumValue += Math.Abs(value.Value);
                    valueCount++;
                }
            }

            status.AverageValue = valueCount > 0 ? sumValue / valueCount : 0;
            return status;
        }

        /// <summary>
        /// 计算类别得分
        /// </summary>
        private static double CalculateCategoryScore(CategoryStatus status)
        {
            if (status.SensorCount == 0) return 100;

            double normalRatio = (double)status.NormalCount / status.SensorCount;
            double alertPenalty = status.MaxAlertLevel switch
            {
                AlertLevel.Normal => 0,
                AlertLevel.Blue => 10,
                AlertLevel.Yellow => 25,
                AlertLevel.Orange => 45,
                AlertLevel.Red => 70,
                _ => 0
            };

            return Math.Max(0, 100 * normalRatio - alertPenalty);
        }

        /// <summary>
        /// 分析单个传感器
        /// </summary>
        private static SensorAlertInfo AnalyzeSensor(SensorDataBase sensor, SensorCategory category)
        {
            var alertInfo = new SensorAlertInfo
            {
                SensorId = sensor.SensorId,
                SensorType = sensor.SensorType,
                Category = category,
                Timestamp = sensor.Timestamp,
                AlertLevel = GetSensorAlertLevel(sensor, category)
            };

            double? value = GetSensorValue(sensor);
            if (value.HasValue)
            {
                alertInfo.Value = value.Value;
                alertInfo.AlertDescription = GenerateAlertDescription(sensor, category, alertInfo.AlertLevel, value.Value);
                alertInfo.SuggestedAction = GetSuggestedAction(category, alertInfo.AlertLevel);
            }

            return alertInfo;
        }

        /// <summary>
        /// 获取传感器预警等级
        /// </summary>
        private static AlertLevel GetSensorAlertLevel(SensorDataBase sensor, SensorCategory category)
        {
            double? value = GetSensorValue(sensor);
            if (!value.HasValue) return AlertLevel.Normal;

            var thresholds = ThresholdConfig.GetAllThresholds();
            if (!thresholds.TryGetValue(category, out var threshold))
                return AlertLevel.Normal;

            return threshold.GetAlertLevel(value.Value);
        }

        /// <summary>
        /// 获取传感器数值
        /// </summary>
        private static double? GetSensorValue(SensorDataBase sensor)
        {
            return sensor switch
            {
                TemperatureSensorData t => t.Temperature,
                HumiditySensorData h => h.Humidity,
                WindSpeedSensorData w => w.WindSpeed,
                PressureSensorData p => p.Pressure,
                VibrationSensorData v => Math.Max(Math.Max(Math.Abs(v.AccelerationX), Math.Abs(v.AccelerationY)), Math.Abs(v.AccelerationZ)),
                TrafficSensorData tr => tr.VehicleCount,
                _ => null
            };
        }

        /// <summary>
        /// 根据传感器类型获取类别
        /// </summary>
        private static SensorCategory GetSensorCategory(string sensorType)
        {
            return sensorType?.ToUpper() switch
            {
                "VIBRATION" => SensorCategory.Vibration,
                "TEMPERATURE" => SensorCategory.Temperature,
                "HUMIDITY" => SensorCategory.Humidity,
                "WINDSPEED" => SensorCategory.WindSpeed,
                "PRESSURE" => SensorCategory.Pressure,
                "TRAFFIC" => SensorCategory.Traffic,
                _ => SensorCategory.Vibration
            };
        }

        /// <summary>
        /// 获取类别名称
        /// </summary>
        private static string GetCategoryName(SensorCategory category)
        {
            return category switch
            {
                SensorCategory.Vibration => "振动监测",
                SensorCategory.Strain => "应变监测",
                SensorCategory.Displacement => "位移监测",
                SensorCategory.Temperature => "温度监测",
                SensorCategory.Humidity => "湿度监测",
                SensorCategory.WindSpeed => "风速监测",
                SensorCategory.Pressure => "压力监测",
                SensorCategory.Traffic => "交通监测",
                _ => "未知监测"
            };
        }

        /// <summary>
        /// 确定健康状态
        /// </summary>
        private static BridgeHealthStatus DetermineHealthStatus(double score, List<SensorAlertInfo> alerts)
        {
            var maxAlert = alerts.Count > 0 ? alerts.Max(a => a.AlertLevel) : AlertLevel.Normal;

            return maxAlert switch
            {
                AlertLevel.Red => BridgeHealthStatus.SevereDamage,
                AlertLevel.Orange => BridgeHealthStatus.ModerateDamage,
                AlertLevel.Yellow => BridgeHealthStatus.LightDamage,
                AlertLevel.Blue => BridgeHealthStatus.SubHealthy,
                _ => score >= 90 ? BridgeHealthStatus.Healthy :
                     score >= 75 ? BridgeHealthStatus.SubHealthy :
                     score >= 60 ? BridgeHealthStatus.LightDamage :
                     score >= 40 ? BridgeHealthStatus.ModerateDamage :
                     BridgeHealthStatus.SevereDamage
            };
        }

        /// <summary>
        /// 生成预警描述
        /// </summary>
        private static string GenerateAlertDescription(SensorDataBase sensor, SensorCategory category, AlertLevel level, double value)
        {
            if (level == AlertLevel.Normal) return "正常";

            string levelDesc = level switch
            {
                AlertLevel.Blue => "注意",
                AlertLevel.Yellow => "警告",
                AlertLevel.Orange => "严重",
                AlertLevel.Red => "危险",
                _ => "未知"
            };

            string valueDesc = category switch
            {
                SensorCategory.Vibration => $"加速度 {value:F4} m/s²",
                SensorCategory.Temperature => $"温度 {value:F1}°C",
                SensorCategory.Humidity => $"湿度 {value:F1}%RH",
                SensorCategory.WindSpeed => $"风速 {value:F1} m/s",
                SensorCategory.Pressure => $"压力 {value:F1} hPa",
                SensorCategory.Traffic => $"车辆数 {value:F0}",
                _ => $"数值 {value:F2}"
            };

            return $"[{levelDesc}] {sensor.SensorId} {valueDesc} 超出正常范围";
        }

        /// <summary>
        /// 获取建议措施
        /// </summary>
        private static string GetSuggestedAction(SensorCategory category, AlertLevel level)
        {
            if (level == AlertLevel.Normal) return "无需处理";

            string categoryAction = category switch
            {
                SensorCategory.Vibration => "检查结构振动源，评估结构稳定性",
                SensorCategory.Strain => "检查结构应力分布，关注裂缝发展",
                SensorCategory.Displacement => "监测变形趋势，检查支座状态",
                SensorCategory.Temperature => "关注温度应力影响",
                SensorCategory.Humidity => "检查防腐涂层状态",
                SensorCategory.WindSpeed => "关注风荷载影响，必要时限制通行",
                SensorCategory.Pressure => "关注气象变化",
                _ => "加强监测"
            };

            string levelAction = level switch
            {
                AlertLevel.Blue => "建议日常巡检时关注",
                AlertLevel.Yellow => "建议安排专项检查",
                AlertLevel.Orange => "建议立即进行检查评估",
                AlertLevel.Red => "建议立即采取应急措施，限制通行",
                _ => ""
            };

            return $"{categoryAction}；{levelAction}";
        }

        /// <summary>
        /// 生成评估结论和建议
        /// </summary>
        private static void GenerateConclusionAndRecommendations(BridgeHealthAssessment assessment)
        {
            // 生成结论
            assessment.Conclusion = assessment.OverallStatus switch
            {
                BridgeHealthStatus.Healthy => $"桥梁整体健康状态良好，健康评分 {assessment.HealthScore:F1} 分，各监测指标正常。",
                BridgeHealthStatus.SubHealthy => $"桥梁处于亚健康状态，健康评分 {assessment.HealthScore:F1} 分，存在轻微异常，建议关注。",
                BridgeHealthStatus.LightDamage => $"桥梁存在轻度损伤，健康评分 {assessment.HealthScore:F1} 分，建议安排检查维护。",
                BridgeHealthStatus.ModerateDamage => $"桥梁存在中度损伤，健康评分 {assessment.HealthScore:F1} 分，需要立即处理。",
                BridgeHealthStatus.SevereDamage => $"桥梁存在严重损伤，健康评分 {assessment.HealthScore:F1} 分，处于危险状态，需紧急处理！",
                _ => "评估状态未知"
            };

            // 生成建议
            if (assessment.AlertSensors.Count > 0)
            {
                var groupedAlerts = assessment.AlertSensors
                    .GroupBy(a => a.AlertLevel)
                    .OrderByDescending(g => g.Key);

                foreach (var group in groupedAlerts)
                {
                    if (group.Key == AlertLevel.Normal) continue;

                    var sensorTypes = group.Select(a => a.SensorType).Distinct();
                    string sensors = string.Join(", ", sensorTypes);

                    string recommendation = group.Key switch
                    {
                        AlertLevel.Red => $"【紧急】{sensors} 等传感器出现红色预警，建议立即采取应急措施！",
                        AlertLevel.Orange => $"【重要】{sensors} 等传感器出现橙色预警，建议立即检查。",
                        AlertLevel.Yellow => $"【注意】{sensors} 等传感器出现黄色预警，建议安排检查。",
                        AlertLevel.Blue => $"{sensors} 等传感器出现蓝色预警，建议日常关注。",
                        _ => $"{sensors} 等传感器异常，建议关注。"
                    };

                    assessment.Recommendations.Add(recommendation);
                }
            }
            else
            {
                assessment.Recommendations.Add("所有传感器数据正常，继续保持定期监测。");
            }

            // 添加各类别状态摘要
            foreach (var categoryStatus in assessment.CategoryStatusMap.Values)
            {
                if (categoryStatus.MaxAlertLevel != AlertLevel.Normal)
                {
                    assessment.Recommendations.Add(
                        $"{categoryStatus.CategoryName}：{categoryStatus.AlertCount}/{categoryStatus.SensorCount} 个传感器异常，" +
                        $"最高预警等级：{GetAlertLevelName(categoryStatus.MaxAlertLevel)}");
                }
            }
        }

        /// <summary>
        /// 获取预警等级名称
        /// </summary>
        private static string GetAlertLevelName(AlertLevel level)
        {
            return level switch
            {
                AlertLevel.Normal => "正常",
                AlertLevel.Blue => "蓝色预警",
                AlertLevel.Yellow => "黄色预警",
                AlertLevel.Orange => "橙色预警",
                AlertLevel.Red => "红色预警",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取健康状态名称
        /// </summary>
        public static string GetHealthStatusName(BridgeHealthStatus status)
        {
            return status switch
            {
                BridgeHealthStatus.Healthy => "健康",
                BridgeHealthStatus.SubHealthy => "亚健康",
                BridgeHealthStatus.LightDamage => "轻度损伤",
                BridgeHealthStatus.ModerateDamage => "中度损伤",
                BridgeHealthStatus.SevereDamage => "严重损伤",
                _ => "未知"
            };
        }

        /// <summary>
        /// 获取健康状态颜色
        /// </summary>
        public static ConsoleColor GetHealthStatusColor(BridgeHealthStatus status)
        {
            return status switch
            {
                BridgeHealthStatus.Healthy => ConsoleColor.Green,
                BridgeHealthStatus.SubHealthy => ConsoleColor.Cyan,
                BridgeHealthStatus.LightDamage => ConsoleColor.Yellow,
                BridgeHealthStatus.ModerateDamage => ConsoleColor.DarkYellow,
                BridgeHealthStatus.SevereDamage => ConsoleColor.Red,
                _ => ConsoleColor.White
            };
        }

        /// <summary>
        /// 获取预警等级颜色
        /// </summary>
        public static ConsoleColor GetAlertLevelColor(AlertLevel level)
        {
            return level switch
            {
                AlertLevel.Normal => ConsoleColor.Green,
                AlertLevel.Blue => ConsoleColor.Cyan,
                AlertLevel.Yellow => ConsoleColor.Yellow,
                AlertLevel.Orange => ConsoleColor.DarkYellow,
                AlertLevel.Red => ConsoleColor.Red,
                _ => ConsoleColor.White
            };
        }
    }
}

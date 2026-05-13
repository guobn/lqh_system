using BridgeVibrationDataSystem.Models.BridgeHealth;
using BridgeVibrationDataSystem.Models.SensorData;

namespace BridgeVibrationDataSystem.Utils
{
    /// <summary>
    /// 桥梁健康状态控制台输出工具类
    /// </summary>
    public static class BridgeHealthConsolePrinter
    {
        private const int BoxWidth = 80;

        /// <summary>
        /// 打印桥梁健康评估报告
        /// </summary>
        public static void PrintHealthAssessment(BridgeHealthAssessment assessment)
        {
            Console.WriteLine();
            PrintSeparator('=');
            PrintCentered("桥梁健康状态评估报告");
            PrintSeparator('=');

            // 基本信息
            PrintSection("评估信息");
            PrintKeyValue("评估时间", assessment.AssessmentTime.ToString("yyyy-MM-dd HH:mm:ss"));
            PrintKeyValue("传感器总数", $"{assessment.NormalSensorCount + assessment.AlertSensorCount} 个");
            PrintKeyValue("正常传感器", $"{assessment.NormalSensorCount} 个", ConsoleColor.Green);
            PrintKeyValue("异常传感器", $"{assessment.AlertSensorCount} 个",
                assessment.AlertSensorCount > 0 ? ConsoleColor.Red : ConsoleColor.Green);

            // 健康状态
            PrintSection("健康状态");
            PrintHealthStatusBox(assessment.OverallStatus, assessment.HealthScore);

            // 预警等级
            PrintSection("预警等级");
            PrintAlertLevelBox(assessment.MaxAlertLevel);

            // 各类别状态
            if (assessment.CategoryStatusMap.Count > 0)
            {
                PrintSection("各类别监测状态");
                foreach (var categoryStatus in assessment.CategoryStatusMap.Values)
                {
                    PrintCategoryStatus(categoryStatus);
                }
            }

            // 异常传感器详情
            if (assessment.AlertSensors.Count > 0)
            {
                PrintSection("异常传感器详情");
                PrintAlertSensors(assessment.AlertSensors);
            }

            // 评估结论
            PrintSection("评估结论");
            PrintWrappedText(assessment.Conclusion);

            // 建议措施
            PrintSection("建议措施");
            foreach (var recommendation in assessment.Recommendations)
            {
                PrintBulletPoint(recommendation);
            }

            PrintSeparator('=');
            Console.WriteLine();
        }

        /// <summary>
        /// 打印传感器数据摘要
        /// </summary>
        public static void PrintSensorDataSummary(List<SensorDataBase> sensorDataList)
        {
            if (sensorDataList == null || sensorDataList.Count == 0) return;

            PrintSeparator('-');
            PrintCentered("传感器数据摘要");
            PrintSeparator('-');

            var grouped = sensorDataList.GroupBy(s => s.SensorType).ToList();
            foreach (var group in grouped)
            {
                var sensors = group.ToList();
                var statusColor = sensors.All(s => s.SensorStatus == "NORMAL") ? ConsoleColor.Green : ConsoleColor.Yellow;

                Console.Write("  ");
                SetColor(statusColor);
                Console.Write($"● {group.Key,-12}");
                ResetColor();
                Console.WriteLine($" : {sensors.Count,3} 个传感器 | 状态: {string.Join(", ", sensors.Select(s => s.SensorStatus).Distinct())}");
            }

            PrintSeparator('-');
        }

        /// <summary>
        /// 打印健康状态框
        /// </summary>
        private static void PrintHealthStatusBox(BridgeHealthStatus status, double score)
        {
            var statusName = BridgeHealthEvaluator.GetHealthStatusName(status);
            var statusColor = BridgeHealthEvaluator.GetHealthStatusColor(status);

            // 状态框
            Console.WriteLine();
            Console.Write("  ");
            PrintBoxTop();
            Console.Write("  ");
            PrintBoxLine($" 状态: {statusName,-8} ", statusColor);
            Console.Write("  ");
            PrintBoxLine($" 评分: {score,6:F1} 分 ", score >= 80 ? ConsoleColor.Green : score >= 60 ? ConsoleColor.Yellow : ConsoleColor.Red);
            Console.Write("  ");
            PrintBoxBottom();
            Console.WriteLine();
        }

        /// <summary>
        /// 打印预警等级框
        /// </summary>
        private static void PrintAlertLevelBox(AlertLevel level)
        {
            var levelName = GetAlertLevelDisplayName(level);
            var levelColor = BridgeHealthEvaluator.GetAlertLevelColor(level);

            Console.Write("  ");
            SetColor(levelColor);
            Console.WriteLine($"▶ 最高预警等级: {levelName}");
            ResetColor();

            // 预警等级图例
            Console.WriteLine();
            Console.WriteLine("  预警等级图例:");
            PrintAlertLevelLegend();
        }

        /// <summary>
        /// 打印预警等级图例
        /// </summary>
        private static void PrintAlertLevelLegend()
        {
            var levels = new[]
            {
                (AlertLevel.Normal, "正常", ConsoleColor.Green),
                (AlertLevel.Blue, "蓝色预警 (注意)", ConsoleColor.Cyan),
                (AlertLevel.Yellow, "黄色预警 (警告)", ConsoleColor.Yellow),
                (AlertLevel.Orange, "橙色预警 (严重)", ConsoleColor.DarkYellow),
                (AlertLevel.Red, "红色预警 (危险)", ConsoleColor.Red)
            };

            foreach (var (level, name, color) in levels)
            {
                Console.Write("    ");
                SetColor(color);
                Console.Write("■");
                ResetColor();
                Console.WriteLine($" {name}");
            }
        }

        /// <summary>
        /// 打印类别状态
        /// </summary>
        private static void PrintCategoryStatus(CategoryStatus status)
        {
            var alertColor = BridgeHealthEvaluator.GetAlertLevelColor(status.MaxAlertLevel);

            Console.Write("  ");
            SetColor(alertColor);
            Console.Write($"● {status.CategoryName,-10}");
            ResetColor();

            Console.Write($" | 传感器: {status.SensorCount,2} 个");
            Console.Write($" | 正常: {status.NormalCount,2} 个");

            if (status.AlertCount > 0)
            {
                SetColor(ConsoleColor.Red);
                Console.Write($" | 异常: {status.AlertCount,2} 个");
                ResetColor();
            }
            else
            {
                Console.Write($" | 异常: {status.AlertCount,2} 个");
            }

            Console.Write($" | 平均值: {status.AverageValue,8:F2}");
            Console.WriteLine();
        }

        /// <summary>
        /// 打印异常传感器列表
        /// </summary>
        private static void PrintAlertSensors(List<SensorAlertInfo> alertSensors)
        {
            // 按预警等级分组
            var grouped = alertSensors
                .GroupBy(a => a.AlertLevel)
                .OrderByDescending(g => g.Key)
                .ToList();

            foreach (var group in grouped)
            {
                if (group.Key == AlertLevel.Normal) continue;

                var color = BridgeHealthEvaluator.GetAlertLevelColor(group.Key);

                foreach (var alert in group)
                {
                    Console.Write("  ");
                    SetColor(color);
                    Console.Write($"[{GetAlertLevelShortName(group.Key)}]");
                    ResetColor();
                    Console.WriteLine($" {alert.SensorId,-12} | {alert.AlertDescription}");

                    if (!string.IsNullOrEmpty(alert.SuggestedAction) && alert.AlertLevel != AlertLevel.Normal)
                    {
                        Console.WriteLine($"         建议: {alert.SuggestedAction}");
                    }
                }
            }
        }

        #region 辅助打印方法

        private static void PrintSeparator(char c)
        {
            Console.WriteLine(new string(c, BoxWidth));
        }

        private static void PrintCentered(string text)
        {
            int padding = (BoxWidth - text.Length) / 2;
            Console.WriteLine(new string(' ', padding) + text);
        }

        private static void PrintSection(string title)
        {
            Console.WriteLine();
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine($"【{title}】");
            ResetColor();
        }

        private static void PrintKeyValue(string key, string value, ConsoleColor? valueColor = null)
        {
            Console.Write($"  {key,-12}: ");
            if (valueColor.HasValue)
            {
                SetColor(valueColor.Value);
                Console.Write(value);
                ResetColor();
            }
            else
            {
                Console.Write(value);
            }
            Console.WriteLine();
        }

        private static void PrintWrappedText(string text)
        {
            const int indent = 2;
            const int maxWidth = BoxWidth - indent;

            var words = text.Split(' ');
            var currentLine = new System.Text.StringBuilder();
            int currentWidth = 0;

            foreach (var word in words)
            {
                if (currentWidth + word.Length + 1 > maxWidth && currentWidth > 0)
                {
                    Console.WriteLine(new string(' ', indent) + currentLine);
                    currentLine.Clear();
                    currentWidth = 0;
                }

                if (currentWidth > 0)
                {
                    currentLine.Append(' ');
                    currentWidth++;
                }

                currentLine.Append(word);
                currentWidth += word.Length;
            }

            if (currentLine.Length > 0)
            {
                Console.WriteLine(new string(' ', indent) + currentLine);
            }
        }

        private static void PrintBulletPoint(string text)
        {
            Console.WriteLine($"  • {text}");
        }

        private static void PrintBoxTop()
        {
            Console.WriteLine("┌" + new string('─', 30) + "┐");
        }

        private static void PrintBoxBottom()
        {
            Console.WriteLine("└" + new string('─', 30) + "┘");
        }

        private static void PrintBoxLine(string text, ConsoleColor color)
        {
            Console.Write("│");
            SetColor(color);
            Console.Write(text.PadRight(30));
            ResetColor();
            Console.WriteLine("│");
        }

        private static void SetColor(ConsoleColor color)
        {
            Console.ForegroundColor = color;
        }

        private static void ResetColor()
        {
            Console.ResetColor();
        }

        private static string GetAlertLevelDisplayName(AlertLevel level)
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

        private static string GetAlertLevelShortName(AlertLevel level)
        {
            return level switch
            {
                AlertLevel.Normal => "正常",
                AlertLevel.Blue => "蓝色",
                AlertLevel.Yellow => "黄色",
                AlertLevel.Orange => "橙色",
                AlertLevel.Red => "红色",
                _ => "未知"
            };
        }

        #endregion
    }
}

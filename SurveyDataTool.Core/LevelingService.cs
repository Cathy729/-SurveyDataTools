using System;
using System.Collections.Generic;
using System.Linq;

namespace SurveyDataTool.Core
{
    // ========== 输入数据模型（保持不变） ==========
    public class LevelingInput
    {
        public List<LevelingSegment> Segments { get; set; }
        public List<LevelingControlPoint> ControlPoints { get; set; }
        public string RouteType { get; set; }  // "affix" 或 "closed"
        public string CorrectionMethod { get; set; } = "distance";
        // 可选：限差参数，单位米，若不提供则自动计算
        public double? Tolerance { get; set; }
    }

    public class LevelingSegment
    {
        public int SegmentId { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public double Dh { get; set; }
        public double DistKm { get; set; }
    }

    public class LevelingControlPoint
    {
        public string Point { get; set; }
        public double H { get; set; }
    }

    // ========== 输出结果模型（增加一行起点记录） ==========
    public class LevelingResult
    {
        public double ClosureError { get; set; }
        public bool IsPass { get; set; }
        public List<LevelingResultRow> ResultTable { get; set; }
        public List<string> Warnings { get; set; }
        public double ToleranceUsed { get; set; } // 实际使用的限差值
    }

    public class LevelingResultRow
    {
        public string Point { get; set; }
        public double AdjustedH { get; set; }
        public double Correction { get; set; }
    }

    // ========== 服务实现（修正版） ==========
    public static class LevelingService
    {
        public static LevelingResult Calculate(LevelingInput input)
        {
            var result = new LevelingResult
            {
                Warnings = new List<string>(),
                ResultTable = new List<LevelingResultRow>()
            };

            // 1. 基础非空校验
            if (input.Segments == null || input.Segments.Count == 0)
            {
                result.Warnings.Add("没有观测段数据");
                return result;
            }
            if (input.ControlPoints == null || input.ControlPoints.Count == 0)
            {
                result.Warnings.Add("没有已知控制点数据");
                return result;
            }

            // 2. 点名链连续性校验（测段之间必须首尾相连）
            for (int i = 0; i < input.Segments.Count - 1; i++)
            {
                if (input.Segments[i].To != input.Segments[i + 1].From)
                {
                    result.Warnings.Add($"测段 {input.Segments[i].SegmentId} 的终点 '{input.Segments[i].To}' 与下一测段 {input.Segments[i + 1].SegmentId} 的起点 '{input.Segments[i + 1].From}' 不一致，路线不连续");
                }
            }

            // 3. 构建已知点字典
            var knownDict = input.ControlPoints.ToDictionary(cp => cp.Point, cp => cp.H);

            string startPoint = input.Segments.First().From;
            string endPoint = input.Segments.Last().To;

            // 4. 闭合路线特殊检查：起点终点应同名（理论上）
            string routeTypeCheck = input.RouteType?.ToLowerInvariant() ?? "";
            if (routeTypeCheck == "closed" && startPoint != endPoint)
            {
                result.Warnings.Add($"闭合路线起点 '{startPoint}' 与终点 '{endPoint}' 不一致，将强制作为闭合路线计算，但建议检查数据");
            }

            // 5. 计算理论高差和、起点高程
            double theoreticalSum = 0;
            double startElevation = 0;
            bool hasValidStartEnd = true;

            // 标准化路线类型（大小写不敏感）
            string routeType = input.RouteType?.ToLowerInvariant() ?? "";

            if (routeType == "affix")
            {
                if (!knownDict.ContainsKey(startPoint))
                {
                    result.Warnings.Add($"附合路线起点 {startPoint} 高程未知");
                    hasValidStartEnd = false;
                }
                if (!knownDict.ContainsKey(endPoint))
                {
                    result.Warnings.Add($"附合路线终点 {endPoint} 高程未知");
                    hasValidStartEnd = false;
                }
                if (hasValidStartEnd)
                {
                    startElevation = knownDict[startPoint];
                    double endElevation = knownDict[endPoint];
                    theoreticalSum = endElevation - startElevation;
                }
            }
            else if (routeType == "closed")
            {
                if (!knownDict.ContainsKey(startPoint))
                {
                    result.Warnings.Add($"闭合路线起点 {startPoint} 高程未知");
                    hasValidStartEnd = false;
                }
                else
                {
                    startElevation = knownDict[startPoint];
                }
                theoreticalSum = 0; // 闭合环理论高差为0
            }
            else
            {
                result.Warnings.Add($"未知路线类型: {input.RouteType}，仅支持 affix 或 closed");
                return result;
            }

            if (!hasValidStartEnd) return result;

            // 6. 实测高差和
            double measuredSum = input.Segments.Sum(s => s.Dh);

            // 7. 闭合差 = 实测 - 理论
            double closure = measuredSum - theoreticalSum;
            result.ClosureError = closure;

            // 8. 确定改正分配权重（优先按距离，若无距离则按段数）
            double totalDist = input.Segments.Sum(s => s.DistKm);
            string correctionMethod = input.CorrectionMethod?.ToLowerInvariant() ?? "distance";
            bool useDistance = (correctionMethod == "distance") && totalDist > 1e-9;
            double totalWeight = useDistance ? totalDist : input.Segments.Count;

            // 9. 逐段计算并推求高程
            double currentH = startElevation;
            // 先添加起点高程到成果表（改正数为0）
            result.ResultTable.Add(new LevelingResultRow
            {
                Point = startPoint,
                AdjustedH = startElevation,
                Correction = 0.0
            });

            for (int i = 0; i < input.Segments.Count; i++)
            {
                var seg = input.Segments[i];
                double weight = useDistance ? seg.DistKm : 1.0;
                double correction = -closure * weight / totalWeight;
                double correctedDh = seg.Dh + correction;
                currentH += correctedDh;

                result.ResultTable.Add(new LevelingResultRow
                {
                    Point = seg.To,
                    AdjustedH = currentH,
                    Correction = correction
                });
            }

            // 10. 附合路线终点高程检验 & 闭合路线闭合差检验
            if (routeType == "affix")
            {
                double expectedEndH = knownDict[endPoint];
                if (Math.Abs(currentH - expectedEndH) > 1e-6)
                {
                    result.Warnings.Add($"附合路线终点高程 {currentH:F4} 与已知 {expectedEndH:F4} 不一致，相差 {currentH - expectedEndH:F6} m（可能是舍入误差）");
                }
            }
            else // 闭合路线
            {
                // 理论上终点应等于起点，若不等则发出警告（显示剩余闭合差）
                if (Math.Abs(currentH - startElevation) > 1e-6)
                {
                    result.Warnings.Add($"闭合路线终点高程 {currentH:F4} 与起点 {startElevation:F4} 不一致，剩余闭合差 {currentH - startElevation:F6} m");
                }
            }

            // 11. 计算限差（若用户未提供则自动计算）
            double tolerance;
            if (input.Tolerance.HasValue && input.Tolerance.Value > 0)
            {
                tolerance = input.Tolerance.Value;
            }
            else
            {
                // 按四等水准限差公式：±20√L (L为路线长度km) 或 ±10√n (n为测站数)
                // 这里按长度计算，若总长为0则按测站数
                if (totalDist > 1e-9)
                {
                    tolerance = 0.020 * Math.Sqrt(totalDist); // 20mm * sqrt(L km)
                }
                else
                {
                    tolerance = 0.010 * Math.Sqrt(input.Segments.Count); // 10mm * sqrt(n)
                }
                // 保证最小限差为1mm
                if (tolerance < 0.001) tolerance = 0.001;
            }
            result.ToleranceUsed = tolerance;
            result.IsPass = Math.Abs(closure) <= tolerance;

            if (!result.IsPass)
            {
                result.Warnings.Add($"闭合差 {closure:F4} m 超限，限差 {tolerance:F4} m");
            }

            return result;
        }
    }
}
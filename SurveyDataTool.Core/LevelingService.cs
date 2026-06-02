using System.Collections.Generic;

namespace SurveyDataTool.Core
{
    // ========== 输入数据模型 ==========
    public class LevelingInput
    {
        public List<LevelingSegment> Segments { get; set; }
        public List<LevelingControlPoint> ControlPoints { get; set; }
        public string RouteType { get; set; }  // "affix" 或 "closed"
        public string CorrectionMethod { get; set; } = "distance";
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

    // ========== 输出结果模型 ==========
    public class LevelingResult
    {
        public double ClosureError { get; set; }
        public bool IsPass { get; set; }
        public List<LevelingResultRow> ResultTable { get; set; }
        public List<string> Warnings { get; set; }
    }

    public class LevelingResultRow
    {
        public string Point { get; set; }
        public double AdjustedH { get; set; }
        public double Correction { get; set; }
    }

    // ========== 服务接口 ==========
    public static class LevelingService
    {
        public static LevelingResult Calculate(LevelingInput input)
        {
            var result = new LevelingResult
            {
                Warnings = new List<string>(),
                ResultTable = new List<LevelingResultRow>()
            };

            // 1. 基础校验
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

            // 2. 构建已知点字典方便查找
            var knownDict = input.ControlPoints.ToDictionary(cp => cp.Point, cp => cp.H);

            // 3. 获取起点和终点点名
            string startPoint = input.Segments.First().From;
            string endPoint = input.Segments.Last().To;

            // 4. 根据路线类型计算理论高差和、起点高程
            double theoreticalSum = 0;
            double startElevation = 0;
            bool hasValidStartEnd = true;

            if (input.RouteType == "affix")  // 附合路线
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
            else if (input.RouteType == "closed") // 闭合路线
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
                theoreticalSum = 0;
            }
            else
            {
                result.Warnings.Add($"未知路线类型: {input.RouteType}，仅支持 affix 或 closed");
                return result;
            }

            if (!hasValidStartEnd)
                return result;

            // 5. 计算实测高差和
            double measuredSum = input.Segments.Sum(s => s.Dh);

            // 6. 闭合差
            double closure = measuredSum - theoreticalSum;
            result.ClosureError = closure;

            // 7. 确定改正分配方式
            double totalDist = input.Segments.Sum(s => s.DistKm);
            bool useDistance = (input.CorrectionMethod == "distance") && totalDist > 0;
            double totalWeight = useDistance ? totalDist : input.Segments.Count;

            // 8. 逐段计算改正数、改正后高差，推求高程
            double currentH = startElevation;
            double accumulatedCorrection = 0; // 用于最后验证（可选）

            for (int i = 0; i < input.Segments.Count; i++)
            {
                var seg = input.Segments[i];
                double weight = useDistance ? seg.DistKm : 1.0;
                double correction = -closure * weight / totalWeight;
                accumulatedCorrection += correction;
                double correctedDh = seg.Dh + correction;
                currentH += correctedDh;

                // 保存成果（每个测段结束的点，即 seg.To）
                result.ResultTable.Add(new LevelingResultRow
                {
                    Point = seg.To,
                    AdjustedH = currentH,
                    Correction = correction
                });
            }

            // 9. 附合路线终点高程应与已知终点一致（理论上）
            if (input.RouteType == "affix")
            {
                double expectedEndH = knownDict[endPoint];
                if (System.Math.Abs(currentH - expectedEndH) > 1e-6)
                {
                    result.Warnings.Add($"附合路线终点高程 {currentH:F4} 与已知 {expectedEndH:F4} 不一致，可能是改正分配舍入误差");
                }
            }
            else // 闭合路线：最终高程应回到起点高程
            {
                if (System.Math.Abs(currentH - startElevation) > 1e-6)
                {
                    result.Warnings.Add($"闭合路线终点高程 {currentH:F4} 与起点 {startElevation:F4} 不一致，闭合差应为 {closure:F4}");
                }
            }

            // 10. 判断是否合格（允许闭合差绝对值小于某个限差，这里简单设为 10mm）
            // 根据实际需要可以改为用户输入的限差，暂时按闭合差 <= 0.010m 算合格
            const double tolerance = 0.010;
            result.IsPass = System.Math.Abs(closure) <= tolerance;

            return result;
        }
    }
}
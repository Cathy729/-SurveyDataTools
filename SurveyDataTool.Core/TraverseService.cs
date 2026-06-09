using System;
using System.Collections.Generic;
using System.Linq;

namespace SurveyDataTool.Core
{
    /// <summary>
    /// 闭合导线平差服务（右角法）
    /// 角度单位：度（小数），边长单位：米
    /// </summary>
    public static class TraverseService
    {
        /// <summary>
        /// 闭合导线平差计算主入口
        /// </summary>
        /// <param name="edges">导线边列表（按行走顺序，最后一条边的终点必须等于第一条边的起点）</param>
        /// <param name="startX">起始点X坐标（北坐标）</param>
        /// <param name="startY">起始点Y坐标（东坐标）</param>
        /// <param name="startAzimuth">起始方位角（度，从北顺时针）</param>
        /// <returns>平差结果，包含角度闭合差、坐标闭合差、平差点坐标等</returns>
        public static TraverseResult Calculate(
            List<TraverseEdge> edges,
            double startX,
            double startY,
            double startAzimuth)
        {
            var result = new TraverseResult
            {
                PointResults = new List<PointResult>(),
                Warnings = new List<string>()
            };

            // ========== 边界校验（新增） ==========
            // 1. 检查边数量
            if (edges == null || edges.Count < 3)
            {
                result.Warnings.Add("导线边数不足3，无法构成闭合导线。");
                return result;
            }

            // 2. 检查角度有效性和边长
            for (int i = 0; i < edges.Count; i++)
            {
                var e = edges[i];
                if (e.Angle < 0 || e.Angle >= 360)
                {
                    result.Warnings.Add($"边 {e.EdgeId} 的右角 {e.Angle} 超出 [0,360) 范围");
                }
                if (e.Length <= 0)
                {
                    result.Warnings.Add($"边 {e.EdgeId} 的边长 {e.Length} 必须大于0");
                }
            }
            if (result.Warnings.Count > 0) return result;

            // 3. 检查点名链是否闭合（最后一个 To 必须等于第一个 From）
            string firstPoint = edges[0].From;
            string lastPoint = edges[edges.Count - 1].To;
            if (lastPoint != firstPoint)
            {
                result.Warnings.Add($"点名链未闭合：起点 {firstPoint}，终点 {lastPoint}。闭合导线必须最后回到起点。");
                return result;
            }

            // 4. 检查起始方位角有效性
            if (startAzimuth < 0 || startAzimuth >= 360)
            {
                result.Warnings.Add($"起始方位角 {startAzimuth} 超出有效范围 [0,360)");
                return result;
            }

            // 5. 检查角度数量与边数量是否匹配（其实 edges 中每个元素都有 Angle，天然匹配，但可检查是否有空值）
            if (edges.Any(e => double.IsNaN(e.Angle) || double.IsInfinity(e.Angle)))
            {
                result.Warnings.Add("检测到无效角度值（NaN或无穷）");
                return result;
            }

            int n = edges.Count;
            if (n < 3)
            {
                result.Warnings.Add("导线边数不足3，无法构成闭合导线");
                return result;
            }

            // ========== 1. 角度闭合差计算与分配 ==========
            // 实测内角和（度）
            double sumMeasured = edges.Sum(e => e.Angle);
            // 闭合导线理论内角和： (n-2)*180°
            double sumTheoretical = (n - 2) * 180.0;
            // 角度闭合差（度）
            double angleErrorDeg = sumMeasured - sumTheoretical;
            // 转换为秒（用于显示和限差比较）
            double angleErrorSec = angleErrorDeg * 3600;
            // 三级导线限差：±24√n 秒
            double angleLimitSec = 24 * Math.Sqrt(n);
            result.AngleClosureError = angleErrorSec;
            result.AnglePass = Math.Abs(angleErrorSec) <= angleLimitSec;

            // 角度改正数：反号平均分配（度）
            double angleCorr = -angleErrorDeg / n;

            // ========== 2. 第一次推算：获取坐标闭合差 ==========
            double azimuth = startAzimuth;
            double totalLength = 0;
            double sumX = 0, sumY = 0;

            for (int i = 0; i < n; i++)
            {
                var e = edges[i];
                totalLength += e.Length;
                // 应用角度改正
                double correctedAngle = e.Angle + angleCorr;
                // 右角递推公式：α后 = α前 + 180° - β右
                azimuth = TraverseCalculatorHelper.CalculateNextAzimuth(azimuth, correctedAngle);
                // 坐标增量
                TraverseCalculatorHelper.CalculateDeltas(e.Length, azimuth, out double dx, out double dy);
                sumX += dx;
                sumY += dy;
            }

            // 坐标闭合差（理论上应闭合，故累加值即为闭合差）
            double fx = sumX;
            double fy = sumY;
            double fp = Math.Sqrt(fx * fx + fy * fy);
            double relative = fp / totalLength;
            result.Fx = fx;
            result.Fy = fy;
            result.Fp = fp;
            result.RelativeClosure = relative;
            // 坐标合格条件：相对闭合差 ≤ 1/2000
            result.PositionPass = relative <= 1.0 / 2000.0;
            if (!result.PositionPass)
                result.Warnings.Add($"相对闭合差超限: 1/{1 / relative:F0} > 1/2000");

            // ========== 3. Bowditch改正数计算 ==========
            List<double> corrX = new List<double>();
            List<double> corrY = new List<double>();
            for (int i = 0; i < n; i++)
            {
                double ratio = edges[i].Length / totalLength;
                // 按边长比例分配闭合差（反号）
                corrX.Add(-fx * ratio);
                corrY.Add(-fy * ratio);
            }

            // ========== 4. 第二次推算：带改正的坐标 ==========
            azimuth = startAzimuth;
            double X = startX, Y = startY;
            result.PointResults.Add(new PointResult { PointName = edges[0].From, X = X, Y = Y });

            for (int i = 0; i < n; i++)
            {
                var e = edges[i];
                double correctedAngle = e.Angle + angleCorr;
                azimuth = TraverseCalculatorHelper.CalculateNextAzimuth(azimuth, correctedAngle);
                TraverseCalculatorHelper.CalculateDeltas(e.Length, azimuth, out double dxRaw, out double dyRaw);
                // 应用坐标改正
                X += dxRaw + corrX[i];
                Y += dyRaw + corrY[i];
                result.PointResults.Add(new PointResult { PointName = e.To, X = X, Y = Y });
            }

            // 可选：闭合检查（最后一点应与起点坐标接近）
            double finalX = result.PointResults.Last().X;
            double finalY = result.PointResults.Last().Y;
            double closureDeltaX = finalX - startX;
            double closureDeltaY = finalY - startY;
            if (Math.Abs(closureDeltaX) > 1e-6 || Math.Abs(closureDeltaY) > 1e-6)
                result.Warnings.Add($"平差后未完全闭合 (ΔX={closureDeltaX:E6}m, ΔY={closureDeltaY:E6}m)");

            return result;
        }
    }
}
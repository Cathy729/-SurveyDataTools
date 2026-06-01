using System;
using System.Collections.Generic;
using System.Linq;

namespace SurveyDataTool.Core
{
    public static class TraverseService
    {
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

            int n = edges.Count;
            // 角度闭合差
            double sumMeasured = edges.Sum(e => e.Angle);
            double sumTheoretical = (n - 2) * 180.0;
            double angleErrorDeg = sumMeasured - sumTheoretical;
            double angleErrorSec = angleErrorDeg * 3600;
            double angleLimitSec = 24 * Math.Sqrt(n);
            result.AngleClosureError = angleErrorSec;
            result.AnglePass = Math.Abs(angleErrorSec) <= angleLimitSec;
            double angleCorr = -angleErrorDeg / n;

            // 第一次推算：获取闭合差
            double azimuth = startAzimuth;
            double totalLength = 0;
            double sumX = 0, sumY = 0;
            for (int i = 0; i < n; i++)
            {
                var e = edges[i];
                totalLength += e.Length;
                double correctedAngle = e.Angle + angleCorr;
                azimuth = TraverseCalculatorHelper.CalculateNextAzimuth(azimuth, correctedAngle);
                TraverseCalculatorHelper.CalculateDeltas(e.Length, azimuth, out double dx, out double dy);
                sumX += dx;
                sumY += dy;
            }
            double fx = sumX;
            double fy = sumY;
            double fp = Math.Sqrt(fx * fx + fy * fy);
            double relative = fp / totalLength;
            result.Fx = fx;
            result.Fy = fy;
            result.Fp = fp;
            result.RelativeClosure = relative;
            result.PositionPass = relative <= 1.0 / 2000.0;
            if (!result.PositionPass)
                result.Warnings.Add($"相对闭合差超限: 1/{1 / relative:F0} > 1/2000");

            // 计算Bowditch改正数
            List<double> corrX = new List<double>();
            List<double> corrY = new List<double>();
            for (int i = 0; i < n; i++)
            {
                double ratio = edges[i].Length / totalLength;
                corrX.Add(-fx * ratio);
                corrY.Add(-fy * ratio);
            }

            // 第二次推算：带改正的坐标
            azimuth = startAzimuth;
            double X = startX, Y = startY;
            result.PointResults.Add(new PointResult { PointName = edges[0].From, X = X, Y = Y });
            for (int i = 0; i < n; i++)
            {
                var e = edges[i];
                double correctedAngle = e.Angle + angleCorr;
                azimuth = TraverseCalculatorHelper.CalculateNextAzimuth(azimuth, correctedAngle);
                TraverseCalculatorHelper.CalculateDeltas(e.Length, azimuth, out double dxRaw, out double dyRaw);
                X += dxRaw + corrX[i];
                Y += dyRaw + corrY[i];
                result.PointResults.Add(new PointResult { PointName = e.To, X = X, Y = Y });
            }

            return result;
        }
    }
}
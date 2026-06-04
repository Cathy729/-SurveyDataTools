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
            if (n < 3)
            {
                result.Warnings.Add("导线边数不足3条");
                return result;
            }

            // ===== 1. 角度闭合差计算 =====
            double sumMeasured = 0;
            for (int i = 0; i < n; i++)
                sumMeasured += edges[i].Angle;

            double sumTheoretical = (n - 2) * 180.0;
            double angleErrorDeg = sumMeasured - sumTheoretical;
            double angleErrorSec = angleErrorDeg * 3600.0;
            double angleLimitSec = 24.0 * Math.Sqrt(n);

            result.AngleClosureError = angleErrorSec;
            result.AnglePass = Math.Abs(angleErrorSec) <= angleLimitSec;

            double angleCorr = -angleErrorDeg / n;  // 每条边的角度改正数（度）

            // ===== 2. 第一次推算：求坐标闭合差（使用改正后角度）=====
            double totalLength = 0;
            double sumX = 0, sumY = 0;
            double currentAzimuth = startAzimuth;

            double[] dxRaw = new double[n];
            double[] dyRaw = new double[n];

            for (int i = 0; i < n; i++)
            {
                var e = edges[i];
                totalLength += e.Length;

                // 改正后的右角
                double correctedAngle = e.Angle + angleCorr;

                // 右角公式：α后 = α前 + 180° - β右
                currentAzimuth = currentAzimuth + 180.0 - correctedAngle;
                // 归一化
                currentAzimuth = currentAzimuth % 360.0;
                if (currentAzimuth < 0) currentAzimuth += 360.0;

                // 坐标增量
                double rad = currentAzimuth * Math.PI / 180.0;
                double dx = e.Length * Math.Cos(rad);
                double dy = e.Length * Math.Sin(rad);

                dxRaw[i] = dx;
                dyRaw[i] = dy;
                sumX += dx;
                sumY += dy;
            }

            // 坐标闭合差
            double fx = sumX;
            double fy = sumY;
            double fp = Math.Sqrt(fx * fx + fy * fy);
            double relative = fp / totalLength;

            result.Fx = fx;
            result.Fy = fy;
            result.Fp = fp;
            result.RelativeClosure = relative;
            result.PositionPass = relative <= (1.0 / 2000.0);

            if (!result.PositionPass)
                result.Warnings.Add($"坐标闭合差超限: Fp={fp:F4}m");

            // ===== 3. Bowditch 改正数 =====
            double[] corrX = new double[n];
            double[] corrY = new double[n];
            for (int i = 0; i < n; i++)
            {
                double ratio = edges[i].Length / totalLength;
                corrX[i] = -fx * ratio;
                corrY[i] = -fy * ratio;
            }

            // ===== 4. 第二次推算：平差后坐标 =====
            currentAzimuth = startAzimuth;
            double X = startX;
            double Y = startY;
            result.PointResults.Add(new PointResult { PointName = edges[0].From, X = X, Y = Y });

            for (int i = 0; i < n; i++)
            {
                var e = edges[i];
                double correctedAngle = e.Angle + angleCorr;

                currentAzimuth = currentAzimuth + 180.0 - correctedAngle;
                currentAzimuth = currentAzimuth % 360.0;
                if (currentAzimuth < 0) currentAzimuth += 360.0;

                double rad = currentAzimuth * Math.PI / 180.0;
                double dx = e.Length * Math.Cos(rad);
                double dy = e.Length * Math.Sin(rad);

                X += dx + corrX[i];
                Y += dy + corrY[i];

                result.PointResults.Add(new PointResult { PointName = e.To, X = X, Y = Y });
            }

            // 可选：输出警告
            if (!result.AnglePass)
                result.Warnings.Add($"角度闭合差 {angleErrorSec:F2} 秒，超限");
            if (!result.PositionPass)
                result.Warnings.Add($"坐标闭合差超限，Fp={fp:F4}m");

            return result;
        }
    }
}
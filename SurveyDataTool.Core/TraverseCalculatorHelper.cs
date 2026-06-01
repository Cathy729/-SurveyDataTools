using System;

namespace SurveyDataTool.Core
{
    /// <summary>
    /// 导线计算辅助函数（工具类）
    /// </summary>
    public static class TraverseCalculatorHelper
    {
        /// <summary>弧度转角度</summary>
        public static double RadToDeg(double rad) => rad * 180.0 / Math.PI;

        /// <summary>角度转弧度</summary>
        public static double DegToRad(double deg) => deg * Math.PI / 180.0;

        /// <summary>将角度规范化到 [0, 360) 范围</summary>
        public static double NormalizeAngle(double angle)
        {
            angle %= 360.0;
            if (angle < 0) angle += 360.0;
            return angle;
        }

        /// <summary>
        /// 使用右角推算坐标方位角
        /// 公式: α_后 = α_前 + 180° - β_右
        /// </summary>
        public static double CalculateNextAzimuth(double prevAzimuth, double rightAngle)
        {
            double azimuth = prevAzimuth + 180.0 - rightAngle;
            return NormalizeAngle(azimuth);
        }

        /// <summary>
        /// 计算坐标增量
        /// </summary>
        public static void CalculateDeltas(double length, double azimuth, out double deltaX, out double deltaY)
        {
            double rad = DegToRad(azimuth);
            deltaX = length * Math.Cos(rad);
            deltaY = length * Math.Sin(rad);
        }

        /// <summary>
        /// Bowditch坐标改正分配
        /// </summary>
        public static void CalculateBowditchCorrections(
            List<TraverseEdge> edges, double totalLength, double fx, double fy,
            out List<double> corrXList, out List<double> corrYList)
        {
            corrXList = new List<double>();
            corrYList = new List<double>();
            foreach (var edge in edges)
            {
                double ratio = edge.Length / totalLength;
                corrXList.Add(-fx * ratio);
                corrYList.Add(-fy * ratio);
            }
        }
    }
}
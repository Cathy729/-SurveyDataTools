using System;
using System.Collections.Generic;

namespace SurveyDataTool.Core
{
    /// <summary>
    /// 导线计算辅助函数（工具类）
    /// 包含弧度角度转换、角度规范化、右角递推、坐标增量、Bowditch改正等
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
        /// <param name="prevAzimuth">前一边的方位角(度)</param>
        /// <param name="rightAngle">右角(度)</param>
        /// <returns>推算后的方位角(度)，已规范化到[0,360)</returns>
        public static double CalculateNextAzimuth(double prevAzimuth, double rightAngle)
        {
            double azimuth = prevAzimuth + 180.0 - rightAngle;
            return NormalizeAngle(azimuth);
        }

        /// <summary>
        /// 计算坐标增量
        /// </summary>
        /// <param name="length">边长(m)</param>
        /// <param name="azimuth">方位角(度)</param>
        /// <param name="deltaX">输出: X增量(北坐标分量)</param>
        /// <param name="deltaY">输出: Y增量(东坐标分量)</param>
        public static void CalculateDeltas(double length, double azimuth, out double deltaX, out double deltaY)
        {
            double rad = DegToRad(azimuth);
            deltaX = length * Math.Cos(rad);
            deltaY = length * Math.Sin(rad);
        }

        /// <summary>
        /// Bowditch坐标改正分配
        /// 公式: Vx_i = -Fx * (L_i / ∑L), Vy_i = -Fy * (L_i / ∑L)
        /// </summary>
        /// <param name="edges">导线边列表</param>
        /// <param name="totalLength">总边长∑L</param>
        /// <param name="fx">X坐标闭合差</param>
        /// <param name="fy">Y坐标闭合差</param>
        /// <param name="corrXList">输出：各边的X改正数列表</param>
        /// <param name="corrYList">输出：各边的Y改正数列表</param>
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
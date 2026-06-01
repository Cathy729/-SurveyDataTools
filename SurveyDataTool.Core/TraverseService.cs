using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Generic;

namespace SurveyDataTool.Core
{
    // ========== 输入数据模型 ==========
    public class TraverseInput
    {
        public List<TraverseEdge> Edges { get; set; }
        public string StartPointName { get; set; }
        public double StartX { get; set; }
        public double StartY { get; set; }
        public double StartAzimuthDeg { get; set; }
    }

    public class TraverseEdge
    {
        public int EdgeId { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public double LengthM { get; set; }
        public double AngleDeg { get; set; }
    }

    // ========== 输出结果模型 ==========
    public class TraverseResult
    {
        public double AngleClosureError { get; set; }
        public double Fx { get; set; }
        public double Fy { get; set; }
        public double Fp { get; set; }
        public bool IsPass { get; set; }
        public List<TraverseResultRow> ResultTable { get; set; }
        public List<string> Warnings { get; set; }
    }

    public class TraverseResultRow
    {
        public string Point { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }

    // ========== 服务接口 ==========
    public static class TraverseService
    {
        public static TraverseResult Calculate(TraverseInput input)
        {
            throw new System.NotImplementedException("导线算法");
        }
    }
}
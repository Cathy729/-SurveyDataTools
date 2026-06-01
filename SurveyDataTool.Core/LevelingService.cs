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
            throw new System.NotImplementedException("水准算法");
        }
    }
}
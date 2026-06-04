using System.Collections.Generic;

namespace SurveyDataTool.Core

{
    /// <summary>
    /// 导线边数据（对应CSV文件中的一行）
    /// </summary>
    public class TraverseEdge
    {
        public string EdgeId { get; set; } = "";   // 默认空字符串
        public string From { get; set; } = "";
        public string To { get; set; } = "";       // 这里添加了 = ""
        public double Length { get; set; }
        public double Angle { get; set; }
    }

    /// <summary>
    /// 导线平差结果
    /// </summary>
    public class TraverseResult
    {
        public double AngleClosureError { get; set; }
        public double Fx { get; set; }
        public double Fy { get; set; }
        public double Fp { get; set; }
        public double RelativeClosure { get; set; }
        public bool AnglePass { get; set; }
        public bool PositionPass { get; set; }
        public bool IsPass => AnglePass && PositionPass;
        public List<PointResult> PointResults { get; set; } = new List<PointResult>();  // 初始化为空列表
        public List<string> Warnings { get; set; } = new List<string>();                // 初始化为空列表
    }

    /// <summary>
    /// 平差后的点坐标
    /// </summary>
    public class PointResult
    {
        public string PointName { get; set; } = "";   // 默认空字符串
        public double X { get; set; }
        public double Y { get; set; }
    }
}
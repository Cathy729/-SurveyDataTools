using SurveyDataTool.Core;
using System;
using System.Collections.Generic;

namespace TestTraverse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 模拟一个闭合四边形导线（边长100m，角度接近90度）
            var edges = new List<TraverseEdge>
            {
                new TraverseEdge { EdgeId = "E1", From = "P1", To = "P2", Length = 100.0, Angle = 89.5 },
                new TraverseEdge { EdgeId = "E2", From = "P2", To = "P3", Length = 100.0, Angle = 90.0 },
                new TraverseEdge { EdgeId = "E3", From = "P3", To = "P4", Length = 100.0, Angle = 90.5 },
                new TraverseEdge { EdgeId = "E4", From = "P4", To = "P1", Length = 100.0, Angle = 90.0 }
            };

            double startX = 0.0;
            double startY = 0.0;
            double startAzimuth = 0.0;  // 起始方位角指向正北

            var result = TraverseService.Calculate(edges, startX, startY, startAzimuth);

            Console.WriteLine("=== 导线平差结果 ===");
            Console.WriteLine($"角度闭合差: {result.AngleClosureError:F2} 秒");
            Console.WriteLine($"角度是否合格: {(result.AnglePass ? "合格" : "不合格")}");
            Console.WriteLine();
            Console.WriteLine($"Fx = {result.Fx:F6} m, Fy = {result.Fy:F6} m");
            Console.WriteLine($"全长闭合差 Fp = {result.Fp:F6} m");
            Console.WriteLine($"全长相对闭合差 = 1/{1 / result.RelativeClosure:F0}");
            Console.WriteLine($"坐标是否合格: {(result.PositionPass ? "合格" : "不合格")}");
            Console.WriteLine();
            Console.WriteLine("=== 平差后坐标成果 ===");
            foreach (var pt in result.PointResults)
            {
                Console.WriteLine($"{pt.PointName}: X = {pt.X:F6}, Y = {pt.Y:F6}");
            }

            if (result.Warnings.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine("=== 警告 ===");
                foreach (var warn in result.Warnings)
                    Console.WriteLine(warn);
            }

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }
    }
}
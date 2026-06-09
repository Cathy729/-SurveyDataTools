using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SurveyDataTool.Core;

namespace SurveyDataTool.IO
{
    public static class TraverseCsvReader
    {
        /// <summary>
        /// 读取单文件导线数据（第一行为控制点，后续行为导线边）
        /// 列名: edge_id, from, to, length_m, angle_deg, start_x, start_y, start_azimuth
        /// 说明: 第一行的 edge_id, from, to, length_m, angle_deg 可留空，只填 start_x, start_y, start_azimuth
        /// </summary>
        public static (List<TraverseEdge> edges, double startX, double startY, double startAzimuth, List<string> errors)
            ReadTraverseData(string filePath)
        {
            var edges = new List<TraverseEdge>();
            var errors = new List<string>();
            double startX = 0, startY = 0, startAzimuth = 0;
            bool hasControlData = false;

            if (!File.Exists(filePath))
            {
                errors.Add($"文件不存在: {filePath}");
                return (edges, startX, startY, startAzimuth, errors);
            }

            var lines = File.ReadAllLines(filePath);
            if (lines.Length < 2)
            {
                errors.Add("文件至少需要两行（第一行控制点，后续导线边）");
                return (edges, startX, startY, startAzimuth, errors);
            }

            // 解析表头
            var header = lines[0].Split(',');
            int idxEdgeId = -1, idxFrom = -1, idxTo = -1, idxLength = -1, idxAngle = -1;
            int idxStartX = -1, idxStartY = -1, idxStartAzimuth = -1;

            for (int i = 0; i < header.Length; i++)
            {
                string col = header[i].Trim().ToLower();
                if (col == "edge_id") idxEdgeId = i;
                else if (col == "from") idxFrom = i;
                else if (col == "to") idxTo = i;
                else if (col == "length_m") idxLength = i;
                else if (col == "angle_deg") idxAngle = i;
                else if (col == "start_x") idxStartX = i;
                else if (col == "start_y") idxStartY = i;
                else if (col == "start_azimuth") idxStartAzimuth = i;
            }

            // 检查必需的边列（控制点列可选）
            if (idxEdgeId == -1) errors.Add("缺少必需列: edge_id");
            if (idxFrom == -1) errors.Add("缺少必需列: from");
            if (idxTo == -1) errors.Add("缺少必需列: to");
            if (idxLength == -1) errors.Add("缺少必需列: length_m");
            if (idxAngle == -1) errors.Add("缺少必需列: angle_deg");
            if (errors.Any()) return (edges, startX, startY, startAzimuth, errors);

            // 读取第一行（控制点数据）
            var firstParts = lines[1].Split(',');
            if (idxStartX != -1 && firstParts.Length > idxStartX && double.TryParse(firstParts[idxStartX].Trim(), out double sx))
            {
                startX = sx;
                hasControlData = true;
            }
            if (idxStartY != -1 && firstParts.Length > idxStartY && double.TryParse(firstParts[idxStartY].Trim(), out double sy))
            {
                startY = sy;
                hasControlData = true;
            }
            if (idxStartAzimuth != -1 && firstParts.Length > idxStartAzimuth && double.TryParse(firstParts[idxStartAzimuth].Trim(), out double sa))
            {
                startAzimuth = sa;
                hasControlData = true;
            }

            if (!hasControlData)
            {
                errors.Add("第一行未找到有效的控制点数据（start_x, start_y, start_azimuth）");
                // 仍然继续读取边数据，但起始坐标默认为0
            }

            // 从第二行开始读取导线边数据（第一行是控制点，不当作边）
            for (int row = 2; row <= lines.Length; row++)
            {
                if (row > lines.Length) break;
                string line = lines[row - 1];
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length <= Math.Max(idxEdgeId, Math.Max(idxFrom, Math.Max(idxTo, Math.Max(idxLength, idxAngle)))))
                {
                    errors.Add($"第{row}行: 列数不足，跳过");
                    continue;
                }

                // 检查 edge_id 是否为空，若为空则跳过（可能为控制点占位行）
                string edgeId = parts[idxEdgeId].Trim();
                if (string.IsNullOrEmpty(edgeId))
                {
                    // 允许空 edge_id，跳过这一行（可能是控制点信息）
                    continue;
                }

                try
                {
                    var edge = new TraverseEdge
                    {
                        EdgeId = edgeId,
                        From = parts[idxFrom].Trim(),
                        To = parts[idxTo].Trim(),
                        Length = double.Parse(parts[idxLength].Trim()),
                        Angle = double.Parse(parts[idxAngle].Trim())
                    };

                    // 有效性检查
                    if (edge.Length <= 0)
                        errors.Add($"第{row}行: 边长必须大于0 (当前={edge.Length})");
                    if (edge.Angle < 0 || edge.Angle >= 360)
                        errors.Add($"第{row}行: 角度应在0-360度之间 (当前={edge.Angle})");
                    if (string.IsNullOrWhiteSpace(edge.From))
                        errors.Add($"第{row}行: from点名不能为空");
                    if (string.IsNullOrWhiteSpace(edge.To))
                        errors.Add($"第{row}行: to点名不能为空");

                    edges.Add(edge);
                }
                catch (FormatException)
                {
                    errors.Add($"第{row}行: 数据格式错误(非数字)");
                }
                catch (Exception ex)
                {
                    errors.Add($"第{row}行: 读取失败 - {ex.Message}");
                }
            }

            return (edges, startX, startY, startAzimuth, errors);
        }

        // ========== 以下为兼容旧代码的方法 ==========

        /// <summary>
        /// 读取导线边文件 (traverse.csv) - 仅读取边数据（第一行为控制点时会被忽略）
        /// </summary>
        public static (List<TraverseEdge> edges, List<string> errors) ReadEdges(string filePath)
        {
            var (edges, _, _, _, errors) = ReadTraverseData(filePath);
            return (edges, errors);
        }

        /// <summary>
        /// 读取控制点文件 (traverse_control.csv) - 键值对格式
        /// </summary>
        public static (double startX, double startY, double startAzimuth, List<string> errors) ReadControl(string filePath)
        {
            double startX = 0, startY = 0, startAzimuth = -1;
            var errors = new List<string>();

            if (!File.Exists(filePath))
            {
                errors.Add($"控制点文件不存在: {filePath}");
                return (startX, startY, startAzimuth, errors);
            }

            var lines = File.ReadAllLines(filePath);
            if (lines.Length < 2)
            {
                errors.Add("控制点文件无数据");
                return (startX, startY, startAzimuth, errors);
            }

            for (int row = 1; row < lines.Length; row++)
            {
                if (string.IsNullOrWhiteSpace(lines[row])) continue;

                var parts = lines[row].Split(',');
                if (parts.Length < 2)
                {
                    errors.Add($"第{row + 1}行: 列数不足");
                    continue;
                }

                string key = parts[0].Trim().ToLower();
                if (!double.TryParse(parts[1].Trim(), out double value))
                {
                    errors.Add($"第{row + 1}行: value不是有效数字");
                    continue;
                }

                switch (key)
                {
                    case "startx": startX = value; break;
                    case "starty": startY = value; break;
                    case "startazimuth": startAzimuth = value; break;
                    default: errors.Add($"第{row + 1}行: 未知的key '{key}'"); break;
                }
            }

            return (startX, startY, startAzimuth, errors);
        }
    }
}
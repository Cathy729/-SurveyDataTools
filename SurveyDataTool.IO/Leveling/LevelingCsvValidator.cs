using System;
using System.Collections.Generic;
using System.Data;

namespace SurveyDataTool.IO.Leveling
{
    public static class LevelingCsvValidator
    {
        /// <summary>
        /// 校验水准CSV数据
        /// </summary>
        /// <param name="dt">要校验的DataTable</param>
        /// <returns>错误列表，如果没有错误则返回空列表</returns>
        public static List<string> Validate(DataTable dt)
        {
            List<string> errors = new List<string>();

            if (dt == null || dt.Rows.Count == 0)
            {
                errors.Add("数据为空");
                return errors;
            }

            // 1. 检查必需列是否存在
            string[] requiredColumns = { "segment_id", "from", "to", "dh" };
            foreach (string col in requiredColumns)
            {
                if (!dt.Columns.Contains(col))
                {
                    errors.Add($"缺少必需列：{col}");
                }
            }

            // 如果缺少必需列，直接返回（避免后续索引越界）
            if (errors.Count > 0)
            {
                return errors;
            }

            // 2. 逐行校验数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                int rowNum = i + 2; // 第1行是表头，所以数据行从第2行开始

                // 检查 segment_id 是否为空
                string? segmentId = row["segment_id"]?.ToString();
                if (string.IsNullOrWhiteSpace(segmentId))
                {
                    errors.Add($"第{rowNum}行：segment_id 为空");
                }

                // 检查 from 是否为空
                string? from = row["from"]?.ToString();
                if (string.IsNullOrWhiteSpace(from))
                {
                    errors.Add($"第{rowNum}行：from 为空");
                }

                // 检查 to 是否为空
                string? to = row["to"]?.ToString();
                if (string.IsNullOrWhiteSpace(to))
                {
                    errors.Add($"第{rowNum}行：to 为空");
                }

                // 检查 dh 是否为有效数字
                string? dhStr = row["dh"]?.ToString();
                if (string.IsNullOrWhiteSpace(dhStr))
                {
                    errors.Add($"第{rowNum}行：dh 为空");
                }
                else
                {
                    if (!double.TryParse(dhStr, out double dh))
                    {
                        errors.Add($"第{rowNum}行：dh 不是有效数字 (值：{dhStr})");
                    }
                }

                // 如果存在 dist_km 列且不为空，检查是否为正数
                if (dt.Columns.Contains("dist_km"))
                {
                    string? distStr = row["dist_km"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(distStr))
                    {
                        if (!double.TryParse(distStr, out double dist) || dist <= 0)
                        {
                            errors.Add($"第{rowNum}行：dist_km 必须为正数 (值：{distStr})");
                        }
                    }
                }
            }

            return errors;
        }
    }
}
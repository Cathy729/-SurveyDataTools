using System.Data;
using System.IO;
using System.Text;

namespace SurveyDataTool.IO.Leveling
{
    public static class LevelingReportGenerator
    {
        /// <summary>
        /// 生成水准平差报告
        /// </summary>
        /// <param name="closureError">闭合差</param>
        /// <param name="isPass">是否合格</param>
        /// <param name="resultTable">成果表</param>
        /// <param name="routeType">路线类型（附合/闭合）</param>
        /// <param name="correctionMode">改正方式（按距离/按站数）</param>
        /// <param name="warnings">警告列表</param>
        /// <param name="filePath">保存路径</param>
        public static void GenerateReport(
            double closureError,
            bool isPass,
            DataTable resultTable,
            string routeType,
            string correctionMode,
            List<string> warnings,
            string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // 标题
            sb.AppendLine("========================================");
            sb.AppendLine("        水准平差计算报告");
            sb.AppendLine("========================================");
            sb.AppendLine();

            // 基本信息
            sb.AppendLine("【基本信息】");
            sb.AppendLine($"生成时间：{System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"路线类型：{routeType}");
            sb.AppendLine($"改正方式：{correctionMode}");
            sb.AppendLine();

            // 计算结果
            sb.AppendLine("【计算结果】");
            sb.AppendLine($"闭合差：{closureError:F4} m");
            sb.AppendLine($"是否合格：{(isPass ? "合格" : "不合格")}");
            sb.AppendLine();

            // 警告信息
            if (warnings != null && warnings.Count > 0)
            {
                sb.AppendLine("【警告信息】");
                foreach (string warning in warnings)
                {
                    sb.AppendLine($"  - {warning}");
                }
                sb.AppendLine();
            }

            // 成果表
            sb.AppendLine("【高程成果表】");
            if (resultTable != null && resultTable.Rows.Count > 0)
            {
                // 写入表头
                for (int i = 0; i < resultTable.Columns.Count; i++)
                {
                    sb.Append(resultTable.Columns[i].ColumnName);
                    if (i < resultTable.Columns.Count - 1)
                    {
                        sb.Append("\t");
                    }
                }
                sb.AppendLine();

                // 写入数据
                foreach (DataRow row in resultTable.Rows)
                {
                    for (int i = 0; i < resultTable.Columns.Count; i++)
                    {
                        object? value = row[i];
                        if (value == null)
                        {
                            sb.Append("");
                        }
                        else
                        {
                            // 如果是数字，保留4位小数
                            if (value is double d)
                            {
                                sb.Append(d.ToString("F4"));
                            }
                            else
                            {
                                sb.Append(value.ToString());
                            }
                        }

                        if (i < resultTable.Columns.Count - 1)
                        {
                            sb.Append("\t");
                        }
                    }
                    sb.AppendLine();
                }
            }
            else
            {
                sb.AppendLine("（无数据）");
            }
            sb.AppendLine();

            sb.AppendLine("========================================");
            sb.AppendLine("            报告结束");
            sb.AppendLine("========================================");

            // 写入文件
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
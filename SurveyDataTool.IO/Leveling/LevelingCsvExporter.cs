using System.Data;
using System.IO;
using System.Text;

namespace SurveyDataTool.IO.Leveling
{
    public static class LevelingCsvExporter
    {
        /// <summary>
        /// 导出DataTable到CSV文件
        /// </summary>
        /// <param name="dt">要导出的DataTable</param>
        /// <param name="filePath">保存的文件路径</param>
        public static void ExportToCsv(DataTable dt, string filePath)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new System.Exception("没有可导出的数据");
            }

            StringBuilder sb = new StringBuilder();

            // 1. 写入表头（列名）
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append(dt.Columns[i].ColumnName);
                if (i < dt.Columns.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.AppendLine();

            // 2. 写入每一行数据
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    object? value = row[i];
                    if (value == null)
                    {
                        sb.Append("");
                    }
                    else
                    {
                        sb.Append(value.ToString());
                    }

                    if (i < dt.Columns.Count - 1)
                    {
                        sb.Append(",");
                    }
                }
                sb.AppendLine();
            }

            // 3. 写入文件
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
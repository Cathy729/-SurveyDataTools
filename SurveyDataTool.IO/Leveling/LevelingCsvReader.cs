using System;
using System.Data;
using System.IO;
using System.Linq;

namespace SurveyDataTool.IO.Leveling
{
    public static class LevelingCsvReader
    {
        public static DataTable ReadCsv(string filePath)
        {
            DataTable dt = new DataTable();

            using (StreamReader reader = new StreamReader(filePath))
            {
                // 读取表头
                string? headerLine = reader.ReadLine();
                if (string.IsNullOrEmpty(headerLine))
                {
                    throw new Exception("文件为空");
                }

                string[] headers = headerLine.Split(',');
                foreach (string header in headers)
                {
                    dt.Columns.Add(header.Trim());
                }

                // 读取数据行
                while (!reader.EndOfStream)
                {
                    string? line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] values = line.Split(',');

                    // 如果列数不匹配，跳过或报错
                    if (values.Length != dt.Columns.Count)
                    {
                        throw new Exception($"列数不匹配：应为{dt.Columns.Count}列，实际{values.Length}列");
                    }

                    DataRow row = dt.NewRow();
                    for (int i = 0; i < values.Length; i++)
                    {
                        // 处理可能的 null 值
                        if (values[i] == null)
                        {
                            row[i] = "";
                        }
                        else
                        {
                            row[i] = values[i].Trim();
                        }
                    }
                    dt.Rows.Add(row);
                }
            }

            return dt;
        }
    }
}
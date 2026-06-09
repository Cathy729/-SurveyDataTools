using System;
using System.IO;
using System.Data;
using System.Windows.Forms;
using SurveyDataTool.IO.Leveling;
using SurveyDataTool.Core;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace SurveyDataTool.App
{
    public partial class LevelingTabControl : UserControl
    {
        public LevelingTabControl()
        {
            InitializeComponent();
            InitializeCustomControls();

            //this.btnImportLeveling.Click += btnImportLeveling_Click;
            //this.btnCalculateLeveling.Click += btnCalculateLeveling_Click;
            //this.btnExportLevelingCsv.Click += btnExportLevelingCsv_Click;
            //this.btnExportLevelingReport.Click += btnExportLevelingReport_Click;
            //this.cmbSampleLeveling.SelectedIndexChanged += cmbSampleLeveling_SelectedIndexChanged;
        }

        private DataTable? _rawData;
        private double _lastClosureError;
        private bool _lastIsPass;
        private DataTable? _lastResultTable;
        private List<string> _lastWarnings = new List<string>();


        private void InitializeCustomControls()
        {
            // 初始化样例数据下拉框
            cmbSampleLeveling.Items.Clear();
            cmbSampleLeveling.Items.Add("附合水准样例");
            cmbSampleLeveling.Items.Add("闭合水准样例");
            cmbSampleLeveling.Items.Add("错误样例");
            cmbSampleLeveling.SelectedIndex = 0;  // 这行会触发 SelectedIndexChanged，自动加载数据

            // 初始化路线类型
            cmbRouteType.Items.Clear();
            cmbRouteType.Items.Add("附合");
            cmbRouteType.Items.Add("闭合");
            cmbRouteType.SelectedIndex = 0;

            // 初始化改正方式
            cmbCorrectionMode.Items.Clear();
            cmbCorrectionMode.Items.Add("按距离");
            cmbCorrectionMode.Items.Add("按站数");
            cmbCorrectionMode.SelectedIndex = 0;

            // 设置只读文本框
            txtClosureError.ReadOnly = true;
            txtIsPass.ReadOnly = true;

            // ========== 新增：清空所有表格 ==========
            dgvRawLeveling.DataSource = null;
            dgvRawLeveling.Rows.Clear();
            dgvRawLeveling.Columns.Clear();

            dgvResultLeveling.DataSource = null;
            dgvResultLeveling.Rows.Clear();
            dgvResultLeveling.Columns.Clear();

            _rawData = null;
            _lastResultTable = null;
            _lastClosureError = 0;
            _lastIsPass = false;
            _lastWarnings.Clear();

            txtClosureError.Text = "";
            txtIsPass.Text = "";
            // ====================================
        }

        // 导入按钮点击事件
        private void btnImportLeveling_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV文件|*.csv";
                ofd.Title = "选择水准数据文件";
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 读取CSV文件
                        _rawData = LevelingCsvReader.ReadCsv(ofd.FileName);

                        // 校验数据
                        List<string> errors = LevelingCsvValidator.Validate(_rawData);
                        if (errors.Count > 0)
                        {
                            MessageBox.Show("数据校验失败：\n" + string.Join("\n", errors),
                                "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 显示到DataGridView
                        dgvRawLeveling.DataSource = _rawData;

                        MessageBox.Show($"导入成功！共读取 {_rawData.Rows.Count} 条数据",
                            "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("导入失败：" + ex.Message,
                            "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            dgvRawLeveling.DataSource = _rawData;
            UpdateRouteMap();  // 添加这行
            MessageBox.Show("导入成功！", "提示");
        }

        // 样例数据选择
        // 样例数据选择
        private void cmbSampleLeveling_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selected = cmbSampleLeveling.SelectedItem?.ToString() ?? "";

            // 获取项目目录中的 CSV 文件路径
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string csvFilePath = "";

            switch (selected)
            {
                case "附合水准样例":
                    csvFilePath = Path.Combine(baseDirectory, "附合.csv");
                    break;
                case "闭合水准样例":
                    csvFilePath = Path.Combine(baseDirectory, "闭合.csv");
                    break;
                case "错误样例":
                    csvFilePath = Path.Combine(baseDirectory, "错误.csv");
                    break;
                default:
                    return;
            }

            // 检查文件是否存在
            if (!File.Exists(csvFilePath))
            {
                MessageBox.Show($"找不到样例文件：{csvFilePath}\n请确保文件放在程序运行目录下",
                    "文件不存在", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 读取 CSV 文件
                _rawData = LevelingCsvReader.ReadCsv(csvFilePath);

                // 校验数据
                List<string> errors = LevelingCsvValidator.Validate(_rawData);
                if (errors.Count > 0 && selected != "错误样例")
                {
                    MessageBox.Show("数据校验失败：\n" + string.Join("\n", errors),
                        "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 显示到表格
                dgvRawLeveling.DataSource = _rawData;

                if (selected == "错误样例")
                {
                    MessageBox.Show("这是一个错误样例，演示校验功能",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"已加载：{selected}",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载样例失败：" + ex.Message,
                    "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateRouteMap();
        }
        // 计算按钮点击事件
        private void btnCalculateLeveling_Click(object? sender, EventArgs e)
        {
            if (_rawData == null || _rawData.Rows.Count == 0)
            {
                MessageBox.Show("请先导入数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 先校验数据
            List<string> errors = LevelingCsvValidator.Validate(_rawData);
            if (errors.Count > 0)
            {
                MessageBox.Show("数据校验失败，请修正后再计算：\n" + string.Join("\n", errors), "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // ========== 构建算法输入对象 ==========
                var input = new LevelingInput
                {
                    Segments = new List<LevelingSegment>(),
                    ControlPoints = new List<LevelingControlPoint>(),
                    RouteType = cmbRouteType.SelectedItem?.ToString() == "附合" ? "affix" : "closed",
                    CorrectionMethod = cmbCorrectionMode.SelectedItem?.ToString() == "按距离" ? "distance" : "station"
                };

                // 解析观测段数据
                foreach (DataRow row in _rawData.Rows)
                {
                    var segment = new LevelingSegment
                    {
                        SegmentId = int.TryParse(row["segment_id"]?.ToString(), out int id) ? id : 0,
                        From = row["from"]?.ToString() ?? "",
                        To = row["to"]?.ToString() ?? "",
                        Dh = double.TryParse(row["dh"]?.ToString(), out double dh) ? dh : 0,
                        DistKm = double.TryParse(row["dist_km"]?.ToString(), out double dist) ? dist : 1.0  // 默认1km
                    };
                    input.Segments.Add(segment);
                }

                // 构建控制点（从原始数据中提取 BM1 和 BM2 的高程）
                // 注意：这里需要你根据实际数据来设置，目前样例数据中 BM1 和 BM2 的高程是模拟的
                // 更好的做法是单独导入一个控制点文件，这里先用硬编码示例
                var controlPoints = new List<LevelingControlPoint>();

                // 从第一行找起点（from）如果是 BM1 或 BM 开头
                string firstPoint = input.Segments.First().From;
                string lastPoint = input.Segments.Last().To;

                if (firstPoint.StartsWith("BM"))
                {
                    // 起点高程需要用户输入，或者从单独文件读取
                    // 这里先设置默认值，你需要添加 UI 控件让用户输入
                    controlPoints.Add(new LevelingControlPoint { Point = firstPoint, H = 100.0 });
                }
                if (lastPoint.StartsWith("BM") && lastPoint != firstPoint)
                {
                    controlPoints.Add(new LevelingControlPoint { Point = lastPoint, H = 104.0 });
                }
                input.ControlPoints = controlPoints;

                // 调用算法
                var result = LevelingService.Calculate(input);

                // 保存结果
                _lastClosureError = result.ClosureError;
                _lastIsPass = result.IsPass;
                _lastWarnings = result.Warnings;

                // 转换成果表为 DataTable 用于显示
                _lastResultTable = new DataTable();
                _lastResultTable.Columns.Add("点号");
                _lastResultTable.Columns.Add("高程(m)");
                _lastResultTable.Columns.Add("改正数(m)");

                foreach (var row in result.ResultTable)
                {
                    _lastResultTable.Rows.Add(row.Point, row.AdjustedH, row.Correction);
                }

                // 显示结果
                txtClosureError.Text = _lastClosureError.ToString("F4");
                txtIsPass.Text = _lastIsPass ? "合格" : "不合格";
                dgvResultLeveling.DataSource = _lastResultTable;

                if (_lastWarnings.Count > 0)
                {
                    MessageBox.Show("计算警告：\n" + string.Join("\n", _lastWarnings), "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("计算完成！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("计算失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateRouteMap();
        }



        // 导出CSV按钮
        private void btnExportLevelingCsv_Click(object? sender, EventArgs e)
        {
            if (_lastResultTable == null || _lastResultTable.Rows.Count == 0)
            {
                MessageBox.Show("没有可导出的结果，请先计算", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV文件|*.csv";
                sfd.FileName = "leveling_result.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LevelingCsvExporter.ExportToCsv(_lastResultTable, sfd.FileName);
                        MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("导出失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 导出报告按钮
        private void btnExportLevelingReport_Click(object? sender, EventArgs e)
        {
            if (_lastResultTable == null || _lastResultTable.Rows.Count == 0)
            {
                MessageBox.Show("没有可导出的结果，请先计算", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "文本文件|*.txt";
                sfd.FileName = "leveling_report.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string routeType = cmbRouteType.SelectedItem?.ToString() ?? "附合";
                        string correctionMode = cmbCorrectionMode.SelectedItem?.ToString() ?? "按距离";

                        LevelingReportGenerator.GenerateReport(
                            _lastClosureError,
                            _lastIsPass,
                            _lastResultTable,
                            routeType,
                            correctionMode,
                            _lastWarnings,
                            sfd.FileName);
                        MessageBox.Show("报告导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("导出失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        // 绘制水准路线图
        // 绘制水准路线图（同时显示距离和高程）
        private void DrawRouteMap(DataTable data)
        {
            if (data == null || data.Rows.Count == 0)
            {
                panel1.BackgroundImage = null;
                return;
            }

            // 创建位图
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // ===== 第一步：解析数据 =====
                List<string> pointNames = new List<string>();
                List<double> cumulativeDist = new List<double>();  // 累计距离
                List<double> elevations = new List<double>();      // 高程（需要用计算后的高程）

                double currentDist = 0;
                double currentH = 100.0;  // 起点高程，可以从已知点获取

                // 获取起点点名和高程
                string firstPoint = data.Rows[0]["from"]?.ToString() ?? "";
                pointNames.Add(firstPoint);
                cumulativeDist.Add(0);

                // 尝试从控制点获取起点高程（如果有的话）
                // 这里暂时用100，你可以传入已知高程
                elevations.Add(currentH);

                for (int i = 0; i < data.Rows.Count; i++)
                {
                    string to = data.Rows[i]["to"]?.ToString() ?? "";
                    double dh = 0;
                    double dist = 1.0;

                    double.TryParse(data.Rows[i]["dh"]?.ToString(), out dh);
                    double.TryParse(data.Rows[i]["dist_km"]?.ToString(), out dist);

                    // 累计距离
                    currentDist += dist;
                    // 累计高程
                    currentH += dh;

                    pointNames.Add(to);
                    cumulativeDist.Add(currentDist);
                    elevations.Add(currentH);
                }

                // 找出高程范围
                double minH = elevations.Min();
                double maxH = elevations.Max();
                double maxDist = cumulativeDist.Max();

                // 添加边距
                int marginLeft = 60;
                int marginRight = 40;
                int marginTop = 40;
                int marginBottom = 50;

                int drawWidth = bmp.Width - marginLeft - marginRight;
                int drawHeight = bmp.Height - marginTop - marginBottom;

                // 坐标转换函数
                Func<double, double, double, double, double, double> mapX = (dist, minD, maxD, startX, width) =>
                    startX + (dist - minD) / maxD * width;

                Func<double, double, double, double, double, double> mapY = (h, minH, maxH, startY, height) =>
                    startY + (maxH - h) / (maxH - minH) * height;  // Y轴反转（高程越大，Y越小）

                // ===== 第二步：绘制坐标轴 =====
                using (Pen axisPen = new Pen(Color.Gray, 1))
                {
                    // X轴（距离轴）
                    g.DrawLine(axisPen, marginLeft - 5, marginTop + drawHeight, marginLeft + drawWidth + 5, marginTop + drawHeight);
                    // Y轴（高程轴）
                    g.DrawLine(axisPen, marginLeft - 5, marginTop - 5, marginLeft - 5, marginTop + drawHeight + 5);
                }

                // 绘制X轴刻度标签（距离）
                using (Font axisFont = new Font("宋体", 8))
                using (Brush axisBrush = new SolidBrush(Color.Black))
                {
                    for (double d = 0; d <= maxDist + 0.1; d += maxDist / 5)
                    {
                        int x = (int)mapX(d, 0, maxDist, marginLeft, drawWidth);
                        g.DrawLine(Pens.Gray, x, marginTop + drawHeight - 3, x, marginTop + drawHeight + 3);
                        g.DrawString($"{d:F1}km", axisFont, axisBrush, x - 15, marginTop + drawHeight + 8);
                    }

                    // Y轴刻度标签（高程）
                    for (double h = minH; h <= maxH + 0.01; h += (maxH - minH) / 5)
                    {
                        int y = (int)mapY(h, minH, maxH, marginTop, drawHeight);
                        g.DrawLine(Pens.Gray, marginLeft - 8, y, marginLeft - 3, y);
                        g.DrawString($"{h:F2}m", axisFont, axisBrush, marginLeft - 45, y - 6);
                    }
                }

                // 轴标签文字
                using (Font labelFont = new Font("宋体", 10, FontStyle.Bold))
                using (Brush labelBrush = new SolidBrush(Color.Black))
                {
                    g.DrawString("距离 (km)", labelFont, labelBrush, marginLeft + drawWidth / 2 - 30, marginTop + drawHeight + 30);
                    g.DrawString("高程 (m)", labelFont, labelBrush, marginLeft - 45, marginTop + drawHeight / 2);
                }

                // ===== 第三步：绘制路线（连线） =====
                Point[] points = new Point[pointNames.Count];
                for (int i = 0; i < pointNames.Count; i++)
                {
                    int x = (int)mapX(cumulativeDist[i], 0, maxDist, marginLeft, drawWidth);
                    int y = (int)mapY(elevations[i], minH, maxH, marginTop, drawHeight);
                    points[i] = new Point(x, y);
                }

                // 绘制连线
                using (Pen linePen = new Pen(Color.Blue, 2))
                {
                    for (int i = 0; i < points.Length - 1; i++)
                    {
                        // 根据高差变化决定颜色
                        double dh = (elevations[i + 1] - elevations[i]);
                        if (dh > 0)
                            linePen.Color = Color.Red;
                        else if (dh < 0)
                            linePen.Color = Color.Green;
                        else
                            linePen.Color = Color.Blue;

                        g.DrawLine(linePen, points[i], points[i + 1]);
                    }
                }

                // 绘制点
                using (Font pointFont = new Font("宋体", 9))
                using (Brush pointBrush = new SolidBrush(Color.Black))
                using (Brush textBrush = new SolidBrush(Color.DarkBlue))
                {
                    for (int i = 0; i < points.Length; i++)
                    {
                        // 画圆点
                        g.FillEllipse(pointBrush, points[i].X - 4, points[i].Y - 4, 8, 8);

                        // 写点名（偏移避免遮挡）
                        int textX = points[i].X - 12;
                        int textY = points[i].Y - 20;
                        g.DrawString(pointNames[i], pointFont, textBrush, textX, textY);

                        // 在高程点旁边标注高程值
                        string hValue = $"{elevations[i]:F3}m";
                        g.DrawString(hValue, pointFont, Brushes.Gray, points[i].X + 6, points[i].Y - 6);
                    }
                }

                // ===== 第四步：添加图例 =====
                using (Font legendFont = new Font("宋体", 9))
                {
                    int legendX = marginLeft;
                    int legendY = marginTop - 25;

                    g.DrawString("图例：", legendFont, Brushes.Black, legendX, legendY);

                    g.DrawLine(new Pen(Color.Red, 2), legendX + 40, legendY + 6, legendX + 65, legendY + 6);
                    g.DrawString("上坡", legendFont, Brushes.Black, legendX + 70, legendY);

                    g.DrawLine(new Pen(Color.Green, 2), legendX + 110, legendY + 6, legendX + 135, legendY + 6);
                    g.DrawString("下坡", legendFont, Brushes.Black, legendX + 140, legendY);

                    g.DrawLine(new Pen(Color.Blue, 2), legendX + 180, legendY + 6, legendX + 205, legendY + 6);
                    g.DrawString("平坡", legendFont, Brushes.Black, legendX + 210, legendY);
                }
            }

            panel1.BackgroundImage = bmp;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
        }
        // 更新路线图
        // 更新路线图（使用原始数据和高程）
        private void UpdateRouteMap()
        {
            if (_rawData != null && _rawData.Rows.Count > 0)
            {
                DrawRouteMap(_rawData);
            }
            else
            {
                panel1.BackgroundImage = null;
            }
        }

    }
}
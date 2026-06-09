using System;
using System.IO;
using System.Data;
using System.Windows.Forms;
using SurveyDataTool.IO.Leveling;
using SurveyDataTool.Core;
using System.Linq;
using System.Collections.Generic;
namespace SurveyDataTool.App
{
    public partial class LevelingTabControl : UserControl
    {
        public LevelingTabControl()
        {
            InitializeComponent();
            InitializeCustomControls();

            this.btnImportLeveling.Click += btnImportLeveling_Click;
            this.btnCalculateLeveling.Click += btnCalculateLeveling_Click;
            this.btnExportLevelingCsv.Click += btnExportLevelingCsv_Click;
            this.btnExportLevelingReport.Click += btnExportLevelingReport_Click;
            this.cmbSampleLeveling.SelectedIndexChanged += cmbSampleLeveling_SelectedIndexChanged;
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
    }
}
using System;
using System.Data;
using System.Windows.Forms;
using SurveyDataTool.IO.Leveling;

namespace SurveyDataTool.App
{
    public partial class LevelingTabControl : UserControl
    {
        public LevelingTabControl()
        {
            InitializeComponent();
            InitializeCustomControls();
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
            cmbSampleLeveling.SelectedIndex = 0;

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
        }

        // 导入按钮点击事件
        private void btnImportLeveling_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV文件|*.csv";
                ofd.Title = "导入水准数据";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _rawData = LevelingCsvReader.ReadCsv(ofd.FileName);
                        List<string> errors = LevelingCsvValidator.Validate(_rawData);
                        if (errors.Count > 0)
                        {
                            MessageBox.Show("校验失败：\n" + string.Join("\n", errors), "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        dgvRawLeveling.DataSource = _rawData;
                        MessageBox.Show("导入成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("导入失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 样例数据选择
        private void cmbSampleLeveling_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selected = cmbSampleLeveling.SelectedItem?.ToString() ?? "";

            // 这里先用模拟数据，等A的算法写好后再替换
            _rawData = CreateSampleData(selected);
            dgvRawLeveling.DataSource = _rawData;

            if (selected == "错误样例")
            {
                MessageBox.Show("这是一个错误样例，演示校验功能", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 创建样例数据（临时，等A的算法完成后可删除）
        private DataTable CreateSampleData(string sampleType)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("segment_id");
            dt.Columns.Add("from");
            dt.Columns.Add("to");
            dt.Columns.Add("dh");
            dt.Columns.Add("dist_km");

            if (sampleType == "附合水准样例")
            {
                dt.Rows.Add("1", "BM1", "A", "2.123", "1.2");
                dt.Rows.Add("2", "A", "B", "-1.456", "1.5");
                dt.Rows.Add("3", "B", "BM2", "3.234", "0.8");
            }
            else if (sampleType == "闭合水准样例")
            {
                dt.Rows.Add("1", "BM1", "A", "1.234", "1.0");
                dt.Rows.Add("2", "A", "B", "-2.345", "1.0");
                dt.Rows.Add("3", "B", "BM1", "1.111", "1.0");
            }
            else if (sampleType == "错误样例")
            {
                dt.Rows.Add("1", "BM1", "A", "abc", "1.2");  // dh不是数字
                dt.Rows.Add("2", "", "B", "1.456", "1.5");   // from为空
                dt.Rows.Add("3", "B", "BM2", "3.234", "");   // 空值
            }

            return dt;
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
                // TODO: 等A的算法写好后，替换这里的模拟计算
                // 临时模拟计算结果
                SimulateCalculate();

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

        // 模拟计算（等A的算法写好后就删除这个方法）
        private void SimulateCalculate()
        {
            _lastClosureError = 0.012;
            _lastIsPass = true;
            _lastWarnings = new List<string>();

            _lastResultTable = new DataTable();
            _lastResultTable.Columns.Add("点号");
            _lastResultTable.Columns.Add("高程(m)");
            _lastResultTable.Rows.Add("BM1", 100.000);
            _lastResultTable.Rows.Add("A", 102.123);
            _lastResultTable.Rows.Add("B", 100.667);
            _lastResultTable.Rows.Add("BM2", 103.901);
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
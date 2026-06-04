using SurveyDataTool.Core;
using SurveyDataTool.IO;
using SurveyDataTool.App;
using SurveyDataTool.IO.Leveling;
using static System.Windows.Forms.AxHost;

namespace SurveyDataTool.App
{
    public partial class MainForm : Form
    {
        private List<TraverseEdge> currentEdges;
        private double startX, startY, startAzimuth;
        private TraverseResult currentResult;

        public MainForm()
        {
            InitializeComponent();
            LevelingTabControl levelingControl = new LevelingTabControl();
            levelingControl.Dock = DockStyle.Fill;
            tabPage1.Controls.Add(levelingControl);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV文件|*.csv";
                ofd.Title = "选择导线数据文件";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var (edges, x, y, az, errors) = TraverseCsvReader.ReadTraverseData(ofd.FileName);

                    if (errors.Any())
                    {
                        MessageBox.Show(string.Join("\n", errors));
                        return;
                    }

                    currentEdges = edges;
                    startX = x;
                    startY = y;
                    startAzimuth = az;

                    // 显示原始数据
                    dataGridView1.DataSource = edges.Select(e => new
                    {
                        e.EdgeId,
                        e.From,
                        e.To,
                        边长 = e.Length,
                        右角 = e.Angle
                    }).ToList();
                }
            }
        }
       
        private void button2_Click(object sender, EventArgs e)
        {
            if (currentEdges == null || currentEdges.Count == 0)
            {
                MessageBox.Show("请先导入CSV文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                currentResult = TraverseService.Calculate(currentEdges, startX, startY, startAzimuth);

                // 显示角度闭合差
                textBox1.Text = $"{currentResult.AngleClosureError:F2} 秒";
                textBox2.Text = currentResult.AnglePass ? "合格" : "不合格";

                // 显示坐标闭合差
                textBox3.Text = $"{currentResult.Fp:F4} m";
                textBox4.Text = currentResult.PositionPass ? "合格" : "不合格";

                // 显示相对闭合差
                double relative = currentResult.RelativeClosure;
                textBox5.Text = relative > 0 ? $"1/{1 / relative:F0}" : "∞";

                // 显示成果表
                dataGridView2.DataSource = currentResult.PointResults.Select(p => new
                {
                    点名 = p.PointName,
                    X坐标 = p.X.ToString("F6"),
                    Y坐标 = p.Y.ToString("F6")
                }).ToList();

                // 显示警告
                if (currentResult.Warnings.Any())
                {
                    MessageBox.Show(string.Join("\n", currentResult.Warnings), "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"计算出错: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (currentResult == null)
            {
                MessageBox.Show("请先计算");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV文件|*.csv";
                sfd.FileName = "导线成果表.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("点名,X(m),Y(m)");
                        foreach (var p in currentResult.PointResults)
                            sw.WriteLine($"{p.PointName},{p.X:F6},{p.Y:F6}");
                    }
                    MessageBox.Show("导出成功");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (currentResult == null)
            {
                MessageBox.Show("请先计算");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "文本文件|*.txt";
                sfd.FileName = "导线平差报告.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var sw = new StreamWriter(sfd.FileName))
                    {
                        sw.WriteLine("导线平差报告");
                        sw.WriteLine($"生成时间: {DateTime.Now}");
                        sw.WriteLine($"角度闭合差: {currentResult.AngleClosureError:F2}秒 {(currentResult.AnglePass ? "合格" : "不合格")}");
                        sw.WriteLine($"坐标闭合差: {currentResult.Fp:F6}m {(currentResult.PositionPass ? "合格" : "不合格")}");
                        sw.WriteLine($"相对闭合差: {textBox5.Text}");
                        sw.WriteLine("\n点坐标成果:");
                        foreach (var p in currentResult.PointResults)
                            sw.WriteLine($"{p.PointName}\t{p.X:F6}\t{p.Y:F6}");
                    }
                    MessageBox.Show("导出成功");
                }
            }
        }
    }
}

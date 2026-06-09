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
            DrawTraverse();
        }
        private void DrawTraverse()
        {
            if (currentResult == null || currentResult.PointResults.Count == 0) return;

            var points = currentResult.PointResults.Select(p => new { p.PointName, p.X, p.Y }).ToList();

            double minX = points.Min(p => p.X);
            double maxX = points.Max(p => p.X);
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);

            double rangeX = maxX - minX;
            double rangeY = maxY - minY;
            if (rangeX < 0.001) rangeX = 100;
            if (rangeY < 0.001) rangeY = 100;

            double scaleX = panel1.Width / rangeX;
            double scaleY = panel1.Height / rangeY;
            double scale = Math.Min(scaleX, scaleY) * 0.8f;

            double offsetX = (panel1.Width - rangeX * scale) / 2 - minX * scale;
            double offsetY = (panel1.Height - rangeY * scale) / 2 - minY * scale;

            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                Pen penLine = new Pen(Color.Black, 3);
                Brush brushPoint = new SolidBrush(Color.Red);
                Font font = new Font("宋体", 9);

                for (int i = 0; i < points.Count - 1; i++)
                {
                    float x1 = (float)(points[i].X * scale + offsetX);
                    float y1 = (float)(points[i].Y * scale + offsetY);
                    float x2 = (float)(points[i + 1].X * scale + offsetX);
                    float y2 = (float)(points[i + 1].Y * scale + offsetY);
                    g.DrawLine(penLine, x1, y1, x2, y2);
                }

                foreach (var p in points)
                {
                    float x = (float)(p.X * scale + offsetX);
                    float y = (float)(p.Y * scale + offsetY);
                    g.FillEllipse(brushPoint, x - 3, y - 3, 6, 6);
                    g.DrawString(p.PointName, font, Brushes.Black, x + 5, y - 5);
                }
            }

            if (panel1.BackgroundImage != null)
                panel1.BackgroundImage.Dispose();
            panel1.BackgroundImage = bmp;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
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
                        sw.WriteLine("点号,X(m),Y(m)");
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = comboBox1.SelectedItem?.ToString();
            currentEdges = new List<TraverseEdge>
        {
            new TraverseEdge { EdgeId = "E1", From = "P1", To = "P2", Length = 100, Angle = 90 },
            new TraverseEdge { EdgeId = "E2", From = "P2", To = "P3", Length = 100, Angle = 90 },
            new TraverseEdge { EdgeId = "E3", From = "P3", To = "P4", Length = 100, Angle = 90 },
            new TraverseEdge { EdgeId = "E4", From = "P4", To = "P1", Length = 100, Angle = 90 }
        };
            startX = 0;
            startY = 0;
            startAzimuth = 0;

            dataGridView1.DataSource = currentEdges.Select(e => new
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

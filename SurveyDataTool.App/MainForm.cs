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

                textBox1.Text = $"{currentResult.AngleClosureError:F2} 秒";
                textBox2.Text = currentResult.AnglePass ? "合格" : "不合格";

                textBox3.Text = $"{currentResult.Fp:F4} m";
                textBox4.Text = currentResult.PositionPass ? "合格" : "不合格";

                double relative = currentResult.RelativeClosure;
                textBox5.Text = relative > 0 ? $"1/{1 / relative:F0}" : "∞";

                dataGridView2.DataSource = currentResult.PointResults.Select(p => new
                {
                    点名 = p.PointName,
                    X坐标 = p.X.ToString("F6"),
                    Y坐标 = p.Y.ToString("F6")
                }).ToList();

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

            var points = currentResult.PointResults;
            int n = points.Count;

            List<double> X = points.Select(p => p.X).ToList();
            List<double> Y = points.Select(p => p.Y).ToList();

            double minX = X.Min();
            double maxX = X.Max();
            double minY = Y.Min();
            double maxY = Y.Max();

            double rangeX = maxX - minX;
            double rangeY = maxY - minY;
            if (rangeX < 0.001) rangeX = 100;
            if (rangeY < 0.001) rangeY = 100;

            double paddingX = rangeX * 0.1;
            double paddingY = rangeY * 0.1;
            minX -= paddingX;
            maxX += paddingX;
            minY -= paddingY;
            maxY += paddingY;
            rangeX = maxX - minX;
            rangeY = maxY - minY;

            int marginLeft = 70;
            int marginRight = 50;
            int marginTop = 60;
            int marginBottom = 80;

            int drawWidth = panel1.Width - marginLeft - marginRight;
            int drawHeight = panel1.Height - marginTop - marginBottom;

            if (drawWidth <= 0) drawWidth = 100;
            if (drawHeight <= 0) drawHeight = 100;

            Func<double, double> mapX = (x) => marginLeft + (x - minX) / rangeX * drawWidth;
            Func<double, double> mapY = (y) => marginTop + drawHeight - (y - minY) / rangeY * drawHeight;

            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (Pen axisPen = new Pen(Color.Gray, 1))
                {
                    g.DrawLine(axisPen, marginLeft - 5, marginTop + drawHeight, marginLeft + drawWidth + 5, marginTop + drawHeight);
                    g.DrawLine(axisPen, marginLeft - 5, marginTop - 5, marginLeft - 5, marginTop + drawHeight + 5);
                }

                using (Font axisFont = new Font("宋体", 8))
                using (Brush axisBrush = new SolidBrush(Color.Black))
                {
                    for (int i = 0; i <= 5; i++)
                    {
                        double x = minX + i * rangeX / 5;
                        int screenX = (int)mapX(x);
                        if (screenX >= marginLeft && screenX <= marginLeft + drawWidth)
                        {
                            g.DrawLine(Pens.Gray, screenX, marginTop + drawHeight - 3, screenX, marginTop + drawHeight + 3);
                            g.DrawString(x.ToString("F1"), axisFont, axisBrush, screenX - 12, marginTop + drawHeight + 8);
                        }
                    }
                    for (int i = 0; i <= 5; i++)
                    {
                        double y = minY + i * rangeY / 5;
                        int screenY = (int)mapY(y);
                        if (screenY >= marginTop && screenY <= marginTop + drawHeight)
                        {
                            g.DrawLine(Pens.Gray, marginLeft - 8, screenY, marginLeft - 3, screenY);
                            g.DrawString(y.ToString("F1"), axisFont, axisBrush, marginLeft - 50, screenY - 6);
                        }
                    }
                }

                using (Font labelFont = new Font("宋体", 10, FontStyle.Bold))
                {
                    g.DrawString("X (m)", labelFont, Brushes.Black, marginLeft + drawWidth / 2 - 20, marginTop + drawHeight + 35);
                    g.DrawString("Y (m)", labelFont, Brushes.Black, marginLeft - 50, marginTop + drawHeight / 2);
                }

                Point[] screenPoints = new Point[n];
                for (int i = 0; i < n; i++)
                    screenPoints[i] = new Point((int)mapX(X[i]), (int)mapY(Y[i]));

                using (Pen linePen = new Pen(Color.Blue, 2))
                {
                    for (int i = 0; i < n - 1; i++)
                        g.DrawLine(linePen, screenPoints[i], screenPoints[i + 1]);
                }

                using (Font pointFont = new Font("宋体", 8))
                using (Brush normalBrush = new SolidBrush(Color.Black))
                using (Brush startBrush = new SolidBrush(Color.Red))
                {
                    for (int i = 0; i < n; i++)
                    {
                        int x = screenPoints[i].X;
                        int y = screenPoints[i].Y;

                        if (x < 0 || x > panel1.Width || y < 0 || y > panel1.Height) continue;

                        if (i == 0)
                        {
                            g.FillEllipse(startBrush, x - 5, y - 5, 10, 10);
                            g.DrawString($"{points[i].PointName}(起)", pointFont, startBrush, x + 8, y - 8);
                        }
                        else
                        {
                            g.FillEllipse(normalBrush, x - 3, y - 3, 6, 6);
                            g.DrawString(points[i].PointName, pointFont, Brushes.Black, x + 6, y - 6);
                        }
                        g.DrawString($"({X[i]:F1},{Y[i]:F1})", pointFont, Brushes.Gray, x + 6, y + 4);
                    }
                }

                using (Font legendFont = new Font("宋体", 9))
                {
                    int legendX = marginLeft;
                    int legendY = marginTop - 30;
                    if (legendY < 5) legendY = 5;

                    g.DrawString("图例：", legendFont, Brushes.Black, legendX, legendY);
                    g.DrawLine(new Pen(Color.Blue, 2), legendX + 40, legendY + 6, legendX + 65, legendY + 6);
                    g.DrawString("导线边", legendFont, Brushes.Black, legendX + 70, legendY);
                    g.FillEllipse(Brushes.Black, legendX + 120, legendY + 3, 6, 6);
                    g.DrawString("导线点", legendFont, Brushes.Black, legendX + 132, legendY);
                    g.FillEllipse(Brushes.Red, legendX + 185, legendY + 2, 8, 8);
                    g.DrawString("起点", legendFont, Brushes.Black, legendX + 198, legendY);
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
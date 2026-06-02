namespace SurveyDataTool.App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            if (tabControl1 == null)
            {
                // 如果没有 TabControl，创建一个
                tabControl1 = new TabControl();
                tabControl1.Dock = DockStyle.Fill;
                this.Controls.Add(tabControl1);
            }

            // 确保至少有一个 Tab 页
            if (tabControl1.TabPages.Count == 0)
            {
                tabControl1.TabPages.Add("水准测量");
                tabControl1.TabPages.Add("导线测量");
            }

            // 获取第一个 Tab 页（水准测量）
            TabPage levelingTab = tabControl1.TabPages[0];
            levelingTab.Text = "水准测量";

            // 创建水准控件并添加到 Tab 页
            levelingControl1 = new LevelingTabControl();
            levelingControl1.Dock = DockStyle.Fill;
            levelingTab.Controls.Add(levelingControl1);

            // 第二个 Tab 页设置名称
            if (tabControl1.TabPages.Count > 1)
            {
                tabControl1.TabPages[1].Text = "导线测量";
            }
        }

        private void levelingControl1_Load(object sender, EventArgs e)
        {

        }
    }
}

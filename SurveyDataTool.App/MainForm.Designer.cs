namespace SurveyDataTool.App
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            levelingControl1 = new LevelingTabControl();
            tabPage2 = new TabPage();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(730, 650);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(levelingControl1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2);
            tabPage1.Size = new Size(650, 344);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "水准测量";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // levelingControl1
            // 
            levelingControl1.AutoScroll = true;
            levelingControl1.AutoSize = true;
            levelingControl1.Dock = DockStyle.Fill;
            levelingControl1.Location = new Point(2, 2);
            levelingControl1.Margin = new Padding(2);
            levelingControl1.Name = "levelingControl1";
            levelingControl1.RightToLeft = RightToLeft.No;
            levelingControl1.Size = new Size(646, 340);
            levelingControl1.TabIndex = 0;
            levelingControl1.Load += levelingControl1_Load;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(2);
            tabPage2.Size = new Size(650, 344);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "导线测量";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 653);
            Controls.Add(tabControl1);
            Margin = new Padding(2);
            Name = "MainForm";
            Text = "SurveyDataTool";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion


        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private LevelingTabControl levelingControl1;
    }
}

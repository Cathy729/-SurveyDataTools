namespace SurveyDataTool.App
{
    partial class LevelingTabControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnImportLeveling = new Button();
            cmbSampleLeveling = new ComboBox();
            btnCalculateLeveling = new Button();
            dgvRawLeveling = new DataGridView();
            cmbRouteType = new ComboBox();
            cmbCorrectionMode = new ComboBox();
            txtClosureError = new TextBox();
            txtIsPass = new TextBox();
            dgvResultLeveling = new DataGridView();
            btnExportLevelingCsv = new Button();
            btnExportLevelingReport = new Button();
            lblRouteType = new Label();
            lblCorrectionMode = new Label();
            lblClosureError = new Label();
            lblIsPass = new Label();
            lblRawData = new Label();
            lblResult = new Label();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRawLeveling).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultLeveling).BeginInit();
            SuspendLayout();
            // 
            // btnImportLeveling
            // 
            btnImportLeveling.Location = new Point(12, 13);
            btnImportLeveling.Name = "btnImportLeveling";
            btnImportLeveling.Size = new Size(100, 33);
            btnImportLeveling.TabIndex = 0;
            btnImportLeveling.Text = "导入CSV";
            btnImportLeveling.UseVisualStyleBackColor = true;
            btnImportLeveling.Click += btnImportLeveling_Click;
            // 
            // cmbSampleLeveling
            // 
            cmbSampleLeveling.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSampleLeveling.Location = new Point(118, 16);
            cmbSampleLeveling.Name = "cmbSampleLeveling";
            cmbSampleLeveling.Size = new Size(120, 28);
            cmbSampleLeveling.TabIndex = 1;
            // 
            // btnCalculateLeveling
            // 
            btnCalculateLeveling.Location = new Point(244, 13);
            btnCalculateLeveling.Name = "btnCalculateLeveling";
            btnCalculateLeveling.Size = new Size(100, 33);
            btnCalculateLeveling.TabIndex = 2;
            btnCalculateLeveling.Text = "计算";
            btnCalculateLeveling.UseVisualStyleBackColor = true;
            btnCalculateLeveling.Click += btnCalculateLeveling_Click;
            // 
            // dgvRawLeveling
            // 
            dgvRawLeveling.ColumnHeadersHeight = 29;
            dgvRawLeveling.Location = new Point(12, 84);
            dgvRawLeveling.Name = "dgvRawLeveling";
            dgvRawLeveling.RowHeadersWidth = 51;
            dgvRawLeveling.Size = new Size(690, 167);
            dgvRawLeveling.TabIndex = 6;
            // 
            // cmbRouteType
            // 
            cmbRouteType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRouteType.Location = new Point(80, 263);
            cmbRouteType.Name = "cmbRouteType";
            cmbRouteType.Size = new Size(264, 28);
            cmbRouteType.TabIndex = 8;
            // 
            // cmbCorrectionMode
            // 
            cmbCorrectionMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCorrectionMode.Location = new Point(496, 267);
            cmbCorrectionMode.Name = "cmbCorrectionMode";
            cmbCorrectionMode.Size = new Size(206, 28);
            cmbCorrectionMode.TabIndex = 10;
            // 
            // txtClosureError
            // 
            txtClosureError.Location = new Point(80, 308);
            txtClosureError.Name = "txtClosureError";
            txtClosureError.Size = new Size(264, 27);
            txtClosureError.TabIndex = 12;
            // 
            // txtIsPass
            // 
            txtIsPass.Location = new Point(496, 311);
            txtIsPass.Name = "txtIsPass";
            txtIsPass.Size = new Size(206, 27);
            txtIsPass.TabIndex = 14;
            // 
            // dgvResultLeveling
            // 
            dgvResultLeveling.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvResultLeveling.ColumnHeadersHeight = 29;
            dgvResultLeveling.Location = new Point(12, 379);
            dgvResultLeveling.Name = "dgvResultLeveling";
            dgvResultLeveling.RowHeadersWidth = 51;
            dgvResultLeveling.Size = new Size(690, 222);
            dgvResultLeveling.TabIndex = 16;
            // 
            // btnExportLevelingCsv
            // 
            btnExportLevelingCsv.Location = new Point(496, 16);
            btnExportLevelingCsv.Name = "btnExportLevelingCsv";
            btnExportLevelingCsv.Size = new Size(100, 33);
            btnExportLevelingCsv.TabIndex = 3;
            btnExportLevelingCsv.Text = "导出CSV";
            btnExportLevelingCsv.UseVisualStyleBackColor = true;
            btnExportLevelingCsv.Click += btnExportLevelingCsv_Click;
            // 
            // btnExportLevelingReport
            // 
            btnExportLevelingReport.Location = new Point(602, 13);
            btnExportLevelingReport.Name = "btnExportLevelingReport";
            btnExportLevelingReport.Size = new Size(100, 33);
            btnExportLevelingReport.TabIndex = 4;
            btnExportLevelingReport.Text = "导出报告";
            btnExportLevelingReport.UseVisualStyleBackColor = true;
            btnExportLevelingReport.Click += btnExportLevelingReport_Click;
            // 
            // lblRouteType
            // 
            lblRouteType.AutoSize = true;
            lblRouteType.Location = new Point(12, 267);
            lblRouteType.Name = "lblRouteType";
            lblRouteType.Size = new Size(69, 20);
            lblRouteType.TabIndex = 7;
            lblRouteType.Text = "路线类型";
            // 
            // lblCorrectionMode
            // 
            lblCorrectionMode.AutoSize = true;
            lblCorrectionMode.Location = new Point(402, 275);
            lblCorrectionMode.Name = "lblCorrectionMode";
            lblCorrectionMode.Size = new Size(69, 20);
            lblCorrectionMode.TabIndex = 9;
            lblCorrectionMode.Text = "改正方式";
            // 
            // lblClosureError
            // 
            lblClosureError.AutoSize = true;
            lblClosureError.Location = new Point(12, 311);
            lblClosureError.Name = "lblClosureError";
            lblClosureError.Size = new Size(54, 20);
            lblClosureError.TabIndex = 11;
            lblClosureError.Text = "闭合差";
            // 
            // lblIsPass
            // 
            lblIsPass.AutoSize = true;
            lblIsPass.Location = new Point(402, 318);
            lblIsPass.Name = "lblIsPass";
            lblIsPass.Size = new Size(69, 20);
            lblIsPass.TabIndex = 13;
            lblIsPass.Text = "是否合格";
            // 
            // lblRawData
            // 
            lblRawData.AutoSize = true;
            lblRawData.Location = new Point(12, 61);
            lblRawData.Name = "lblRawData";
            lblRawData.Size = new Size(69, 20);
            lblRawData.TabIndex = 5;
            lblRawData.Text = "原始数据";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(12, 356);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(69, 20);
            lblResult.TabIndex = 15;
            lblResult.Text = "计算结果";
            // 
            // panel1
            // 
            panel1.Location = new Point(714, 78);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(423, 542);
            panel1.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(714, 41);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 23;
            label1.Text = "导线图";
            // 
            // LevelingTabControl
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(dgvResultLeveling);
            Controls.Add(lblResult);
            Controls.Add(txtIsPass);
            Controls.Add(lblIsPass);
            Controls.Add(txtClosureError);
            Controls.Add(lblClosureError);
            Controls.Add(cmbCorrectionMode);
            Controls.Add(lblCorrectionMode);
            Controls.Add(cmbRouteType);
            Controls.Add(lblRouteType);
            Controls.Add(dgvRawLeveling);
            Controls.Add(lblRawData);
            Controls.Add(btnExportLevelingReport);
            Controls.Add(btnExportLevelingCsv);
            Controls.Add(btnCalculateLeveling);
            Controls.Add(cmbSampleLeveling);
            Controls.Add(btnImportLeveling);
            Name = "LevelingTabControl";
            Size = new Size(1137, 622);
            ((System.ComponentModel.ISupportInitialize)dgvRawLeveling).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultLeveling).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        // 控件声明
        private System.Windows.Forms.Button btnImportLeveling;
        private System.Windows.Forms.ComboBox cmbSampleLeveling;
        private System.Windows.Forms.Button btnCalculateLeveling;
        private System.Windows.Forms.Button btnExportLevelingCsv;
        private System.Windows.Forms.Button btnExportLevelingReport;
        private System.Windows.Forms.DataGridView dgvRawLeveling;
        private System.Windows.Forms.DataGridView dgvResultLeveling;
        private System.Windows.Forms.ComboBox cmbRouteType;
        private System.Windows.Forms.ComboBox cmbCorrectionMode;
        private System.Windows.Forms.TextBox txtClosureError;
        private System.Windows.Forms.TextBox txtIsPass;
        private TextBox txtStartH;
        private TextBox txtEndH;
        private Label lblStartH;
        private Label lblEndH;
        private System.Windows.Forms.Label lblRouteType;
        private System.Windows.Forms.Label lblCorrectionMode;
        private System.Windows.Forms.Label lblClosureError;
        private System.Windows.Forms.Label lblIsPass;
        private System.Windows.Forms.Label lblRawData;
        private System.Windows.Forms.Label lblResult;
        private Panel panel1;
        private Label label1;
    }
}
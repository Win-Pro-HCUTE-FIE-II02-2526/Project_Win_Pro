namespace QUAN_LY_SINH_VIEN
{
    partial class uc_Dashboard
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.panel_Total = new System.Windows.Forms.Panel();
            this.lbl_TotalIcon = new System.Windows.Forms.Label();
            this.lbl_Total = new System.Windows.Forms.Label();
            this.panel_Male = new System.Windows.Forms.Panel();
            this.lbl_MaleIcon = new System.Windows.Forms.Label();
            this.lbl_Male = new System.Windows.Forms.Label();
            this.panel_Female = new System.Windows.Forms.Panel();
            this.lbl_FemaleIcon = new System.Windows.Forms.Label();
            this.lbl_Female = new System.Windows.Forms.Label();
            this.panel_Other = new System.Windows.Forms.Panel();
            this.lbl_OtherIcon = new System.Windows.Forms.Label();
            this.lbl_Other = new System.Windows.Forms.Label();
            this.chart_Gender = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel_Total.SuspendLayout();
            this.panel_Male.SuspendLayout();
            this.panel_Female.SuspendLayout();
            this.panel_Other.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Gender)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Total
            // 
            this.panel_Total.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.panel_Total.Controls.Add(this.lbl_TotalIcon);
            this.panel_Total.Controls.Add(this.lbl_Total);
            this.panel_Total.Location = new System.Drawing.Point(25, 25);
            this.panel_Total.Name = "panel_Total";
            this.panel_Total.Size = new System.Drawing.Size(220, 115);
            this.panel_Total.TabIndex = 0;
            // 
            // lbl_TotalIcon
            // 
            this.lbl_TotalIcon.Font = new System.Drawing.Font("Segoe UI", 26F);
            this.lbl_TotalIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.lbl_TotalIcon.Location = new System.Drawing.Point(10, 25);
            this.lbl_TotalIcon.Name = "lbl_TotalIcon";
            this.lbl_TotalIcon.Size = new System.Drawing.Size(60, 60);
            this.lbl_TotalIcon.TabIndex = 0;
            this.lbl_TotalIcon.Text = "👥";
            this.lbl_TotalIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Total
            // 
            this.lbl_Total.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Total.ForeColor = System.Drawing.Color.White;
            this.lbl_Total.Location = new System.Drawing.Point(75, 20);
            this.lbl_Total.Name = "lbl_Total";
            this.lbl_Total.Size = new System.Drawing.Size(135, 75);
            this.lbl_Total.TabIndex = 1;
            this.lbl_Total.Text = "Tổng số:\r\n-- SV";
            this.lbl_Total.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel_Male
            // 
            this.panel_Male.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panel_Male.Controls.Add(this.lbl_MaleIcon);
            this.panel_Male.Controls.Add(this.lbl_Male);
            this.panel_Male.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_Male.Location = new System.Drawing.Point(265, 25);
            this.panel_Male.Name = "panel_Male";
            this.panel_Male.Size = new System.Drawing.Size(220, 115);
            this.panel_Male.TabIndex = 1;
            this.panel_Male.MouseEnter += new System.EventHandler(this.panel_Male_MouseEnter);
            this.panel_Male.MouseLeave += new System.EventHandler(this.panel_Male_MouseLeave);
            // 
            // lbl_MaleIcon
            // 
            this.lbl_MaleIcon.Font = new System.Drawing.Font("Segoe UI", 26F);
            this.lbl_MaleIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(239)))), ((int)(((byte)(252)))));
            this.lbl_MaleIcon.Location = new System.Drawing.Point(10, 25);
            this.lbl_MaleIcon.Name = "lbl_MaleIcon";
            this.lbl_MaleIcon.Size = new System.Drawing.Size(60, 60);
            this.lbl_MaleIcon.TabIndex = 0;
            this.lbl_MaleIcon.Text = "👨";
            this.lbl_MaleIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_MaleIcon.MouseEnter += new System.EventHandler(this.panel_Male_MouseEnter);
            this.lbl_MaleIcon.MouseLeave += new System.EventHandler(this.panel_Male_MouseLeave);
            // 
            // lbl_Male
            // 
            this.lbl_Male.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Male.ForeColor = System.Drawing.Color.White;
            this.lbl_Male.Location = new System.Drawing.Point(75, 20);
            this.lbl_Male.Name = "lbl_Male";
            this.lbl_Male.Size = new System.Drawing.Size(135, 75);
            this.lbl_Male.TabIndex = 1;
            this.lbl_Male.Text = "Nam:\r\n-- %";
            this.lbl_Male.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Male.MouseEnter += new System.EventHandler(this.panel_Male_MouseEnter);
            this.lbl_Male.MouseLeave += new System.EventHandler(this.panel_Male_MouseLeave);
            // 
            // panel_Female
            // 
            this.panel_Female.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.panel_Female.Controls.Add(this.lbl_FemaleIcon);
            this.panel_Female.Controls.Add(this.lbl_Female);
            this.panel_Female.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_Female.Location = new System.Drawing.Point(505, 25);
            this.panel_Female.Name = "panel_Female";
            this.panel_Female.Size = new System.Drawing.Size(220, 115);
            this.panel_Female.TabIndex = 2;
            this.panel_Female.MouseEnter += new System.EventHandler(this.panel_Female_MouseEnter);
            this.panel_Female.MouseLeave += new System.EventHandler(this.panel_Female_MouseLeave);
            // 
            // lbl_FemaleIcon
            // 
            this.lbl_FemaleIcon.Font = new System.Drawing.Font("Segoe UI", 26F);
            this.lbl_FemaleIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(235)))), ((int)(((byte)(233)))));
            this.lbl_FemaleIcon.Location = new System.Drawing.Point(10, 25);
            this.lbl_FemaleIcon.Name = "lbl_FemaleIcon";
            this.lbl_FemaleIcon.Size = new System.Drawing.Size(60, 60);
            this.lbl_FemaleIcon.TabIndex = 0;
            this.lbl_FemaleIcon.Text = "👩";
            this.lbl_FemaleIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_FemaleIcon.MouseEnter += new System.EventHandler(this.panel_Female_MouseEnter);
            this.lbl_FemaleIcon.MouseLeave += new System.EventHandler(this.panel_Female_MouseLeave);
            // 
            // lbl_Female
            // 
            this.lbl_Female.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Female.ForeColor = System.Drawing.Color.White;
            this.lbl_Female.Location = new System.Drawing.Point(75, 20);
            this.lbl_Female.Name = "lbl_Female";
            this.lbl_Female.Size = new System.Drawing.Size(135, 75);
            this.lbl_Female.TabIndex = 1;
            this.lbl_Female.Text = "Nữ:\r\n-- %";
            this.lbl_Female.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Female.MouseEnter += new System.EventHandler(this.panel_Female_MouseEnter);
            this.lbl_Female.MouseLeave += new System.EventHandler(this.panel_Female_MouseLeave);
            // 
            // panel_Other
            // 
            this.panel_Other.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.panel_Other.Controls.Add(this.lbl_OtherIcon);
            this.panel_Other.Controls.Add(this.lbl_Other);
            this.panel_Other.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panel_Other.Location = new System.Drawing.Point(745, 25);
            this.panel_Other.Name = "panel_Other";
            this.panel_Other.Size = new System.Drawing.Size(220, 115);
            this.panel_Other.TabIndex = 3;
            this.panel_Other.MouseEnter += new System.EventHandler(this.panel_Other_MouseEnter);
            this.panel_Other.MouseLeave += new System.EventHandler(this.panel_Other_MouseLeave);
            // 
            // lbl_OtherIcon
            // 
            this.lbl_OtherIcon.Font = new System.Drawing.Font("Segoe UI", 26F);
            this.lbl_OtherIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(233)))), ((int)(((byte)(247)))));
            this.lbl_OtherIcon.Location = new System.Drawing.Point(10, 25);
            this.lbl_OtherIcon.Name = "lbl_OtherIcon";
            this.lbl_OtherIcon.Size = new System.Drawing.Size(60, 60);
            this.lbl_OtherIcon.TabIndex = 0;
            this.lbl_OtherIcon.Text = "✨";
            this.lbl_OtherIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_OtherIcon.MouseEnter += new System.EventHandler(this.panel_Other_MouseEnter);
            this.lbl_OtherIcon.MouseLeave += new System.EventHandler(this.panel_Other_MouseLeave);
            // 
            // lbl_Other
            // 
            this.lbl_Other.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_Other.ForeColor = System.Drawing.Color.White;
            this.lbl_Other.Location = new System.Drawing.Point(75, 20);
            this.lbl_Other.Name = "lbl_Other";
            this.lbl_Other.Size = new System.Drawing.Size(135, 75);
            this.lbl_Other.TabIndex = 1;
            this.lbl_Other.Text = "Khác:\r\n-- %";
            this.lbl_Other.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Other.MouseEnter += new System.EventHandler(this.panel_Other_MouseEnter);
            this.lbl_Other.MouseLeave += new System.EventHandler(this.panel_Other_MouseLeave);
            // 
            // chart_Gender
            // 
            this.chart_Gender.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chart_Gender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            chartArea2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            chartArea2.Name = "ChartArea1";
            this.chart_Gender.ChartAreas.Add(chartArea2);
            legend2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            legend2.Font = new System.Drawing.Font("Segoe UI", 10F);
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend1";
            this.chart_Gender.Legends.Add(legend2);
            this.chart_Gender.Location = new System.Drawing.Point(25, 162);
            this.chart_Gender.Name = "chart_Gender";
            this.chart_Gender.Size = new System.Drawing.Size(940, 533);
            this.chart_Gender.TabIndex = 4;
            // 
            // uc_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.chart_Gender);
            this.Controls.Add(this.panel_Other);
            this.Controls.Add(this.panel_Female);
            this.Controls.Add(this.panel_Male);
            this.Controls.Add(this.panel_Total);
            this.Name = "uc_Dashboard";
            this.Size = new System.Drawing.Size(995, 720);
            this.Load += new System.EventHandler(this.uc_Dashboard_Load);
            this.panel_Total.ResumeLayout(false);
            this.panel_Male.ResumeLayout(false);
            this.panel_Female.ResumeLayout(false);
            this.panel_Other.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart_Gender)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Total;
        private System.Windows.Forms.Label lbl_TotalIcon;
        private System.Windows.Forms.Label lbl_Total;
        private System.Windows.Forms.Panel panel_Male;
        private System.Windows.Forms.Label lbl_MaleIcon;
        private System.Windows.Forms.Label lbl_Male;
        private System.Windows.Forms.Panel panel_Female;
        private System.Windows.Forms.Label lbl_FemaleIcon;
        private System.Windows.Forms.Label lbl_Female;
        private System.Windows.Forms.Panel panel_Other;
        private System.Windows.Forms.Label lbl_OtherIcon;
        private System.Windows.Forms.Label lbl_Other;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Gender;
    }
}
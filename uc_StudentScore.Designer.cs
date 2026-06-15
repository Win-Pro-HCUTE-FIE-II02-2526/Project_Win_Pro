namespace QUAN_LY_SINH_VIEN
{
    partial class uc_StudentScore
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
            this.lbl_Title = new System.Windows.Forms.Label();
            this.pnl_InfoCard = new System.Windows.Forms.Panel();
            this.lbl_Lname = new System.Windows.Forms.Label();
            this.lbl_Fname = new System.Windows.Forms.Label();
            this.lbl_MssvTag = new System.Windows.Forms.Label();
            this.txb_Lname = new System.Windows.Forms.TextBox();
            this.txb_Fname = new System.Windows.Forms.TextBox();
            this.txb_MSSV = new System.Windows.Forms.TextBox();
            this.dgv_Scores = new System.Windows.Forms.DataGridView();
            this.pnl_SummaryCard = new System.Windows.Forms.Panel();
            this.btn_Print = new System.Windows.Forms.Button();
            this.lbl_XepLoai = new System.Windows.Forms.Label();
            this.lbl_TongTC = new System.Windows.Forms.Label();
            this.lbl_DiemTB = new System.Windows.Forms.Label();
            this.btn_ExportWord = new System.Windows.Forms.Button();
            this.pnl_InfoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Scores)).BeginInit();
            this.pnl_SummaryCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.lbl_Title.Location = new System.Drawing.Point(20, 15);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(495, 32);
            this.lbl_Title.TabIndex = 4;
            this.lbl_Title.Text = "TRA CỨU BẢNG ĐIỂM CHI TIẾT SINH VIÊN";
            // 
            // pnl_InfoCard
            // 
            this.pnl_InfoCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_InfoCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(243)))), ((int)(((byte)(244)))));
            this.pnl_InfoCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_InfoCard.Controls.Add(this.lbl_Lname);
            this.pnl_InfoCard.Controls.Add(this.lbl_Fname);
            this.pnl_InfoCard.Controls.Add(this.lbl_MssvTag);
            this.pnl_InfoCard.Controls.Add(this.txb_Lname);
            this.pnl_InfoCard.Controls.Add(this.txb_Fname);
            this.pnl_InfoCard.Controls.Add(this.txb_MSSV);
            this.pnl_InfoCard.Location = new System.Drawing.Point(25, 65);
            this.pnl_InfoCard.Name = "pnl_InfoCard";
            this.pnl_InfoCard.Size = new System.Drawing.Size(1025, 90);
            this.pnl_InfoCard.TabIndex = 0;
            // 
            // lbl_Lname
            // 
            this.lbl_Lname.AutoSize = true;
            this.lbl_Lname.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Lname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lbl_Lname.Location = new System.Drawing.Point(620, 15);
            this.lbl_Lname.Name = "lbl_Lname";
            this.lbl_Lname.Size = new System.Drawing.Size(39, 21);
            this.lbl_Lname.TabIndex = 0;
            this.lbl_Lname.Text = "Tên:";
            // 
            // lbl_Fname
            // 
            this.lbl_Fname.AutoSize = true;
            this.lbl_Fname.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Fname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lbl_Fname.Location = new System.Drawing.Point(320, 15);
            this.lbl_Fname.Name = "lbl_Fname";
            this.lbl_Fname.Size = new System.Drawing.Size(121, 21);
            this.lbl_Fname.TabIndex = 1;
            this.lbl_Fname.Text = "Họ và tên đệm:";
            // 
            // lbl_MssvTag
            // 
            this.lbl_MssvTag.AutoSize = true;
            this.lbl_MssvTag.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_MssvTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.lbl_MssvTag.Location = new System.Drawing.Point(20, 15);
            this.lbl_MssvTag.Name = "lbl_MssvTag";
            this.lbl_MssvTag.Size = new System.Drawing.Size(125, 21);
            this.lbl_MssvTag.TabIndex = 2;
            this.lbl_MssvTag.Text = "Mã số sinh viên:";
            // 
            // txb_Lname
            // 
            this.txb_Lname.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txb_Lname.Location = new System.Drawing.Point(624, 42);
            this.txb_Lname.Name = "txb_Lname";
            this.txb_Lname.Size = new System.Drawing.Size(160, 31);
            this.txb_Lname.TabIndex = 2;
            // 
            // txb_Fname
            // 
            this.txb_Fname.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txb_Fname.Location = new System.Drawing.Point(324, 42);
            this.txb_Fname.Name = "txb_Fname";
            this.txb_Fname.Size = new System.Drawing.Size(260, 31);
            this.txb_Fname.TabIndex = 1;
            // 
            // txb_MSSV
            // 
            this.txb_MSSV.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txb_MSSV.Location = new System.Drawing.Point(24, 42);
            this.txb_MSSV.Name = "txb_MSSV";
            this.txb_MSSV.Size = new System.Drawing.Size(260, 31);
            this.txb_MSSV.TabIndex = 0;
            // 
            // dgv_Scores
            // 
            this.dgv_Scores.AllowUserToAddRows = false;
            this.dgv_Scores.AllowUserToDeleteRows = false;
            this.dgv_Scores.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_Scores.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Scores.ColumnHeadersHeight = 35;
            this.dgv_Scores.Location = new System.Drawing.Point(25, 175);
            this.dgv_Scores.Name = "dgv_Scores";
            this.dgv_Scores.ReadOnly = true;
            this.dgv_Scores.RowHeadersVisible = false;
            this.dgv_Scores.RowHeadersWidth = 51;
            this.dgv_Scores.RowTemplate.Height = 32;
            this.dgv_Scores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Scores.Size = new System.Drawing.Size(1001, 435);
            this.dgv_Scores.TabIndex = 1;
            // 
            // pnl_SummaryCard
            // 
            this.pnl_SummaryCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_SummaryCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(249)))));
            this.pnl_SummaryCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_SummaryCard.Controls.Add(this.btn_Print);
            this.pnl_SummaryCard.Controls.Add(this.lbl_XepLoai);
            this.pnl_SummaryCard.Controls.Add(this.lbl_TongTC);
            this.pnl_SummaryCard.Controls.Add(this.lbl_DiemTB);
            this.pnl_SummaryCard.Controls.Add(this.btn_ExportWord);
            this.pnl_SummaryCard.Location = new System.Drawing.Point(25, 635);
            this.pnl_SummaryCard.Name = "pnl_SummaryCard";
            this.pnl_SummaryCard.Size = new System.Drawing.Size(1025, 95);
            this.pnl_SummaryCard.TabIndex = 2;
            // 
            // btn_Print
            // 
            this.btn_Print.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Print.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.btn_Print.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Print.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_Print.ForeColor = System.Drawing.Color.White;
            this.btn_Print.Location = new System.Drawing.Point(620, 25);
            this.btn_Print.Name = "btn_Print";
            this.btn_Print.Size = new System.Drawing.Size(160, 45);
            this.btn_Print.TabIndex = 0;
            this.btn_Print.Text = "🖨️ In bảng điểm";
            this.btn_Print.UseVisualStyleBackColor = false;
            this.btn_Print.Click += new System.EventHandler(this.btn_Print_Click);
            // 
            // lbl_XepLoai
            // 
            this.lbl_XepLoai.AutoSize = true;
            this.lbl_XepLoai.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lbl_XepLoai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(57)))), ((int)(((byte)(70)))));
            this.lbl_XepLoai.Location = new System.Drawing.Point(440, 32);
            this.lbl_XepLoai.Name = "lbl_XepLoai";
            this.lbl_XepLoai.Size = new System.Drawing.Size(120, 28);
            this.lbl_XepLoai.TabIndex = 1;
            this.lbl_XepLoai.Text = "Xếp Loại: --";
            // 
            // lbl_TongTC
            // 
            this.lbl_TongTC.AutoSize = true;
            this.lbl_TongTC.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_TongTC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(85)))), ((int)(((byte)(104)))));
            this.lbl_TongTC.Location = new System.Drawing.Point(230, 34);
            this.lbl_TongTC.Name = "lbl_TongTC";
            this.lbl_TongTC.Size = new System.Drawing.Size(171, 25);
            this.lbl_TongTC.TabIndex = 2;
            this.lbl_TongTC.Text = "Tổng Số Tín Chỉ: --";
            // 
            // lbl_DiemTB
            // 
            this.lbl_DiemTB.AutoSize = true;
            this.lbl_DiemTB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_DiemTB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.lbl_DiemTB.Location = new System.Drawing.Point(15, 31);
            this.lbl_DiemTB.Name = "lbl_DiemTB";
            this.lbl_DiemTB.Size = new System.Drawing.Size(198, 28);
            this.lbl_DiemTB.TabIndex = 3;
            this.lbl_DiemTB.Text = "Điểm Trung Bình: --";
            // 
            // btn_ExportWord
            // 
            this.btn_ExportWord.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ExportWord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btn_ExportWord.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ExportWord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ExportWord.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_ExportWord.ForeColor = System.Drawing.Color.White;
            this.btn_ExportWord.Location = new System.Drawing.Point(795, 25);
            this.btn_ExportWord.Name = "btn_ExportWord";
            this.btn_ExportWord.Size = new System.Drawing.Size(205, 45);
            this.btn_ExportWord.TabIndex = 4;
            this.btn_ExportWord.Text = "📝 Xuất tệp Word (.docx)";
            this.btn_ExportWord.UseVisualStyleBackColor = false;
            this.btn_ExportWord.Click += new System.EventHandler(this.btn_ExportWord_Click);
            // 
            // uc_StudentScore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnl_SummaryCard);
            this.Controls.Add(this.dgv_Scores);
            this.Controls.Add(this.pnl_InfoCard);
            this.Controls.Add(this.lbl_Title);
            this.Name = "uc_StudentScore";
            this.Size = new System.Drawing.Size(1078, 753);
            this.Load += new System.EventHandler(this.uc_StudentScore_Load);
            this.pnl_InfoCard.ResumeLayout(false);
            this.pnl_InfoCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Scores)).EndInit();
            this.pnl_SummaryCard.ResumeLayout(false);
            this.pnl_SummaryCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel pnl_InfoCard;
        private System.Windows.Forms.Label lbl_Lname;
        private System.Windows.Forms.Label lbl_Fname;
        private System.Windows.Forms.Label lbl_MssvTag;
        private System.Windows.Forms.TextBox txb_Lname;
        private System.Windows.Forms.TextBox txb_Fname;
        private System.Windows.Forms.TextBox txb_MSSV;
        private System.Windows.Forms.DataGridView dgv_Scores;
        private System.Windows.Forms.Panel pnl_SummaryCard;
        private System.Windows.Forms.Label lbl_XepLoai;
        private System.Windows.Forms.Label lbl_TongTC;
        private System.Windows.Forms.Label lbl_DiemTB;
        private System.Windows.Forms.Button btn_ExportWord;
        private System.Windows.Forms.Button btn_Print;
    }
}
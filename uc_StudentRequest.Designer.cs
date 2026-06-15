namespace QUAN_LY_SINH_VIEN
{
    partial class uc_StudentRequest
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
            this.pnl_LeftContainer = new System.Windows.Forms.Panel();
            this.btn_Send = new System.Windows.Forms.Button();
            this.txb_MSSV = new System.Windows.Forms.TextBox();
            this.lbl_MSSV = new System.Windows.Forms.Label();
            this.lbl_LeftNote = new System.Windows.Forms.Label();
            this.pnl_RightContainer = new System.Windows.Forms.Panel();
            this.txb_Content = new System.Windows.Forms.TextBox();
            this.lbl_Content = new System.Windows.Forms.Label();
            this.pnl_LeftContainer.SuspendLayout();
            this.pnl_RightContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.lbl_Title.Location = new System.Drawing.Point(25, 20);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(496, 32);
            this.lbl_Title.TabIndex = 0;
            this.lbl_Title.Text = "CỔNG TIẾP NHẬN ĐƠN TÍN CHỈ TRỰC TUYẾN";
            // 
            // pnl_LeftContainer
            // 
            this.pnl_LeftContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnl_LeftContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_LeftContainer.Controls.Add(this.btn_Send);
            this.pnl_LeftContainer.Controls.Add(this.txb_MSSV);
            this.pnl_LeftContainer.Controls.Add(this.lbl_MSSV);
            this.pnl_LeftContainer.Controls.Add(this.lbl_LeftNote);
            this.pnl_LeftContainer.Location = new System.Drawing.Point(30, 80);
            this.pnl_LeftContainer.Name = "pnl_LeftContainer";
            this.pnl_LeftContainer.Size = new System.Drawing.Size(360, 640);
            this.pnl_LeftContainer.TabIndex = 1;
            // 
            // btn_Send
            // 
            this.btn_Send.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btn_Send.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Send.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Send.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_Send.ForeColor = System.Drawing.Color.White;
            this.btn_Send.Location = new System.Drawing.Point(25, 170);
            this.btn_Send.Name = "btn_Send";
            this.btn_Send.Size = new System.Drawing.Size(310, 46);
            this.btn_Send.TabIndex = 3;
            this.btn_Send.Text = "🚀 Gửi đơn yêu cầu";
            this.btn_Send.UseVisualStyleBackColor = false;
            this.btn_Send.Click += new System.EventHandler(this.btn_Send_Click);
            // 
            // txb_MSSV
            // 
            this.txb_MSSV.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txb_MSSV.Location = new System.Drawing.Point(25, 110);
            this.txb_MSSV.Name = "txb_MSSV";
            this.txb_MSSV.Size = new System.Drawing.Size(310, 32);
            this.txb_MSSV.TabIndex = 2;
            // 
            // lbl_MSSV
            // 
            this.lbl_MSSV.AutoSize = true;
            this.lbl_MSSV.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_MSSV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lbl_MSSV.Location = new System.Drawing.Point(21, 80);
            this.lbl_MSSV.Name = "lbl_MSSV";
            this.lbl_MSSV.Size = new System.Drawing.Size(161, 23);
            this.lbl_MSSV.TabIndex = 1;
            this.lbl_MSSV.Text = "Xác nhận mã số SV:";
            // 
            // lbl_LeftNote
            // 
            this.lbl_LeftNote.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lbl_LeftNote.ForeColor = System.Drawing.Color.DimGray;
            this.lbl_LeftNote.Location = new System.Drawing.Point(21, 20);
            this.lbl_LeftNote.Name = "lbl_LeftNote";
            this.lbl_LeftNote.Size = new System.Drawing.Size(314, 50);
            this.lbl_LeftNote.TabIndex = 0;
            this.lbl_LeftNote.Text = "* Vui lòng kiểm tra chính xác thông tin cá nhân trước khi thực hiện gửi đơn xác t" +
    "hực.";
            // 
            // pnl_RightContainer
            // 
            this.pnl_RightContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnl_RightContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_RightContainer.Controls.Add(this.txb_Content);
            this.pnl_RightContainer.Controls.Add(this.lbl_Content);
            this.pnl_RightContainer.Location = new System.Drawing.Point(415, 80);
            this.pnl_RightContainer.Name = "pnl_RightContainer";
            this.pnl_RightContainer.Size = new System.Drawing.Size(635, 640);
            this.pnl_RightContainer.TabIndex = 2;
            // 
            // txb_Content
            // 
            this.txb_Content.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txb_Content.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txb_Content.Location = new System.Drawing.Point(25, 60);
            this.txb_Content.Multiline = true;
            this.txb_Content.Name = "txb_Content";
            this.txb_Content.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txb_Content.Size = new System.Drawing.Size(585, 550);
            this.txb_Content.TabIndex = 1;
            // 
            // lbl_Content
            // 
            this.lbl_Content.AutoSize = true;
            this.lbl_Content.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Content.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lbl_Content.Location = new System.Drawing.Point(21, 20);
            this.lbl_Content.Name = "lbl_Content";
            this.lbl_Content.Size = new System.Drawing.Size(341, 23);
            this.lbl_Content.TabIndex = 0;
            this.lbl_Content.Text = "Nội dung chi tiết đơn kiến nghị / giải trình:";
            // 
            // uc_StudentRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnl_RightContainer);
            this.Controls.Add(this.pnl_LeftContainer);
            this.Controls.Add(this.lbl_Title);
            this.Name = "uc_StudentRequest";
            this.Size = new System.Drawing.Size(1078, 753);
            this.Load += new System.EventHandler(this.uc_StudentRequest_Load);
            this.pnl_LeftContainer.ResumeLayout(false);
            this.pnl_LeftContainer.PerformLayout();
            this.pnl_RightContainer.ResumeLayout(false);
            this.pnl_RightContainer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel pnl_LeftContainer;
        private System.Windows.Forms.Label lbl_LeftNote;
        private System.Windows.Forms.Label lbl_MSSV;
        private System.Windows.Forms.TextBox txb_MSSV;
        private System.Windows.Forms.Button btn_Send;
        private System.Windows.Forms.Panel pnl_RightContainer;
        private System.Windows.Forms.Label lbl_Content;
        private System.Windows.Forms.TextBox txb_Content;
    }
}
namespace QUAN_LY_SINH_VIEN
{
    partial class uc_StudentRequest
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_MSSV = new System.Windows.Forms.Label();
            this.lbl_FullName = new System.Windows.Forms.Label();
            this.txb_RequestContent = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_SendRequest = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvMyRequests = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_MSSV
            // 
            this.lbl_MSSV.AutoSize = true;
            this.lbl_MSSV.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_MSSV.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_MSSV.Location = new System.Drawing.Point(17, 74);
            this.lbl_MSSV.Name = "lbl_MSSV";
            this.lbl_MSSV.Size = new System.Drawing.Size(70, 28);
            this.lbl_MSSV.TabIndex = 0;
            this.lbl_MSSV.Text = "MSSV:";
            // 
            // lbl_FullName
            // 
            this.lbl_FullName.AutoSize = true;
            this.lbl_FullName.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_FullName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbl_FullName.Location = new System.Drawing.Point(17, 102);
            this.lbl_FullName.Name = "lbl_FullName";
            this.lbl_FullName.Size = new System.Drawing.Size(80, 28);
            this.lbl_FullName.TabIndex = 2;
            this.lbl_FullName.Text = "Họ tên:";
            // 
            // txb_RequestContent
            // 
            this.txb_RequestContent.Location = new System.Drawing.Point(71, 161);
            this.txb_RequestContent.Multiline = true;
            this.txb_RequestContent.Name = "txb_RequestContent";
            this.txb_RequestContent.Size = new System.Drawing.Size(461, 174);
            this.txb_RequestContent.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(67, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Nội dung yêu cầu:";
            // 
            // btn_SendRequest
            // 
            this.btn_SendRequest.Location = new System.Drawing.Point(457, 341);
            this.btn_SendRequest.Name = "btn_SendRequest";
            this.btn_SendRequest.Size = new System.Drawing.Size(75, 23);
            this.btn_SendRequest.TabIndex = 5;
            this.btn_SendRequest.Text = "Yêu cầu";
            this.btn_SendRequest.UseVisualStyleBackColor = true;
            this.btn_SendRequest.Click += new System.EventHandler(this.btn_SendRequest_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(200, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 45);
            this.label1.TabIndex = 6;
            this.label1.Text = "GỬI YÊU CẦU";
            // 
            // dgvMyRequests
            // 
            this.dgvMyRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyRequests.Location = new System.Drawing.Point(71, 396);
            this.dgvMyRequests.Name = "dgvMyRequests";
            this.dgvMyRequests.RowHeadersWidth = 51;
            this.dgvMyRequests.RowTemplate.Height = 24;
            this.dgvMyRequests.Size = new System.Drawing.Size(461, 224);
            this.dgvMyRequests.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(67, 370);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 23);
            this.label2.TabIndex = 8;
            this.label2.Text = "Yêu cầu đã gửi:";
            // 
            // uc_StudentRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvMyRequests);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_SendRequest);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txb_RequestContent);
            this.Controls.Add(this.lbl_FullName);
            this.Controls.Add(this.lbl_MSSV);
            this.Name = "uc_StudentRequest";
            this.Size = new System.Drawing.Size(615, 641);
            this.Load += new System.EventHandler(this.uc_StudentRequest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_MSSV;
        private System.Windows.Forms.Label lbl_FullName;
        private System.Windows.Forms.TextBox txb_RequestContent;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_SendRequest;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvMyRequests;
        private System.Windows.Forms.Label label2;
    }
}

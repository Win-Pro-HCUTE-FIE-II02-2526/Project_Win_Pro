namespace QUAN_LY_SINH_VIEN
{
    partial class uc_AdminRequest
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbo_FilterStatus = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Reload = new System.Windows.Forms.Button();
            this.dgvAllRequests = new System.Windows.Forms.DataGridView();
            this.btn_Approve = new System.Windows.Forms.Button();
            this.btn_Decline = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(93, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(502, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "QUẢN LÝ YÊU CẦU SINH VIÊN  ";
            // 
            // cbo_FilterStatus
            // 
            this.cbo_FilterStatus.FormattingEnabled = true;
            this.cbo_FilterStatus.Location = new System.Drawing.Point(101, 132);
            this.cbo_FilterStatus.Name = "cbo_FilterStatus";
            this.cbo_FilterStatus.Size = new System.Drawing.Size(218, 24);
            this.cbo_FilterStatus.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(22, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "Bộ lọc:";
            // 
            // btn_Reload
            // 
            this.btn_Reload.Location = new System.Drawing.Point(347, 133);
            this.btn_Reload.Name = "btn_Reload";
            this.btn_Reload.Size = new System.Drawing.Size(75, 23);
            this.btn_Reload.TabIndex = 4;
            this.btn_Reload.Text = "Tải lại";
            this.btn_Reload.UseVisualStyleBackColor = true;
            // 
            // dgvAllRequests
            // 
            this.dgvAllRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllRequests.Location = new System.Drawing.Point(27, 171);
            this.dgvAllRequests.Name = "dgvAllRequests";
            this.dgvAllRequests.RowHeadersWidth = 51;
            this.dgvAllRequests.RowTemplate.Height = 24;
            this.dgvAllRequests.Size = new System.Drawing.Size(568, 225);
            this.dgvAllRequests.TabIndex = 5;
            // 
            // btn_Approve
            // 
            this.btn_Approve.Location = new System.Drawing.Point(101, 432);
            this.btn_Approve.Name = "btn_Approve";
            this.btn_Approve.Size = new System.Drawing.Size(75, 23);
            this.btn_Approve.TabIndex = 6;
            this.btn_Approve.Text = "Duyệt";
            this.btn_Approve.UseVisualStyleBackColor = true;
            // 
            // btn_Decline
            // 
            this.btn_Decline.Location = new System.Drawing.Point(347, 432);
            this.btn_Decline.Name = "btn_Decline";
            this.btn_Decline.Size = new System.Drawing.Size(75, 23);
            this.btn_Decline.TabIndex = 7;
            this.btn_Decline.Text = "Từ chối";
            this.btn_Decline.UseVisualStyleBackColor = true;
            // 
            // uc_AdminRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_Decline);
            this.Controls.Add(this.btn_Approve);
            this.Controls.Add(this.dgvAllRequests);
            this.Controls.Add(this.btn_Reload);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbo_FilterStatus);
            this.Controls.Add(this.label1);
            this.Name = "uc_AdminRequest";
            this.Size = new System.Drawing.Size(645, 650);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbo_FilterStatus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_Reload;
        private System.Windows.Forms.DataGridView dgvAllRequests;
        private System.Windows.Forms.Button btn_Approve;
        private System.Windows.Forms.Button btn_Decline;
    }
}

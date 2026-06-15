namespace QUAN_LY_SINH_VIEN
{
    partial class uc_AdminApprove
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbl_Title = new System.Windows.Forms.Label();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.btn_Approve = new System.Windows.Forms.Button();
            this.btn_Decline = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl_Title.Location = new System.Drawing.Point(20, 20);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(590, 32);
            this.lbl_Title.TabIndex = 0;
            this.lbl_Title.Text = "HỆ THỐNG PHÊ DUYỆT ĐƠN TÍN CHỈ TRỰC TUYẾN";
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.BackgroundColor = System.Drawing.Color.White;
            this.dgvPending.ColumnHeadersHeight = 29;
            this.dgvPending.Location = new System.Drawing.Point(20, 80);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.RowHeadersWidth = 51;
            this.dgvPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPending.Size = new System.Drawing.Size(1038, 450);
            this.dgvPending.TabIndex = 1;
            this.dgvPending.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPending_CellClick);
            // 
            // btn_Approve
            // 
            this.btn_Approve.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Approve.Location = new System.Drawing.Point(20, 560);
            this.btn_Approve.Name = "btn_Approve";
            this.btn_Approve.Size = new System.Drawing.Size(180, 45);
            this.btn_Approve.TabIndex = 2;
            this.btn_Approve.Text = "✔️ Approved";
            this.btn_Approve.Click += new System.EventHandler(this.btn_Approve_Click);
            // 
            // btn_Decline
            // 
            this.btn_Decline.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Decline.Location = new System.Drawing.Point(220, 560);
            this.btn_Decline.Name = "btn_Decline";
            this.btn_Decline.Size = new System.Drawing.Size(180, 45);
            this.btn_Decline.TabIndex = 3;
            this.btn_Decline.Text = "❌ Declined";
            this.btn_Decline.Click += new System.EventHandler(this.btn_Decline_Click);
            // 
            // uc_AdminApprove
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.dgvPending);
            this.Controls.Add(this.btn_Approve);
            this.Controls.Add(this.btn_Decline);
            this.Name = "uc_AdminApprove";
            this.Size = new System.Drawing.Size(1078, 753);
            this.Load += new System.EventHandler(this.uc_AdminApprove_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.Button btn_Approve;
        private System.Windows.Forms.Button btn_Decline;
    }
}
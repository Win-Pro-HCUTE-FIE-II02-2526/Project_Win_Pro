namespace QUAN_LY_SINH_VIEN
{
    partial class uc_ClassroomInformation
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
            this.dgvClassrooms = new System.Windows.Forms.DataGridView();
            this.btn_ClearSearch = new System.Windows.Forms.Button();
            this.btn_Search = new System.Windows.Forms.Button();
            this.txb_Search = new System.Windows.Forms.TextBox();
            this.txb_GVCN = new System.Windows.Forms.TextBox();
            this.lbl_GVCN = new System.Windows.Forms.Label();
            this.txb_SiSo = new System.Windows.Forms.TextBox();
            this.lbl_SiSo = new System.Windows.Forms.Label();
            this.txb_TenLop = new System.Windows.Forms.TextBox();
            this.lbl_TenLop = new System.Windows.Forms.Label();
            this.txb_MaLop = new System.Windows.Forms.TextBox();
            this.lbl_MaLop = new System.Windows.Forms.Label();
            this.lbl_Title = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassrooms)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvClassrooms
            // 
            this.dgvClassrooms.AllowUserToAddRows = false;
            this.dgvClassrooms.AllowUserToDeleteRows = false;
            this.dgvClassrooms.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvClassrooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvClassrooms.ColumnHeadersHeight = 32;
            this.dgvClassrooms.Location = new System.Drawing.Point(385, 84);
            this.dgvClassrooms.Name = "dgvClassrooms";
            this.dgvClassrooms.ReadOnly = true;
            this.dgvClassrooms.RowHeadersVisible = false;
            this.dgvClassrooms.RowHeadersWidth = 51;
            this.dgvClassrooms.RowTemplate.Height = 30;
            this.dgvClassrooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClassrooms.Size = new System.Drawing.Size(673, 650);
            this.dgvClassrooms.TabIndex = 29;
            this.dgvClassrooms.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClassrooms_CellClick);
            // 
            // btn_ClearSearch
            // 
            this.btn_ClearSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ClearSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_ClearSearch.Location = new System.Drawing.Point(948, 22);
            this.btn_ClearSearch.Name = "btn_ClearSearch";
            this.btn_ClearSearch.Size = new System.Drawing.Size(110, 34);
            this.btn_ClearSearch.TabIndex = 28;
            this.btn_ClearSearch.Text = "Xóa lọc";
            this.btn_ClearSearch.UseVisualStyleBackColor = true;
            this.btn_ClearSearch.Click += new System.EventHandler(this.btn_ClearSearch_Click);
            // 
            // btn_Search
            // 
            this.btn_Search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Search.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Search.Location = new System.Drawing.Point(835, 22);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(105, 34);
            this.btn_Search.TabIndex = 27;
            this.btn_Search.Text = "Tìm kiếm";
            this.btn_Search.UseVisualStyleBackColor = true;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // txb_Search
            // 
            this.txb_Search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txb_Search.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txb_Search.Location = new System.Drawing.Point(525, 24);
            this.txb_Search.Name = "txb_Search";
            this.txb_Search.Size = new System.Drawing.Size(300, 30);
            this.txb_Search.TabIndex = 26;
            // 
            // txb_GVCN
            // 
            this.txb_GVCN.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txb_GVCN.Location = new System.Drawing.Point(25, 354);
            this.txb_GVCN.Name = "txb_GVCN";
            this.txb_GVCN.Size = new System.Drawing.Size(320, 30);
            this.txb_GVCN.TabIndex = 24;
            // 
            // lbl_GVCN
            // 
            this.lbl_GVCN.AutoSize = true;
            this.lbl_GVCN.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_GVCN.Location = new System.Drawing.Point(25, 324);
            this.lbl_GVCN.Name = "lbl_GVCN";
            this.lbl_GVCN.Size = new System.Drawing.Size(126, 23);
            this.lbl_GVCN.TabIndex = 23;
            this.lbl_GVCN.Text = "GV Chủ nhiệm:";
            // 
            // txb_SiSo
            // 
            this.txb_SiSo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txb_SiSo.Location = new System.Drawing.Point(25, 274);
            this.txb_SiSo.Name = "txb_SiSo";
            this.txb_SiSo.Size = new System.Drawing.Size(320, 30);
            this.txb_SiSo.TabIndex = 22;
            // 
            // lbl_SiSo
            // 
            this.lbl_SiSo.AutoSize = true;
            this.lbl_SiSo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_SiSo.Location = new System.Drawing.Point(25, 244);
            this.lbl_SiSo.Name = "lbl_SiSo";
            this.lbl_SiSo.Size = new System.Drawing.Size(49, 23);
            this.lbl_SiSo.TabIndex = 21;
            this.lbl_SiSo.Text = "Sĩ số:";
            // 
            // txb_TenLop
            // 
            this.txb_TenLop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txb_TenLop.Location = new System.Drawing.Point(25, 194);
            this.txb_TenLop.Name = "txb_TenLop";
            this.txb_TenLop.Size = new System.Drawing.Size(320, 30);
            this.txb_TenLop.TabIndex = 20;
            // 
            // lbl_TenLop
            // 
            this.lbl_TenLop.AutoSize = true;
            this.lbl_TenLop.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_TenLop.Location = new System.Drawing.Point(25, 164);
            this.lbl_TenLop.Name = "lbl_TenLop";
            this.lbl_TenLop.Size = new System.Drawing.Size(69, 23);
            this.lbl_TenLop.TabIndex = 19;
            this.lbl_TenLop.Text = "Tên lớp:";
            // 
            // txb_MaLop
            // 
            this.txb_MaLop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txb_MaLop.Location = new System.Drawing.Point(25, 114);
            this.txb_MaLop.Name = "txb_MaLop";
            this.txb_MaLop.Size = new System.Drawing.Size(320, 30);
            this.txb_MaLop.TabIndex = 18;
            // 
            // lbl_MaLop
            // 
            this.lbl_MaLop.AutoSize = true;
            this.lbl_MaLop.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_MaLop.Location = new System.Drawing.Point(25, 84);
            this.lbl_MaLop.Name = "lbl_MaLop";
            this.lbl_MaLop.Size = new System.Drawing.Size(68, 23);
            this.lbl_MaLop.TabIndex = 17;
            this.lbl_MaLop.Text = "Mã lớp:";
            // 
            // lbl_Title
            // 
            this.lbl_Title.AutoSize = true;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.lbl_Title.Location = new System.Drawing.Point(20, 19);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(259, 32);
            this.lbl_Title.TabIndex = 16;
            this.lbl_Title.Text = "THÔNG TIN LỚP HỌC";
            // 
            // uc_ClassroomInformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvClassrooms);
            this.Controls.Add(this.btn_ClearSearch);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.txb_Search);
            this.Controls.Add(this.txb_GVCN);
            this.Controls.Add(this.lbl_GVCN);
            this.Controls.Add(this.txb_SiSo);
            this.Controls.Add(this.lbl_SiSo);
            this.Controls.Add(this.txb_TenLop);
            this.Controls.Add(this.lbl_TenLop);
            this.Controls.Add(this.txb_MaLop);
            this.Controls.Add(this.lbl_MaLop);
            this.Controls.Add(this.lbl_Title);
            this.Name = "uc_ClassroomInformation";
            this.Size = new System.Drawing.Size(1078, 753);
            this.Load += new System.EventHandler(this.uc_ClassroomInformation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassrooms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvClassrooms;
        private System.Windows.Forms.Button btn_ClearSearch;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.TextBox txb_Search;
        private System.Windows.Forms.TextBox txb_GVCN;
        private System.Windows.Forms.Label lbl_GVCN;
        private System.Windows.Forms.TextBox txb_SiSo;
        private System.Windows.Forms.Label lbl_SiSo;
        private System.Windows.Forms.TextBox txb_TenLop;
        private System.Windows.Forms.Label lbl_TenLop;
        private System.Windows.Forms.TextBox txb_MaLop;
        private System.Windows.Forms.Label lbl_MaLop;
        private System.Windows.Forms.Label lbl_Title;
    }
}

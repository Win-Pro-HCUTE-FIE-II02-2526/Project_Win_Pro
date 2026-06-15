namespace QUAN_LY_SINH_VIEN
{
    partial class UC_ClassroomManage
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
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.txb_search = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txb_MaLop = new System.Windows.Forms.TextBox();
            this.txb_TenLop = new System.Windows.Forms.TextBox();
            this.txb_GVCN = new System.Windows.Forms.TextBox();
            this.nud_SiSo = new System.Windows.Forms.NumericUpDown();
            this.dgvClassroom = new System.Windows.Forms.DataGridView();
            this.gb_ClassroomInformation = new System.Windows.Forms.GroupBox();
            this.gb_ThaoTac = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nud_SiSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassroom)).BeginInit();
            this.gb_ClassroomInformation.SuspendLayout();
            this.gb_ThaoTac.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Add
            // 
            this.btn_Add.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_Add.Location = new System.Drawing.Point(6, 34);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(102, 49);
            this.btn_Add.TabIndex = 0;
            this.btn_Add.Text = "Thêm";
            this.btn_Add.UseVisualStyleBackColor = true;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_Edit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_Edit.Location = new System.Drawing.Point(6, 167);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(102, 53);
            this.btn_Edit.TabIndex = 2;
            this.btn_Edit.Text = "Chỉnh sửa";
            this.btn_Edit.UseVisualStyleBackColor = false;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.btn_Delete.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_Delete.Location = new System.Drawing.Point(6, 100);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(102, 53);
            this.btn_Delete.TabIndex = 3;
            this.btn_Delete.Text = "Xóa";
            this.btn_Delete.UseVisualStyleBackColor = true;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_Clear.Location = new System.Drawing.Point(6, 235);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(102, 53);
            this.btn_Clear.TabIndex = 4;
            this.btn_Clear.Text = "Xóa toàn bộ";
            this.btn_Clear.UseVisualStyleBackColor = true;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // txb_search
            // 
            this.txb_search.Location = new System.Drawing.Point(118, 383);
            this.txb_search.Name = "txb_search";
            this.txb_search.Size = new System.Drawing.Size(100, 22);
            this.txb_search.TabIndex = 5;
            this.txb_search.TextChanged += new System.EventHandler(this.txb_search_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 383);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Tìm Kiếm:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(58, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 23);
            this.label2.TabIndex = 7;
            this.label2.Text = "Mã lớp:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(310, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 23);
            this.label3.TabIndex = 8;
            this.label3.Text = "Tên lớp:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label4.Location = new System.Drawing.Point(57, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 23);
            this.label4.TabIndex = 9;
            this.label4.Text = "Sĩ số:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label5.Location = new System.Drawing.Point(310, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 23);
            this.label5.TabIndex = 10;
            this.label5.Text = "GVCN:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // txb_MaLop
            // 
            this.txb_MaLop.Location = new System.Drawing.Point(61, 107);
            this.txb_MaLop.Name = "txb_MaLop";
            this.txb_MaLop.Size = new System.Drawing.Size(174, 32);
            this.txb_MaLop.TabIndex = 11;
            this.txb_MaLop.TextChanged += new System.EventHandler(this.txb_MaLop_TextChanged);
            // 
            // txb_TenLop
            // 
            this.txb_TenLop.Location = new System.Drawing.Point(314, 107);
            this.txb_TenLop.Name = "txb_TenLop";
            this.txb_TenLop.Size = new System.Drawing.Size(188, 32);
            this.txb_TenLop.TabIndex = 12;
            // 
            // txb_GVCN
            // 
            this.txb_GVCN.Location = new System.Drawing.Point(314, 199);
            this.txb_GVCN.Name = "txb_GVCN";
            this.txb_GVCN.Size = new System.Drawing.Size(188, 32);
            this.txb_GVCN.TabIndex = 13;
            // 
            // nud_SiSo
            // 
            this.nud_SiSo.Location = new System.Drawing.Point(60, 199);
            this.nud_SiSo.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nud_SiSo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_SiSo.Name = "nud_SiSo";
            this.nud_SiSo.Size = new System.Drawing.Size(174, 32);
            this.nud_SiSo.TabIndex = 14;
            this.nud_SiSo.Value = new decimal(new int[] {
            40,
            0,
            0,
            0});
            // 
            // dgvClassroom
            // 
            this.dgvClassroom.AllowUserToAddRows = false;
            this.dgvClassroom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClassroom.Location = new System.Drawing.Point(32, 411);
            this.dgvClassroom.MultiSelect = false;
            this.dgvClassroom.Name = "dgvClassroom";
            this.dgvClassroom.ReadOnly = true;
            this.dgvClassroom.RowHeadersWidth = 51;
            this.dgvClassroom.RowTemplate.Height = 24;
            this.dgvClassroom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClassroom.Size = new System.Drawing.Size(700, 218);
            this.dgvClassroom.TabIndex = 15;
            this.dgvClassroom.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClassroom_CellClick);
            // 
            // gb_ClassroomInformation
            // 
            this.gb_ClassroomInformation.Controls.Add(this.txb_MaLop);
            this.gb_ClassroomInformation.Controls.Add(this.label2);
            this.gb_ClassroomInformation.Controls.Add(this.label5);
            this.gb_ClassroomInformation.Controls.Add(this.txb_GVCN);
            this.gb_ClassroomInformation.Controls.Add(this.nud_SiSo);
            this.gb_ClassroomInformation.Controls.Add(this.txb_TenLop);
            this.gb_ClassroomInformation.Controls.Add(this.label3);
            this.gb_ClassroomInformation.Controls.Add(this.label4);
            this.gb_ClassroomInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.gb_ClassroomInformation.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.gb_ClassroomInformation.Location = new System.Drawing.Point(18, 58);
            this.gb_ClassroomInformation.Name = "gb_ClassroomInformation";
            this.gb_ClassroomInformation.Size = new System.Drawing.Size(562, 304);
            this.gb_ClassroomInformation.TabIndex = 30;
            this.gb_ClassroomInformation.TabStop = false;
            this.gb_ClassroomInformation.Text = "Thông tin lớp học";
            this.gb_ClassroomInformation.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // gb_ThaoTac
            // 
            this.gb_ThaoTac.Controls.Add(this.btn_Add);
            this.gb_ThaoTac.Controls.Add(this.btn_Delete);
            this.gb_ThaoTac.Controls.Add(this.btn_Clear);
            this.gb_ThaoTac.Controls.Add(this.btn_Edit);
            this.gb_ThaoTac.ForeColor = System.Drawing.SystemColors.Highlight;
            this.gb_ThaoTac.Location = new System.Drawing.Point(596, 58);
            this.gb_ThaoTac.Name = "gb_ThaoTac";
            this.gb_ThaoTac.Size = new System.Drawing.Size(128, 304);
            this.gb_ThaoTac.TabIndex = 31;
            this.gb_ThaoTac.TabStop = false;
            this.gb_ThaoTac.Text = "Thao tác:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label6.Location = new System.Drawing.Point(220, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(316, 46);
            this.label6.TabIndex = 15;
            this.label6.Text = "QUẢN LÝ LỚP HỌC";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // UC_ClassroomManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label6);
            this.Controls.Add(this.gb_ThaoTac);
            this.Controls.Add(this.gb_ClassroomInformation);
            this.Controls.Add(this.dgvClassroom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txb_search);
            this.Name = "UC_ClassroomManage";
            this.Size = new System.Drawing.Size(782, 654);
            this.Load += new System.EventHandler(this.UC_ClassroomManage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nud_SiSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassroom)).EndInit();
            this.gb_ClassroomInformation.ResumeLayout(false);
            this.gb_ClassroomInformation.PerformLayout();
            this.gb_ThaoTac.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.TextBox txb_search;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txb_MaLop;
        private System.Windows.Forms.TextBox txb_TenLop;
        private System.Windows.Forms.TextBox txb_GVCN;
        private System.Windows.Forms.NumericUpDown nud_SiSo;
        private System.Windows.Forms.DataGridView dgvClassroom;
        private System.Windows.Forms.GroupBox gb_ClassroomInformation;
        private System.Windows.Forms.GroupBox gb_ThaoTac;
        private System.Windows.Forms.Label label6;
    }
}

namespace QUAN_LY_SINH_VIEN
{
    partial class uc_CourseManage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvCourses = new Guna.UI2.WinForms.Guna2DataGridView();
            this.txb_MaMH = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_TenMH = new Guna.UI2.WinForms.Guna2TextBox();
            this.txb_Mota = new Guna.UI2.WinForms.Guna2TextBox();
            this.nud_SoTC = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lbl_SoTC = new System.Windows.Forms.Label();
            this.btn_AddCourse = new Guna.UI2.WinForms.Guna2Button();
            this.btn_EditCourse = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DeleteCourse = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Clear = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_SoTC)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCourses
            // 
            this.dgvCourses.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvCourses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCourses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCourses.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvCourses.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCourses.ColumnHeadersHeight = 35;
            this.dgvCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCourses.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCourses.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCourses.Location = new System.Drawing.Point(400, 20);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.RowHeadersVisible = false;
            this.dgvCourses.RowHeadersWidth = 51;
            this.dgvCourses.RowTemplate.Height = 35;
            this.dgvCourses.Size = new System.Drawing.Size(657, 711);
            this.dgvCourses.TabIndex = 9;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvCourses.ThemeStyle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvCourses.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCourses.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.dgvCourses.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCourses.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCourses.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvCourses.ThemeStyle.HeaderStyle.Height = 35;
            this.dgvCourses.ThemeStyle.ReadOnly = true;
            this.dgvCourses.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCourses.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvCourses.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvCourses.ThemeStyle.RowsStyle.Height = 35;
            this.dgvCourses.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCourses.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvCourses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCourses_CellClick);
            this.dgvCourses.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCourses_CellContentClick);
            // 
            // txb_MaMH
            // 
            this.txb_MaMH.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_MaMH.DefaultText = "";
            this.txb_MaMH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txb_MaMH.ForeColor = System.Drawing.Color.Black;
            this.txb_MaMH.Location = new System.Drawing.Point(25, 20);
            this.txb_MaMH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_MaMH.Name = "txb_MaMH";
            this.txb_MaMH.PlaceholderText = "Mã môn học (Ví dụ: MH01)*";
            this.txb_MaMH.SelectedText = "";
            this.txb_MaMH.Size = new System.Drawing.Size(340, 40);
            this.txb_MaMH.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.txb_MaMH.TabIndex = 0;
            // 
            // txb_TenMH
            // 
            this.txb_TenMH.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_TenMH.DefaultText = "";
            this.txb_TenMH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txb_TenMH.ForeColor = System.Drawing.Color.Black;
            this.txb_TenMH.Location = new System.Drawing.Point(25, 80);
            this.txb_TenMH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_TenMH.Name = "txb_TenMH";
            this.txb_TenMH.PlaceholderText = "Tên môn học *";
            this.txb_TenMH.SelectedText = "";
            this.txb_TenMH.Size = new System.Drawing.Size(340, 40);
            this.txb_TenMH.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.txb_TenMH.TabIndex = 1;
            // 
            // txb_Mota
            // 
            this.txb_Mota.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_Mota.DefaultText = "";
            this.txb_Mota.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txb_Mota.ForeColor = System.Drawing.Color.Black;
            this.txb_Mota.Location = new System.Drawing.Point(25, 210);
            this.txb_Mota.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_Mota.Multiline = true;
            this.txb_Mota.Name = "txb_Mota";
            this.txb_Mota.PlaceholderText = "Mô tả tóm tắt nội dung môn học...";
            this.txb_Mota.SelectedText = "";
            this.txb_Mota.Size = new System.Drawing.Size(340, 100);
            this.txb_Mota.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            this.txb_Mota.TabIndex = 3;
            // 
            // nud_SoTC
            // 
            this.nud_SoTC.BackColor = System.Drawing.Color.Transparent;
            this.nud_SoTC.BorderRadius = 4;
            this.nud_SoTC.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nud_SoTC.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nud_SoTC.Location = new System.Drawing.Point(120, 150);
            this.nud_SoTC.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nud_SoTC.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.nud_SoTC.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_SoTC.Name = "nud_SoTC";
            this.nud_SoTC.Size = new System.Drawing.Size(120, 36);
            this.nud_SoTC.TabIndex = 2;
            this.nud_SoTC.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lbl_SoTC
            // 
            this.lbl_SoTC.AutoSize = true;
            this.lbl_SoTC.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_SoTC.ForeColor = System.Drawing.Color.Gray;
            this.lbl_SoTC.Location = new System.Drawing.Point(25, 158);
            this.lbl_SoTC.Name = "lbl_SoTC";
            this.lbl_SoTC.Size = new System.Drawing.Size(55, 21);
            this.lbl_SoTC.TabIndex = 8;
            this.lbl_SoTC.Text = "Số TC:";
            // 
            // btn_AddCourse
            // 
            this.btn_AddCourse.Animated = true;
            this.btn_AddCourse.BorderRadius = 4;
            this.btn_AddCourse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddCourse.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btn_AddCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_AddCourse.ForeColor = System.Drawing.Color.White;
            this.btn_AddCourse.Location = new System.Drawing.Point(25, 340);
            this.btn_AddCourse.Name = "btn_AddCourse";
            this.btn_AddCourse.Size = new System.Drawing.Size(160, 40);
            this.btn_AddCourse.TabIndex = 4;
            this.btn_AddCourse.Text = "➕ Thêm môn";
            this.btn_AddCourse.Click += new System.EventHandler(this.btn_AddCourse_Click);
            // 
            // btn_EditCourse
            // 
            this.btn_EditCourse.Animated = true;
            this.btn_EditCourse.BorderRadius = 4;
            this.btn_EditCourse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_EditCourse.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btn_EditCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_EditCourse.ForeColor = System.Drawing.Color.Black;
            this.btn_EditCourse.Location = new System.Drawing.Point(205, 340);
            this.btn_EditCourse.Name = "btn_EditCourse";
            this.btn_EditCourse.Size = new System.Drawing.Size(160, 40);
            this.btn_EditCourse.TabIndex = 5;
            this.btn_EditCourse.Text = "✏️ Sửa môn";
            this.btn_EditCourse.Click += new System.EventHandler(this.btn_EditCourse_Click);
            // 
            // btn_DeleteCourse
            // 
            this.btn_DeleteCourse.Animated = true;
            this.btn_DeleteCourse.BorderRadius = 4;
            this.btn_DeleteCourse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_DeleteCourse.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btn_DeleteCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_DeleteCourse.ForeColor = System.Drawing.Color.White;
            this.btn_DeleteCourse.Location = new System.Drawing.Point(29, 400);
            this.btn_DeleteCourse.Name = "btn_DeleteCourse";
            this.btn_DeleteCourse.Size = new System.Drawing.Size(160, 40);
            this.btn_DeleteCourse.TabIndex = 6;
            this.btn_DeleteCourse.Text = "🗑️ Xóa môn";
            this.btn_DeleteCourse.Click += new System.EventHandler(this.btn_DeleteCourse_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.Animated = true;
            this.btn_Clear.BorderRadius = 4;
            this.btn_Clear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Clear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btn_Clear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Clear.ForeColor = System.Drawing.Color.White;
            this.btn_Clear.Location = new System.Drawing.Point(205, 400);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(160, 40);
            this.btn_Clear.TabIndex = 7;
            this.btn_Clear.Text = "🔄 Làm mới";
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // uc_CourseManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_Clear);
            this.Controls.Add(this.btn_DeleteCourse);
            this.Controls.Add(this.btn_EditCourse);
            this.Controls.Add(this.btn_AddCourse);
            this.Controls.Add(this.lbl_SoTC);
            this.Controls.Add(this.nud_SoTC);
            this.Controls.Add(this.txb_Mota);
            this.Controls.Add(this.txb_TenMH);
            this.Controls.Add(this.txb_MaMH);
            this.Controls.Add(this.dgvCourses);
            this.Name = "uc_CourseManage";
            this.Size = new System.Drawing.Size(1078, 753);
            this.Load += new System.EventHandler(this.uc_CourseManage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_SoTC)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvCourses;
        private Guna.UI2.WinForms.Guna2TextBox txb_MaMH;
        private Guna.UI2.WinForms.Guna2TextBox txb_TenMH;
        private Guna.UI2.WinForms.Guna2TextBox txb_Mota;
        private Guna.UI2.WinForms.Guna2NumericUpDown nud_SoTC;
        private System.Windows.Forms.Label lbl_SoTC;
        private Guna.UI2.WinForms.Guna2Button btn_AddCourse;
        private Guna.UI2.WinForms.Guna2Button btn_EditCourse;
        private Guna.UI2.WinForms.Guna2Button btn_DeleteCourse;
        private Guna.UI2.WinForms.Guna2Button btn_Clear;
    }
}
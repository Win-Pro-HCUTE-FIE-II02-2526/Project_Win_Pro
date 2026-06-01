namespace QUAN_LY_SINH_VIEN
{
    partial class uc_CourseRegister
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cboStudent = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblStudent = new System.Windows.Forms.Label();
            this.txb_SearchCourse = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_Search = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ClearSearch = new Guna.UI2.WinForms.Guna2Button();
            this.dgvCourses = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgvClasses = new Guna.UI2.WinForms.Guna2DataGridView();
            this.dgvRegistered = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lbl_TitleMaster = new System.Windows.Forms.Label();
            this.lbl_TitleDetail = new System.Windows.Forms.Label();
            this.lbl_SelectedInfo = new System.Windows.Forms.Label();
            this.lbl_TitleRegistered = new System.Windows.Forms.Label();
            this.lbl_TotalCredits = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClasses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistered)).BeginInit();
            this.SuspendLayout();
            // 
            // cboStudent
            // 
            this.cboStudent.BackColor = System.Drawing.Color.Transparent;
            this.cboStudent.BorderRadius = 4;
            this.cboStudent.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStudent.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.cboStudent.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.cboStudent.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStudent.ForeColor = System.Drawing.Color.Black;
            this.cboStudent.ItemHeight = 30;
            this.cboStudent.Location = new System.Drawing.Point(165, 20);
            this.cboStudent.Name = "cboStudent";
            this.cboStudent.Size = new System.Drawing.Size(320, 36);
            this.cboStudent.TabIndex = 0;
            this.cboStudent.SelectedIndexChanged += new System.EventHandler(this.cboStudent_SelectedIndexChanged);
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStudent.Location = new System.Drawing.Point(20, 25);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(138, 25);
            this.lblStudent.TabIndex = 1;
            this.lblStudent.Text = "Chọn sinh viên:";
            // 
            // txb_SearchCourse
            // 
            this.txb_SearchCourse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txb_SearchCourse.BorderRadius = 4;
            this.txb_SearchCourse.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txb_SearchCourse.DefaultText = "";
            this.txb_SearchCourse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txb_SearchCourse.ForeColor = System.Drawing.Color.Black;
            this.txb_SearchCourse.Location = new System.Drawing.Point(545, 20);
            this.txb_SearchCourse.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txb_SearchCourse.Name = "txb_SearchCourse";
            this.txb_SearchCourse.PlaceholderText = "Nhập mã số hoặc tên môn học...";
            this.txb_SearchCourse.SelectedText = "";
            this.txb_SearchCourse.Size = new System.Drawing.Size(280, 36);
            this.txb_SearchCourse.TabIndex = 2;
            // 
            // btn_Search
            // 
            this.btn_Search.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Search.Animated = true;
            this.btn_Search.BorderRadius = 4;
            this.btn_Search.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.btn_Search.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Search.ForeColor = System.Drawing.Color.White;
            this.btn_Search.Location = new System.Drawing.Point(835, 20);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(105, 36);
            this.btn_Search.TabIndex = 3;
            this.btn_Search.Text = "Tìm kiếm";
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // btn_ClearSearch
            // 
            this.btn_ClearSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ClearSearch.Animated = true;
            this.btn_ClearSearch.BorderRadius = 4;
            this.btn_ClearSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btn_ClearSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_ClearSearch.ForeColor = System.Drawing.Color.White;
            this.btn_ClearSearch.Location = new System.Drawing.Point(948, 20);
            this.btn_ClearSearch.Name = "btn_ClearSearch";
            this.btn_ClearSearch.Size = new System.Drawing.Size(110, 36);
            this.btn_ClearSearch.TabIndex = 4;
            this.btn_ClearSearch.Text = "Xóa lọc";
            this.btn_ClearSearch.Click += new System.EventHandler(this.btn_ClearSearch_Click);
            // 
            // dgvCourses
            // 
            this.dgvCourses.AllowUserToAddRows = false;
            this.dgvCourses.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvCourses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCourses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCourses.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            this.dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCourses.ColumnHeadersHeight = 32;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCourses.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCourses.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCourses.Location = new System.Drawing.Point(20, 110);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.ReadOnly = true;
            this.dgvCourses.RowHeadersVisible = false;
            this.dgvCourses.RowHeadersWidth = 51;
            this.dgvCourses.RowTemplate.Height = 30;
            this.dgvCourses.Size = new System.Drawing.Size(1038, 170);
            this.dgvCourses.TabIndex = 5;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvCourses.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvCourses.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCourses.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvCourses.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCourses.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCourses.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCourses.ThemeStyle.HeaderStyle.Height = 32;
            this.dgvCourses.ThemeStyle.ReadOnly = true;
            this.dgvCourses.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvCourses.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCourses.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCourses.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvCourses.ThemeStyle.RowsStyle.Height = 30;
            this.dgvCourses.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCourses.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvCourses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCourses_CellClick);
            // 
            // dgvClasses
            // 
            this.dgvClasses.AllowUserToAddRows = false;
            this.dgvClasses.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvClasses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvClasses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvClasses.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            this.dgvClasses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvClasses.ColumnHeadersHeight = 32;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvClasses.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvClasses.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvClasses.Location = new System.Drawing.Point(20, 330);
            this.dgvClasses.Name = "dgvClasses";
            this.dgvClasses.ReadOnly = true;
            this.dgvClasses.RowHeadersVisible = false;
            this.dgvClasses.RowHeadersWidth = 51;
            this.dgvClasses.RowTemplate.Height = 32;
            this.dgvClasses.Size = new System.Drawing.Size(1038, 175);
            this.dgvClasses.TabIndex = 6;
            this.dgvClasses.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvClasses.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvClasses.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvClasses.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvClasses.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvClasses.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvClasses.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvClasses.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvClasses.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvClasses.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvClasses.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvClasses.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvClasses.ThemeStyle.HeaderStyle.Height = 32;
            this.dgvClasses.ThemeStyle.ReadOnly = true;
            this.dgvClasses.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvClasses.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvClasses.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvClasses.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvClasses.ThemeStyle.RowsStyle.Height = 32;
            this.dgvClasses.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvClasses.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvClasses.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClasses_CellContentClick);
            // 
            // dgvRegistered
            // 
            this.dgvRegistered.AllowUserToAddRows = false;
            this.dgvRegistered.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.dgvRegistered.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvRegistered.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRegistered.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            this.dgvRegistered.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvRegistered.ColumnHeadersHeight = 32;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRegistered.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvRegistered.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRegistered.Location = new System.Drawing.Point(20, 555);
            this.dgvRegistered.Name = "dgvRegistered";
            this.dgvRegistered.ReadOnly = true;
            this.dgvRegistered.RowHeadersVisible = false;
            this.dgvRegistered.RowHeadersWidth = 51;
            this.dgvRegistered.Size = new System.Drawing.Size(1038, 175);
            this.dgvRegistered.TabIndex = 10;
            this.dgvRegistered.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRegistered.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvRegistered.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvRegistered.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvRegistered.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvRegistered.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvRegistered.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRegistered.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvRegistered.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRegistered.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRegistered.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRegistered.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRegistered.ThemeStyle.HeaderStyle.Height = 32;
            this.dgvRegistered.ThemeStyle.ReadOnly = true;
            this.dgvRegistered.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvRegistered.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRegistered.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRegistered.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvRegistered.ThemeStyle.RowsStyle.Height = 22;
            this.dgvRegistered.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRegistered.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvRegistered.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRegistered_CellContentClick);
            // 
            // lbl_TitleMaster
            // 
            this.lbl_TitleMaster.AutoSize = true;
            this.lbl_TitleMaster.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_TitleMaster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.lbl_TitleMaster.Location = new System.Drawing.Point(16, 80);
            this.lbl_TitleMaster.Name = "lbl_TitleMaster";
            this.lbl_TitleMaster.Size = new System.Drawing.Size(266, 25);
            this.lbl_TitleMaster.TabIndex = 7;
            this.lbl_TitleMaster.Text = "MÔN HỌC DỰ KIẾN ĐĂNG KÝ";
            // 
            // lbl_TitleDetail
            // 
            this.lbl_TitleDetail.AutoSize = true;
            this.lbl_TitleDetail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_TitleDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lbl_TitleDetail.Location = new System.Drawing.Point(16, 300);
            this.lbl_TitleDetail.Name = "lbl_TitleDetail";
            this.lbl_TitleDetail.Size = new System.Drawing.Size(259, 25);
            this.lbl_TitleDetail.TabIndex = 8;
            this.lbl_TitleDetail.Text = "DANH SÁCH LỚP HỌC PHẦN";
            // 
            // lbl_SelectedInfo
            // 
            this.lbl_SelectedInfo.AutoSize = true;
            this.lbl_SelectedInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lbl_SelectedInfo.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl_SelectedInfo.Location = new System.Drawing.Point(355, 301);
            this.lbl_SelectedInfo.Name = "lbl_SelectedInfo";
            this.lbl_SelectedInfo.Size = new System.Drawing.Size(253, 23);
            this.lbl_SelectedInfo.TabIndex = 9;
            this.lbl_SelectedInfo.Text = "(Click chọn một môn để xem lớp)";
            // 
            // lbl_TitleRegistered
            // 
            this.lbl_TitleRegistered.AutoSize = true;
            this.lbl_TitleRegistered.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_TitleRegistered.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lbl_TitleRegistered.Location = new System.Drawing.Point(16, 525);
            this.lbl_TitleRegistered.Name = "lbl_TitleRegistered";
            this.lbl_TitleRegistered.Size = new System.Drawing.Size(330, 25);
            this.lbl_TitleRegistered.TabIndex = 11;
            this.lbl_TitleRegistered.Text = "DANH SÁCH MÔN HỌC ĐÃ ĐĂNG KÝ";
            // 
            // lbl_TotalCredits
            // 
            this.lbl_TotalCredits.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_TotalCredits.AutoSize = true;
            this.lbl_TotalCredits.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_TotalCredits.ForeColor = System.Drawing.Color.Firebrick;
            this.lbl_TotalCredits.Location = new System.Drawing.Point(731, 523);
            this.lbl_TotalCredits.Name = "lbl_TotalCredits";
            this.lbl_TotalCredits.Size = new System.Drawing.Size(268, 25);
            this.lbl_TotalCredits.TabIndex = 12;
            this.lbl_TotalCredits.Text = "Tổng số tín chỉ đã đăng ký: 0";
            // 
            // uc_CourseRegister
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbl_TotalCredits);
            this.Controls.Add(this.lbl_TitleRegistered);
            this.Controls.Add(this.dgvRegistered);
            this.Controls.Add(this.lbl_SelectedInfo);
            this.Controls.Add(this.lbl_TitleDetail);
            this.Controls.Add(this.lbl_TitleMaster);
            this.Controls.Add(this.dgvClasses);
            this.Controls.Add(this.dgvCourses);
            this.Controls.Add(this.btn_ClearSearch);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.txb_SearchCourse);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.cboStudent);
            this.Name = "uc_CourseRegister";
            this.Size = new System.Drawing.Size(1078, 753);
            this.Load += new System.EventHandler(this.uc_CourseRegister_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClasses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistered)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ComboBox cboStudent;
        private System.Windows.Forms.Label lblStudent;
        private Guna.UI2.WinForms.Guna2TextBox txb_SearchCourse;
        private Guna.UI2.WinForms.Guna2Button btn_Search;
        private Guna.UI2.WinForms.Guna2Button btn_ClearSearch;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCourses;
        private Guna.UI2.WinForms.Guna2DataGridView dgvClasses;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRegistered;
        private System.Windows.Forms.Label lbl_TitleMaster;
        private System.Windows.Forms.Label lbl_TitleDetail;
        private System.Windows.Forms.Label lbl_SelectedInfo;
        private System.Windows.Forms.Label lbl_TitleRegistered;
        private System.Windows.Forms.Label lbl_TotalCredits;
    }
}
namespace QUAN_LY_SINH_VIEN
{
    partial class uc_Contact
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
            this.pnl_FilterHeader = new System.Windows.Forms.Panel();
            this.btn_AddGroupQuick = new System.Windows.Forms.Button();
            this.btn_Export = new System.Windows.Forms.Button();
            this.btn_Filter = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lbl_SearchTitle = new System.Windows.Forms.Label();
            this.cboGroup = new System.Windows.Forms.ComboBox();
            this.lbl_GroupTitle = new System.Windows.Forms.Label();
            this.dgvContacts = new System.Windows.Forms.DataGridView();
            this.pnl_Detail = new System.Windows.Forms.Panel();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lbl_AddressTitle = new System.Windows.Forms.Label();
            this.grb_Gender = new System.Windows.Forms.GroupBox();
            this.rdoFemale = new System.Windows.Forms.RadioButton();
            this.rdoMale = new System.Windows.Forms.RadioButton();
            this.dtpDob = new System.Windows.Forms.DateTimePicker();
            this.lbl_DobTitle = new System.Windows.Forms.Label();
            this.txtLname = new System.Windows.Forms.TextBox();
            this.lbl_LnameTitle = new System.Windows.Forms.Label();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_Add = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lbl_EmailTitle = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lbl_PhoneTitle = new System.Windows.Forms.Label();
            this.txtFname = new System.Windows.Forms.TextBox();
            this.lbl_NameTitle = new System.Windows.Forms.Label();
            this.lbl_DetailHeader = new System.Windows.Forms.Label();
            this.pic_Avatar = new System.Windows.Forms.PictureBox();
            this.pnl_FilterHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContacts)).BeginInit();
            this.pnl_Detail.SuspendLayout();
            this.grb_Gender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Avatar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_FilterHeader
            // 
            this.pnl_FilterHeader.BackColor = System.Drawing.Color.White;
            this.pnl_FilterHeader.Controls.Add(this.btn_AddGroupQuick);
            this.pnl_FilterHeader.Controls.Add(this.btn_Export);
            this.pnl_FilterHeader.Controls.Add(this.btn_Filter);
            this.pnl_FilterHeader.Controls.Add(this.txtSearch);
            this.pnl_FilterHeader.Controls.Add(this.lbl_SearchTitle);
            this.pnl_FilterHeader.Controls.Add(this.cboGroup);
            this.pnl_FilterHeader.Controls.Add(this.lbl_GroupTitle);
            this.pnl_FilterHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_FilterHeader.Location = new System.Drawing.Point(0, 0);
            this.pnl_FilterHeader.Name = "pnl_FilterHeader";
            this.pnl_FilterHeader.Size = new System.Drawing.Size(995, 90);
            this.pnl_FilterHeader.TabIndex = 0;
            // 
            // btn_AddGroupQuick
            // 
            this.btn_AddGroupQuick.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(184)))), ((int)(((byte)(92)))));
            this.btn_AddGroupQuick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddGroupQuick.FlatAppearance.BorderSize = 0;
            this.btn_AddGroupQuick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AddGroupQuick.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_AddGroupQuick.ForeColor = System.Drawing.Color.White;
            this.btn_AddGroupQuick.Location = new System.Drawing.Point(245, 32);
            this.btn_AddGroupQuick.Name = "btn_AddGroupQuick";
            this.btn_AddGroupQuick.Size = new System.Drawing.Size(35, 33);
            this.btn_AddGroupQuick.TabIndex = 6;
            this.btn_AddGroupQuick.Text = "＋";
            this.btn_AddGroupQuick.UseVisualStyleBackColor = false;
           
            // 
            // btn_Export
            // 
            this.btn_Export.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(115)))), ((int)(((byte)(232)))));
            this.btn_Export.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Export.FlatAppearance.BorderSize = 0;
            this.btn_Export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Export.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Export.ForeColor = System.Drawing.Color.White;
            this.btn_Export.Location = new System.Drawing.Point(845, 30);
            this.btn_Export.Name = "btn_Export";
            this.btn_Export.Size = new System.Drawing.Size(130, 36);
            this.btn_Export.TabIndex = 5;
            this.btn_Export.Text = "📥 Export";
            this.btn_Export.UseVisualStyleBackColor = false;
            this.btn_Export.Click += new System.EventHandler(this.btn_Export_Click);
            // 
            // btn_Filter
            // 
            this.btn_Filter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(180)))), ((int)(((byte)(215)))));
            this.btn_Filter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Filter.FlatAppearance.BorderSize = 0;
            this.btn_Filter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Filter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Filter.ForeColor = System.Drawing.Color.White;
            this.btn_Filter.Location = new System.Drawing.Point(580, 30);
            this.btn_Filter.Name = "btn_Filter";
            this.btn_Filter.Size = new System.Drawing.Size(100, 36);
            this.btn_Filter.TabIndex = 4;
            this.btn_Filter.Text = "Lọc";
            this.btn_Filter.UseVisualStyleBackColor = false;
            this.btn_Filter.Click += new System.EventHandler(this.btn_Filter_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.Location = new System.Drawing.Point(300, 32);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(260, 32);
            this.txtSearch.TabIndex = 3;
            // 
            // lbl_SearchTitle
            // 
            this.lbl_SearchTitle.AutoSize = true;
            this.lbl_SearchTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_SearchTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_SearchTitle.Location = new System.Drawing.Point(296, 9);
            this.lbl_SearchTitle.Name = "lbl_SearchTitle";
            this.lbl_SearchTitle.Size = new System.Drawing.Size(159, 20);
            this.lbl_SearchTitle.TabIndex = 2;
            this.lbl_SearchTitle.Text = "Tìm kiếm tên hoặc SĐT";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroup.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Location = new System.Drawing.Point(20, 32);
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(220, 33);
            this.cboGroup.TabIndex = 1;
            this.cboGroup.SelectedIndexChanged += new System.EventHandler(this.cboGroup_SelectedIndexChanged);
            // 
            // lbl_GroupTitle
            // 
            this.lbl_GroupTitle.AutoSize = true;
            this.lbl_GroupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_GroupTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_GroupTitle.Location = new System.Drawing.Point(16, 9);
            this.lbl_GroupTitle.Name = "lbl_GroupTitle";
            this.lbl_GroupTitle.Size = new System.Drawing.Size(100, 20);
            this.lbl_GroupTitle.TabIndex = 0;
            this.lbl_GroupTitle.Text = "Nhóm liên hệ";
            // 
            // dgvContacts
            // 
            this.dgvContacts.AllowUserToAddRows = false;
            this.dgvContacts.AllowUserToDeleteRows = false;
            this.dgvContacts.BackgroundColor = System.Drawing.Color.White;
            this.dgvContacts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContacts.ColumnHeadersHeight = 40;
            this.dgvContacts.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvContacts.Location = new System.Drawing.Point(0, 90);
            this.dgvContacts.Name = "dgvContacts";
            this.dgvContacts.ReadOnly = true;
            this.dgvContacts.RowHeadersVisible = false;
            this.dgvContacts.RowTemplate.Height = 35;
            this.dgvContacts.Size = new System.Drawing.Size(600, 630);
            this.dgvContacts.TabIndex = 1;
            this.dgvContacts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvContacts_CellClick);
            // 
            // pnl_Detail
            // 
            this.pnl_Detail.BackColor = System.Drawing.Color.White;
            this.pnl_Detail.Controls.Add(this.txtAddress);
            this.pnl_Detail.Controls.Add(this.lbl_AddressTitle);
            this.pnl_Detail.Controls.Add(this.grb_Gender);
            this.pnl_Detail.Controls.Add(this.dtpDob);
            this.pnl_Detail.Controls.Add(this.lbl_DobTitle);
            this.pnl_Detail.Controls.Add(this.txtLname);
            this.pnl_Detail.Controls.Add(this.lbl_LnameTitle);
            this.pnl_Detail.Controls.Add(this.btn_Delete);
            this.pnl_Detail.Controls.Add(this.btn_Edit);
            this.pnl_Detail.Controls.Add(this.btn_Add);
            this.pnl_Detail.Controls.Add(this.txtEmail);
            this.pnl_Detail.Controls.Add(this.lbl_EmailTitle);
            this.pnl_Detail.Controls.Add(this.txtPhone);
            this.pnl_Detail.Controls.Add(this.lbl_PhoneTitle);
            this.pnl_Detail.Controls.Add(this.txtFname);
            this.pnl_Detail.Controls.Add(this.lbl_NameTitle);
            this.pnl_Detail.Controls.Add(this.lbl_DetailHeader);
            this.pnl_Detail.Controls.Add(this.pic_Avatar);
            this.pnl_Detail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Detail.Location = new System.Drawing.Point(600, 90);
            this.pnl_Detail.Name = "pnl_Detail";
            this.pnl_Detail.Size = new System.Drawing.Size(395, 630);
            this.pnl_Detail.TabIndex = 2;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.Location = new System.Drawing.Point(20, 485);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(350, 60);
            this.txtAddress.TabIndex = 16;
            // 
            // lbl_AddressTitle
            // 
            this.lbl_AddressTitle.AutoSize = true;
            this.lbl_AddressTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AddressTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_AddressTitle.Location = new System.Drawing.Point(16, 462);
            this.lbl_AddressTitle.Name = "lbl_AddressTitle";
            this.lbl_AddressTitle.Size = new System.Drawing.Size(56, 20);
            this.lbl_AddressTitle.TabIndex = 15;
            this.lbl_AddressTitle.Text = "Địa chỉ";
            // 
            // grb_Gender
            // 
            this.grb_Gender.Controls.Add(this.rdoFemale);
            this.grb_Gender.Controls.Add(this.rdoMale);
            this.grb_Gender.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.grb_Gender.ForeColor = System.Drawing.Color.Gray;
            this.grb_Gender.Location = new System.Drawing.Point(210, 315);
            this.grb_Gender.Name = "grb_Gender";
            this.grb_Gender.Size = new System.Drawing.Size(160, 65);
            this.grb_Gender.TabIndex = 14;
            this.grb_Gender.TabStop = false;
            this.grb_Gender.Text = "Giới tính";
            // 
            // rdoFemale
            // 
            this.rdoFemale.AutoSize = true;
            this.rdoFemale.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoFemale.ForeColor = System.Drawing.Color.Black;
            this.rdoFemale.Location = new System.Drawing.Point(90, 27);
            this.rdoFemale.Name = "rdoFemale";
            this.rdoFemale.Size = new System.Drawing.Size(52, 25);
            this.rdoFemale.TabIndex = 1;
            this.rdoFemale.Text = "Nữ";
            this.rdoFemale.UseVisualStyleBackColor = true;
            // 
            // rdoMale
            // 
            this.rdoMale.AutoSize = true;
            this.rdoMale.Checked = true;
            this.rdoMale.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdoMale.ForeColor = System.Drawing.Color.Black;
            this.rdoMale.Location = new System.Drawing.Point(15, 27);
            this.rdoMale.Name = "rdoMale";
            this.rdoMale.Size = new System.Drawing.Size(64, 25);
            this.rdoMale.TabIndex = 0;
            this.rdoMale.TabStop = true;
            this.rdoMale.Text = "Nam";
            this.rdoMale.UseVisualStyleBackColor = true;
            // 
            // dtpDob
            // 
            this.dtpDob.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDob.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDob.Location = new System.Drawing.Point(20, 340);
            this.dtpDob.Name = "dtpDob";
            this.dtpDob.Size = new System.Drawing.Size(170, 30);
            this.dtpDob.TabIndex = 13;
            // 
            // lbl_DobTitle
            // 
            this.lbl_DobTitle.AutoSize = true;
            this.lbl_DobTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_DobTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_DobTitle.Location = new System.Drawing.Point(16, 317);
            this.lbl_DobTitle.Name = "lbl_DobTitle";
            this.lbl_DobTitle.Size = new System.Drawing.Size(78, 20);
            this.lbl_DobTitle.TabIndex = 12;
            this.lbl_DobTitle.Text = "Ngày sinh";
            // 
            // txtLname
            // 
            this.txtLname.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtLname.Location = new System.Drawing.Point(210, 270);
            this.txtLname.Name = "txtLname";
            this.txtLname.Size = new System.Drawing.Size(160, 31);
            this.txtLname.TabIndex = 11;
            // 
            // lbl_LnameTitle
            // 
            this.lbl_LnameTitle.AutoSize = true;
            this.lbl_LnameTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_LnameTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_LnameTitle.Location = new System.Drawing.Point(206, 247);
            this.lbl_LnameTitle.Name = "lbl_LnameTitle";
            this.lbl_LnameTitle.Size = new System.Drawing.Size(33, 20);
            this.lbl_LnameTitle.TabIndex = 10;
            this.lbl_LnameTitle.Text = "Tên";
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btn_Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Delete.FlatAppearance.BorderSize = 0;
            this.btn_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Delete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Delete.ForeColor = System.Drawing.Color.White;
            this.btn_Delete.Location = new System.Drawing.Point(265, 565);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(105, 42);
            this.btn_Delete.TabIndex = 10;
            this.btn_Delete.Text = "Delete";
            this.btn_Delete.UseVisualStyleBackColor = false;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(220)))), ((int)(((byte)(180)))));
            this.btn_Edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Edit.FlatAppearance.BorderSize = 0;
            this.btn_Edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Edit.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(145, 565);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(105, 42);
            this.btn_Edit.TabIndex = 9;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.UseVisualStyleBackColor = false;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(180)))), ((int)(((byte)(240)))));
            this.btn_Add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Add.FlatAppearance.BorderSize = 0;
            this.btn_Add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Add.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(20, 565);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(105, 42);
            this.btn_Add.TabIndex = 8;
            this.btn_Add.Text = "Add";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtEmail.Location = new System.Drawing.Point(210, 415);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(160, 31);
            this.txtEmail.TabIndex = 7;
            // 
            // lbl_EmailTitle
            // 
            this.lbl_EmailTitle.AutoSize = true;
            this.lbl_EmailTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_EmailTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_EmailTitle.Location = new System.Drawing.Point(206, 392);
            this.lbl_EmailTitle.Name = "lbl_EmailTitle";
            this.lbl_EmailTitle.Size = new System.Drawing.Size(46, 20);
            this.lbl_EmailTitle.TabIndex = 6;
            this.lbl_EmailTitle.Text = "Email";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPhone.Location = new System.Drawing.Point(20, 415);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(170, 31);
            this.txtPhone.TabIndex = 5;
            // 
            // lbl_PhoneTitle
            // 
            this.lbl_PhoneTitle.AutoSize = true;
            this.lbl_PhoneTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_PhoneTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_PhoneTitle.Location = new System.Drawing.Point(16, 392);
            this.lbl_PhoneTitle.Name = "lbl_PhoneTitle";
            this.lbl_PhoneTitle.Size = new System.Drawing.Size(99, 20);
            this.lbl_PhoneTitle.TabIndex = 4;
            this.lbl_PhoneTitle.Text = "Số điện thoại";
            // 
            // txtFname
            // 
            this.txtFname.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtFname.Location = new System.Drawing.Point(20, 270);
            this.txtFname.Name = "txtFname";
            this.txtFname.Size = new System.Drawing.Size(170, 31);
            this.txtFname.TabIndex = 3;
            // 
            // lbl_NameTitle
            // 
            this.lbl_NameTitle.AutoSize = true;
            this.lbl_NameTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_NameTitle.ForeColor = System.Drawing.Color.Gray;
            this.lbl_NameTitle.Location = new System.Drawing.Point(16, 247);
            this.lbl_NameTitle.Name = "lbl_NameTitle";
            this.lbl_NameTitle.Size = new System.Drawing.Size(56, 20);
            this.lbl_NameTitle.TabIndex = 2;
            this.lbl_NameTitle.Text = "Họ lót";
            // 
            // lbl_DetailHeader
            // 
            this.lbl_DetailHeader.AutoSize = true;
            this.lbl_DetailHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DetailHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lbl_DetailHeader.Location = new System.Drawing.Point(16, 195);
            this.lbl_DetailHeader.Name = "lbl_DetailHeader";
            this.lbl_DetailHeader.Size = new System.Drawing.Size(140, 23);
            this.lbl_DetailHeader.TabIndex = 1;
            this.lbl_DetailHeader.Text = "Thông tin chi tiết";
            // 
            // pic_Avatar
            // 
            this.pic_Avatar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pic_Avatar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pic_Avatar.Location = new System.Drawing.Point(130, 15);
            this.pic_Avatar.Name = "pic_Avatar";
            this.pic_Avatar.Size = new System.Drawing.Size(140, 140);
            this.pic_Avatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_Avatar.TabIndex = 0;
            this.pic_Avatar.TabStop = false;
            this.pic_Avatar.Click += new System.EventHandler(this.pic_Avatar_Click);
            // 
            // uc_Contact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnl_Detail);
            this.Controls.Add(this.dgvContacts);
            this.Controls.Add(this.pnl_FilterHeader);
            this.Name = "uc_Contact";
            this.Size = new System.Drawing.Size(995, 720);
            this.Load += new System.EventHandler(this.uc_Contact_Load);
            this.pnl_FilterHeader.ResumeLayout(false);
            this.pnl_FilterHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContacts)).EndInit();
            this.pnl_Detail.ResumeLayout(false);
            this.pnl_Detail.PerformLayout();
            this.grb_Gender.ResumeLayout(false);
            this.grb_Gender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Avatar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_FilterHeader;
        private System.Windows.Forms.Label lbl_GroupTitle;
        private System.Windows.Forms.ComboBox cboGroup;
        private System.Windows.Forms.Label lbl_SearchTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btn_Filter;
        private System.Windows.Forms.Button btn_Export;
        private System.Windows.Forms.DataGridView dgvContacts;
        private System.Windows.Forms.Panel pnl_Detail;
        private System.Windows.Forms.PictureBox pic_Avatar;
        private System.Windows.Forms.Label lbl_DetailHeader;
        private System.Windows.Forms.Label lbl_NameTitle;
        private System.Windows.Forms.TextBox txtFname;
        private System.Windows.Forms.Label lbl_PhoneTitle;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lbl_EmailTitle;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Button btn_AddGroupQuick;
        private System.Windows.Forms.TextBox txtLname;
        private System.Windows.Forms.Label lbl_LnameTitle;
        private System.Windows.Forms.DateTimePicker dtpDob;
        private System.Windows.Forms.Label lbl_DobTitle;
        private System.Windows.Forms.GroupBox grb_Gender;
        private System.Windows.Forms.RadioButton rdoFemale;
        private System.Windows.Forms.RadioButton rdoMale;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lbl_AddressTitle;
    }
}
namespace QUAN_LY_SINH_VIEN
{
    partial class uc_Assign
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
            this.lbl_TitleHR = new System.Windows.Forms.Label();
            this.cboHR = new System.Windows.Forms.ComboBox();
            this.lbl_TitleCourse = new System.Windows.Forms.Label();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.btn_Assign = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.dgvAssign = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssign)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_TitleHR
            // 
            this.lbl_TitleHR.AutoSize = true;
            this.lbl_TitleHR.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_TitleHR.ForeColor = System.Drawing.Color.Gray;
            this.lbl_TitleHR.Location = new System.Drawing.Point(40, 20);
            this.lbl_TitleHR.Name = "lbl_TitleHR";
            this.lbl_TitleHR.Size = new System.Drawing.Size(182, 20);
            this.lbl_TitleHR.TabIndex = 0;
            this.lbl_TitleHR.Text = "Chọn nhân sự / giảng viên";
            // 
            // cboHR
            // 
            this.cboHR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHR.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboHR.FormattingEnabled = true;
            this.cboHR.Location = new System.Drawing.Point(44, 45);
            this.cboHR.Name = "cboHR";
            this.cboHR.Size = new System.Drawing.Size(350, 33);
            this.cboHR.TabIndex = 1;
            // 
            // lbl_TitleCourse
            // 
            this.lbl_TitleCourse.AutoSize = true;
            this.lbl_TitleCourse.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_TitleCourse.ForeColor = System.Drawing.Color.Gray;
            this.lbl_TitleCourse.Location = new System.Drawing.Point(430, 20);
            this.lbl_TitleCourse.Name = "lbl_TitleCourse";
            this.lbl_TitleCourse.Size = new System.Drawing.Size(108, 20);
            this.lbl_TitleCourse.TabIndex = 2;
            this.lbl_TitleCourse.Text = "Chọn môn học";
            // 
            // cboCourse
            // 
            this.cboCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCourse.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboCourse.FormattingEnabled = true;
            this.cboCourse.Location = new System.Drawing.Point(434, 45);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.Size = new System.Drawing.Size(350, 33);
            this.cboCourse.TabIndex = 3;
            // 
            // btn_Assign
            // 
            this.btn_Assign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(110)))), ((int)(((byte)(210)))));
            this.btn_Assign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Assign.FlatAppearance.BorderSize = 0;
            this.btn_Assign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Assign.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Assign.ForeColor = System.Drawing.Color.White;
            this.btn_Assign.Location = new System.Drawing.Point(820, 25);
            this.btn_Assign.Name = "btn_Assign";
            this.btn_Assign.Size = new System.Drawing.Size(130, 42);
            this.btn_Assign.TabIndex = 4;
            this.btn_Assign.Text = "Phân công";
            this.btn_Assign.UseVisualStyleBackColor = false;
            this.btn_Assign.Click += new System.EventHandler(this.btn_Assign_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btn_Cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cancel.FlatAppearance.BorderSize = 0;
            this.btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(820, 75);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(130, 42);
            this.btn_Cancel.TabIndex = 5;
            this.btn_Cancel.Text = "Hủy";
            this.btn_Cancel.UseVisualStyleBackColor = false;
          
            // 
            // dgvAssign
            // 
            this.dgvAssign.AllowUserToAddRows = false;
            this.dgvAssign.AllowUserToDeleteRows = false;
            this.dgvAssign.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssign.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAssign.ColumnHeadersHeight = 40;
            this.dgvAssign.Location = new System.Drawing.Point(44, 150);
            this.dgvAssign.Name = "dgvAssign";
            this.dgvAssign.ReadOnly = true;
            this.dgvAssign.RowHeadersVisible = false;
            this.dgvAssign.RowTemplate.Height = 35;
            this.dgvAssign.Size = new System.Drawing.Size(906, 530);
            this.dgvAssign.TabIndex = 6;
            // 
            // uc_Assign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.dgvAssign);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_Assign);
            this.Controls.Add(this.cboCourse);
            this.Controls.Add(this.lbl_TitleCourse);
            this.Controls.Add(this.cboHR);
            this.Controls.Add(this.lbl_TitleHR);
            this.Name = "uc_Assign";
            this.Size = new System.Drawing.Size(995, 720);
          
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssign)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_TitleHR;
        private System.Windows.Forms.ComboBox cboHR;
        private System.Windows.Forms.Label lbl_TitleCourse;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Button btn_Assign;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.DataGridView dgvAssign;
    }
}
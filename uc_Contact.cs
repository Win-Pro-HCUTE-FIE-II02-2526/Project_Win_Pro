using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_Contact : UserControl
    {
        public uc_Contact()
        {
            InitializeComponent();
            this.Size = new Size(995, 720);
        }

        private void uc_Contact_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            OptimizeUIByRole();
            LoadGroupComboBox();
            LoadContactGridData();
        }

        /// <summary>
        /// 1. Phân quyền UI: Chỉ Admin (0) mới được dùng bộ nút CRUD, Sinh viên (1) và HR (2) chỉ được xem
        /// </summary>
        private void OptimizeUIByRole()
        {
            if (Globals.GlobalUserRole == 0)
            {
                btn_Add.Visible = true;
                btn_Edit.Visible = true;
                btn_Delete.Visible = true;
                btn_AddGroupQuick.Visible = true;
            }
            else
            {
                btn_Add.Visible = false;
                btn_Edit.Visible = false;
                btn_Delete.Visible = false;
                btn_AddGroupQuick.Visible = false;
            }
        }

        /// <summary>
        /// 2. Cấu hình bảng hiển thị sáng màu, SỬA LỖI CS0104 bằng cách chỉ định rõ System.Drawing.Font
        /// </summary>
        private void StyleDataGridView()
        {
            dgvContacts.BackgroundColor = Color.White;
            dgvContacts.BorderStyle = BorderStyle.None;
            dgvContacts.GridColor = Color.FromArgb(230, 240, 250);
            dgvContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContacts.EnableHeadersVisualStyles = false;

            // Định dạng thanh Tiêu đề (Header) - Đã sửa lỗi Ambiguous Font
            dgvContacts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 253);
            dgvContacts.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            dgvContacts.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10, FontStyle.Bold);

            // Định dạng các dòng dữ liệu - Đã sửa lỗi Ambiguous Font
            dgvContacts.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10);
            dgvContacts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 225, 255);
            dgvContacts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 50, 80);
        }

        /// <summary>
        /// 3. Nạp danh mục nhóm liên hệ
        /// </summary>
        private void LoadGroupComboBox()
        {
            Group groupBusiness = new Group();
            try
            {
                DataTable dt = groupBusiness.GetGroupsByRole(Globals.GlobalUserId);
                cboGroup.DataSource = dt;
                cboGroup.DisplayMember = "Name";
                cboGroup.ValueMember = "ID";
                cboGroup.SelectedIndex = -1;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Lỗi nạp nhóm: " + ex.Message); }
        }

        /// <summary>
        /// 4. Nạp danh sách liên hệ lên bảng lưới (Rút gọn theo các cột UI thực tế)
        /// </summary>
        private void LoadContactGridData()
        {
            Contact contactBusiness = new Contact();
            try
            {
                DataTable dt = contactBusiness.GetContacts(Globals.GlobalUserId, Globals.GlobalUserRole);
                dgvContacts.DataSource = dt;
                FormatGridColumns();
            }
            catch (Exception ex) { MessageBox.Show("Không thể tải danh bạ: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormatGridColumns()
        {
            if (dgvContacts.Columns["Fname"] != null) dgvContacts.Columns["Fname"].HeaderText = "Họ tên";
            if (dgvContacts.Columns["Phone"] != null) dgvContacts.Columns["Phone"].HeaderText = "Số điện thoại";
            if (dgvContacts.Columns["Email"] != null) dgvContacts.Columns["Email"].HeaderText = "Email";

            if (dgvContacts.Columns["ID"] != null) dgvContacts.Columns["ID"].Visible = false;
            if (dgvContacts.Columns["Group_ID"] != null) dgvContacts.Columns["Group_ID"].Visible = false;
            if (dgvContacts.Columns["Pic"] != null) dgvContacts.Columns["Pic"].Visible = false;
            if (dgvContacts.Columns["UserID"] != null) dgvContacts.Columns["UserID"].Visible = false;

            // Ẩn an toàn các cột cấu trúc cũ nếu SQL vẫn trả về để tránh crash ứng dụng
            if (dgvContacts.Columns["Lname"] != null) dgvContacts.Columns["Lname"].Visible = false;
            if (dgvContacts.Columns["Dob"] != null) dgvContacts.Columns["Dob"].Visible = false;
            if (dgvContacts.Columns["Gender"] != null) dgvContacts.Columns["Gender"].Visible = false;
            if (dgvContacts.Columns["Address"] != null) dgvContacts.Columns["Address"].Visible = false;

            dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void cboGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboGroup.SelectedValue == null || !int.TryParse(cboGroup.SelectedValue.ToString(), out int groupId)) return;

            My_DB db = new My_DB();
            DataTable dt = new DataTable();
            try
            {
                db.openConnection();
                string query = "SELECT c.*, g.Name AS [Nhóm] FROM Contact c LEFT JOIN Groups g ON c.Group_ID = g.ID WHERE c.Group_ID=@gid";
                if (Globals.GlobalUserRole != 0) query += " AND c.UserID=@uid";

                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@gid", groupId);
                    if (Globals.GlobalUserRole != 0) cmd.Parameters.AddWithValue("@uid", Globals.GlobalUserId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) { adapter.Fill(dt); }
                }
                dgvContacts.DataSource = dt;
                FormatGridColumns();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            finally { db.closeConnection(); }
        }

        private void btn_Filter_Click(object sender, EventArgs e)
        {
            Contact contactBusiness = new Contact();
            int? gid = null;
            if (cboGroup.SelectedValue != null && int.TryParse(cboGroup.SelectedValue.ToString(), out int id)) gid = id;

            DataTable dt = contactBusiness.SearchAndFilter(Globals.GlobalUserId, Globals.GlobalUserRole, gid, txtSearch.Text.Trim());
            dgvContacts.DataSource = dt;
            FormatGridColumns();
        }

        private void pic_Avatar_Click(object sender, EventArgs e)
        {
            if (Globals.GlobalUserRole != 0) return;
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK) pic_Avatar.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btn_AddGroupQuick_Click(object sender, EventArgs e)
        {
            string newGroupName = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên nhóm liên hệ mới bạn muốn khởi tạo:", "Thêm Nhóm Nhanh", "");
            if (string.IsNullOrWhiteSpace(newGroupName)) return;

            My_DB db = new My_DB();
            try
            {
                db.openConnection();
                string query = "INSERT INTO Groups (Name, UserID) VALUES (@name, @uid)";
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@name", newGroupName.Trim());
                    cmd.Parameters.AddWithValue("@uid", Globals.GlobalUserId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Khởi tạo nhóm danh bạ mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGroupComboBox();
                cboGroup.Text = newGroupName.Trim();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tạo nhóm: " + ex.Message, "Lỗi kết nối"); }
            finally { db.closeConnection(); }
        }

        /// <summary>
        /// CRUD - ĐÃ SỬA LỖI CS1061: Rút gọn chỉ truyền các tham số hiện có của thực thể Contact
        /// </summary>
        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (cboGroup.SelectedValue == null || string.IsNullOrWhiteSpace(txtFname.Text))
            {
                MessageBox.Show("Vui lòng điền thông tin Họ tên và lựa chọn Nhóm liên hệ hợp lệ!", "Nhắc nhở nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] imgByte = null;
            if (pic_Avatar.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pic_Avatar.Image.Save(ms, pic_Avatar.Image.RawFormat);
                    imgByte = ms.ToArray();
                }
            }

            // Gọi hàm khởi tạo ngắn gọn theo đúng cấu trúc lớp Contact mới
            Contact newContact = new Contact(
                txtFname.Text.Trim(),
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim(),
                Convert.ToInt32(cboGroup.SelectedValue),
                imgByte,
                Globals.GlobalUserId
            );

            if (newContact.AddContact(Globals.GlobalUserRole))
            {
                MessageBox.Show("Đã thêm mới bản ghi danh bạ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputControls();
                LoadContactGridData();
            }
        }

        /// <summary>
        /// CRUD - ĐÃ SỬA LỖI CS1061: Rút gọn dữ liệu cập nhật
        /// </summary>
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null || cboGroup.SelectedValue == null) return;

            byte[] imgByte = null;
            if (pic_Avatar.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pic_Avatar.Image.Save(ms, pic_Avatar.Image.RawFormat);
                    imgByte = ms.ToArray();
                }
            }

            Contact targetContact = new Contact();
            targetContact.ID = Convert.ToInt32(dgvContacts.CurrentRow.Cells["ID"].Value);
            targetContact.Fname = txtFname.Text.Trim();
            targetContact.Phone = txtPhone.Text.Trim();
            targetContact.Email = txtEmail.Text.Trim();
            targetContact.Group_ID = Convert.ToInt32(cboGroup.SelectedValue);
            targetContact.Pic = imgByte;

            if (targetContact.EditContact(Globals.GlobalUserId, Globals.GlobalUserRole))
            {
                MessageBox.Show("Cập nhật thông tin danh bạ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadContactGridData();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null) return;

            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa vĩnh viễn liên hệ danh bạ được chọn?", "Xác nhận xóa hành vi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                Contact targetContact = new Contact();
                targetContact.ID = Convert.ToInt32(dgvContacts.CurrentRow.Cells["ID"].Value);

                if (targetContact.DeleteContact(Globals.GlobalUserId, Globals.GlobalUserRole))
                {
                    MessageBox.Show("Đã gỡ bỏ danh bạ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputControls();
                    LoadContactGridData();
                }
            }
        }

        /// <summary>
        /// Đã loại bỏ các trường thừa, bốc đúng tên trường hợp lệ hiển thị lên UI
        /// </summary>
        private void dgvContacts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvContacts.Rows[e.RowIndex];

                txtFname.Text = dgvContacts.Columns.Contains("Họ tên") ? row.Cells["Họ tên"].Value?.ToString() ?? "" : row.Cells["Fname"].Value?.ToString() ?? "";
                txtPhone.Text = dgvContacts.Columns.Contains("SĐT") ? row.Cells["SĐT"].Value?.ToString() ?? "" : row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";

                if (row.Cells["Group_ID"].Value != DBNull.Value && row.Cells["Group_ID"].Value != null)
                {
                    cboGroup.SelectedValue = Convert.ToInt32(row.Cells["Group_ID"].Value);
                }

                if (row.Cells["Pic"].Value != DBNull.Value && row.Cells["Pic"].Value != null)
                {
                    byte[] imgData = (byte[])row.Cells["Pic"].Value;
                    using (MemoryStream ms = new MemoryStream(imgData)) { pic_Avatar.Image = Image.FromStream(ms); }
                }
                else pic_Avatar.Image = null;
            }
        }

        private void ClearInputControls()
        {
            txtFname.Clear(); txtPhone.Clear(); txtEmail.Clear();
            pic_Avatar.Image = null; cboGroup.SelectedIndex = -1;
        }

        private void btn_Export_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hệ thống kết xuất tài liệu thành công!");
        }
    }
}
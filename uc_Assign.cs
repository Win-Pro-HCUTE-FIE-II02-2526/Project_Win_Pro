using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_Assign : UserControl
    {
        public uc_Assign()
        {
            InitializeComponent();
            this.Size = new Size(995, 720);
        }

        private void uc_Assign_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            OptimizeUIByRole();
            LoadHRComboBox();
            LoadCourseComboBox();
            LoadAssignGrid();
        }

        /// <summary>
        /// Phân quyền chức năng: Chỉ tài khoản Admin (0) mới được phép nhấn Phân công hoặc Hủy
        /// </summary>
        private void OptimizeUIByRole()
        {
            if (Globals.GlobalUserRole == 0)
            {
                btn_Assign.Enabled = true;
                btn_Cancel.Enabled = true;
            }
            else
            {
                btn_Assign.Enabled = false;
                btn_Cancel.Enabled = false;
            }
        }

        private void StyleDataGridView()
        {
            dgvAssign.BackgroundColor = Color.White;
            dgvAssign.BorderStyle = BorderStyle.None;
            dgvAssign.GridColor = Color.FromArgb(230, 240, 250);
            dgvAssign.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssign.EnableHeadersVisualStyles = false;

            dgvAssign.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 253);
            dgvAssign.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(44, 62, 80);
            dgvAssign.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10, FontStyle.Bold);

            dgvAssign.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10);
        }

        /// <summary>
        /// Nạp danh sách giảng viên lên cboHR
        /// </summary>
        private void LoadHRComboBox()
        {
            My_DB db = new My_DB();
            string query = "SELECT MSGV, Fname + ' ' + Lname AS HoTenHR FROM HR WHERE VALID = 1";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cboHR.DataSource = dt;
                    cboHR.DisplayMember = "HoTenHR"; // Hiển thị họ tên
                    cboHR.ValueMember = "MSGV";       // Giá trị ngầm là mã số
                    cboHR.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            finally { db.closeConnection(); }
        }

        /// <summary>
        /// Nạp danh sách môn học lên cboCourse
        /// </summary>
        private void LoadCourseComboBox()
        {
            My_DB db = new My_DB();
            string query = "SELECT MaMH, TenMH FROM Course";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cboCourse.DataSource = dt;
                    cboCourse.DisplayMember = "TenMH";
                    cboCourse.ValueMember = "MaMH";
                    cboCourse.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            finally { db.closeConnection(); }
        }

        /// <summary>
        /// Thực hiện truy vấn JOIN 3 bảng để hiển thị danh sách phân công trực quan
        /// </summary>
        private void LoadAssignGrid()
        {
            My_DB db = new My_DB();
            string query = @"SELECT a.MSGV AS [MSGV], h.Fname + ' ' + h.Lname AS [Họ tên HR], 
                             a.MaMH AS [Mã MH], c.TenMH AS [Tên môn], c.SoTC AS [Số TC]
                             FROM Assign a
                             INNER JOIN HR h ON a.MSGV = h.MSGV
                             INNER JOIN Course c ON a.MaMH = c.MaMH";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvAssign.DataSource = dt;
                    dgvAssign.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            finally { db.closeConnection(); }
        }

        /// <summary>
        /// Hàm kiểm tra đếm số lượng môn học hiện tại của Giảng viên
        /// </summary>
        private int CountAssignedCourses(string msgv)
        {
            My_DB db = new My_DB();
            string query = "SELECT COUNT(*) FROM Assign WHERE MSGV = @msgv";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@msgv", msgv);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception) { return 0; }
            finally { db.closeConnection(); }
        }

        /// <summary>
        /// Sự kiện nút "Phân công": Kiểm tra nghiệp vụ và thực thi lệnh chèn dữ liệu
        /// </summary>
        private void btn_Assign_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra an toàn dữ liệu đầu vào
            if (cboHR.SelectedValue == null || cboCourse.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng lựa chọn đầy đủ Nhân sự và Môn học trước khi phân công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string msgv = cboHR.SelectedValue.ToString();
            string mamh = cboCourse.SelectedValue.ToString();

            // 2. Kiểm tra Business Rule: Không vượt quá giới hạn hạn định 5 môn
            if (CountAssignedCourses(msgv) >= 5)
            {
                MessageBox.Show("Thao tác bị hủy! Giảng viên này đã phụ trách đạt giới hạn tối đa 5 môn học.", "Cảnh báo nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 3. Thực thi truy vấn tham số hóa chèn bản ghi mới
            My_DB db = new My_DB();
            string query = "INSERT INTO Assign (MSGV, MaMH) VALUES (@msgv, @mamh)";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@msgv", msgv);
                    cmd.Parameters.AddWithValue("@mamh", mamh);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Phân công giảng dạy cho nhân sự thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAssignGrid(); // Làm mới DataGridView ngay sau khi thao tác
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Cặp giảng viên và môn học này đã được liên kết phân công từ trước!", "Trùng khóa chính", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { db.closeConnection(); }
        }

        /// <summary>
        /// Sự kiện nút "Hủy": Xóa dòng phân công được chọn khỏi hệ thống
        /// </summary>
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            if (dgvAssign.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng click chọn một dòng phân công trên bảng lưới để thực hiện hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã khóa chính phức hợp từ dòng đang chọn trên DataGridView
            string msgv = dgvAssign.CurrentRow.Cells["MSGV"].Value.ToString();
            string mamh = dgvAssign.CurrentRow.Cells["Mã MH"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn hủy phân công môn học này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                My_DB db = new My_DB();
                string query = "DELETE FROM Assign WHERE MSGV = @msgv AND MaMH = @mamh";
                try
                {
                    db.openConnection();
                    using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                    {
                        cmd.Parameters.AddWithValue("@msgv", msgv);
                        cmd.Parameters.AddWithValue("@mamh", mamh);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa bỏ bản ghi phân công thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAssignGrid(); // Refresh grid
                    }
                }
                catch (Exception ex) { MessageBox.Show("Gặp sự cố khi thực thi lệnh xóa: " + ex.Message); }
                finally { db.closeConnection(); }
            }
        }
    }
}
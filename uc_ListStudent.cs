using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_ListStudent : UserControl
    {
        public uc_ListStudent()
        {
            InitializeComponent();
        }

        // 1. Sự kiện nạp UserControl: Gọi hàm nạp dữ liệu gốc ban đầu
        private void uc_ListStudent_Load(object sender, EventArgs e)
        {
            LoadStudentData();
        }

        // 2. ĐÃ ĐỒNG BỘ TÊN HÀM: Tìm kiếm Realtime theo từ khóa người dùng gõ
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            My_DB db = new My_DB();
            string keyword = txb_Search.Text.Trim();

            // Ép kiểu CAST(MSSV AS VARCHAR) để trường số INT có thể tìm kiếm bằng từ khóa LIKE
            string query = "SELECT MSSV, Fname AS [Họ đệm], Lname AS [Tên], Dob AS [Ngày sinh], Gder AS [Giới tính], Phone AS [SĐT], Email " +
                           "FROM Student WHERE CAST(MSSV AS VARCHAR) LIKE @key OR Fname LIKE @key OR Lname LIKE @key";

            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.Add("@key", SqlDbType.NVarChar).Value = "%" + keyword + "%";

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();

            try
            {
                db.openConnection();
                adapter.Fill(table);
                dgvStudents.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc tìm kiếm dữ liệu: " + ex.Message, "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }

        // 3. Sự kiện bấm nút Tải lại: Reset ô tìm kiếm và nạp lại bảng dữ liệu gốc
        private void btn_Reload_Click(object sender, EventArgs e)
        {
            txb_Search.Clear();
            LoadStudentData();
        }

        // 4. Sự kiện bấm nút Sửa: Truyền MSSV sang Form sửa và tự động reload bảng
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            int selectedMSSV = GetSelectedBaseMSSV();

            if (selectedMSSV == -1)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng danh sách để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            f_EditStudent editForm = new f_EditStudent();

            // Truyền mã số sinh viên được chọn sang biến TargetMSSV của form sửa
            editForm.TargetMSSV = selectedMSSV;

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadStudentData(); // Tự động làm mới danh sách sau khi sửa thành công
            }
        }

        // 5. Sự kiện bấm nút Xóa: Thực hiện xóa hồ sơ và ràng buộc dữ liệu liên quan
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            int selectedMSSV = GetSelectedBaseMSSV();

            if (selectedMSSV == -1)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng danh sách để thực hiện xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hiển thị hộp thoại yêu cầu xác nhận xóa dữ liệu
            DialogResult confirmResult = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hoàn toàn sinh viên có mã số: {selectedMSSV} ra khỏi hệ thống?\n(Hành động này không thể hoàn tác!)",
                "Xác nhận xóa dữ liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmResult == DialogResult.Yes)
            {
                Student sv = new Student();
                sv.MSSV = selectedMSSV;

                // Hàm DeleteStudent trong Model sẽ tự xóa Score và DKMH trước để tránh dính lỗi Foreign Key Khóa ngoại
                if (sv.DeleteStudent())
                {
                    MessageBox.Show("Xóa hồ sơ sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudentData(); // Làm mới lại bảng GridView sau khi xóa thành công
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Lỗi kết nối hoặc hệ thống SQL Server bị chặn.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 6. ĐÃ SỬA LỖI LOGIC: Gọi nạp hộp thoại f_AddStudent chuẩn User Control
        private void btn_Add_Click(object sender, EventArgs e)
        {
            QUAN_LY_SINH_VIEN.f_AddStudent addForm = new QUAN_LY_SINH_VIEN.f_AddStudent();

            // Mở form thêm dưới dạng hộp thoại độc lập ShowDialog
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadStudentData(); // Tự động làm mới danh sách ngay sau khi thêm sinh viên thành công!
            }
        }

        /// <summary>
        /// Hàm kết nối cơ sở dữ liệu và đổ dữ liệu sinh viên lên bảng GridView
        /// </summary>
        public void LoadStudentData()
        {
            My_DB db = new My_DB();
            SqlCommand cmd = new SqlCommand("SELECT MSSV, Fname AS [Họ đệm], Lname AS [Tên], Dob AS [Ngày sinh], Gder AS [Giới tính], Phone AS [SĐT], Email FROM Student", db.getConnection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();

            try
            {
                db.openConnection();
                table.Clear();
                adapter.Fill(table);
                dgvStudents.DataSource = table;

                // THÊM 2 DÒNG NÀY: Giúp click vào bất kỳ ô nào cũng tự động chọn nguyên dòng đó
                dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvStudents.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể nạp danh sách dữ liệu sinh viên: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// Hàm phụ trợ bóc tách lấy MSSV của dòng đang được người dùng click chọn
        /// </summary>
        private int GetSelectedBaseMSSV()
        {
            if (dgvStudents.CurrentRow != null && dgvStudents.CurrentRow.Index >= 0)
            {
                // Trỏ thẳng vào tên cột "MSSV" của DataGridView để tránh lệch chỉ mục cột
                return Convert.ToInt32(dgvStudents.CurrentRow.Cells["MSSV"].Value);
            }
            return -1;
        }
    }
}
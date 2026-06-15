using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_Classroom : UserControl
    {
        private Classroom classroomModel = new Classroom();

        public uc_Classroom()
        {
            InitializeComponent();
        }
        private void uc_Classroom_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }
        private void LoadGridData()
        {
            dgvClassrooms.DataSource = classroomModel.GetClassrooms();
            dgvClassrooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaLop.Text) || string.IsNullOrWhiteSpace(txb_TenLop.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã lớp và Tên lớp học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txb_SiSo.Text.Trim(), out int siso) || siso <= 0)
            {
                MessageBox.Show("Sĩ số lớp học phải là một số nguyên dương hợp lệ!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Classroom newClass = new Classroom();
            newClass.MaLop = txb_MaLop.Text.Trim();
            newClass.TenLop = txb_TenLop.Text.Trim();
            newClass.SiSo = siso;
            newClass.Gvcn = txb_GVCN.Text.Trim();
            if (newClass.AddClassroom())
            {
                MessageBox.Show("Thêm dữ liệu lớp học mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGridData(); 
                ClearInputFields(); 
            }
            else
            {
                MessageBox.Show("Thêm lớp học thất bại! Mã lớp học này có thể đã tồn tại trong hệ thống.", "Lỗi trùng khóa chính", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_Search_Click(object sender, EventArgs e)
        {
            string keyword = txb_Search.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadGridData();
                return;
            }

            My_DB db = new My_DB();
            DataTable dt = new DataTable();
            string query = "SELECT MaLop AS [Mã Lớp], TenLop AS [Tên Lớp], SiSo AS [Sĩ Số], GVCN AS [GV Chủ Nhiệm] " +
                           "FROM Classroom WHERE TenLop LIKE @key";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvClassrooms.DataSource = dt; 
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thực thi tìm kiếm: " + ex.Message); }
            finally { db.closeConnection(); }
        }
        private void btn_ClearSearch_Click(object sender, EventArgs e)
        {
            txb_Search.Clear();
            LoadGridData();
        }
        private void ClearInputFields()
        {
            txb_MaLop.Clear();
            txb_TenLop.Clear();
            txb_SiSo.Clear();
            txb_GVCN.Clear();
            txb_MaLop.Focus();
        }

        private void dgvClassrooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClassrooms.Rows[e.RowIndex];

                // Đổ dữ liệu vào các ô TextBox tương ứng
                txb_MaLop.Text = row.Cells["Mã Lớp"].Value.ToString().Trim();
                txb_TenLop.Text = row.Cells["Tên Lớp"].Value.ToString().Trim();
                txb_SiSo.Text = row.Cells["Sĩ Số"].Value.ToString().Trim();
                txb_GVCN.Text = row.Cells["GV Chủ Nhiệm"].Value.ToString().Trim();

                // Khóa ô Mã lớp lại không cho sửa (vì Mã lớp là Khóa chính)
                txb_MaLop.ReadOnly = true;
            }
        }

        // 2. SỰ KIỆN: CLICK NÚT SỬA LỚP HỌC (UPDATE)
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào cơ bản
            if (string.IsNullOrWhiteSpace(txb_MaLop.Text) || string.IsNullOrWhiteSpace(txb_TenLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp học từ bảng cần chỉnh sửa thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txb_SiSo.Text.Trim(), out int siso) || siso <= 0)
            {
                MessageBox.Show("Sĩ số lớp học sửa đổi phải là số nguyên dương!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đóng gói dữ liệu vào Model
            Classroom editClass = new Classroom();
            editClass.MaLop = txb_MaLop.Text.Trim();
            editClass.TenLop = txb_TenLop.Text.Trim();
            editClass.SiSo = siso;
            editClass.Gvcn = txb_GVCN.Text.Trim();

            // Gọi hàm cập nhật dữ liệu xuống SQL
            if (editClass.UpdateClassroom())
            {
                MessageBox.Show("Cập nhật thông tin lớp học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGridData();
                ClearInputFields();
                txb_MaLop.ReadOnly = false; // Mở khóa ô Mã lớp cho lượt nhập mới
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại! Vui lòng kiểm tra lại kết nối hệ thống.", "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. SỰ KIỆN: CLICK NÚT XÓA LỚP HỌC (DELETE CÓ HỘP THOẠI XÁC NHẬN)
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            string maLopCanXoa = txb_MaLop.Text.Trim();
            string tenLopCanXoa = txb_TenLop.Text.Trim();

            if (string.IsNullOrEmpty(maLopCanXoa))
            {
                MessageBox.Show("Vui lòng chọn lớp học cần xóa từ bảng danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // HIỂN THỊ HỘP THOẠI XÁC NHẬN TRƯỚC KHI XÓA THEO ĐÚNG YÊU CẦU ĐỀ BÀI
            DialogResult confirmResult = MessageBox.Show(
                $"Bạn có chắc chắn muốn XÓA HOÀN TOÀN lớp học: [{maLopCanXoa}] - {tenLopCanXoa} khỏi hệ thống?",
                "Xác nhận yêu cầu xóa dữ liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult == DialogResult.Yes)
            {
                // Thực thi hàm xóa từ tầng Model
                if (classroomModel.DeleteClassroom(maLopCanXoa))
                {
                    MessageBox.Show($"Đã xóa thành công lớp học [{maLopCanXoa}] khỏi cơ sở dữ liệu!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGridData();
                    ClearInputFields();
                    txb_MaLop.ReadOnly = false; // Mở lại ô nhập mã lớp
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Lớp học này có thể đang chứa dữ liệu Sinh viên liên kết (Ràng buộc Khóa ngoại).", "Chặn xóa dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       
    }
}
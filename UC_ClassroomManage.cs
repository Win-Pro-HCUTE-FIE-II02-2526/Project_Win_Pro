using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace QUAN_LY_SINH_VIEN
{
    // ĐÃ SỬA LỖI: Sửa chữ 'uc_' thành 'UC_' để khớp chính xác với file Designer
    public partial class UC_ClassroomManage : UserControl
    {
        public UC_ClassroomManage()
        {
            InitializeComponent();
        }
        // ==========================================
        // SỰ KIỆN 1: LOAD — Khi UserControl được nạp lên
        // ==========================================
        private void UC_ClassroomManage_Load(object sender, EventArgs e)
        {
            LoadClassroomData();

            // Phân quyền: Student và HR chỉ được xem
            if (Globals.GlobalRole == "Student" || Globals.GlobalRole == "HR")
            {
                gb_ThaoTac.Visible = false;              // Ẩn toàn bộ nút bấm Thao tác
                gb_ClassroomInformation.Enabled = false; // Vô hiệu hóa vùng nhập liệu
            }
        }
        // ==========================================
        // HÀM PHỤ TRỢ: Nạp toàn bộ dữ liệu lên DataGridView
        // ==========================================
        public void LoadClassroomData()
        {
            if (Globals.GlobalRole == "Student" || Globals.GlobalRole == "HR")
            {
                gb_ThaoTac.Visible = false;              // Ẩn đi vùng chứa các nút Thêm, Sửa, Xóa
                gb_ClassroomInformation.Enabled = false; // Khóa mờ các ô Textbox để không cho gõ vào
            }
            try
            {
                DataTable dt = Classroom.GetClassrooms();
                dgvClassroom.DataSource = dt;
                dgvClassroom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvClassroom.MultiSelect = false;
                dgvClassroom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message,
                    "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ==========================================
        // SỰ KIỆN 2: btn_Add_Click — THÊM LỚP HỌC MỚI
        // ==========================================
        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaLop.Text) ||
                string.IsNullOrWhiteSpace(txb_TenLop.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã lớp và Tên lớp!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Classroom cls = new Classroom(
                txb_MaLop.Text.Trim().ToUpper(),
                txb_TenLop.Text.Trim(),
                (int)nud_SiSo.Value,
                txb_GVCN.Text.Trim()
            );
            if (cls.AddClassroom())
            {
                MessageBox.Show("Thêm lớp học mới thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClassroomData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Mã lớp có thể đã tồn tại.",
                    "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ==========================================
        // SỰ KIỆN 3: txb_search_TextChanged — TÌM KIẾM REALTIME
        // ==========================================
        // ĐÃ SỬA LỖI: Đổi thành 'txb_search' (chữ s thường) để khớp với Designer
        private void txb_search_TextChanged(object sender, EventArgs e)
        {
            My_DB db = new My_DB();
            string keyword = txb_search.Text.Trim();
            string query = "SELECT MaLop AS [Mã lớp], " +
                "TenLop AS [Tên lớp], " +
                "SiSo AS [Sĩ số], " +
                "GVCN AS [Giáo viên chủ nhiệm] " +
                "FROM Classroom " +
                "WHERE MaLop LIKE @key OR TenLop LIKE @key OR GVCN LIKE @key";
            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.Add("@key", SqlDbType.NVarChar).Value = "%" + keyword + "%";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            try
            {
                db.openConnection();
                adapter.Fill(table);
                dgvClassroom.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message,
                    "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.closeConnection();
            }
        }
        // ==========================================
        // SỰ KIỆN 4: dgvClassroom_CellClick — ĐỔ DỮ LIỆU LÊN TEXTBOX
        // ==========================================
        private void dgvClassroom_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClassroom.Rows[e.RowIndex];
                txb_MaLop.Text = row.Cells[0].Value.ToString();
                txb_TenLop.Text = row.Cells[1].Value.ToString();
                nud_SiSo.Value = Convert.ToInt32(row.Cells[2].Value);
                txb_GVCN.Text = row.Cells[3].Value != DBNull.Value
                    ? row.Cells[3].Value.ToString() : "";
                txb_MaLop.Enabled = false;
            }
        }
        // ==========================================
        // SỰ KIỆN 5: btn_Clear_Click — LÀM MỚI FORM
        // ==========================================
        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        // ==========================================
        // SỰ KIỆN 6: btn_Edit_Click — SỬA LỚP HỌC
        // ==========================================
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaLop.Text) ||
                string.IsNullOrWhiteSpace(txb_TenLop.Text))
            {
                MessageBox.Show("Vui lòng chọn một lớp học trên bảng để sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Classroom cls = new Classroom(
                txb_MaLop.Text.Trim(),
                txb_TenLop.Text.Trim(),
                (int)nud_SiSo.Value,
                txb_GVCN.Text.Trim()
            );
            if (cls.EditClassroom())
            {
                MessageBox.Show("Cập nhật thông tin lớp học thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClassroomData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại! Kiểm tra lại kết nối.",
                    "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ==========================================
        // SỰ KIỆN 7: btn_Delete_Click — XÓA LỚP HỌC
        // ==========================================
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn một lớp học trên bảng để xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa lớp này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (confirm == DialogResult.Yes)
            {
                Classroom cls = new Classroom();
                cls.MaLop = txb_MaLop.Text.Trim();
                if (cls.DeleteClassroom())
                {
                    MessageBox.Show("Xóa lớp học thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClassroomData();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Kiểm tra lại kết nối hoặc ràng buộc dữ liệu.",
                        "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // HÀM PHỤ TRỢ: Xóa trắng toàn bộ ô nhập liệu
        // ==========================================
        private void ClearFields()
        {
            txb_MaLop.Clear();
            txb_TenLop.Clear();
            txb_GVCN.Clear();
            nud_SiSo.Value = 40;
            txb_MaLop.Enabled = true;
            txb_MaLop.Focus();
            txb_search.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void txb_MaLop_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
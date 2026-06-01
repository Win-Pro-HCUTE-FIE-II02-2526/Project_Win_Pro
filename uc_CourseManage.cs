using System;
using System.Data;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_CourseManage : UserControl
    {
        public uc_CourseManage()
        {
            InitializeComponent();
        }

        private void uc_CourseManage_Load(object sender, EventArgs e)
        {
            LoadCourseData();
        }

        public void LoadCourseData()
        {
            try
            {
                DataTable dt = Course.GetCourses();
                dgvCourses.DataSource = dt;

                dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCourses.MultiSelect = false;
                dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XỬ LÝ: THÊM MÔN HỌC MỚI
        private void btn_AddCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaMH.Text) || string.IsNullOrWhiteSpace(txb_TenMH.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Mã môn học và Tên môn học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ĐỐI CHIẾU: Truyền giá trị ô số vào biến SoTC, còn Tuan mặc định là 15, HocKy mặc định là 1
            Course c = new Course(
                txb_MaMH.Text.Trim().ToUpper(),
                txb_TenMH.Text.Trim(),
                (int)nud_SoTC.Value, // Gán tạm giá trị ô Numeric vào trường Số tín chỉ
                15,                    // Giá trị mặc định cho cột Tuan (Không được để trống)
                1,                     // Giá trị mặc định cho cột HocKy (Không được để trống)
                txb_Mota.Text.Trim()
            );

            if (c.AddCourse())
            {
                MessageBox.Show("Thêm dữ liệu môn học mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCourseData();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Kiểm tra lại đường truyền kết nối hoặc mã môn học đã bị trùng lập ngầm.", "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XỬ LÝ: SỬA MÔN HỌC ĐANG CHỌN
        private void btn_EditCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaMH.Text) || string.IsNullOrWhiteSpace(txb_TenMH.Text)) return;

            Course c = new Course(
                txb_MaMH.Text.Trim(),
                txb_TenMH.Text.Trim(),
                (int)nud_SoTC.Value,
                15,
                1,
                txb_Mota.Text.Trim()
            );

            if (c.EditCourse())
            {
                MessageBox.Show("Cập nhật thông tin chỉnh sửa môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCourseData();
            }
        }

        // XỬ LÝ: XÓA MÔN HỌC
        private void btn_DeleteCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txb_MaMH.Text)) return;

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa môn học [{txb_MaMH.Text.Trim()}]?\nToàn bộ bảng điểm liên quan sẽ bị xóa sạch!",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes)
            {
                Course c = new Course();
                c.MaMH = txb_MaMH.Text.Trim();

                if (c.DeleteCourse())
                {
                    MessageBox.Show("Xóa môn học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCourseData();
                    ClearFields();
                }
            }
        }

        // ĐỔ DỮ LIỆU TỪ BẢNG NGƯỢC LÊN TEXTBOX KHI CLICK CHỌN DÒNG
        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

                txb_MaMH.Text = row.Cells[0].Value.ToString();
                txb_TenMH.Text = row.Cells[1].Value.ToString();
                nud_SoTC.Value = Convert.ToInt32(row.Cells[2].Value); // Đọc giá trị SoTC đổ vào ô số
                txb_Mota.Text = row.Cells[5].Value != DBNull.Value ? row.Cells[5].Value.ToString() : "";

                txb_MaMH.Enabled = false;
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txb_MaMH.Clear();
            txb_TenMH.Clear();
            txb_Mota.Clear();
            nud_SoTC.Value = 3; // Reset về 3 tín chỉ mặc định cho đẹp form
            txb_MaMH.Enabled = true;
            txb_MaMH.Focus();
        }

        private void dgvCourses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
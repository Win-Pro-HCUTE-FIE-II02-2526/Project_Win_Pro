using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_CourseRegister : UserControl
    {
        private Student studentModel = new Student();
        private string selectedCourseID = ""; // Lưu mã môn học đang được chọn ở bảng Master

        public uc_CourseRegister()
        {
            InitializeComponent();
        }

        // Sự kiện Form Load: Tự động nạp dữ liệu ban đầu
        private void uc_CourseRegister_Load(object sender, EventArgs e)
        {
            LoadStudentComboBox();
            LoadMasterCourses(""); // Mặc định hiển thị toàn bộ môn học gốc
            SetupGridButtons(); // Khởi tạo các nút bấm trên các bảng lưới
            UpdateRegisteredListAndCredits(); // Tải danh sách môn đã đăng ký của SV đầu tiên
        }

        // 1. Đổ dữ liệu Sinh viên lên ComboBox
        private void LoadStudentComboBox()
        {
            My_DB db = new My_DB();
            DataTable dt = new DataTable();
            try
            {
                db.openConnection();
                SqlCommand cmd = new SqlCommand("SELECT MSSV, Fname + ' ' + Lname AS HoTen FROM Student", db.getConnection);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);

                cboStudent.DataSource = dt;
                cboStudent.DisplayMember = "HoTen";
                cboStudent.ValueMember = "MSSV";
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            finally { db.closeConnection(); }
        }

        // 2. Đổ danh sách môn học lên bảng Master phía trên
        private void LoadMasterCourses(string keyword)
        {
            My_DB db = new My_DB();
            DataTable dt = new DataTable();
            string query = "SELECT MaMH AS [Mã MH], TenMH AS [Tên môn học], SoTC AS [Số tín chỉ], Mota AS [Mô tả] FROM Course";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " WHERE MaMH LIKE @key OR TenMH LIKE @key";
            }

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                        cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
                dgvCourses.DataSource = dt;
                dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp danh sách môn: " + ex.Message); }
            finally { db.closeConnection(); }
        }

        // 3. Khởi tạo cấu trúc nút bấm: Bước 2 chỉ có nút Chọn, Bước 3 có nút Hủy
        private void SetupGridButtons()
        {
            // Cấu hình cho BẢNG 2 (Bước 2): CHỈ CÓ NÚT CHỌN ĐĂNG KÝ
            dgvClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClasses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (!dgvClasses.Columns.Contains("btnAction"))
            {
                DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                btnCol.Name = "btnAction";
                btnCol.HeaderText = "Chọn ĐK";
                btnCol.Text = "Chọn ✔";
                btnCol.UseColumnTextForButtonValue = true;
                dgvClasses.Columns.Add(btnCol);
            }

            // Xóa nút Hủy ở bảng 2 nếu lỡ có từ trước để tránh dính giao diện cũ
            if (dgvClasses.Columns.Contains("btnDelete"))
            {
                dgvClasses.Columns.Remove("btnDelete");
            }

            // Cấu hình cho BẢNG 3 (Bước 3): THÊM NÚT HỦY ĐĂNG KÝ VÀO ĐÂY
            dgvRegistered.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistered.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (!dgvRegistered.Columns.Contains("btnCancelRegistered"))
            {
                DataGridViewButtonColumn btnCancelCol = new DataGridViewButtonColumn();
                btnCancelCol.Name = "btnCancelRegistered";
                btnCancelCol.HeaderText = "Thao tác";
                btnCancelCol.Text = "Hủy ✖";
                btnCancelCol.UseColumnTextForButtonValue = true;
                dgvRegistered.Columns.Add(btnCancelCol);
            }
        }

        // 4. Đồng bộ nạp dữ liệu lên Bảng kết quả (Bảng thứ 3) và cập nhật số Tín chỉ
        private void UpdateRegisteredListAndCredits()
        {
            if (cboStudent.SelectedValue != null && int.TryParse(cboStudent.SelectedValue.ToString(), out int mssv))
            {
                DataTable dtRegistered = studentModel.GetRegisteredCourses(mssv);
                dgvRegistered.DataSource = dtRegistered;
                dgvRegistered.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Đẩy cột nút bấm Hủy của bảng 3 về phía cuối cùng bên phải
                if (dgvRegistered.Columns.Contains("btnCancelRegistered"))
                {
                    dgvRegistered.Columns["btnCancelRegistered"].DisplayIndex = dgvRegistered.Columns.Count - 1;
                }

                int totalCredits = studentModel.GetTotalRegisteredCredits(mssv);
                lbl_TotalCredits.Text = "Tổng số tín chỉ đã đăng ký: " + totalCredits + " TC";
            }
        }

        // SỰ KIỆN: Chọn môn ở bảng 1 -> Hiện danh sách nhóm lớp ở bảng 2
        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCourses.Rows[e.RowIndex];
                selectedCourseID = row.Cells["Mã MH"].Value.ToString();
                string tenMH = row.Cells["Tên môn học"].Value.ToString();

                lbl_SelectedInfo.Text = $"👉 Đang xem môn: [{selectedCourseID}] - {tenMH}";

                dgvClasses.DataSource = Course.GetClassesByCourse(selectedCourseID);

                if (dgvClasses.Columns.Contains("btnAction"))
                    dgvClasses.Columns["btnAction"].DisplayIndex = dgvClasses.Columns.Count - 1;
            }
        }

        // SỰ KIỆN BẢNG 2 (BƯỚC 2): CHỈ XỬ LÝ NHẤN NÚT CHỌN ĐỂ ĐĂNG KÝ
        private void dgvClasses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Kiểm tra người dùng click chuẩn xác vào ô chứa nút "Chọn ✔"
            if (dgvClasses.Columns[e.ColumnIndex].Name == "btnAction")
            {
                if (cboStudent.SelectedValue == null || string.IsNullOrEmpty(selectedCourseID)) return;

                int mssv = Convert.ToInt32(cboStudent.SelectedValue);
                string nhomLop = dgvClasses.Rows[e.RowIndex].Cells["Nhóm lớp"].Value.ToString();

                int currentCourseCredits = Convert.ToInt32(dgvCourses.CurrentRow.Cells["Số tín chỉ"].Value);
                int totalCredits = studentModel.GetTotalRegisteredCredits(mssv);

                // Kiểm tra điều kiện ràng buộc tối đa 24 TC
                if (totalCredits + currentCourseCredits > 24)
                {
                    MessageBox.Show($"Đăng ký thất bại! Tổng số tín chỉ sẽ vượt quá giới hạn (Tối đa 24 TC)!", "Hệ thống chặn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (studentModel.RegisterCourse(mssv, selectedCourseID))
                {
                    MessageBox.Show($"Đăng ký thành công nhóm lớp [{nhomLop}] môn [{selectedCourseID}]!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    int currentReg = Convert.ToInt32(dgvClasses.Rows[e.RowIndex].Cells["Số SV đăng ký"].Value);
                    dgvClasses.Rows[e.RowIndex].Cells["Số SV đăng ký"].Value = currentReg + 1;

                    // Đồng bộ: Đẩy môn học mới xuống bảng thứ 3 ở đáy
                    UpdateRegisteredListAndCredits();
                }
                else
                {
                    MessageBox.Show("Sinh viên đã đăng ký học phần môn này từ trước!", "Trùng lặp học phần", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // SỰ KIỆN MỚI - BẢNG 3 (BƯỚC 3): XỬ LÝ NHẤN NÚT HỦY ĐĂNG KÝ MÔN HỌC
        // Bạn nhớ kiểm tra trong file Designer xem bảng thứ 3 đã được gán sự kiện CellContentClick tới hàm này chưa nhé!
        private void dgvRegistered_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Kiểm tra click chuẩn xác vào nút "Hủy ✖" ở bảng kết quả đăng ký dưới cùng
            if (dgvRegistered.Columns[e.ColumnIndex].Name == "btnCancelRegistered")
            {
                int mssv = Convert.ToInt32(cboStudent.SelectedValue);
                // Bốc mã môn học trực tiếp từ dòng dữ liệu đang chọn ở bảng 3
                string maMHCanHuy = dgvRegistered.Rows[e.RowIndex].Cells["Mã MH"].Value.ToString();
                string tenMHCanHuy = dgvRegistered.Rows[e.RowIndex].Cells["Tên môn học"].Value.ToString();

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn HỦY đăng ký học phần môn: [{maMHCanHuy}] - {tenMHCanHuy}?",
                    "Xác nhận rút môn học",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    if (studentModel.UnregisterCourse(mssv, maMHCanHuy))
                    {
                        MessageBox.Show($"Đã hủy đăng ký môn học [{maMHCanHuy}] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Làm mới lại bảng 3 để xóa bỏ dòng môn vừa hủy và tính lại tổng số tín chỉ
                        UpdateRegisteredListAndCredits();

                        // Nếu môn học vừa hủy trùng với môn đang hiển thị ở Bước 2, nạp lại để cập nhật giảm số lượng SV ảo
                        if (selectedCourseID == maMHCanHuy)
                        {
                            dgvClasses.DataSource = Course.GetClassesByCourse(selectedCourseID);
                            if (dgvClasses.Columns.Contains("btnAction"))
                                dgvClasses.Columns["btnAction"].DisplayIndex = dgvClasses.Columns.Count - 1;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Hủy thất bại! Hệ thống không tìm thấy lịch trình đăng ký tương ứng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        // Khi đổi chọn sinh viên trên ComboBox -> Tải lại dữ liệu của SV đó
        private void cboStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dgvClasses.DataSource != null)
            {
                selectedCourseID = "";
                lbl_SelectedInfo.Text = "(Click chọn một môn để xem lớp)";
                dgvClasses.DataSource = null;
            }
            UpdateRegisteredListAndCredits();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            LoadMasterCourses(txb_SearchCourse.Text.Trim());
        }

        private void btn_ClearSearch_Click(object sender, EventArgs e)
        {
            txb_SearchCourse.Clear();
            LoadMasterCourses("");
            lbl_SelectedInfo.Text = "(Click chọn một môn để xem lớp)";
            if (dgvClasses.DataSource != null)
            {
                dgvClasses.DataSource = null;
            }
        }
    }
}
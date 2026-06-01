using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class f_AddStudent : Form
    {
        private byte[] studentImage = null;

        public f_AddStudent()
        {
            InitializeComponent();
            // Đổ bóng hiệu ứng viền hiện đại cho Form Dialog
            Guna.UI2.WinForms.Guna2ShadowForm shadow = new Guna.UI2.WinForms.Guna2ShadowForm();
            shadow.SetShadowForm(this);
        }

        // 1. Xử lý nút: Chọn hình ảnh sinh viên từ máy tính
        private void btn_ChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Giải phóng ảnh cũ nếu có để tránh tràn bộ nhớ
                    if (picStudent.Image != null) picStudent.Image.Dispose();

                    picStudent.Image = Image.FromFile(ofd.FileName);

                    // Chuyển đổi dữ liệu ảnh sang kiểu byte array để lưu xuống SQL Server
                    using (MemoryStream ms = new MemoryStream())
                    {
                        picStudent.Image.Save(ms, picStudent.Image.RawFormat);
                        studentImage = ms.ToArray();
                    }
                }
            }
        }

        // 2. Xử lý nút: Kiểm tra logic và thực thi THÊM SINH VIÊN
        private void btn_Add_Click(object sender, EventArgs e)
        {
            // Kiểm tra rỗng các trường bắt buộc cốt lõi
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtFname.Text) ||
                string.IsNullOrWhiteSpace(txtLname.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ các thông tin bắt buộc (MSSV, Họ đệm, Tên, SĐT, Email)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra định dạng MSSV (Phải hoàn toàn là số)
            if (!int.TryParse(txtMSSV.Text.Trim(), out int mssv))
            {
                MessageBox.Show("Mã số sinh viên (MSSV) bắt buộc phải là ký tự số!", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return;
            }

            // Kiểm tra định dạng Họ và Tên không chứa số/ký tự lạ (Hỗ trợ Unicode tiếng Việt)
            string namePattern = @"^[a-zA-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠàáâãèéêìíòóôõùúăđĩũơƯĂÂÊÔƠỨỪỬỮỰẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂưăâêôơứừửữựấẩẫậắằẳẵặẹẻẽềềểỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪỬỮỰYỲÝỶỸỸửữựỳýỷỹ\s]+$";
            if (!Regex.IsMatch(txtFname.Text.Trim(), namePattern) || !Regex.IsMatch(txtLname.Text.Trim(), namePattern))
            {
                MessageBox.Show("Họ và Tên sinh viên không được chứa chữ số hoặc ký tự đặc biệt!", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra logic Ngày sinh (Yêu cầu độ tuổi đi học hợp lệ từ 17 - 60 tuổi)
            DateTime birthDate = dtpDob.Value;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;

            if (birthDate >= DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không thể lớn hơn hoặc bằng ngày hiện tại!", "Lỗi ngày sinh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (age < 17 || age > 60)
            {
                MessageBox.Show($"Độ tuổi của sinh viên ({age} tuổi) không hợp lệ (Yêu cầu từ 17 - 60 tuổi)!", "Lỗi ngày sinh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra ràng buộc phải chọn ảnh thẻ
            if (studentImage == null)
            {
                MessageBox.Show("Vui lòng chọn ảnh thẻ đại diện cho sinh viên!", "Thiếu ảnh thẻ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Khởi tạo đối tượng từ lớp Model nghiệp vụ dữ liệu Student
            Student sv = new Student(
                mssv,
                txtFname.Text.Trim(),
                txtLname.Text.Trim(),
                dtpDob.Value,
                cboGender.Text,
                txtPhone.Text.Trim(),
                txtAddress.Text.Trim(),
                txtHometown.Text.Trim(),
                txtEmail.Text.Trim(),
                studentImage
            );

            // Thực thi ghi dữ liệu xuống cơ sở dữ liệu
            if (sv.AddStudent())
            {
                MessageBox.Show("Thêm dữ liệu hồ sơ sinh viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Đánh dấu trạng thái thành công để uc_ListStudent tự động tải lại bảng
                this.Close();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Mã số sinh viên (MSSV) này có thể đã tồn tại trong hệ thống.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Xử lý nút: Làm mới (Clear) toàn bộ các ô nhập liệu về trạng thái trống
        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txtMSSV.Clear();
            txtFname.Clear();
            txtLname.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtHometown.Clear();
            txtEmail.Clear();
            cboGender.SelectedIndex = 0; // Đưa về lựa chọn đầu tiên ("Nam")
            dtpDob.Value = new DateTime(2005, 1, 1); // Đưa về ngày mặc định

            if (picStudent.Image != null)
            {
                picStudent.Image.Dispose();
                picStudent.Image = null;
            }
            studentImage = null;
        }

        // 4. Xử lý nút: HỦY BỎ / ĐÓNG HỘP THOẠI (Thay thế nút đăng xuất cũ)
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            // Chỉ đóng riêng cửa sổ Form thêm này lại để quay về màn hình danh sách chính, không tắt App bừa bãi
            this.Close();
        }

        // 5. Sự kiện dọn dẹp an toàn khi Form đóng lại để giải phóng RAM
        private void f_AddStudent_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (picStudent.Image != null)
            {
                picStudent.Image.Dispose(); // Giải phóng con trỏ ảnh tránh lỗi Out of memory
            }
        }

     
    }
}
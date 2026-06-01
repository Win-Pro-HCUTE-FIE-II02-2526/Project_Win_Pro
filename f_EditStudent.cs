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
    public partial class f_EditStudent : Form
    {
        // Biến lưu trữ mảng byte của ảnh đại diện
        private byte[] studentImage = null;

        public f_EditStudent()
        {
            InitializeComponent();
            // Đổ bóng hiệu ứng viền cho cửa sổ Form thêm chuyên nghiệp
            Guna.UI2.WinForms.Guna2ShadowForm shadow = new Guna.UI2.WinForms.Guna2ShadowForm();
            shadow.SetShadowForm(this);
        }

        // Thuộc tính nhận MSSV truyền từ User Control danh sách sang
        public int TargetMSSV { get; set; }

        private void f_EditStudent_Load(object sender, EventArgs e)
        {
            // Chỉ thực hiện gán khi nhận được mã số hợp lệ truyền sang
            if (TargetMSSV > 0)
            {
                // Gọi hàm từ lớp Student để tìm thông tin chi tiết sinh viên theo mã số
                Student sv = Student.GetStudentByID(TargetMSSV);

                if (sv != null)
                {
                    // CHÈN DỮ LIỆU VÀO ĐÚNG CÁC TEXTBOX GUNA2 CỦA BẠN:
                    txb_EditMSSV.Text = sv.MSSV.ToString();
                    txb_EditMSSV.Enabled = false; // Khóa không cho người dùng sửa mã số sinh viên

                    txb_EditFname.Text = sv.Fname;
                    txb_EditLname.Text = sv.Lname;
                    dtpEditDob.Value = sv.Dob;
                    cboEditGender.Text = sv.Gender;
                    txb_EditPhone.Text = sv.Phone;
                    txb_EditAddress.Text = sv.Address;
                    txb_EditHometown.Text = sv.Hometown;
                    txb_EditEmail.Text = sv.Email;

                    // Giữ lại mảng byte ảnh gốc phòng khi người dùng giữ nguyên ảnh thẻ
                    studentImage = sv.Picture;

                    // Hiển thị ảnh thẻ lên Guna2PictureBox của bạn nếu có dữ liệu ảnh
                    if (sv.Picture != null && sv.Picture.Length > 0)
                    {
                        using (MemoryStream ms = new MemoryStream(sv.Picture))
                        {
                            picEditStudent.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        picEditStudent.Image = null; // Trống ảnh nếu DB không có hình
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu sinh viên hợp lệ!", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // CHỨC NĂNG: KIỂM TRA RÀNG BUỘC VÀ CẬP NHẬT HOÀN TẤT DỮ LIỆU [cite: 353]
        private void btn_Verify_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng các trường dữ liệu bắt buộc
            if (string.IsNullOrWhiteSpace(txb_EditFname.Text) ||
                string.IsNullOrWhiteSpace(txb_EditLname.Text) ||
                string.IsNullOrWhiteSpace(txb_EditPhone.Text) ||
                string.IsNullOrWhiteSpace(txb_EditEmail.Text))
            {
                MessageBox.Show("Vui lòng không để trống các thông tin cốt lõi (Họ đệm, Tên, SĐT, Email)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra định dạng Họ và Tên (Chỉ chứa chữ cái Unicode tiếng Việt và khoảng trắng)
            string namePattern = @"^[a-zA-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠàáâãèéêìíòóôõùúăđĩũơƯĂÂÊÔƠỨỪỬỮỰẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂưăâêôơứừửữựấẩẫậắằẳẵặẹẻẽềềểỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪỬỮỰYỲÝỶỸỸửữựỳýỷỹ\s]+$";
            if (!Regex.IsMatch(txb_EditFname.Text.Trim(), namePattern) || !Regex.IsMatch(txb_EditLname.Text.Trim(), namePattern))
            {
                MessageBox.Show("Họ và Tên sinh viên không được phép chứa chữ số hay ký tự đặc biệt!", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Kiểm tra định dạng Số điện thoại (Chỉ chứa từ 10 đến 11 ký tự số)
            if (!Regex.IsMatch(txb_EditPhone.Text.Trim(), @"^\d{10,11}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! Vui lòng nhập từ 10 đến 11 ký tự số.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_EditPhone.Focus();
                return;
            }

            // 4. Kiểm tra cấu trúc Email hợp lệ
            string emailPattern = @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$";
            if (!Regex.IsMatch(txb_EditEmail.Text.Trim(), emailPattern))
            {
                MessageBox.Show("Địa chỉ Email sai định dạng tiêu chuẩn (Ví dụ đúng: example@gmail.com)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_EditEmail.Focus();
                return;
            }

            // 5. Kiểm tra logic ngày sinh hợp lệ (Yêu cầu độ tuổi từ 17 đến 60 tuổi)
            DateTime birthDate = dtpEditDob.Value;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;

            if (birthDate >= DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không thể lớn hơn hoặc bằng ngày hiện tại!", "Lỗi logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (age < 17 || age > 60)
            {
                MessageBox.Show($"Độ tuổi hiện tại ({age} tuổi) không hợp lệ quy chế đào tạo (Yêu cầu từ 17 - 60 tuổi)!", "Lỗi độ tuổi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Khởi tạo đối tượng từ Model Student và gán dữ liệu chỉnh sửa mới
            Student sv = new Student(
                TargetMSSV,
                txb_EditFname.Text.Trim(),
                txb_EditLname.Text.Trim(),
                dtpEditDob.Value,
                cboEditGender.Text,
                txb_EditPhone.Text.Trim(),
                txb_EditAddress.Text.Trim(),
                txb_EditHometown.Text.Trim(),
                txb_EditEmail.Text.Trim(),
                studentImage
            );

           // Thực thi cập nhật xuống Database qua tầng Model 
             if (sv.EditStudent()) 
            {
                MessageBox.Show("Cập nhật hồ sơ chỉnh sửa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Trả tín hiệu OK về cho uc_ListStudent tự động nạp lại bảng 
                this.Close();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại! Lỗi đường truyền hệ thống cơ sở dữ liệu SQL Server.", "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       // CHỨC NĂNG: THAY ĐỔI ẢNH THẺ ĐẠI DIỆN MỚI CHUẨN RAM 
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Dọn dẹp con trỏ ảnh cũ để không bị khóa file hệ thống
                    if (picEditStudent.Image != null) picEditStudent.Image.Dispose();

                    picEditStudent.Image = Image.FromFile(ofd.FileName);

                    // Chuyển ảnh mới sang mảng byte
                    using (MemoryStream ms = new MemoryStream())
                    {
                        picEditStudent.Image.Save(ms, picEditStudent.Image.RawFormat);
                        studentImage = ms.ToArray();
                    }
                }
            }
        }

        // CHỨC NĂNG: HỦY BỎ TIẾN TRÌNH CHỈNH SỬA
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form quay về bảng danh sách mà không thay đổi dữ liệu
        }

       
    }
}
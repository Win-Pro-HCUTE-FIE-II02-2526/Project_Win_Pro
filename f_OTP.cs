using System;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class f_OTP : Form
    {
        private string receivedOTP;
        private string destinationEmail;

       // Hàm khởi tạo nhận dữ liệu mã OTP và Email đích [cite: 180]
        public f_OTP(string otp, string email)
        {
            InitializeComponent();
            this.receivedOTP = otp;
            this.destinationEmail = email; // [cite: 180]
        }

        private void btn_Verify_Click(object sender, EventArgs e)
        {
           // Đối chiếu mã người dùng nhập với mã hệ thống sinh ra [cite: 176, 207]
            if (txt_Code.Text.Trim().Equals(receivedOTP))
            {
                MessageBox.Show("Xác nhận mã OTP thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); // [cite: 209]
                this.DialogResult = DialogResult.OK; // Đánh dấu hoàn thành hợp lệ [cite: 210]
                this.Close();
            }
            else
            {
                MessageBox.Show("Mã xác nhận không chính xác, vui lòng kiểm tra lại!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error); // [cite: 213]
            }
        }

        private void btn_Resend_Click(object sender, EventArgs e)
        {
            try
            {
                // Gọi trực tiếp hàm gửi từ Globals giúp chạy mượt mà ở mọi luồng mà không lo lỗi ép kiểu
                receivedOTP = Globals.SendOTPEmail(destinationEmail);
                MessageBox.Show("Mã OTP mới đã được gửi lại vào hòm thư của bạn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi lại mã: " + ex.Message, "Lỗi kết nối");
            }
        }
    }
}
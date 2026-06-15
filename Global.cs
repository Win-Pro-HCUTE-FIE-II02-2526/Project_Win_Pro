using System;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public static class Globals
    {
        // =========================================================================
        // 1. CÁC THUỘC TÍNH PHIÊN ĐĂNG NHẬP (ĐÃ CHUYỂN ROLE SANG KIỂU INT ĐỂ ĐỒNG BỘ)
        // =========================================================================
        public static int GlobalUserId { get; private set; }
        public static string GlobalUserName { get; private set; }
        public static int GlobalUserRole { get; private set; } // Đã chuyển thành int (0: Admin, 1: Sinh viên, 2: HR)
        public static string GlobalUserEmail { get; private set; }

        /// <summary>
        /// Hàm thiết lập thông tin người dùng khi đăng nhập thành công
        /// </summary>
        public static void SetGlobalUserInfo(int id, string username, int role, string email)
        {
            GlobalUserId = id;
            GlobalUserName = username;
            GlobalUserRole = role; // Đồng bộ kiểu dữ liệu số nguyên phân quyền
            GlobalUserEmail = email;
        }

        /// <summary>
        /// Hàm xóa sạch phiên đăng nhập khi người dùng nhấn Đăng xuất
        /// </summary>
        public static void ClearSession()
        {
            GlobalUserId = 0;
            GlobalUserName = string.Empty;
            GlobalUserRole = 1; // Mặc định chuyển về Sinh viên khi thoát để bảo mật dữ liệu
            GlobalUserEmail = string.Empty;
        }

        // =========================================================================
        // 2. CƠ CHẾ TỰ ĐỘNG PHÁT SINH VÀ GỬI MÃ OTP QUA HỆ THỐNG EMAIL
        // =========================================================================
        public static string SendOTPEmail(string targetEmail)
        {
            Random rand = new Random();
            string otpCode = rand.Next(100000, 999999).ToString();

            try
            {
                string senderEmail = "duongduyvinh206@gmail.com";
                string appPassword = "iqcgngauxmqzhvom"; // Mật khẩu ứng dụng 16 ký tự cố định

                var fromAddress = new MailAddress(senderEmail, "HỆ THỐNG QUẢN LÝ SV");
                var toAddress = new MailAddress(targetEmail);

                string subject = "Mã xác thực hệ thống - OTP Code";
                string body = $"Mã OTP xác thực mới của bạn là: {otpCode}\nLưu ý: Mã này chỉ có hiệu lực trong vòng 5  phút.";

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(senderEmail, appPassword);
                smtp.Timeout = 20000;

                using (var message = new MailMessage(fromAddress, toAddress) { Subject = subject, Body = body })
                {
                    smtp.Send(message);
                }

                return otpCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chi tiết lỗi phản hồi từ máy chủ SMTP:\n" + ex.Message, "Lỗi thực thi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }
}
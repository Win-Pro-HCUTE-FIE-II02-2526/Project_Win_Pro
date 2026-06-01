using System;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public static class Globals
    {
        // ==========================================
        // 1. CÁC THUỘC TÍNH LƯU THÔNG TIN PHIÊN ĐĂNG NHẬP (ĐÃ THÊM EMAIL)
        // ==========================================
        public static int GlobalUserID { get; private set; }
        public static string GlobalUserName { get; private set; }
        public static string GlobalRole { get; private set; }
        public static string GlobalUserEmail { get; private set; } // Thêm thuộc tính lưu Email toàn cục

        /// <summary>
        /// Hàm thiết lập thông tin người dùng khi đăng nhập thành công (Đã đồng bộ 4 tham số)
        /// </summary>
        public static void SetGlobalUserInfo(int id, string username, string role, string email)
        {
            GlobalUserID = id;
            GlobalUserName = username;
            GlobalRole = role;
            GlobalUserEmail = email; // Lưu Email phiên làm việc
        }

        /// <summary>
        /// Hàm xóa sạch phiên đăng nhập khi người dùng nhấn Đăng xuất
        /// </summary>
        public static void ClearSession()
        {
            GlobalUserID = 0;
            GlobalUserName = string.Empty;
            GlobalRole = string.Empty;
            GlobalUserEmail = string.Empty;
        }
        public static string SendOTPEmail(string targetEmail)
        {
            Random rand = new Random();
            string otpCode = rand.Next(100000, 999999).ToString();

            try
            {
                string senderEmail = "duongduyvinh206@gmail.com";
                string appPassword = "iqcgngauxmqzhvom"; // Mật khẩu ứng dụng 16 ký tự viết liền

                var fromAddress = new MailAddress(senderEmail, "HỆ THỐNG QUẢN LÝ SV");
                var toAddress = new MailAddress(targetEmail);

                string subject = "Mã xác thực hệ thống - OTP Code";
                string body = $"Mã OTP xác thực mới của bạn là: {otpCode}\nLưu ý: Mã này chỉ có hiệu lực trong vòng 5 phút.";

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
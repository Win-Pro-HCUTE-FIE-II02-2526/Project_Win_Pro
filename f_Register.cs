using QUAN_LY_SINH_VIEN;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class f_Register : Form
    {
        private int position; // Quyền nhận diện được truyền từ Form Login (0: Admin, 1: Student, 2: HR)

        public f_Register()
        {
            InitializeComponent();
        }

        public f_Register(int pos)
        {
            InitializeComponent();
            this.position = pos;
        }

        private void bt_Register_Click(object sender, EventArgs e)
        {
            if (!verif())
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin và chọn ảnh!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputData())
            {
                return; 
            }
            if (!IsStrongPassword(txb_Pass.Text))
            {
                MessageBox.Show("Mật khẩu phải chứa ít nhất 8 ký tự, bao gồm ít nhất 1 chữ hoa, 1 số và 1 ký tự đặc biệt!", "Mật khẩu yếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_Pass.Focus();
                return;
            }
            if (!existUser())
            {
                MessageBox.Show("Tên Tài Khoản Đã Tồn Tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txb_User.Focus();
                return;
            }
            if (!existEmail())
            {
                MessageBox.Show("Email Đã Tồn Tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txb_Email.Focus();
                return;
            }
            string generatedOTP = sendOTP(txb_Email.Text.Trim());

            if (generatedOTP != null)
            {
                f_OTP otpForm = new f_OTP(generatedOTP, txb_Email.Text.Trim());
                this.Hide();

                if (otpForm.ShowDialog() == DialogResult.OK) 
                {
                    if (Register())
                    {
                        MessageBox.Show("Đăng Ký Thành Công. Vui lòng chờ Admin duyệt tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.FormClosing -= f_Register_FormClosing;
                        this.Close();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Lỗi trong quá trình thao tác dữ liệu xuống Cơ sở dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show();
                    }
                }
                else
                {
                    this.Show();
                }
            }
        }

        /// <summary>
        /// Hàm tổng hợp thực hiện kiểm tra tính hợp lệ của dữ liệu đầu vào
        /// </summary>
        private bool ValidateInputData()
        {
            // a. Kiểm tra trường định dạng ID (Phải hoàn toàn là các ký tự số từ 0-9)
            if (!Regex.IsMatch(txb_ID.Text.Trim(), @"^\d+$"))
            {
                MessageBox.Show("Mã số định danh (ID) bắt buộc phải là ký tự số!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_ID.Focus();
                return false;
            }

            // b. Kiểm tra Fname và Lname (Hỗ trợ đầy đủ bảng mã chữ tiếng Việt Unicode có dấu, không chứa số/ký tự đặc biệt)
            string namePattern = @"^[a-zA-ZÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚĂĐĨŨƠàáâãèéêìíòóôõùúăđĩũơƯĂÂÊÔƠỨỪỬỮỰẤẦẨẪẬẮẰẲẴẶẸẺẼỀỀỂưăâêôơứừửữựấầẩẫậắằẳẵặẹẻẽềềểỄỆỈỊỌỎỐỒỔỖỘỚỜỞỠỢỤỦỨỪỬỮỰYỲÝỶỸỸửữựỳýỷỹ\s]+$";

            if (!Regex.IsMatch(txb_Fname.Text.Trim(), namePattern))
            {
                MessageBox.Show("Họ và tên đệm (Fname) không được chứa số hoặc ký tự đặc biệt!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_Fname.Focus();
                return false;
            }

            if (!Regex.IsMatch(txb_Lname.Text.Trim(), namePattern))
            {
                MessageBox.Show("Tên (Lname) không được chứa số hoặc ký tự đặc biệt!", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_Lname.Focus();
                return false;
            }

            // c. Kiểm tra logic Ngày sinh (Tính toán số tuổi chính xác đến thời điểm hiện tại)
            DateTime birthDate = dtp_BirthDate.Value;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age))
            {
                age--; // Trừ hao nếu ngày hôm nay chưa vượt qua ngày sinh nhật trong năm
            }

            if (birthDate >= DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không thể lớn hơn hoặc bằng ngày hiện tại!", "Lỗi ngày sinh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (age < 17 || age > 60)
            {
                MessageBox.Show($"Độ tuổi đăng ký ({age} tuổi) không hợp lệ! Hệ thống yêu cầu độ tuổi từ 17 đến 60 tuổi.", "Lỗi ngày sinh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ptb_Picture_Click(object sender, EventArgs e)
        {
            OpenFileDialog opnfd = new OpenFileDialog();
            opnfd.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (opnfd.ShowDialog() == DialogResult.OK)
            {
                ptb_Picture.Image = new Bitmap(opnfd.FileName);
                ptb_Picture.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        bool Register()
        {
            My_DB my_db = new My_DB();
            MemoryStream picture = new MemoryStream();
            ptb_Picture.Image.Save(picture, ptb_Picture.Image.RawFormat);

            SqlCommand command;

            // ĐÃ FIX: Điều hướng bảng dữ liệu dựa theo biến phân quyền `position` nhận từ ComboBox của Form Đăng nhập truyền sang
            if (position == 2)
            {
                command = new SqlCommand(
                    "INSERT INTO HR (MSGV, Fname, Lname, Position, Username, Pass, Email, Pic, Valid) " +
                    "VALUES (@id, @fn, @ln, @pos, @user, @pass, @email, @pic, @val)", my_db.getConnection);
            }
            else
            {
                command = new SqlCommand(
                    "INSERT INTO Login (Id, Fname, Lname, Position, UserName, Password, Email, Pic, Valid) " +
                    "VALUES (@id, @fn, @ln, @pos, @user, @pass, @email, @pic, @val)", my_db.getConnection);
            }

            command.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(txb_ID.Text.Trim());
            command.Parameters.Add("@fn", SqlDbType.NVarChar).Value = txb_Fname.Text.Trim();
            command.Parameters.Add("@ln", SqlDbType.NVarChar).Value = txb_Lname.Text.Trim();
            command.Parameters.Add("@pos", SqlDbType.Int).Value = position;
            command.Parameters.Add("@user", SqlDbType.VarChar).Value = txb_User.Text.Trim();
            command.Parameters.Add("@pass", SqlDbType.VarChar).Value = txb_Pass.Text;
            command.Parameters.Add("@email", SqlDbType.VarChar).Value = txb_Email.Text.Trim();
            command.Parameters.Add("@pic", SqlDbType.Image).Value = picture.ToArray();
            command.Parameters.Add("@val", SqlDbType.Int).Value = 0; // Luôn để mặc định VALID = 0 chờ duyệt 

            try
            {
                my_db.openConnection();
                bool result = command.ExecuteNonQuery() == 1;
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi dữ liệu: " + ex.Message);
                return false;
            }
            finally
            {
                my_db.closeConnection();
            }
        }

        bool existUser()
        {
            My_DB my_db = new My_DB();
            SqlCommand cmd = new SqlCommand(
                "SELECT (SELECT Count(*) FROM Login WHERE UserName = @user) + (SELECT Count(*) FROM HR WHERE Username = @user)",
                my_db.getConnection);
            cmd.Parameters.Add("@user", SqlDbType.VarChar).Value = txb_User.Text.Trim();

            try
            {
                my_db.openConnection();
                bool exists = (int)cmd.ExecuteScalar() > 0;
                return !exists;
            }
            catch { return false; }
            finally { my_db.closeConnection(); }
        }

        bool existEmail()
        {
            My_DB my_db = new My_DB();
            SqlCommand cmd = new SqlCommand(
                "SELECT (SELECT Count(*) FROM Login WHERE Email = @email) + (SELECT Count(*) FROM HR WHERE Email = @email)",
                my_db.getConnection);
            cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = txb_Email.Text.Trim();

            try
            {
                my_db.openConnection();
                bool exists = (int)cmd.ExecuteScalar() > 0;
                return !exists;
            }
            catch { return false; }
            finally { my_db.closeConnection(); }
        }

        bool verif()
        {
            return !(string.IsNullOrWhiteSpace(txb_ID.Text) || string.IsNullOrWhiteSpace(txb_Fname.Text) ||
                     string.IsNullOrWhiteSpace(txb_Lname.Text) || string.IsNullOrWhiteSpace(txb_User.Text) ||
                     string.IsNullOrWhiteSpace(txb_Pass.Text) || string.IsNullOrWhiteSpace(txb_Email.Text) ||
                     ptb_Picture.Image == null);
        }

        public string sendOTP(string targetEmail)
        {
            Random rand = new Random();
            string otpCode = rand.Next(100000, 999999).ToString();

            try
            {
                string senderEmail = "duongduyvinh206@gmail.com";
                string appPassword = "iqcgngauxmqzhvom";

                var fromAddress = new MailAddress(senderEmail, "HỆ THỐNG QUẢN LÝ");
                var toAddress = new MailAddress(targetEmail);

                string subject = "Mã xác thực đăng ký tài khoản";
                string body = $"Mã OTP xác thực của bạn là: {otpCode}\nLưu ý: Mã này chỉ có hiệu lực trong vòng 5 phút.";

                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                // Cấu hình chứng thực bắt buộc đặt sau cấu hình Port mạng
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
                MessageBox.Show("Lỗi gửi Email từ hệ thống:\n" + ex.Message, "Lỗi thực thi mạng SMTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void f_Register_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát đăng ký không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                this.FormClosing -= f_Register_FormClosing;
                Application.Exit();
            }
        }

        private void f_Register_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (ptb_Picture.Image != null)
            {
                ptb_Picture.Image.Dispose();
            }
        }

        bool IsStrongPassword(string password)
        {
            string pattern = @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
            return Regex.IsMatch(password, pattern);
        }
    }
}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class f_Forget : Form
    {
        public f_Forget()
        {
            InitializeComponent();
        }

        private void btn_Accept_Click(object sender, EventArgs e)
        {
            string emailInput = txb_Email.Text.Trim();

            if (string.IsNullOrWhiteSpace(emailInput))
            {
                MessageBox.Show("Vui lòng điền thông tin Email khôi phục!", "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Kiểm tra xem Email có tồn tại trong hệ thống DB không [cite: 234]
            if (CheckEmail(emailInput))
            {
                try
                {
                    // 2. Tiến hành gửi mã OTP [cite: 236]
                    string generatedOTP = Globals.SendOTPEmail(emailInput);

                    // 3. Mở Form OTP và truyền dữ liệu sang [cite: 236]
                    f_OTP otpForm = new f_OTP(generatedOTP, emailInput);
                    this.Hide(); // [cite: 238]

                    if (otpForm.ShowDialog() == DialogResult.OK) // Người dùng nhập đúng OTP [cite: 239]
                    {
                        // 4. Kích hoạt mở tiếp Form đặt mật khẩu mới [cite: 241]
                        f_Newpass newpassForm = new f_Newpass(emailInput);
                         if (newpassForm.ShowDialog() == DialogResult.OK) // Đổi mật khẩu thành công [cite: 243]
                        {
                            this.Close(); // Đóng hoàn toàn luồng khôi phục [cite: 246]
                        }
                    }
                    else
                    {
                        this.Show(); // Hiện lại form nếu hủy xác thực OTP [cite: 249]
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi hệ thống");
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Địa chỉ Email này không tồn tại trên hệ thống dữ liệu!", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Stop); // [cite: 252]
            }
        }

        private bool CheckEmail(string email)
        {
            My_DB my_db = new My_DB(); // [cite: 256]
            // Thực hiện quét kiểm tra trùng khớp ở cả 2 bảng Login và HR [cite: 257, 259]
            string query = "SELECT Count(*) FROM Login WHERE Email = @email UNION SELECT Count(*) FROM HR WHERE Email = @email";
            SqlCommand cmd = new SqlCommand(query, my_db.getConnection); // [cite: 258, 260]
            cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = email; // [cite: 261]

            try
            {
                my_db.openConnection(); // [cite: 262]
                int totalCount = 0;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        totalCount += reader.GetInt32(0);
                    }
                }
                return totalCount > 0;
            }
            catch { return false; }
            finally { my_db.closeConnection(); } // [cite: 264]
        }
    }
}
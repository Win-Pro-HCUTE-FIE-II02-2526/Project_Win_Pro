using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class f_Newpass : Form
    {
        private string targetEmail; // Lưu Email cần đổi mật khẩu

        // Hàm khởi tạo bắt buộc nhận Email từ f_Forget truyền sang
        public f_Newpass(string email)
        {
            InitializeComponent();
            this.targetEmail = email;
        }

        private void btn_Changepass_Click(object sender, EventArgs e)
        {
            string pass = txb_Newpass.Text;
            string confirmPass = txb_ConfirmNewpass.Text;

            if (string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin vào các trường mật khẩu!", "Thông báo");
                return;
            }

            if (!pass.Equals(confirmPass))
            {
                MessageBox.Show("Mật khẩu xác nhận không trùng khớp, vui lòng nhập lại!", "Sai lệch dữ liệu");
                return;
            }

            if (UpdatePassword(targetEmail, pass))
            {
                MessageBox.Show("Mật khẩu tài khoản của bạn đã được cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Quá trình cập nhật mật khẩu thất bại. Vui lòng thử lại sau!", "Lỗi kết nối");
            }
        }

        private bool UpdatePassword(string email, string newPassword)
        {
            My_DB my_db = new My_DB();
            my_db.openConnection();
            SqlTransaction transaction = my_db.getConnection.BeginTransaction();

            try
            {
                // Cập nhật đồng loạt mật khẩu mới ở cả 2 bảng tương ứng để tránh sót dữ liệu
                string queryLogin = "UPDATE Login SET Password = @pass WHERE UserName = (SELECT UserName FROM Login WHERE Email = @email)";
                SqlCommand cmdLogin = new SqlCommand(queryLogin, my_db.getConnection, transaction);
                cmdLogin.Parameters.Add("@pass", SqlDbType.VarChar).Value = newPassword;
                cmdLogin.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                cmdLogin.ExecuteNonQuery();

                string queryHR = "UPDATE HR SET Pass = @pass WHERE Email = @email";
                SqlCommand cmdHR = new SqlCommand(queryHR, my_db.getConnection, transaction);
                cmdHR.Parameters.Add("@pass", SqlDbType.VarChar).Value = newPassword;
                cmdHR.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                cmdHR.ExecuteNonQuery();

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
            finally
            {
                my_db.closeConnection();
            }
        }
    }
}
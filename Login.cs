using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void bt_Cancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bt_Login_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra người dùng đã nhập liệu chưa
            if (string.IsNullOrWhiteSpace(txt_UserName.Text) || string.IsNullOrWhiteSpace(txt_Password.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Kiểm tra xem đã chọn Vai trò trong ComboBox chưa
            if (cbo_Role.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn vai trò đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            My_DB db = new My_DB();
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            // 2. Định nghĩa quyền dựa theo Lựa chọn (Text) trong ComboBox
            string query = "";
            string selectedRole = cbo_Role.Text;

            if (selectedRole == "Admin")
            {
                // Quyền Admin: Quét bảng Login với Position = 0
                query = "SELECT * FROM Login WHERE UserName = @User AND Password = @Password AND Position = 0";
            }
            else if (selectedRole == "HR")
            {
                // Quyền HR: Quét bảng HR với Position = 2 và tài khoản đã được duyệt (Valid = 1)
                query = "SELECT * FROM HR WHERE Username = @User AND Pass = @Password AND Position = 2 AND Valid = 1";
            }
            else // Sinh viên
            {
                // Quyền Student: Quét bảng Login với Position = 1 và tài khoản đã được duyệt (Valid = 1)
                query = "SELECT * FROM Login WHERE UserName = @User AND Password = @Password AND Position = 1 AND Valid = 1";
            }

            SqlCommand command = new SqlCommand(query, db.getConnection);
            command.Parameters.Add("@User", SqlDbType.VarChar).Value = txt_UserName.Text.Trim();
            command.Parameters.Add("@Password", SqlDbType.VarChar).Value = txt_Password.Text;

            try
            {
                adapter.SelectCommand = command;
                adapter.Fill(table);

                if (table.Rows.Count > 0)
                {
                    DataRow row = table.Rows[0];

                    // Lấy chính xác quyền được lưu trong cơ sở dữ liệu để chuyển tiếp sang f_main
                    int finalPosition = Convert.ToInt32(row["Position"]);

                    // Kiểm tra ID thông minh dựa vào bảng dữ liệu (HR dùng MSGV, Login dùng Id)
                    int userId = (finalPosition == 2) ? Convert.ToInt32(row["MSGV"]) : Convert.ToInt32(row["Id"]);

                    string roleLabel = "Student";
                    if (finalPosition == 0) roleLabel = "Admin";
                    else if (finalPosition == 2) roleLabel = "HR";

                    // Đọc đúng cột Username của từng bảng (HR viết thường, Login viết hoa chữ N)
                    string currentUsername = (finalPosition == 2) ? row["Username"].ToString() : row["UserName"].ToString();

                    // 3. Lưu thông tin phiên đăng nhập vào lớp toàn cục Globals
                    Globals.SetGlobalUserInfo(
                        userId,
                        currentUsername,
                        roleLabel,
                        row["Email"].ToString()
                    );

                    MessageBox.Show($"Chào mừng {Globals.GlobalUserName}! Đăng nhập thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. Mở Form chính f_main và truyền quyền chính xác để phân quyền chức năng
                    f_main main = new f_main(finalPosition, currentUsername, row["Email"].ToString());
                    main.Show();
                    this.Hide();
                }
                else
                {
                    // Đưa ra thông báo lỗi chi tiết theo từng nhóm vai trò đang chọn
                    string errorMsg = "Tài khoản/Mật khẩu không chính xác hoặc tài khoản của bạn đang chờ phê duyệt!";
                    if (selectedRole == "Quản trị viên")
                    {
                        errorMsg = "Tài khoản hoặc Mật khẩu Quản trị viên không chính xác!";
                    }

                    MessageBox.Show(errorMsg, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống khi đăng nhập: " + ex.Message, "Lỗi kết nối");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            try
            {
                // Cấu hình ComboBox khi form load lên để tránh bị trống
                if (cbo_Role.Items.Count > 0)
                {
                    cbo_Role.SelectedIndex = 0; // Tự động chọn dòng đầu tiên (Sinh viên)
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load ảnh hệ thống: " + ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Xác định quyền truyền sang Form Đăng ký: 
            // Nếu ComboBox đang chọn "Nhân sự HR" thì truyền quyền số 2, ngược lại mặc định truyền quyền số 1 (Student)
            int registerPosition = (cbo_Role.Text == "Nhân sự HR") ? 2 : 1;

            f_Register fRegister = new f_Register(registerPosition);
            fRegister.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            f_Forget fForget = new f_Forget();
            fForget.Show();
            this.Hide();
        }
    }
}
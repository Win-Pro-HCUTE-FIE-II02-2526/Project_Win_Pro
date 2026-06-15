using System;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class f_main : Form
    {
        private int position;
        private string currentUsername;
        private string currentUserEmail;

        public f_main()
        {
            InitializeComponent();
        }

        // ĐÃ NÂNG CẤP: Nhận đầy đủ bộ thông tin phiên làm việc từ Form Login truyền sang
        public f_main(int pos, string username, string email)
        {
            InitializeComponent();
            this.position = pos;
            this.currentUsername = username;
            this.currentUserEmail = email;
        }

        private void f_main_Load(object sender, EventArgs e)
        {
            // ÉP HIỂN THỊ TRỰC TIẾP: Tránh việc bộ nhớ đệm cache của Designer đè chữ "Đang tải..."
            lbl_CurrentUserName.Text = "Xin chào, " + this.currentUsername;

            // Phân quyền hệ thống và gán nhãn vai trò tương ứng
            if (position == 0)
            {
                lbl_Role.Text = "Vai trò: Quản trị viên (Admin)";
            }
            else if (position == 1)
            {
                lbl_Role.Text = "Vai trò: Sinh viên (Student)";

                // Giới hạn tính năng
                btn_AccountManage.Visible = false;
                btn_ScoreManage.Text = "📝 Xem điểm cá nhân";

                // Đẩy các nút phía dưới lên để lấp khoảng trống
                btn_ClassManagement.Top = 371;
                btn_Request.Top = 427;
            }
            else if (position == 2)
            {
                lbl_Role.Text = "Vai trò: Nhân sự (HR)";
                btn_AccountManage.Visible = false;

                // Đẩy các nút phía dưới lên để lấp khoảng trống
                btn_ClassManagement.Top = 371;
                btn_Request.Top = 427;
            }

            // Nạp phân hệ đầu tiên lên vùng chứa trung tâm
            ShowStudentListSection();
        }

        private void LoadUserControlIntoContainer(UserControl uc)
        {
            if (pnl_MainContainer.Controls.Count > 0)
            {
                foreach (Control ctrl in pnl_MainContainer.Controls)
                {
                    ctrl.Dispose();
                }
                pnl_MainContainer.Controls.Clear();
            }

            uc.Dock = DockStyle.Fill;
            pnl_MainContainer.Controls.Add(uc);
            uc.BringToFront();
        }

        private void ShowStudentListSection()
        {
            lbl_TitleHeader.Text = "QUẢN LÝ SINH VIÊN";
            uc_ListStudent ucStudent = new uc_ListStudent();
            LoadUserControlIntoContainer(ucStudent);
        }

        private void btn_StudentManage_Click(object sender, EventArgs e)
        {
            ShowStudentListSection();
        }

        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "TỔNG QUAN HỆ THỐNG";
            // LoadUserControlIntoContainer(new uc_Dashboard());
        }

        private void btn_CourseManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ MÔN HỌC";
            LoadUserControlIntoContainer(new uc_CourseManage());
        }

        private void btn_ScoreManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ ĐIỂM SỐ";
            // LoadUserControlIntoContainer(new uc_ScoreManage());
        }

        private void btn_AccountManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ TÀI KHOẢN HỆ THỐNG";
            // LoadUserControlIntoContainer(new uc_AccountManage());
        }
        private void btn_CourseRegister_Click (object sender, EventArgs e)
        {
            // Cập nhật dòng chữ tiêu đề Header hệ thống
            lbl_TitleHeader.Text = "ĐĂNG KÝ HỌC PHẦN TÍN CHỈ";

            // KÍCH HOẠT: Tạo mảnh ghép Đăng ký môn và nhúng trực tiếp vào Panel vùng chứa trung tâm f_main
            LoadUserControlIntoContainer(new uc_CourseRegister());
        }
        private void btn_Logout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                Globals.ClearSession();
                this.Hide();
                Login loginForm = new Login();
                loginForm.ShowDialog();
                this.Close();
            }
        }

        private void btn_RegisterCourse_Click(object sender, EventArgs e)
        {

        }

        private void btn_ClassManagement_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ LỚP HỌC";
            LoadUserControlIntoContainer(new UC_ClassroomManage());
        }

        private void btn_Request_Click(object sender, EventArgs e)
        {
            // Phân quyền: Admin thấy form duyệt, Sinh viên thấy form gửi
            if (this.position == 0)
            {
                // Admin → Mở form quản lý request
                lbl_TitleHeader.Text = "QUẢN LÝ YÊU CẦU SINH VIÊN";
                LoadUserControlIntoContainer(new uc_AdminRequest());
            }
            else
            {
                // Sinh viên → Mở form gửi request
                lbl_TitleHeader.Text = "GỬI YÊU CẦU";
                LoadUserControlIntoContainer(new uc_StudentRequest());
            }
        }
    }
}
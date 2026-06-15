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
        public f_main(int pos, string username, string email)
        {
            InitializeComponent();
            this.position = pos;
            this.currentUsername = username;
            this.currentUserEmail = email;
        }

        private void f_main_Load(object sender, EventArgs e)
        {
            lbl_CurrentUserName.Text = "Xin chào, " + this.currentUsername;

            if (position == 0) // VAI TRÒ: QUẢN TRỊ VIÊN (ADMIN)
            {
                lbl_Role.Text = "Vai trò: Quản trị viên (Admin)";
                btn_ClassroomManage.Visible = true; // Hiện nút lớp học
                btn_AccountManage.Visible = true;
                btn_Request.Visible = true;         // Hiện nút đơn/phê duyệt chung
                btn_CourseManage.Visible = true;
                btn_StudentManage.Visible = true;
            }
            else if (position == 1) // VAI TRÒ: SINH VIÊN (STUDENT)
            {
                lbl_Role.Text = "Vai trò: Sinh viên (Student)";
                btn_CourseRegister.Visible = true;
                btn_Request.Visible = true;         // Hiện nút đơn/phê duyệt chung
                btn_ClassroomManage.Visible = true;  // BẬT ĐỒNG BỘ: Cho phép Sinh viên thấy nút để bấm vào xem thông tin

                // Ẩn các chức năng quản lý tối cao của Admin
                btn_AccountManage.Visible = false;
                btn_CourseManage.Visible = false;
                btn_ScoreManage.Text = "📝 Xem điểm cá nhân";
            }
            else if (position == 2) // VAI TRÒ: NHÂN SỰ (HR)
            {
                lbl_Role.Text = "Vai trò: Nhân sự (HR)";
                btn_ClassroomManage.Visible = true; // Hiện nút lớp học

                btn_AccountManage.Visible = false;
                btn_Request.Visible = false;        // HR không tham gia vào luồng đơn từ này
            }

            // Nạp phân hệ danh sách sinh viên lên vùng chứa trung tâm mặc định ban đầu
            ShowStudentListSection();
        }

        private void LoadUserControlIntoContainer(UserControl uc)
        {
            if (pnl_MainContainer.Controls.Count > 0)
            {
                foreach (Control ctrl in pnl_MainContainer.Controls)
                {
                    ctrl.Dispose(); // Giải phóng RAM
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
            LoadUserControlIntoContainer(new uc_Dashboard());
        }

        private void btn_CourseManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ MÔN HỌC";
            LoadUserControlIntoContainer(new uc_CourseManage());
        }

        private void btn_ScoreManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ ĐIỂM SỐ";
            LoadUserControlIntoContainer(new uc_StudentScore());
        }

        private void btn_AccountManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ TÀI KHOẢN HỆ THỐNG";
            // LoadUserControlIntoContainer(new uc_AccountManage());
        }

        private void btn_CourseRegister_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "ĐĂNG KÝ HỌC PHẦN TÍN CHỈ";
            LoadUserControlIntoContainer(new uc_CourseRegister());
        }
        private void btn_ClassroomManage_Click(object sender, EventArgs e)
        {
            if (position == 0) // Nếu là tài khoản Admin -> Cho vào màn hình có đầy đủ quyền Thêm/Sửa/Xóa
            {
                lbl_TitleHeader.Text = "QUẢN LÝ DANH MỤC LỚP HỌC - CLASSROOM (ADMIN)";
                LoadUserControlIntoContainer(new uc_Classroom());
            }
            else // Nếu là Student hoặc HR -> Cho vào màn hình chỉ xem và tìm kiếm thông tin
            {
                lbl_TitleHeader.Text = "TRA CỨU THÔNG TIN LỚP HỌC - CLASSROOM INFORMATION";
                LoadUserControlIntoContainer(new uc_ClassroomInformation());
            }
        }
        private void btn_Request_Click(object sender, EventArgs e)
        {
            if (position == 0) // Nếu là Admin -> Cho đi đến giao diện Duyệt đơn
            {
                lbl_TitleHeader.Text = "HỆ THỐNG XỬ LÝ VÀ PHÊ DUYỆT ĐƠN TÍN CHỈ TRỰC TUYẾN";
                LoadUserControlIntoContainer(new uc_AdminApprove());
            }
            else if (position == 1) // Nếu là Sinh viên -> Cho đi đến giao diện Gửi đơn yêu cầu
            {
                lbl_TitleHeader.Text = "CỔNG TIẾP NHẬN ĐƠN KIẾN NGHỊ / GIẢI TRÌNH SINH VIÊN";
                LoadUserControlIntoContainer(new uc_StudentRequest());
            }
            else
            {
                MessageBox.Show("Tài khoản của bạn không có quyền truy cập vào phân hệ này!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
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

        private void pnl_Sidebar_Paint(object sender, PaintEventArgs e)
        {
            // Sự kiện vẽ nền Sidebar nếu cần trang trí màu sắc nâng cao
        }

        private void btn_ContactManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "QUẢN LÝ DANH BẠ";
            LoadUserControlIntoContainer(new uc_Contact());
        }

        private void btn_GroupManage_Click(object sender, EventArgs e)
        {
            lbl_TitleHeader.Text = "PHÂN CÔNG NHÂN SỰ";
            LoadUserControlIntoContainer(new uc_Assign());
        }
    }
}
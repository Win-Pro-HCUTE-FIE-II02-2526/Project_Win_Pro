// =============================================
// FILE: uc_StudentRequest.cs
// MỤC ĐÍCH: UserControl cho sinh viên gửi và xem request
// =============================================

using System;
using System.Data;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_StudentRequest : UserControl
    {
        public uc_StudentRequest()
        {
            InitializeComponent();
        }

        // ==========================================
        // SỰ KIỆN 1: LOAD — Nạp thông tin sinh viên và danh sách request
        // ==========================================
        private void uc_StudentRequest_Load(object sender, EventArgs e)
        {
            // Lấy MSSV và họ tên từ biến toàn cục Globals (đã lưu khi đăng nhập)
            // Xem Globals.cs: Globals.GlobalUserID chứa MSSV của người đang đăng nhập
            lbl_MSSV.Text = Globals.GlobalUserID.ToString();
            lbl_FullName.Text = Globals.GlobalUserName;

            // Nạp danh sách request đã gửi của sinh viên đang đăng nhập
            LoadMyRequests();
        }

        // ==========================================
        // HÀM PHỤ TRỢ: Nạp danh sách request của sinh viên hiện tại
        // ==========================================
        private void LoadMyRequests()
        {
            try
            {
                // Gọi GetRequestsByMSSV() với MSSV đang đăng nhập
                DataTable dt = Request.GetRequestsByMSSV(Globals.GlobalUserID.ToString());
                dgvMyRequests.DataSource = dt;

                dgvMyRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMyRequests.MultiSelect = false;
                dgvMyRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách yêu cầu: " + ex.Message,
                    "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SỰ KIỆN 2: btn_SendRequest_Click — GỬI REQUEST MỚI
        // ==========================================
        private void btn_SendRequest_Click(object sender, EventArgs e)
        {
            // ---- BƯỚC 1: KIỂM TRA NỘI DUNG ----
            if (string.IsNullOrWhiteSpace(txb_RequestContent.Text))
            {
                MessageBox.Show("Vui lòng nhập nội dung yêu cầu!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ---- BƯỚC 2: TẠO ĐỐI TƯỢNG REQUEST ----
            Request req = new Request(
                Globals.GlobalUserID.ToString(),   // MSSV lấy từ phiên đăng nhập
                Globals.GlobalUserName,            // Họ tên lấy từ phiên đăng nhập
                txb_RequestContent.Text.Trim(),    // Nội dung người dùng nhập
                DateTime.Now,                      // Ngày gửi = thời điểm hiện tại
                "Pending"                          // Trạng thái mặc định = Đang chờ
            );

            // ---- BƯỚC 3: GỬI VÀ XỬ LÝ KẾT QUẢ ----
            if (req.AddRequest())
            {
                MessageBox.Show("Gửi yêu cầu thành công! Vui lòng chờ Admin xem xét.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txb_RequestContent.Clear();  // Xóa nội dung đã nhập
                LoadMyRequests();            // Tải lại bảng để hiển thị request mới
            }
            else
            {
                MessageBox.Show("Gửi yêu cầu thất bại! Vui lòng thử lại.",
                    "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
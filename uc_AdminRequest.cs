// =============================================
// FILE: uc_AdminRequest.cs
// MỤC ĐÍCH: UserControl cho Admin quản lý (duyệt/từ chối) request
// =============================================

using System;
using System.Data;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_AdminRequest : UserControl
    {
        public uc_AdminRequest()
        {
            InitializeComponent();
        }

        // ==========================================
        // SỰ KIỆN 1: LOAD — Khởi tạo ComboBox và nạp dữ liệu
        // ==========================================
        private void uc_AdminRequest_Load(object sender, EventArgs e)
        {
            // Cấu hình ComboBox bộ lọc trạng thái
            cbo_FilterStatus.Items.Clear();
            cbo_FilterStatus.Items.Add("Tất cả");       // Index 0
            cbo_FilterStatus.Items.Add("Pending");       // Index 1
            cbo_FilterStatus.Items.Add("Approved");      // Index 2
            cbo_FilterStatus.Items.Add("Declined");      // Index 3
            cbo_FilterStatus.SelectedIndex = 0;          // Mặc định: Hiển thị tất cả

            // Nạp toàn bộ request lên bảng
            LoadAllRequests();
        }

        // ==========================================
        // HÀM PHỤ TRỢ: Nạp danh sách request lên DataGridView
        // ==========================================
        private void LoadAllRequests()
        {
            try
            {
                DataTable dt = Request.GetRequests();
                dgvAllRequests.DataSource = dt;

                dgvAllRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAllRequests.MultiSelect = false;
                dgvAllRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message,
                    "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SỰ KIỆN 2: btn_Approve_Click — DUYỆT REQUEST
        // ==========================================
        private void btn_Approve_Click(object sender, EventArgs e)
        {
            // ---- BƯỚC 1: LẤY REQUESTID CỦA DÒNG ĐANG CHỌN ----
            int requestId = GetSelectedRequestID();

            if (requestId == -1)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu trên bảng để duyệt!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ---- BƯỚC 2: XÁC NHẬN HÀNH ĐỘNG ----
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn DUYỆT yêu cầu này?",
                "Xác nhận duyệt",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                // ---- BƯỚC 3: GỌI HÀM APPROVE ----
                if (Request.ApproveRequest(requestId))
                {
                    MessageBox.Show("Đã duyệt yêu cầu thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllRequests();  // Tải lại bảng
                }
                else
                {
                    MessageBox.Show("Duyệt thất bại!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // SỰ KIỆN 3: btn_Decline_Click — TỪ CHỐI REQUEST
        // ==========================================
        private void btn_Decline_Click(object sender, EventArgs e)
        {
            int requestId = GetSelectedRequestID();

            if (requestId == -1)
            {
                MessageBox.Show("Vui lòng chọn một yêu cầu trên bảng để từ chối!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn TỪ CHỐI yêu cầu này?",
                "Xác nhận từ chối",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                if (Request.DeclineRequest(requestId))
                {
                    MessageBox.Show("Đã từ chối yêu cầu!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllRequests();
                }
                else
                {
                    MessageBox.Show("Từ chối thất bại!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // SỰ KIỆN 4: cbo_FilterStatus_SelectedIndexChanged — LỌC THEO TRẠNG THÁI
        // ==========================================
        // Cách tạo sự kiện: Chọn cbo_FilterStatus → Events → SelectedIndexChanged
        private void cbo_FilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = cbo_FilterStatus.Text;

                DataTable dt;

                if (selected == "Tất cả")
                {
                    // Lấy tất cả request
                    dt = Request.GetRequests();
                }
                else
                {
                    // Lọc theo trạng thái được chọn (Pending/Approved/Declined)
                    dt = Request.GetRequestsByStatus(selected);
                }

                dgvAllRequests.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // SỰ KIỆN 5: btn_Reload_Click — TẢI LẠI BẢNG
        // ==========================================
        private void btn_Reload_Click(object sender, EventArgs e)
        {
            cbo_FilterStatus.SelectedIndex = 0;  // Reset bộ lọc về "Tất cả"
            LoadAllRequests();
        }

        // ==========================================
        // HÀM PHỤ TRỢ: Lấy RequestID của dòng đang chọn
        // ==========================================
        private int GetSelectedRequestID()
        {
            // Kiểm tra có dòng nào đang được chọn không
            if (dgvAllRequests.CurrentRow != null &&
                dgvAllRequests.CurrentRow.Index >= 0)
            {
                // Lấy giá trị cột "Mã yêu cầu" (chính là RequestID)
                return Convert.ToInt32(
                    dgvAllRequests.CurrentRow.Cells["Mã yêu cầu"].Value);
            }
            return -1;  // Trả -1 nếu chưa chọn dòng nào
        }
    }
}
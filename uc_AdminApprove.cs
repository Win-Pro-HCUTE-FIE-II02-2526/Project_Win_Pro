using System;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_AdminApprove : UserControl
    {
        private Request requestModel = new Request();
        private int selectedRequestID = -1; // Biến trung gian lưu ID đơn đang chọn

        public uc_AdminApprove()
        {
            InitializeComponent();
        }

        private void uc_AdminApprove_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvPending.DataSource = requestModel.GetPendingRequests();
            dgvPending.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            selectedRequestID = -1; // Reset lại biến chọn dòng
        }

        // Sự kiện click chọn 1 dòng đơn của sinh viên trên bảng
        private void dgvPending_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRequestID = Convert.ToInt32(dgvPending.Rows[e.RowIndex].Cells["Mã Đơn"].Value);
            }
        }

        // HÀNH ĐỘNG 1: ADMIN BẤM DUYỆT ĐƠN (APPROVED)
        private void btn_Approve_Click(object sender, EventArgs e)
        {
            if (selectedRequestID == -1)
            {
                MessageBox.Show("Vui lòng click chọn một dòng đơn yêu cầu từ bảng danh sách trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (requestModel.UpdateStatus(selectedRequestID, "Approved"))
            {
                MessageBox.Show("Đã phê duyệt (Approved) thành công yêu cầu của sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid(); // Tải lại bảng đơn, đơn vừa duyệt sẽ biến mất khỏi danh sách chờ
            }
        }

        // HÀNH ĐỘNG 2: ADMIN BẤM TỪ CHỐI ĐƠN (DECLINED)
        private void btn_Decline_Click(object sender, EventArgs e)
        {
            if (selectedRequestID == -1)
            {
                MessageBox.Show("Vui lòng click chọn một dòng đơn yêu cầu từ bảng danh sách trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn BÁC BỎ (Declined) đơn yêu cầu này không?", "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                if (requestModel.UpdateStatus(selectedRequestID, "Declined"))
                {
                    MessageBox.Show("Đã từ chối (Declined) đơn yêu cầu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
            }
        }
    }
}
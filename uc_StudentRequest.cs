using System;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_StudentRequest : UserControl
    {
        private Request requestModel = new Request();

        public uc_StudentRequest()
        {
            InitializeComponent();
        }

        // Sự kiện nạp Form: ĐÃ ĐỒNG BỘ TÊN BIẾN TOÀN CỤC CHUẨN
        private void uc_StudentRequest_Load(object sender, EventArgs e)
        {
            // Tự động bốc MSSV từ phiên làm việc toàn cục sau khi đăng nhập thành công (Sửa thành GlobalUserId)
            if (Globals.GlobalUserId > 0)
            {
                txb_MSSV.Text = Globals.GlobalUserId.ToString();
                txb_MSSV.ReadOnly = true; // Khóa chặt ô lại để bảo mật, sinh viên không thể đổi MSSV của người khác để phá hoại
            }
        }

        private void btn_Send_Click(object sender, EventArgs e)
        {
            // Phòng hờ nếu lỗi phiên làm việc chưa nhận diện được số
            if (!int.TryParse(txb_MSSV.Text.Trim(), out int mssv))
            {
                MessageBox.Show("Hệ thống không nhận diện được Mã số sinh viên hợp lệ!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txb_Content.Text))
            {
                MessageBox.Show("Vui lòng điền chi tiết lý do và nội dung đơn yêu cầu giải quyết!", "Thông báo nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txb_Content.Focus();
                return;
            }

            // Gọi hàm đẩy dữ liệu xuống database
            if (requestModel.InsertRequest(mssv, txb_Content.Text.Trim()))
            {
                MessageBox.Show("Đơn yêu cầu trực tuyến của bạn đã được gửi thành công!\nVui lòng chờ phản hồi phê duyệt từ Admin hệ thống.", "Gửi thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txb_Content.Clear(); // Dọn trống khung soạn thảo sau khi gửi đơn thành công
            }
            else
            {
                MessageBox.Show("Quá trình gửi đơn thất bại! Vui lòng kiểm tra lại kết nối Cơ sở dữ liệu SQL Server.", "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
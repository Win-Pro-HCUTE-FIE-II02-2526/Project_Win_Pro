using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_ClassroomInformation : UserControl
    {
        // Sử dụng lại tầng nghiệp vụ kết nối dữ liệu từ lớp Classroom của câu 1
        private Classroom classroomModel = new Classroom();

        public uc_ClassroomInformation()
        {
            InitializeComponent();
        }

        // Sự kiện nạp Form: Gọi nạp dữ liệu và cấu hình trạng thái ban đầu
        private void uc_ClassroomInformation_Load(object sender, EventArgs e)
        {
            LoadGridData();
            SetFieldsReadOnly(); // Đảm bảo các ô nhập dữ liệu chỉ được xem, không cho sửa
        }

        // Hàm tải danh sách lớp học đổ lên DataGridView
        private void LoadGridData()
        {
            dgvClassrooms.DataSource = classroomModel.GetClassrooms();
            dgvClassrooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Hàm cấu hình khóa trạng thái nhập liệu (Chỉ cho phép xem thông tin)
        private void SetFieldsReadOnly()
        {
            txb_MaLop.ReadOnly = true;
            txb_TenLop.ReadOnly = true;
            txb_SiSo.ReadOnly = true;
            txb_GVCN.ReadOnly = true;
        }

        // SỰ KIỆN CELLCLICK: Click chọn 1 dòng trên bảng -> Hiện chi tiết thông tin sang nhóm ô bên trái
        private void dgvClassrooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClassrooms.Rows[e.RowIndex];

                txb_MaLop.Text = row.Cells["Mã Lớp"].Value.ToString().Trim();
                txb_TenLop.Text = row.Cells["Tên Lớp"].Value.ToString().Trim();
                txb_SiSo.Text = row.Cells["Sĩ Số"].Value.ToString().Trim();
                txb_GVCN.Text = row.Cells["GV Chủ Nhiệm"].Value.ToString().Trim();
            }
        }

        // SỰ KIỆN: CLICK NÚT TÌM KIẾM THEO TÊN LỚP HỌC
        private void btn_Search_Click(object sender, EventArgs e)
        {
            string keyword = txb_Search.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                LoadGridData();
                return;
            }

            My_DB db = new My_DB();
            DataTable dt = new DataTable();
            string query = "SELECT MaLop AS [Mã Lớp], TenLop AS [Tên Lớp], SiSo AS [Sĩ Số], GVCN AS [GV Chủ Nhiệm] " +
                           "FROM Classroom WHERE TenLop LIKE @key";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
                dgvClassrooms.DataSource = dt; // Đổ dữ liệu kết quả tìm kiếm lên lưới
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thực thi tìm kiếm: " + ex.Message); }
            finally { db.closeConnection(); }
        }

        // SỰ KIỆN: CLICK NÚT XÓA LỌC ĐỂ QUAY VỀ DANH SÁCH GỐC
        private void btn_ClearSearch_Click(object sender, EventArgs e)
        {
            txb_Search.Clear();
            LoadGridData();
            ClearInputFields();
        }

        // Hàm dọn dẹp trống thông tin các ô xem chi tiết
        private void ClearInputFields()
        {
            txb_MaLop.Clear();
            txb_TenLop.Clear();
            txb_SiSo.Clear();
            txb_GVCN.Clear();
        }
    }
}
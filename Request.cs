using System;
using System.Data;
using System.Data.SqlClient;

namespace QUAN_LY_SINH_VIEN
{
    public class Request
    {
        private My_DB db = new My_DB();

        // 1. Sinh viên gửi một request mới (Mặc định trạng thái là Pending)
        public bool InsertRequest(int mssv, string noiDung)
        {
            try
            {
                db.openConnection();
                string query = "INSERT INTO Requests (MSSV, NoiDung, TrangThai) VALUES (@mssv, @noidung, 'Pending')";
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@mssv", mssv);
                    cmd.Parameters.AddWithValue("@noidung", noiDung);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                // IN CHI TIẾT LỖI RA CỬA SỔ OUTPUT CỦA VISUAL STUDIO ĐỂ DEBUG
                System.Diagnostics.Debug.WriteLine("LỖI INSERT REQUEST: " + ex.Message);
                return false;
            }
            finally { db.closeConnection(); }
        }

        // 2. Admin lấy danh sách các request đang chờ duyệt (Pending)
        public DataTable GetPendingRequests()
        {
            DataTable dt = new DataTable();
            string query = "SELECT r.RequestID AS [Mã Đơn], r.MSSV AS [MSSV], " +
                           "(s.Fname + ' ' + s.Lname) AS [Họ Tên SV], " +
                           "r.NoiDung AS [Nội Dung Yêu Cầu], r.NgayGui AS [Ngày Gửi] " +
                           "FROM Requests r JOIN Student s ON r.MSSV = s.MSSV WHERE r.TrangThai = 'Pending'";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                // IN CHI TIẾT LỖI RA CỬA SỔ OUTPUT CỦA VISUAL STUDIO ĐỂ DEBUG
                System.Diagnostics.Debug.WriteLine("LỖI GET PENDING REQUESTS: " + ex.Message);
            }
            finally { db.closeConnection(); }
            return dt;
        }

        // 3. Admin cập nhật trạng thái đơn (Approved hoặc Declined)
        public bool UpdateStatus(int requestId, string status)
        {
            try
            {
                db.openConnection();
                string query = "UPDATE Requests SET TrangThai = @status WHERE RequestID = @id";
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", requestId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                // IN CHI TIẾT LỖI RA CỬA SỔ OUTPUT CỦA VISUAL STUDIO ĐỂ DEBUG
                System.Diagnostics.Debug.WriteLine("LỖI UPDATE STATUS REQUEST: " + ex.Message);
                return false;
            }
            finally { db.closeConnection(); }
        }
    }
}
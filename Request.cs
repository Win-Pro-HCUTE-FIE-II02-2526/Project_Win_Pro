// =============================================
// FILE: Request.cs
// MỤC ĐÍCH: Lớp model quản lý nghiệp vụ bảng Request
// PHONG CÁCH: Giống Student.cs và Course.cs
// =============================================

using QUAN_LY_SINH_VIEN;
using System;
using System.Data;
using System.Data.SqlClient;

public class Request
{
    // ==========================================
    // PHẦN 1: KHAI BÁO KẾT NỐI VÀ THUỘC TÍNH
    // ==========================================

    My_DB db = new My_DB();

    public int RequestID { get; set; }          // ID tự tăng (IDENTITY)
    public string MSSV { get; set; }            // Mã số sinh viên gửi
    public string FullName { get; set; }        // Họ tên sinh viên
    public string RequestContent { get; set; }  // Nội dung yêu cầu
    public DateTime RequestDate { get; set; }   // Ngày giờ gửi
    public string Status { get; set; }          // Trạng thái: Pending/Approved/Declined

    // ==========================================
    // PHẦN 2: CONSTRUCTOR
    // ==========================================

    // Constructor mặc định
    public Request() { }

    // Constructor đầy đủ (không cần RequestID vì IDENTITY tự tăng)
    public Request(string mssv, string fullName, string requestContent,
                   DateTime requestDate, string status)
    {
        MSSV = mssv;
        FullName = fullName;
        RequestContent = requestContent;
        RequestDate = requestDate;
        Status = status;
    }

    // ==========================================
    // PHẦN 3: AddRequest() — Sinh viên gửi request mới
    // ==========================================

    /// <summary>
    /// Thêm một request mới vào bảng Request.
    /// RequestID sẽ được SQL Server tự động gán (IDENTITY).
    /// Status mặc định = "Pending".
    /// </summary>
    public bool AddRequest()
    {
        try
        {
            db.openConnection();

            // Không INSERT cột RequestID vì nó là IDENTITY (tự tăng)
            string query = "INSERT INTO Request (MSSV, FullName, RequestContent, RequestDate, Status) " +
                           "VALUES (@mssv, @fullName, @content, @date, @status)";

            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@mssv", MSSV);
                cmd.Parameters.AddWithValue("@fullName", FullName);
                cmd.Parameters.AddWithValue("@content", RequestContent);
                cmd.Parameters.AddWithValue("@date", RequestDate);
                cmd.Parameters.AddWithValue("@status", Status);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        catch
        {
            return false;
        }
        finally
        {
            db.closeConnection();
        }
    }

    // ==========================================
    // PHẦN 4: GetRequests() — Admin xem tất cả request
    // ==========================================

    /// <summary>
    /// Lấy toàn bộ danh sách request (dùng cho Admin).
    /// Sắp xếp theo ngày gửi mới nhất trước.
    /// </summary>
    public static DataTable GetRequests()
    {
        My_DB db = new My_DB();
        DataTable dt = new DataTable();

        string query = "SELECT RequestID AS [Mã yêu cầu], " +
                       "MSSV AS [MSSV], " +
                       "FullName AS [Họ tên], " +
                       "RequestContent AS [Nội dung], " +
                       "RequestDate AS [Ngày gửi], " +
                       "Status AS [Trạng thái] " +
                       "FROM Request " +
                       "ORDER BY RequestDate DESC";
        // ORDER BY RequestDate DESC: Sắp xếp từ mới nhất đến cũ nhất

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
        finally
        {
            db.closeConnection();
        }

        return dt;
    }

    // ==========================================
    // PHẦN 5: GetRequestsByMSSV() — Sinh viên xem request của mình
    // ==========================================

    /// <summary>
    /// Lấy danh sách request của một sinh viên cụ thể (lọc theo MSSV).
    /// </summary>
    public static DataTable GetRequestsByMSSV(string mssv)
    {
        My_DB db = new My_DB();
        DataTable dt = new DataTable();

        string query = "SELECT RequestID AS [Mã yêu cầu], " +
                       "RequestContent AS [Nội dung], " +
                       "RequestDate AS [Ngày gửi], " +
                       "Status AS [Trạng thái] " +
                       "FROM Request " +
                       "WHERE MSSV = @mssv " +
                       "ORDER BY RequestDate DESC";

        try
        {
            db.openConnection();
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@mssv", mssv);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
        }
        finally
        {
            db.closeConnection();
        }

        return dt;
    }

    // ==========================================
    // PHẦN 6: ApproveRequest() — Admin duyệt request
    // ==========================================

    /// <summary>
    /// Cập nhật trạng thái request thành "Approved".
    /// </summary>
    public static bool ApproveRequest(int requestId)
    {
        My_DB db = new My_DB();
        try
        {
            db.openConnection();

            // Câu SQL UPDATE: Đổi Status thành "Approved"
            string query = "UPDATE Request SET Status = @status WHERE RequestID = @id";

            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@status", "Approved");
                cmd.Parameters.AddWithValue("@id", requestId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        catch
        {
            return false;
        }
        finally
        {
            db.closeConnection();
        }
    }

    // ==========================================
    // PHẦN 7: DeclineRequest() — Admin từ chối request
    // ==========================================

    /// <summary>
    /// Cập nhật trạng thái request thành "Declined".
    /// </summary>
    public static bool DeclineRequest(int requestId)
    {
        My_DB db = new My_DB();
        try
        {
            db.openConnection();

            // Câu SQL UPDATE: Đổi Status thành "Declined"
            string query = "UPDATE Request SET Status = @status WHERE RequestID = @id";

            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@status", "Declined");
                cmd.Parameters.AddWithValue("@id", requestId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        catch
        {
            return false;
        }
        finally
        {
            db.closeConnection();
        }
    }

    // ==========================================
    // PHẦN 8: GetRequestsByStatus() — Lọc theo trạng thái
    // ==========================================

    /// <summary>
    /// Lấy danh sách request theo trạng thái (Pending/Approved/Declined).
    /// Dùng cho chức năng lọc của Admin.
    /// </summary>
    public static DataTable GetRequestsByStatus(string status)
    {
        My_DB db = new My_DB();
        DataTable dt = new DataTable();

        string query = "SELECT RequestID AS [Mã yêu cầu], " +
                       "MSSV AS [MSSV], " +
                       "FullName AS [Họ tên], " +
                       "RequestContent AS [Nội dung], " +
                       "RequestDate AS [Ngày gửi], " +
                       "Status AS [Trạng thái] " +
                       "FROM Request " +
                       "WHERE Status = @status " +
                       "ORDER BY RequestDate DESC";

        try
        {
            db.openConnection();
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@status", status);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
        }
        finally
        {
            db.closeConnection();
        }

        return dt;
    }
}
// =============================================
// FILE: Classroom.cs
// MỤC ĐÍCH: Lớp model quản lý nghiệp vụ CRUD bảng Classroom
// PHONG CÁCH: Giống Student.cs và Course.cs trong project
// =============================================
using QUAN_LY_SINH_VIEN;     // Để truy cập lớp My_DB
using System;
using System.Data;            // Để dùng DataTable
using System.Data.SqlClient;  // Để dùng SqlCommand, SqlDataAdapter
public class Classroom
{
    // ==========================================
    // PHẦN 1: KHAI BÁO KẾT NỐI VÀ THUỘC TÍNH
    // ==========================================
    // Tạo đối tượng kết nối CSDL từ lớp My_DB (giống Student.cs dòng 13)
    My_DB db = new My_DB();
    // Khai báo 4 thuộc tính tương ứng 4 cột trong bảng Classroom
    public string MaLop { get; set; }    // Mã lớp — VARCHAR(20) — Khóa chính
    public string TenLop { get; set; }   // Tên lớp — NVARCHAR(100)
    public int SiSo { get; set; }        // Sĩ số — INT
    public string GVCN { get; set; }     // Giáo viên chủ nhiệm — NVARCHAR(100)
    // ==========================================
    // PHẦN 2: CONSTRUCTOR (HÀM KHỞI TẠO)
    // ==========================================
    // Constructor mặc định (không tham số)
    // Dùng khi cần tạo object rỗng rồi gán thuộc tính sau (VD: khi xóa chỉ cần MaLop)
    public Classroom() { }
    // Constructor đầy đủ tham số
    // Dùng khi tạo object với đầy đủ thông tin (VD: khi thêm mới hoặc sửa)
    public Classroom(string maLop, string tenLop, int siSo, string gvcn)
    {
        MaLop = maLop;
        TenLop = tenLop;
        SiSo = siSo;
        GVCN = gvcn;
    }
    // ==========================================
    // PHẦN 3: PHƯƠNG THỨC AddClassroom()
    // ==========================================
    /// <summary>
    /// Thêm một lớp học mới vào bảng Classroom trong CSDL.
    /// Trả về true nếu thêm thành công, false nếu thất bại.
    /// </summary>
    public bool AddClassroom()
    {
        try
        {
            // Bước 1: Mở kết nối đến SQL Server
            db.openConnection();
            // Bước 2: Viết câu lệnh SQL INSERT với tham số @
            // Dùng tham số @ để chống SQL Injection (tấn công chèn mã SQL)
            string query = "INSERT INTO Classroom (MaLop, TenLop, SiSo, GVCN) " +
                           "VALUES (@maLop, @tenLop, @siSo, @gvcn)";
            // Bước 3: Tạo SqlCommand — đối tượng chứa câu SQL và kết nối
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                // Bước 4: Gán giá trị cho từng tham số @
                cmd.Parameters.AddWithValue("@maLop", MaLop);
                cmd.Parameters.AddWithValue("@tenLop", TenLop);
                cmd.Parameters.AddWithValue("@siSo", SiSo);
                cmd.Parameters.AddWithValue("@gvcn", (object)GVCN ?? DBNull.Value);
                // Giải thích: (object)GVCN ?? DBNull.Value
                // Nếu GVCN = null → gửi DBNull.Value xuống SQL (tránh lỗi)
                // Nếu GVCN có giá trị → gửi giá trị bình thường
                // Bước 5: Thực thi câu SQL và đếm số dòng bị ảnh hưởng
                // ExecuteNonQuery() dùng cho INSERT/UPDATE/DELETE (không trả về bảng)
                return cmd.ExecuteNonQuery() > 0;
                // Nếu > 0 → có dòng được thêm → return true
                // Nếu = 0 → không thêm được → return false
            }
        }
        catch
        {
            // Nếu có lỗi (VD: trùng khóa chính MaLop) → return false
            return false;
        }
        finally
        {
            // Luôn đóng kết nối dù thành công hay thất bại
            // finally luôn chạy cho dù try thành công hay catch bắt lỗi
            db.closeConnection();
        }
    }
    // ==========================================
    // PHẦN 4: PHƯƠNG THỨC GetClassrooms()
    // ==========================================
    /// <summary>
    /// Lấy toàn bộ danh sách lớp học từ CSDL.
    /// Trả về DataTable để đổ lên DataGridView.
    /// </summary>
    public static DataTable GetClassrooms()
    {
        // Tạo đối tượng kết nối mới (vì đây là phương thức static)
        // Phương thức static không thuộc về một object cụ thể
        // → không dùng được biến db ở trên (biến db thuộc instance)
        My_DB db = new My_DB();
        DataTable dt = new DataTable();
        // Câu SQL SELECT với alias tiếng Việt cho DataGridView hiển thị đẹp
        string query = "SELECT MaLop AS [Mã lớp], " +
                       "TenLop AS [Tên lớp], " +
                       "SiSo AS [Sĩ số], " +
                       "GVCN AS [Giáo viên chủ nhiệm] " +
                       "FROM Classroom";
        try
        {
            db.openConnection();
            // SqlDataAdapter là cầu nối giữa SQL Server và DataTable
            // Nó thực thi câu SELECT và đổ kết quả vào DataTable
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                    // Fill() = Thực thi SQL → Lấy kết quả → Đổ vào DataTable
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
    // PHẦN 5: PHƯƠNG THỨC EditClassroom()
    // ==========================================
    public bool EditClassroom()
    {
        try
        {
            db.openConnection();
            string query = "UPDATE Classroom " +
                           "SET TenLop=@tenLop, SiSo=@siSo, GVCN=@gvcn " +
                           "WHERE MaLop=@maLop";
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@maLop", MaLop);
                cmd.Parameters.AddWithValue("@tenLop", TenLop);
                cmd.Parameters.AddWithValue("@siSo", SiSo);
                cmd.Parameters.AddWithValue("@gvcn", (object)GVCN ?? DBNull.Value);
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
    // PHẦN 6: PHƯƠNG THỨC DeleteClassroom()
    // ==========================================
    public bool DeleteClassroom()
    {
        try
        {
            db.openConnection();
            string query = "DELETE FROM Classroom WHERE MaLop=@maLop";
            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@maLop", MaLop);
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
}
using QUAN_LY_SINH_VIEN;
using System;
using System.Data;
using System.Data.SqlClient;

public class Course
{
    My_DB db = new My_DB();
    public string MaMH { get; set; }
    public string TenMH { get; set; }
    public int SoTC { get; set; }     
    public int Tuan { get; set; }     
    public int HocKy { get; set; }    
    public string Mota { get; set; }

    public Course() { }

    public Course(string mamh, string tenmh, int sotc, int tuan, int hocky, string mota)
    {
        MaMH = mamh; TenMH = tenmh; SoTC = sotc; Tuan = tuan; HocKy = hocky; Mota = mota;
    }
    public bool AddCourse()
    {
        try
        {
            db.openConnection();
            string query = "INSERT INTO Course (MaMH, TenMH, SoTC, Tuan, HocKy, Mota) VALUES (@id, @name, @stc, @tuan, @hk, @desc)";

            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@id", MaMH);
                cmd.Parameters.AddWithValue("@name", TenMH);
                cmd.Parameters.AddWithValue("@stc", SoTC);
                cmd.Parameters.AddWithValue("@tuan", Tuan);
                cmd.Parameters.AddWithValue("@hk", HocKy);
                cmd.Parameters.AddWithValue("@desc", (object)Mota ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        catch { return false; }
        finally { db.closeConnection(); }
    }
    public bool EditCourse()
    {
        try
        {
            db.openConnection();
            string query = "UPDATE Course SET TenMH=@name, SoTC=@stc, Tuan=@tuan, HocKy=@hk, Mota=@desc WHERE MaMH=@id";

            using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
            {
                cmd.Parameters.AddWithValue("@id", MaMH);
                cmd.Parameters.AddWithValue("@name", TenMH);
                cmd.Parameters.AddWithValue("@stc", SoTC);
                cmd.Parameters.AddWithValue("@tuan", Tuan);
                cmd.Parameters.AddWithValue("@hk", HocKy);
                cmd.Parameters.AddWithValue("@desc", (object)Mota ?? DBNull.Value);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        catch { return false; }
        finally { db.closeConnection(); }
    }
    public bool DeleteCourse()
    {
        SqlTransaction transaction = null;
        try
        {
            db.openConnection();
            transaction = db.getConnection.BeginTransaction();

            string query1 = "DELETE FROM Score WHERE MaMH=@id";
            using (SqlCommand cmd1 = new SqlCommand(query1, db.getConnection, transaction))
            {
                cmd1.Parameters.AddWithValue("@id", MaMH);
                cmd1.ExecuteNonQuery();
            }

            string query2 = "DELETE FROM Course WHERE MaMH=@id";
            using (SqlCommand cmd2 = new SqlCommand(query2, db.getConnection, transaction))
            {
                cmd2.Parameters.AddWithValue("@id", MaMH);
                int rows = cmd2.ExecuteNonQuery();

                transaction.Commit();
                return rows > 0;
            }
        }
        catch
        {
            if (transaction != null) transaction.Rollback();
            return false;
        }
        finally { db.closeConnection(); }
    }
    public static DataTable GetCourses()
    {
        My_DB db = new My_DB();
        DataTable dt = new DataTable();
        string query = "SELECT MaMH AS [Mã môn], TenMH AS [Tên môn học], SoTC AS [Số tín chỉ], Tuan AS [Số tuần], HocKy AS [Học kỳ], Mota AS [Mô tả] FROM Course";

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
        finally { db.closeConnection(); }
        return dt;
    }
}
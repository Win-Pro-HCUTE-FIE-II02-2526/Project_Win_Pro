using QUAN_LY_SINH_VIEN;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Student
{
    My_DB db = new My_DB();

    public int MSSV { get; set; }
    public string Fname { get; set; }
    public string Lname { get; set; }
    public DateTime Dob { get; set; }
    public string Gender { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string Hometown { get; set; }
    public string Email { get; set; }
    public byte[] Picture { get; set; }

    // Constructor mặc định
    public Student() { }

    // Constructor đầy đủ tham số
    public Student(int mssv, string fname, string lname, DateTime dob,
        string gender, string phone, string address, string hometown,
        string email, byte[] picture)
    {
        MSSV = mssv; Fname = fname; Lname = lname; Dob = dob;
        Gender = gender; Phone = phone; Address = address;
        Hometown = hometown; Email = email; Picture = picture;
    }

    // Chức năng Thêm Sinh Viên
    public bool AddStudent()
    {
        try
        {
            db.openConnection();
            string query = "INSERT INTO Student (MSSV, Fname, Lname, Dob, Gder, Phone, Address, Htown, Email, Pture) " +
                           "VALUES (@mssv, @fname, @lname, @dob, @gder, @phone, @addr, @htown, @email, @pic)";

            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.AddWithValue("@mssv", MSSV);
            cmd.Parameters.AddWithValue("@fname", Fname);
            cmd.Parameters.AddWithValue("@lname", Lname);
            cmd.Parameters.AddWithValue("@dob", Dob);
            cmd.Parameters.AddWithValue("@gder", Gender);
            cmd.Parameters.AddWithValue("@phone", Phone);
            cmd.Parameters.AddWithValue("@addr", Address);
            cmd.Parameters.AddWithValue("@htown", Hometown);
            cmd.Parameters.AddWithValue("@email", Email);
            cmd.Parameters.AddWithValue("@pic", (object)Picture ?? DBNull.Value);

            int rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }
        catch { return false; }
        finally { db.closeConnection(); }
    }

    // Chức năng Sửa Hồ Sơ Sinh Viên
    public bool EditStudent()
    {
        try
        {
            db.openConnection();
            string query = "UPDATE Student SET Fname=@fname, Lname=@lname, Dob=@dob, Gder=@gder, " +
                           "Phone=@phone, Address=@addr, Htown=@htown, Email=@email, Pture=@pic WHERE MSSV=@mssv";

            SqlCommand cmd = new SqlCommand(query, db.getConnection);
            cmd.Parameters.AddWithValue("@mssv", MSSV);
            cmd.Parameters.AddWithValue("@fname", Fname);
            cmd.Parameters.AddWithValue("@lname", Lname);
            cmd.Parameters.AddWithValue("@dob", Dob);
            cmd.Parameters.AddWithValue("@gder", Gender);
            cmd.Parameters.AddWithValue("@phone", Phone);
            cmd.Parameters.AddWithValue("@addr", Address);
            cmd.Parameters.AddWithValue("@htown", Hometown);
            cmd.Parameters.AddWithValue("@email", Email);
            cmd.Parameters.AddWithValue("@pic", (object)Picture ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch { return false; }
        finally { db.closeConnection(); }
    }
    public bool DeleteStudent()
    {
        int rowsAffected = 0;
        SqlTransaction transaction = null;

        try
        {
            db.openConnection();
            transaction = db.getConnection.BeginTransaction();
            string queryScore = "DELETE FROM Score WHERE MSSV = @id";
            SqlCommand cmdScore = new SqlCommand(queryScore, db.getConnection, transaction);
            cmdScore.Parameters.Add("@id", SqlDbType.Int).Value = MSSV;
            cmdScore.ExecuteNonQuery();
            string queryDKMH = "DELETE FROM DKMH WHERE MSSV = @id";
            SqlCommand cmdDKMH = new SqlCommand(queryDKMH, db.getConnection, transaction);
            cmdDKMH.Parameters.Add("@id", SqlDbType.Int).Value = MSSV;
            cmdDKMH.ExecuteNonQuery();
            string queryStudent = "DELETE FROM Student WHERE MSSV = @id";
            SqlCommand cmdStudent = new SqlCommand(queryStudent, db.getConnection, transaction);
            cmdStudent.Parameters.Add("@id", SqlDbType.Int).Value = MSSV;
            rowsAffected = cmdStudent.ExecuteNonQuery();
            transaction.Commit();
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            if (transaction != null)
            {
                transaction.Rollback();
            }
            System.Diagnostics.Debug.WriteLine("Lỗi thực thi xóa SQL: " + ex.Message);
            return false;
        }
        finally
        {
            db.closeConnection();
        }
    }
    public static Student GetStudentByID(int mssv)
    {
        My_DB db = new My_DB();
        SqlCommand cmd = new SqlCommand("SELECT * FROM Student WHERE MSSV = @id", db.getConnection);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = mssv;

        DataTable table = new DataTable();
        SqlDataAdapter adapter = new SqlDataAdapter(cmd);

        try
        {
            db.openConnection();
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                DataRow row = table.Rows[0];
                byte[] pic = row["Pture"] != DBNull.Value ? (byte[])row["Pture"] : null;

                return new Student(
                    Convert.ToInt32(row["MSSV"]),
                    row["Fname"].ToString(),
                    row["Lname"].ToString(),
                    Convert.ToDateTime(row["Dob"]),
                    row["Gder"].ToString(),
                    row["Phone"].ToString(),
                    row["Address"].ToString(),
                    row["Htown"].ToString(),
                    row["Email"].ToString(),
                    pic
                );
            }
        }
        catch (Exception) { return null; }
        finally { db.closeConnection(); }

        return null;
    }
    public static DataTable GetStudents()
    {
        My_DB db = new My_DB();
        DataTable dt = new DataTable();
        try
        {
            db.openConnection();
            string query = "SELECT MSSV, Fname AS [Họ đệm], Lname AS [Tên], Dob AS [Ngày sinh], Gder AS [Giới tính], Phone AS [SĐT], Email FROM Student";
            SqlDataAdapter adapter = new SqlDataAdapter(query, db.getConnection);
            adapter.Fill(dt);
        }
        finally { db.closeConnection(); }
        return dt;
    }
}
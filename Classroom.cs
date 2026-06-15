using System;
using System.Data;
using System.Data.SqlClient;

namespace QUAN_LY_SINH_VIEN
{
    public class Classroom
    {
      
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public int SiSo { get; set; }
        public string Gvcn { get; set; }
        private My_DB db = new My_DB();
        public Classroom() { }
        public Classroom(string maLop, string tenLop, int siSo, string gvcn)
        {
            this.MaLop = maLop;
            this.TenLop = tenLop;
            this.SiSo = siSo;
            this.Gvcn = gvcn;
        }
        public bool AddClassroom()
        {
            try
            {
                db.openConnection();
                string query = "INSERT INTO Classroom (MaLop, TenLop, SiSo, GVCN) VALUES (@ma, @ten, @siso, @gvcn)";

                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.Char, 10).Value = this.MaLop;
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = this.TenLop;
                    cmd.Parameters.Add("@siso", SqlDbType.Int).Value = this.SiSo;
                    cmd.Parameters.Add("@gvcn", SqlDbType.NVarChar, 100).Value = this.Gvcn ?? (object)DBNull.Value;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddClassroom: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// Phương thức GetClassrooms(): Lấy toàn bộ danh sách lớp học đổ ra bảng tạm DataTable
        /// </summary>
        public DataTable GetClassrooms()
        {
            DataTable dt = new DataTable();
            string query = "SELECT MaLop AS [Mã Lớp], TenLop AS [Tên Lớp], SiSo AS [Sĩ Số], GVCN AS [GV Chủ Nhiệm] FROM Classroom";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); // Đổ dữ liệu từ SQL Server đầy vào DataTable
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetClassrooms: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }

            return dt; // Trả về bảng chứa dữ liệu để DataGridView hiển thị lên màn hình
        }
        public bool UpdateClassroom()
        {
            try
            {
                db.openConnection();
                string query = "UPDATE Classroom SET TenLop = @ten, SiSo = @siso, GVCN = @gvcn WHERE MaLop = @ma";

                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.Char, 10).Value = this.MaLop;
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = this.TenLop;
                    cmd.Parameters.Add("@siso", SqlDbType.Int).Value = this.SiSo;
                    cmd.Parameters.Add("@gvcn", SqlDbType.NVarChar, 100).Value = this.Gvcn ?? (object)DBNull.Value;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi UpdateClassroom: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }
        public bool DeleteClassroom(string maLop)
        {
            try
            {
                db.openConnection();
                string query = "DELETE FROM Classroom WHERE MaLop = @ma";

                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.Add("@ma", SqlDbType.Char, 10).Value = maLop;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DeleteClassroom: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}
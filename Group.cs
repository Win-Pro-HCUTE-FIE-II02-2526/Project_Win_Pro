using System;
using System.Data;
using System.Data.SqlClient;

namespace QUAN_LY_SINH_VIEN
{
    public class Group
    {
        // Các thuộc tính ánh xạ cấu trúc bảng Groups trong cơ sở dữ liệu
        public int ID { get; set; }
        public string Name { get; set; }
        public int UserID { get; set; }

        // Các hàm khởi tạo (Constructors)
        public Group() { }

        public Group(string name, int userId)
        {
            this.Name = name;
            this.UserID = userId;
        }

        public Group(int id, string name, int userId)
        {
            this.ID = id;
            this.Name = name;
            this.UserID = userId;
        }

        /// <summary>
        /// Hàm lấy danh sách nhóm dựa theo 3 vai trò hệ thống: 0-Admin, 1-Sinh viên, 2-HR
        /// </summary>
        public DataTable GetGroupsByRole(int loggedInUserId)
        {
            My_DB db = new My_DB();
            DataTable dt = new DataTable();

            try
            {
                db.openConnection();

                // BƯỚC 1: Xác định vai trò thực tế của tài khoản đăng nhập dựa vào UserID
                string checkRoleSql = "SELECT Role FROM Login WHERE UserID = @uid";
                int userRole = 1; // Mặc định nếu lỗi thì chỉ coi là Sinh viên để bảo mật

                using (SqlCommand cmdCheck = new SqlCommand(checkRoleSql, db.getConnection))
                {
                    cmdCheck.Parameters.AddWithValue("@uid", loggedInUserId);
                    object roleObj = cmdCheck.ExecuteScalar();
                    if (roleObj != null)
                    {
                        userRole = Convert.ToInt32(roleObj);
                    }
                }

                // BƯỚC 2: Rẽ nhánh xử lý dữ liệu (Business Rules) dựa trên con số vai trò
                string query = "";

                if (userRole == 0)
                {
                    // VAI TRÒ 0 (ADMIN): Được quyền kiểm soát và xem TẤT CẢ các nhóm hiện có
                    query = "SELECT ID, Name FROM Groups";
                }
                else if (userRole == 2)
                {
                    // VAI TRÒ 2 (HR / GIẢNG VIÊN): Chỉ hiển thị các nhóm do chính HR này quản lý
                    query = "SELECT ID, Name FROM Groups WHERE UserID = @uid";
                }
                else
                {
                    // VAI TRÒ 1 (SINH VIÊN): Sinh viên không quản lý danh bạ nhóm, trả về cấu trúc trống
                    query = "SELECT ID, Name FROM Groups WHERE 1 = 0";
                }

                // BƯỚC 3: Thực thi truy vấn an toàn bằng Parameterized Query
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    // Chỉ gán tham số lọc nếu tài khoản đăng nhập là HR (Vai trò 2)
                    if (userRole == 2)
                    {
                        cmd.Parameters.AddWithValue("@uid", loggedInUserId);
                    }

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi phân quyền hệ thống: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
            return dt;
        }

        /// <summary>
        /// Thêm mới nhóm liên hệ (Đặc quyền duy nhất của Admin)
        /// </summary>
        public bool AddGroup(int userRole)
        {
            // CHẶN TUYỆT ĐỐI: Nếu không phải Admin (0) thì từ chối xử lý nghiệp vụ
            if (userRole != 0)
            {
                System.Diagnostics.Debug.WriteLine("Quyền hạn bị từ chối: Chỉ tài khoản Admin mới có quyền tạo nhóm.");
                return false;
            }

            My_DB db = new My_DB();
            string query = "INSERT INTO Groups (Name, UserID) VALUES (@name, @uid)";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@name", this.Name);
                    cmd.Parameters.AddWithValue("@uid", this.UserID); // Lưu mã người quản trị tạo nhóm

                    int result = cmd.ExecuteNonQuery();
                    return (result > 0);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi AddGroup: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// Chỉnh sửa tên nhóm liên hệ (Đặc quyền duy nhất của Admin)
        /// </summary>
        public bool EditGroup(int userRole)
        {
            // CHẶN TUYỆT ĐỐI: Không phải Admin thì không được sửa
            if (userRole != 0) return false;

            My_DB db = new My_DB();
            string query = "UPDATE Groups SET Name = @name WHERE ID = @id";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@id", this.ID);
                    cmd.Parameters.AddWithValue("@name", this.Name);

                    int result = cmd.ExecuteNonQuery();
                    return (result > 0);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi EditGroup: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// Xóa bỏ nhóm liên hệ khỏi hệ thống (Đặc quyền duy nhất của Admin)
        /// </summary>
        public bool DeleteGroup(int userRole)
        {
            // CHẶN TUYỆT ĐỐI: Không phải Admin thì không được xóa
            if (userRole != 0) return false;

            My_DB db = new My_DB();
            string query = "DELETE FROM Groups WHERE ID = @id";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@id", this.ID);

                    int result = cmd.ExecuteNonQuery();
                    return (result > 0);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DeleteGroup: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}
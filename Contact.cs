using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUAN_LY_SINH_VIEN
{
    public class Contact
    {
        // Rút gọn: Chỉ giữ lại đúng các thuộc tính có trên giao diện của bạn
        public int ID { get; set; }
        public string Fname { get; set; }        // Họ tên (txtFname)
        public string Phone { get; set; }        // Số điện thoại (txtPhone)
        public string Email { get; set; }        // Email (txtEmail)
        public int Group_ID { get; set; }        // Mã nhóm liên hệ (cboGroup)
        public byte[] Pic { get; set; }          // Ảnh đại diện (pic_Avatar)
        public int UserID { get; set; }          // ID người sở hữu danh bạ (Globals.GlobalUserId)

        // Hàm khởi tạo không tham số
        public Contact() { }

        // Hàm khởi tạo gọn đúng theo các ô nhập liệu trên UI
        public Contact(string fname, string phone, string email, int groupID, byte[] pic, int userID)
        {
            this.Fname = fname;
            this.Phone = phone;
            this.Email = email;
            this.Group_ID = groupID;
            this.Pic = pic;
            this.UserID = userID;
        }

        /// <summary>
        /// READ: Lấy danh sách liên hệ theo phân quyền bảo mật
        /// </summary>
        public DataTable GetContacts(int currentUserId, int currentUserRole)
        {
            My_DB db = new My_DB();
            DataTable dt = new DataTable();

            string query = @"SELECT c.ID, c.Fname, c.Phone, c.Email, c.Group_ID, c.Pic, c.UserID, g.Name AS [Nhóm]
                             FROM Contact c
                             LEFT JOIN Groups g ON c.Group_ID = g.ID";

            // Nếu không phải Admin (0), bắt buộc chỉ được xem danh bạ của chính mình
            if (currentUserRole != 0)
            {
                query += " WHERE c.UserID = @uid";
            }

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    if (currentUserRole != 0)
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi GetContacts: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
            return dt;
        }

        /// <summary>
        /// CREATE: Thêm mới liên hệ (Chỉ Admin mới có quyền)
        /// </summary>
        public bool AddContact(int currentUserRole)
        {
            if (currentUserRole != 0)
            {
                MessageBox.Show("Tài khoản của bạn không có đặc quyền Thêm liên hệ vào hệ thống.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            My_DB db = new My_DB();
            string query = @"INSERT INTO Contact (Fname, Phone, Email, Group_ID, Pic, UserID) 
                             VALUES (@fn, @ph, @em, @gid, @p, @uid)";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@fn", this.Fname);
                    cmd.Parameters.AddWithValue("@ph", this.Phone);
                    cmd.Parameters.AddWithValue("@em", this.Email);
                    cmd.Parameters.AddWithValue("@gid", this.Group_ID);
                    cmd.Parameters.AddWithValue("@uid", this.UserID);

                    if (this.Pic != null)
                        cmd.Parameters.AddWithValue("@p", this.Pic);
                    else
                        cmd.Parameters.AddWithValue("@p", DBNull.Value);

                    int result = cmd.ExecuteNonQuery();
                    return (result > 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi SQL AddContact: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// UPDATE: Sửa thông tin liên hệ (Chỉ Admin mới có quyền)
        /// </summary>
        public bool EditContact(int currentUserId, int currentUserRole)
        {
            if (currentUserRole != 0)
            {
                MessageBox.Show("Tài khoản của bạn không có đặc quyền Chỉnh sửa danh bạ.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            My_DB db = new My_DB();
            string query = @"UPDATE Contact 
                             SET Fname = @fn, Phone = @ph, Email = @em, Group_ID = @gid, Pic = @p 
                             WHERE ID = @id";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@id", this.ID);
                    cmd.Parameters.AddWithValue("@fn", this.Fname);
                    cmd.Parameters.AddWithValue("@ph", this.Phone);
                    cmd.Parameters.AddWithValue("@em", this.Email);
                    cmd.Parameters.AddWithValue("@gid", this.Group_ID);

                    if (this.Pic != null)
                        cmd.Parameters.AddWithValue("@p", this.Pic);
                    else
                        cmd.Parameters.AddWithValue("@p", DBNull.Value);

                    int result = cmd.ExecuteNonQuery();
                    return (result > 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi SQL EditContact: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// DELETE: Xóa liên hệ (Chỉ Admin mới có quyền)
        /// </summary>
        public bool DeleteContact(int currentUserId, int currentUserRole)
        {
            if (currentUserRole != 0)
            {
                MessageBox.Show("Tài khoản của bạn không có đặc quyền Xóa liên hệ.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            My_DB db = new My_DB();
            string query = "DELETE FROM Contact WHERE ID = @id";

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
                MessageBox.Show("Lỗi SQL DeleteContact: " + ex.Message);
                return false;
            }
            finally
            {
                db.closeConnection();
            }
        }

        /// <summary>
        /// SEARCH/FILTER: Tìm kiếm kết hợp lọc theo nhóm
        /// </summary>
        public DataTable SearchAndFilter(int currentUserId, int currentUserRole, int? groupId, string keyword)
        {
            My_DB db = new My_DB();
            DataTable dt = new DataTable();

            string query = @"SELECT c.ID, c.Fname, c.Phone, c.Email, c.Group_ID, c.Pic, c.UserID, g.Name AS [Nhóm]
                             FROM Contact c
                             LEFT JOIN Groups g ON c.Group_ID = g.ID
                             WHERE 1=1";

            // Cô lập dữ liệu nếu không phải Admin
            if (currentUserRole != 0)
            {
                query += " AND c.UserID = @uid";
            }

            // Lọc theo ComboBox nhóm liên hệ
            if (groupId.HasValue)
            {
                query += " AND c.Group_ID = @gid";
            }

            // Tìm kiếm tương đối theo Tên hoặc Số điện thoại
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (c.Fname LIKE @key OR c.Phone LIKE @key)";
            }

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    if (currentUserRole != 0) cmd.Parameters.AddWithValue("@uid", currentUserId);
                    if (groupId.HasValue) cmd.Parameters.AddWithValue("@gid", groupId.Value);
                    if (!string.IsNullOrWhiteSpace(keyword)) cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi SearchAndFilter: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
            return dt;
        }
    }
}
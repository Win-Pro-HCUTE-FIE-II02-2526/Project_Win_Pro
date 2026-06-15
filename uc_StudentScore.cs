using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MiniSoftware;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_StudentScore : UserControl
    {
        private string path_template = Application.StartupPath + @"\Template\Template_BangDiem.docx";
        private Request requestModel = new Request();

        public uc_StudentScore()
        {
            InitializeComponent();
        }

        private void uc_StudentScore_Load(object sender, EventArgs e)
        {
            txb_Fname.ReadOnly = true;
            txb_Lname.ReadOnly = true;

            // Đã sửa lỗi đồng bộ đặt tên: Chuyển đổi sang GlobalUserId chuẩn xác 100%
            if (Globals.GlobalUserId > 0 && string.IsNullOrEmpty(txb_MSSV.Text))
            {
                txb_MSSV.Text = Globals.GlobalUserId.ToString();
            }

            LoadScoreData();
        }

        private void LoadScoreData()
        {
            if (string.IsNullOrWhiteSpace(txb_MSSV.Text)) return;

            My_DB db = new My_DB();
            DataTable dt = new DataTable();

            string sql = "SELECT Course.MaMH AS [Mã MH], Course.TenMH AS [Tên Môn Học], Course.SoTC AS [Số TC], " +
                         "Course.Tuan AS [Số Tuần], Course.HocKy AS [Học Kỳ], " +
                         "Score.DiemQT AS [Điểm QT], Score.DiemCK AS [Điểm CK], Score.DiemTK AS [Điểm TK], Score.Mota AS [Mô Tả], " +
                         "Student.Fname, Student.Lname " +
                         "FROM Course " +
                         "JOIN Score ON Course.MaMH = Score.MaMH " +
                         "JOIN Student ON Score.MSSV = Student.MSSV " +
                         "WHERE Score.MSSV = @mssv";

            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(sql, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@mssv", txb_MSSV.Text.Trim());
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    txb_Fname.Text = dt.Rows[0]["Fname"].ToString();
                    txb_Lname.Text = dt.Rows[0]["Lname"].ToString();

                    int sotc = 0;
                    double diem = 0;

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        double diemTK = Convert.ToDouble(dt.Rows[i]["Điểm TK"]);
                        int tinChi = Convert.ToInt32(dt.Rows[i]["Số TC"]);

                        diem += diemTK * tinChi;
                        sotc += tinChi;
                    }

                    double DiemTB = Math.Round(diem / sotc, 2);

                    string xeploai = DiemTB >= 9 ? "Xuất Sắc" :
                                     DiemTB >= 8 ? "Giỏi" :
                                     DiemTB >= 6.5 ? "Khá" :
                                     DiemTB >= 5 ? "Trung Bình" : "Yếu";

                    lbl_DiemTB.Text = "Điểm Trung Bình: " + DiemTB.ToString("0.00");
                    lbl_TongTC.Text = "Tổng Số Tín Chỉ: " + sotc + " TC";
                    lbl_XepLoai.Text = "Xếp Loại: " + xeploai;

                    dgv_Scores.DataSource = dt;

                    dgv_Scores.Columns["Fname"].Visible = false;
                    dgv_Scores.Columns["Lname"].Visible = false;
                    dgv_Scores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    ColorizeFailedCourses();
                }
                else
                {
                    LoadStudentNameOnly(txb_MSSV.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi thực thi dữ liệu: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void LoadStudentNameOnly(string mssv)
        {
            My_DB db = new My_DB();
            string query = "SELECT Fname, Lname FROM Student WHERE MSSV = @mssv";
            try
            {
                db.openConnection();
                using (SqlCommand cmd = new SqlCommand(query, db.getConnection))
                {
                    cmd.Parameters.AddWithValue("@mssv", mssv);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txb_Fname.Text = reader["Fname"].ToString();
                            txb_Lname.Text = reader["Lname"].ToString();
                            lbl_DiemTB.Text = "Điểm Trung Bình: Chưa có";
                            lbl_TongTC.Text = "Tổng Số Tín Chỉ: 0 TC";
                            lbl_XepLoai.Text = "Xếp Loại: --";
                            dgv_Scores.DataSource = null;
                        }
                        else
                        {
                            ClearInterface();
                        }
                    }
                }
            }
            catch { }
            finally
            {
                db.closeConnection();
            }
        }

        private void ColorizeFailedCourses()
        {
            for (int i = 0; i < dgv_Scores.Rows.Count; i++)
            {
                double diemTK = Convert.ToDouble(dgv_Scores.Rows[i].Cells["Điểm TK"].Value);
                if (diemTK < 5.0)
                {
                    dgv_Scores.Rows[i].DefaultCellStyle.ForeColor = Color.DarkRed;
                    dgv_Scores.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 240);
                }
            }
        }

        private void btn_ExportWord_Click(object sender, EventArgs e)
        {
            if (dgv_Scores.Rows.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Word Document|*.docx";
                sfd.FileName = $"BangDiem_SV_{txb_MSSV.Text.Trim()}.docx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<object> dataList = new List<object>();

                        for (int r = 0; r < dgv_Scores.Rows.Count; r++)
                        {
                            if (dgv_Scores.Rows[r].IsNewRow) continue;

                            var cell0 = dgv_Scores.Rows[r].Cells[0].Value;
                            var cell1 = dgv_Scores.Rows[r].Cells[1].Value;
                            var cell2 = dgv_Scores.Rows[r].Cells[2].Value;
                            var cell5 = dgv_Scores.Rows[r].Cells[5].Value;
                            var cell6 = dgv_Scores.Rows[r].Cells[6].Value;
                            var cell7 = dgv_Scores.Rows[r].Cells[7].Value;

                            if (cell0 == null || cell1 == null || cell2 == null) continue;

                            dataList.Add(new
                            {
                                Mamh = cell0.ToString(),
                                Tenmh = cell1.ToString(),
                                Sotc = int.Parse(cell2.ToString()),
                                Diemqt = float.Parse(cell5 != null ? cell5.ToString() : "0"),
                                Diemck = float.Parse(cell6 != null ? cell6.ToString() : "0"),
                                Diemtk = float.Parse(cell7 != null ? cell7.ToString() : "0")
                            });
                        }

                        var value = new
                        {
                            Score = dataList.ToArray(),
                            Fname = txb_Fname.Text.Trim(),
                            Lname = txb_Lname.Text.Trim(),
                            Mssv = txb_MSSV.Text.Trim(),
                            DTB = lbl_DiemTB.Text,
                            SOTC = lbl_TongTC.Text,
                            XEPLOAI = lbl_XepLoai.Text,
                            ky_ten = "Trưởng Khoa Công Nghệ Thông Tin"
                        };

                        MiniWord.SaveAsByTemplate(sfd.FileName, path_template, value);
                        MessageBox.Show("Kết xuất tệp hồ sơ bảng điểm văn bản Word thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gặp sự cố khi xuất file Word: " + ex.Message, "Lỗi thực thi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btn_Print_Click(object sender, EventArgs e)
        {
            if (dgv_Scores.Rows.Count == 0) return;

            PrintDialog printDialog = new PrintDialog();
            PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = "Bảng Điểm Sinh Viên - HCMUTE";

            printDialog.Document = printDoc;
            printDoc.PrintPage += new PrintPageEventHandler(PrintDoc_PrintPage);

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bm = new Bitmap(this.dgv_Scores.Width, this.dgv_Scores.Height);
            dgv_Scores.DrawToBitmap(bm, new Rectangle(0, 0, this.dgv_Scores.Width, this.dgv_Scores.Height));
            e.Graphics.DrawImage(bm, 40, 40);
        }

        private void ClearInterface()
        {
            lbl_DiemTB.Text = "Điểm Trung Bình: --";
            lbl_TongTC.Text = "Tổng Số Tín Chỉ: --";
            lbl_XepLoai.Text = "Xếp Loại: --";
            txb_Fname.Clear();
            txb_Lname.Clear();
            dgv_Scores.DataSource = null;
        }
    }
}
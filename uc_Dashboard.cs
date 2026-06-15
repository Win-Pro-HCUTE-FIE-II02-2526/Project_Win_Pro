using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QUAN_LY_SINH_VIEN
{
    public partial class uc_Dashboard : UserControl
    {
        // Đã đồng bộ tên biến dùng chung (Dùng chữ color đầy đủ)
        private Color colorMaleOriginal = Color.FromArgb(52, 152, 219);
        private Color colorFemaleOriginal = Color.FromArgb(231, 76, 60);
        private Color colorOtherOriginal = Color.FromArgb(155, 89, 182);

        public uc_Dashboard()
        {
            InitializeComponent();
        }

        private void uc_Dashboard_Load(object sender, EventArgs e)
        {
            panel_Male.BackColor = colorMaleOriginal;
            panel_Female.BackColor = colorFemaleOriginal;
            panel_Other.BackColor = colorOtherOriginal;

            LoadDashboardStatistics();
        }

        private void LoadDashboardStatistics()
        {
            My_DB db = new My_DB();
            double total = 0, totalMale = 0, totalFemale = 0, totalOther = 0;

            try
            {
                db.openConnection();

                // 1. Tính tổng sinh viên toàn trường
                string sqlTotal = "SELECT COUNT(*) FROM Student";
                using (SqlCommand cmd = new SqlCommand(sqlTotal, db.getConnection))
                {
                    total = Convert.ToDouble(cmd.ExecuteScalar());
                }

                if (total > 0)
                {
                    // 2. Đếm số lượng sinh viên Nam
                    string sqlMale = "SELECT COUNT(*) FROM Student WHERE Gder = N'Nam'";
                    using (SqlCommand cmd = new SqlCommand(sqlMale, db.getConnection))
                    {
                        totalMale = Convert.ToDouble(cmd.ExecuteScalar());
                    }

                    // 3. Đếm số lượng sinh viên Nữ
                    string sqlFemale = "SELECT COUNT(*) FROM Student WHERE Gder = N'Nữ'";
                    using (SqlCommand cmd = new SqlCommand(sqlFemale, db.getConnection))
                    {
                        totalFemale = Convert.ToDouble(cmd.ExecuteScalar());
                    }

                    // 4. Các giới tính còn lại xếp vào mục Khác
                    totalOther = total - (totalMale + totalFemale);

                    // Quy đổi ra tỷ lệ phần trăm chuẩn
                    double pctMale = (totalMale / total) * 100;
                    double pctFemale = (totalFemale / total) * 100;
                    double pctOther = (totalOther / total) * 100;

                    // Hiển thị text lên màn hình
                    lbl_Total.Text = "Tổng Sinh Viên : " + total;
                    lbl_Male.Text = "Nam : " + pctMale.ToString("0.00") + "%";
                    lbl_Female.Text = "Nữ : " + pctFemale.ToString("0.00") + "%";
                    lbl_Other.Text = "Khác : " + pctOther.ToString("0.00") + "%";

                    // Vẽ biểu đồ tròn trực quan hình bánh (Pie Chart)
                    BuildPieChart(totalMale, totalFemale, totalOther);
                }
                else
                {
                    ResetLabels();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Sự cố tải Dashboard: " + ex.Message);
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void BuildPieChart(double male, double female, double other)
        {
            chart_Gender.Series.Clear();
            chart_Gender.Titles.Clear();
            chart_Gender.Titles.Add("Biểu đồ phân bố tỷ lệ giới tính Sinh viên toàn trường");

            Series series = new Series("GenderSeries")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            if (male > 0)
            {
                DataPoint p = new DataPoint();
                p.SetValueXY("Nam", male);
                p.Color = colorMaleOriginal;
                series.Points.Add(p);
            }

            if (female > 0)
            {
                DataPoint p = new DataPoint();
                p.SetValueXY("Nữ", female);
                p.Color = colorFemaleOriginal;
                series.Points.Add(p);
            }

            if (other > 0)
            {
                DataPoint p = new DataPoint();
                p.SetValueXY("Khác", other);
                p.Color = colorOtherOriginal;
                series.Points.Add(p);
            }

            chart_Gender.Series.Add(series);
        }

        private void ResetLabels()
        {
            lbl_Total.Text = "Tổng Sinh Viên : 0";
            lbl_Male.Text = "Nam : 0.00%";
            lbl_Female.Text = "Nữ : 0.00%";
            lbl_Other.Text = "Khác : 0.00%";
            chart_Gender.Series.Clear();
        }

        // ==========================================
        // SỰ KIỆN HOVER ĐỔI MÀU PANEL (ĐÃ ĐỒNG BỘ TÊN BIẾN CHUẨN)
        // ==========================================

        private void panel_Male_MouseEnter(object sender, EventArgs e)
        {
            panel_Male.BackColor = Color.White;
            lbl_Male.ForeColor = colorMaleOriginal;
        }

        private void panel_Male_MouseLeave(object sender, EventArgs e)
        {
            panel_Male.BackColor = colorMaleOriginal;
            lbl_Male.ForeColor = Color.White;
        }

        private void panel_Female_MouseEnter(object sender, EventArgs e)
        {
            panel_Female.BackColor = Color.White;
            lbl_Female.ForeColor = colorFemaleOriginal;
        }

        private void panel_Female_MouseLeave(object sender, EventArgs e)
        {
            panel_Female.BackColor = colorFemaleOriginal;
            lbl_Female.ForeColor = Color.White;
        }

        private void panel_Other_MouseEnter(object sender, EventArgs e)
        {
            panel_Other.BackColor = Color.White;
            lbl_Other.ForeColor = colorOtherOriginal;
        }

        private void panel_Other_MouseLeave(object sender, EventArgs e)
        {
            panel_Other.BackColor = colorOtherOriginal;
            lbl_Other.ForeColor = Color.White;
        }
    }
}
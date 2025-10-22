// File: Forms/Thong_Ke_Bao_Cao.cs
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using Quan_Ly_Vao_Ra_Bai_Xe.Services;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Thong_Ke_Bao_Cao : Form
    {
        private readonly RevenueService _revenueService;

        public Thong_Ke_Bao_Cao()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;

            _revenueService = new RevenueService(new TransactionService());

            // Gán các control từ Designer vào biến
            //this.lblDoanhThuThang = this.Controls.Find("lblDoanhThuThang", true)[0] as Label;
            //this.lblSoVeThangMoi = this.Controls.Find("lblSoVeThangMoi", true)[0] as Label;

            this.Load += Thong_Ke_Bao_Cao_Load;
        }

        private void Thong_Ke_Bao_Cao_Load(object sender, EventArgs e)
        {
            // Thiết lập mặc định và gắn sự kiện
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            btnXemBaoCao.Click += BtnXemBaoCao_Click;
            btnHomNay.Click += (s, ev) => SetDateRangeAndReload(DateTime.Today, DateTime.Today);
            btnTuanNay.Click += (s, ev) =>
            {
                var homNay = DateTime.Today;
                int diff = (7 + (homNay.DayOfWeek - DayOfWeek.Monday)) % 7;
                var dauTuan = homNay.AddDays(-1 * diff).Date;
                SetDateRangeAndReload(dauTuan, homNay);
            };
            btnThangNay.Click += (s, ev) =>
            {
                var homNay = DateTime.Today;
                var dauThang = new DateTime(homNay.Year, homNay.Month, 1);
                SetDateRangeAndReload(dauThang, homNay);
            };

            // Tải dữ liệu lần đầu cho ngày hôm nay
            LoadReport();
        }

        private void SetDateRangeAndReload(DateTime from, DateTime to)
        {
            dtpFrom.Value = from;
            dtpTo.Value = to;
            LoadReport();
        }

        private void BtnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadReport();
        }

        private void LoadReport()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                StatisticsReport report = _revenueService.GetStatistics(dtpFrom.Value, dtpTo.Value);
                UpdateKpis(report);
                UpdateRevenueDetails(report);
                UpdateTrafficDetails(report);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void UpdateKpis(StatisticsReport report)
        {
            lblTongDoanhThu.Text = report.TongDoanhThuVeLuot.ToString("N0") + " VNĐ";
            lblDoanhThuThang.Text = report.TongDoanhThuVeThang.ToString("N0") + " VNĐ";
            lblSoVeThangMoi.Text = report.SoVeThangMoi.ToString();
            lblXeTrongBai.Text = report.XeDangTrongBai.ToString();
        }

        private void UpdateRevenueDetails(StatisticsReport report)
        {
            // DataGridView giờ chỉ hiển thị chi tiết vé lượt
            dgvDoanhThu.DataSource = null;
            dgvDoanhThu.AutoGenerateColumns = false;
            if (!dgvDoanhThu.Columns.Contains("LoaiXe"))
            {
                dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Xe", DataPropertyName = "LoaiXe", Name = "LoaiXe" });
                dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Lượt Ra", DataPropertyName = "SoLuotRa", Name = "SoLuotRa" });
                dgvDoanhThu.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Doanh Thu", DataPropertyName = "DoanhThu", Name = "DoanhThu", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            }
            dgvDoanhThu.DataSource = report.ThongKeTheoLoaiXe;

            // Biểu đồ tròn sẽ so sánh tỷ trọng giữa 2 nguồn doanh thu chính
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            chartDoanhThu.Legends[0].Enabled = true;
            chartDoanhThu.Titles.Add("Tỷ Trọng Nguồn Doanh Thu");
            var series = chartDoanhThu.Series.Add("DoanhThu");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;

            // Thêm miếng bánh cho "Doanh thu Vé Lượt"
            if (report.TongDoanhThuVeLuot > 0)
            {
                DataPoint dpLuot = new DataPoint();
                dpLuot.SetValueY(report.TongDoanhThuVeLuot);
                dpLuot.LegendText = "Vé Lượt";
                dpLuot.Label = $"{report.TongDoanhThuVeLuot:N0}";
                series.Points.Add(dpLuot);
            }

            // Thêm miếng bánh cho "Doanh thu Vé Tháng"
            if (report.TongDoanhThuVeThang > 0)
            {
                DataPoint dpThang = new DataPoint();
                dpThang.SetValueY(report.TongDoanhThuVeThang);
                dpThang.LegendText = "Vé Tháng";
                dpThang.Label = $"{report.TongDoanhThuVeThang:N0}";
                series.Points.Add(dpThang);
            }
        }

        private void UpdateTrafficDetails(StatisticsReport report)
        {
            // Bảng và biểu đồ này giờ chỉ hiển thị thông tin của vé lượt
            dgvLuotXe.DataSource = null;
            dgvLuotXe.AutoGenerateColumns = false;
            if (!dgvLuotXe.Columns.Contains("LoaiXe"))
            {
                dgvLuotXe.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Xe", DataPropertyName = "LoaiXe", Name = "LoaiXe" });
                dgvLuotXe.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Lượt Vào", DataPropertyName = "SoLuotVao", Name = "SoLuotVao" });
                dgvLuotXe.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Lượt Ra", DataPropertyName = "SoLuotRa", Name = "SoLuotRa" });
            }
            dgvLuotXe.DataSource = report.ThongKeTheoLoaiXe;

            chartLuotXe.Series.Clear();
            chartLuotXe.Titles.Clear();
            chartLuotXe.Legends[0].Enabled = true;
            chartLuotXe.ChartAreas[0].AxisX.Interval = 1;
            chartLuotXe.Titles.Add("Thống Kê Lượt Gửi Xe (Vé Lượt)");

            var seriesIn = chartLuotXe.Series.Add("Lượt Vào");
            seriesIn.ChartType = SeriesChartType.Column;
            var seriesOut = chartLuotXe.Series.Add("Lượt Ra");
            seriesOut.ChartType = SeriesChartType.Column;

            foreach (var item in report.ThongKeTheoLoaiXe)
            {
                seriesIn.Points.AddXY(item.LoaiXe, item.SoLuotVao);
                seriesOut.Points.AddXY(item.LoaiXe, item.SoLuotRa);
            }
        }
    }
}
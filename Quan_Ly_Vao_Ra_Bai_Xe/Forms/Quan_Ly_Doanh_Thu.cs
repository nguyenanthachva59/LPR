using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using Quan_Ly_Vao_Ra_Bai_Xe.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Quan_Ly_Doanh_Thu : Form
    {
        private readonly RevenueService _revenueService;
        private readonly TransactionService _transactionService;

        // Giữ dữ liệu hiện tại để xuất CSV / tìm kiếm
        private List<Transaction> _currentTransactions = new();
        private DataTable _currentTable = new();

        private Dictionary<string, string> _gateDisplayNameMap = new Dictionary<string, string>();

        public Quan_Ly_Doanh_Thu()
        {
            InitializeComponent();

            // Khởi tạo services (repo đọc DB, path chỉ để tương thích)
            _transactionService = new TransactionService();   // dùng SQL trực tiếp
            _revenueService = new RevenueService(_transactionService);
        }

        // Đặt phương thức này ở đâu đó trong class Quan_Ly_Doanh_Thu
        private void LoadGateDisplayNames()
        {
            _gateDisplayNameMap.Clear();
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT GateName, DisplayName FROM Gates", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var gateName = reader["GateName"]?.ToString();
                    var displayName = reader["DisplayName"]?.ToString();

                    if (!string.IsNullOrEmpty(gateName) && !string.IsNullOrEmpty(displayName))
                    {
                        _gateDisplayNameMap[gateName] = displayName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi nghiêm trọng khi tải tên cổng:\n\n" + ex.ToString(),
                                "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // =================================================================
            // THÊM DÒNG MessageBox NÀY ĐỂ KIỂM TRA KẾT QUẢ
            // =================================================================
            MessageBox.Show($"Đã tải thành công {_gateDisplayNameMap.Count} tên cổng vào bộ nhớ.",
                            "Kiểm Tra Tải Cổng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Quan_Ly_Doanh_Thu_Load(object sender, EventArgs e)
        {
            LoadGateDisplayNames();
            // Bind event nút
            btnTaiNgay.Click += BtnTaiNgay_Click;
            btnTaiThang.Click += BtnTaiThang_Click;
            btnXuatCSV.Click += BtnXuatCSV_Click;
            btnTim.Click += BtnTim_Click;

            // Khởi tạo combobox tháng/năm
            cbThang.Items.Clear();
            for (int m = 1; m <= 12; m++) cbThang.Items.Add(m);
            cbThang.SelectedItem = DateTime.Now.Month;

            // Gợi ý năm từ dữ liệu (nếu không có, lấy ±2 năm)
            var all = _transactionService.GetAll();
            var years = all.Any() ? all.Select(t => t.exitTime.Year).Distinct().OrderBy(y => y).ToList()
                                  : new List<int> { DateTime.Now.Year - 1, DateTime.Now.Year, DateTime.Now.Year + 1 };
            cbNam.Items.Clear();
            foreach (var y in years) cbNam.Items.Add(y);
            if (cbNam.Items.Count > 0) cbNam.SelectedItem = DateTime.Now.Year;

            dtpNgay.Value = DateTime.Now.Date;

            // Tải mặc định: theo ngày hôm nay
            LoadTheoNgay();
        }

        private void BtnTaiNgay_Click(object sender, EventArgs e) => LoadTheoNgay();
        private void BtnTaiThang_Click(object sender, EventArgs e) => LoadTheoThang();

        private void LoadTheoNgay()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var date = dtpNgay.Value.Date;
                _currentTransactions = _transactionService.GetByDate(date);

                // Bảng chi tiết
                _currentTable = ToTable(_currentTransactions);
                dgvNgay.DataSource = _currentTable;

                // Tổng
                var total = _revenueService.TotalOfDate(date);
                lblTongNgay.Text = $"Tổng doanh thu {date:dd/MM/yyyy}: {total:N0} đ (lượt: {_currentTransactions.Count})";

                // Biểu đồ theo giờ (nếu có chart)
                if (TryGetChart("chartNgay", out Chart chart))
                {
                    var data = _revenueService.ByHour(date);
                    BindChart(chart, data, "Giờ", d => d.Time.ToString("HH:mm"));
                }

                lblTrangThai.Text = "Đã tải doanh thu theo ngày.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu theo ngày từ CSDL: " + ex.Message);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void LoadTheoThang()
        {
            if (cbNam.SelectedItem == null || cbThang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Năm và Tháng.");
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                int year = (int)cbNam.SelectedItem;
                int month = (int)cbThang.SelectedItem;
                _currentTransactions = _transactionService.GetByMonth(year, month);

                _currentTable = ToTable(_currentTransactions);
                dgvThang.DataSource = _currentTable;

                var total = _revenueService.TotalOfMonth(year, month);
                lblTongThang.Text = $"Tổng doanh thu tháng {month}/{year}: {total:N0} đ (lượt: {_currentTransactions.Count})";

                if (TryGetChart("chartThang", out Chart chart))
                {
                    var data = _revenueService.ByDay(year, month);
                    BindChart(chart, data, "Ngày", d => d.Time.ToString("dd/MM"));
                }

                lblTrangThai.Text = "Đã tải doanh thu theo tháng.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu theo tháng từ CSDL: " + ex.Message);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void BtnXuatCSV_Click(object sender, EventArgs e)
        {
            if (_currentTable == null || _currentTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.");
                return;
            }

            using (var sfd = new SaveFileDialog()
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"doanhthu_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportDataTableToCsv(_currentTable, sfd.FileName);
                        MessageBox.Show("Xuất CSV thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất CSV: " + ex.Message);
                    }
                }
            }
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            var kw = txtTim.Text;
            var filtered = _revenueService.Search(_currentTransactions, kw);
            var table = ToTable(filtered);
            // Xác định đang ở tab nào để bind
            if (tabControl1.SelectedTab == tabNgay) dgvNgay.DataSource = table;
            else dgvThang.DataSource = table;

            lblTrangThai.Text = $"Đã lọc: {filtered.Count}/{_currentTransactions.Count} bản ghi.";
        }

        // Helpers
        private DataTable ToTable(List<Transaction> items)
        {
            var dt = new DataTable();
            dt.Columns.Add("Mã vé");
            dt.Columns.Add("Biển số");
            dt.Columns.Add("Loại thẻ");
            dt.Columns.Add("Vào lúc");
            dt.Columns.Add("Ra lúc");
            dt.Columns.Add("Cổng vào");
            dt.Columns.Add("Cổng ra");
            dt.Columns.Add("Phí", typeof(decimal));

            foreach (var t in items.OrderBy(i => i.exitTime))
            {
                // Lấy tên hiển thị, nếu không có thì dùng tên gốc
                string gateInDisplay = _gateDisplayNameMap.GetValueOrDefault(t.gateIn, t.gateIn);
                string gateOutDisplay = _gateDisplayNameMap.GetValueOrDefault(t.gateOut, t.gateOut);

                dt.Rows.Add(
                    t.id,
                    t.plate,
                    (t.cardType?.ToLowerInvariant()) switch { "hourly" => "Lượt", "monthly" => "Vé tháng", _ => t.cardType },
                    t.entryTime.ToString("dd/MM/yyyy HH:mm"),
                    t.exitTime.ToString("dd/MM/yyyy HH:mm"),
                    gateInDisplay,  // <-- SỬA Ở ĐÂY
                    gateOutDisplay, // <-- VÀ Ở ĐÂY
                    t.fee
                );
            }
            return dt;
        }
        private void ExportDataTableToCsv(DataTable dt, string filePath)
        {
            using (var sw = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // Header
                var headers = dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName));
                sw.WriteLine(string.Join(",", headers));
                // Rows
                foreach (DataRow row in dt.Rows)
                {
                    var cells = row.ItemArray.Select(v => EscapeCsv(v?.ToString() ?? ""));
                    sw.WriteLine(string.Join(",", cells));
                }
            }
        }

        private string EscapeCsv(string input)
        {
            if (input.Contains("\"") || input.Contains(",") || input.Contains("\n"))
            {
                return "\"" + input.Replace("\"", "\"\"") + "\"";
            }
            return input;
        }

        private bool TryGetChart(string name, out Chart chart)
        {
            chart = this.Controls.Find(name, true).FirstOrDefault() as Chart;
            return chart != null;
        }

        private void BindChart(Chart chart, List<RevenueRecord> data, string xTitle, Func<RevenueRecord, string> xSelector)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Titles.Clear();

            var area = new ChartArea("area");
            area.AxisX.Title = xTitle;
            area.AxisY.Title = "Doanh thu (đ)";
            chart.ChartAreas.Add(area);

            var series = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column
            };

            foreach (var item in data)
            {
                series.Points.AddXY(xSelector(item), (double)item.Total);
            }

            chart.Series.Add(series);
            chart.Titles.Add("Biểu đồ doanh thu");
        }
    }
}

using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Nhat_Ky_He_Thong : Form
    {
        private BindingList<EventLog> _current = new();
        public Nhat_Ky_He_Thong()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            WireEvents();
            InitDefaults();
            InitGrid();
            this.Shown += (s, e) => Reload();
        }
        private void WireEvents()
        {
            // Gắn sự kiện cho các control
            btnLoad.Click += (s, e) => Reload();
            btnClearFilter.Click += (s, e) =>
            {
                InitDefaults(); // Reset các bộ lọc
                Reload();
            };
            btnExport.Click += (s, e) => ExportToCsv();

            // Tìm kiếm khi nhấn Enter
            tbtimkiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { Reload(); e.Handled = e.SuppressKeyPress = true; }
            };

            // Tự động tải lại khi thay đổi bộ lọc
            dateTimePicker1.ValueChanged += (s, e) => Reload();
            dateTimePicker2.ValueChanged += (s, e) => Reload();
            cbblog.SelectedIndexChanged += (s, e) => Reload();
            cbbhuong.SelectedIndexChanged += (s, e) => Reload();
            cbbloaive.SelectedIndexChanged += (s, e) => Reload();
            cbbloaixe.SelectedIndexChanged += (s, e) => Reload();
            chkOnlyAlert.CheckedChanged += (s, e) => Reload();

            // Hiển thị ảnh khi chọn dòng
            dgvlog.SelectionChanged += (s, e) => ShowSelectedImage();
        }
        private void InitDefaults()
        {
            // Reset các giá trị mặc định cho bộ lọc
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;

            cbblog.Items.Clear();
            cbblog.Items.AddRange(new object[] { "All", "EVENT", "ALERT" });
            cbblog.SelectedIndex = 0;

            cbbhuong.Items.Clear();
            cbbhuong.Items.AddRange(new object[] { "All", "IN", "OUT" });
            cbbhuong.SelectedIndex = 0;

            cbbloaive.Items.Clear();
            cbbloaive.Items.AddRange(new object[] { "All", "monthly", "hourly", "free", "unknown" });
            cbbloaive.SelectedIndex = 0;

            tbtimkiem.Clear();
            chkOnlyAlert.Checked = false;

            LoadVehicleTypesFilter();
        }
        private void LoadVehicleTypesFilter()
        {
            cbbloaixe.Items.Clear();
            cbbloaixe.Items.Add("All");
            try
            {
                using (var conn = SqlHelper.GetOpenConnection())
                using (var cmd = new SqlCommand("SELECT TypeName FROM VehicleTypes ORDER BY TypeName", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cbbloaixe.Items.Add(reader["TypeName"].ToString());
                    }
                }
            }
            catch { }
            cbbloaixe.SelectedIndex = 0;
        }
        private void InitGrid()
        {
            dgvlog.AutoGenerateColumns = false;
            dgvlog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvlog.MultiSelect = false;
            dgvlog.ReadOnly = true;
            dgvlog.AllowUserToAddRows = false;
            dgvlog.RowHeadersVisible = false;

            // === THÊM 3 DÒNG SAU VÀO ĐÂY ===
            // 1. Tự động co giãn các cột để lấp đầy toàn bộ chiều ngang của lưới
            dgvlog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 2. Không cho phép người dùng kéo để thay đổi kích thước cột
            dgvlog.AllowUserToResizeColumns = false;

            // 3. Không cho phép người dùng kéo để thay đổi kích thước hàng
            dgvlog.AllowUserToResizeRows = false;
            // ================================

            // Các dòng code còn lại giữ nguyên
            tg.DataPropertyName = nameof(EventLog.Ts);
            loai.DataPropertyName = nameof(EventLog.Type);
            sukien.DataPropertyName = nameof(EventLog.Direction);
            bienso.DataPropertyName = nameof(EventLog.Plate);
            ve.DataPropertyName = nameof(EventLog.TicketType);
            loaixe.DataPropertyName = nameof(EventLog.VehicleTypeName);
            nhanvien.DataPropertyName = nameof(EventLog.EmployeeName);
            phien.DataPropertyName = nameof(EventLog.SessionId);
            phi.DataPropertyName = nameof(EventLog.Fee);

            tg.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            phi.DefaultCellStyle.Format = "N0";

            dgvlog.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvlog.Columns[e.ColumnIndex].Name == "alert")
                {
                    if (dgvlog.Rows[e.RowIndex].DataBoundItem is EventLog ev)
                    {
                        bool isAlert = ev.Type == LogType.ALERT || (ev.Anomalies != null && ev.Anomalies.Any());
                        e.Value = isAlert
                            ? (ev.Anomalies != null && ev.Anomalies.Any() ? string.Join(", ", ev.Anomalies) : "ALERT")
                            : "";
                        e.FormattingApplied = true;
                    }
                }
            };
            dgvlog.DataSource = _current;
        }

        // ===== Nạp dữ liệu theo bộ lọc =====
        private void Reload()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                var from = dateTimePicker1.Value.Date;
                var to = dateTimePicker2.Value.Date.AddDays(1).AddTicks(-1);

                if (to < from)
                {
                    return; // Không làm gì nếu ngày không hợp lệ, vì sẽ bị gọi liên tục
                }

                var events = ReadEventLogs(from, to);
                var filtered = ApplyFilters(events);

                _current.Clear();
                foreach (var item in filtered)
                {
                    _current.Add(item);
                }

                ColorizeRows();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Lỗi nạp nhật ký: " + ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
        private IEnumerable<EventLog> ReadEventLogs(DateTime from, DateTime to)
        {
            try
            {
                return EventLogRepo.ReadRange(from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc EventLogs từ CSDL: " + ex.Message,
                                "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Enumerable.Empty<EventLog>();
            }
        }

        private IEnumerable<EventLog> ApplyFilters(IEnumerable<EventLog> src)
        {
            string kind = cbblog.SelectedItem?.ToString() ?? "All";
            if (kind == "EVENT") src = src.Where(x => x.Type == LogType.EVENT);
            if (kind == "ALERT") src = src.Where(x => x.Type == LogType.ALERT);

            string dir = cbbhuong.SelectedItem?.ToString() ?? "All";
            if (dir == "IN") src = src.Where(x => x.Direction == Direction.IN);
            if (dir == "OUT") src = src.Where(x => x.Direction == Direction.OUT);

            string ticket = cbbloaive.SelectedItem?.ToString() ?? "All";
            if (ticket != "All" && Enum.TryParse<TicketType>(ticket, true, out var ttype))
                src = src.Where(x => x.TicketType == ttype);

            string vtype = cbbloaixe.SelectedItem?.ToString() ?? "All";
            if (vtype != "All")
            {
                src = src.Where(x => string.Equals(x.VehicleTypeName, vtype, StringComparison.OrdinalIgnoreCase));
            }

            if (chkOnlyAlert.Checked)
                src = src.Where(x => x.Type == LogType.ALERT || (x.Anomalies != null && x.Anomalies.Count > 0));

            var q = (tbtimkiem.Text ?? "").Trim();
            if (!string.IsNullOrEmpty(q))
            {
                string qLower = q.ToLowerInvariant();
                src = src.Where(x =>
                    (x.Plate ?? "").ToLowerInvariant().Contains(qLower) ||
                    (x.PlateRead ?? "").ToLowerInvariant().Contains(qLower) ||
                    (x.SessionId ?? "").ToLowerInvariant().Contains(qLower) ||
                    (x.EmployeeName ?? "").ToLowerInvariant().Contains(qLower)
                );
            }
            return src;
        }
        private void ColorizeRows()
        {
            foreach (DataGridViewRow row in dgvlog.Rows)
            {
                if (row.DataBoundItem is EventLog e)
                {
                    if (e.Type == LogType.ALERT || (e.Anomalies != null && e.Anomalies.Count > 0))
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
                    else
                        row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }
        private void ShowSelectedImage()
        {
            if (dgvlog.CurrentRow?.DataBoundItem is not EventLog e) return;

            string img = e?.Image?.Thumb ?? e?.Image?.Path;
            string abs = LogService.ToAbsolute(img);

            try
            {
                ptbanh.Image?.Dispose();
                if (!string.IsNullOrEmpty(abs) && File.Exists(abs))
                {
                    using var tmp = Image.FromFile(abs);
                    ptbanh.Image = new Bitmap(tmp);
                    ptbanh.SizeMode = PictureBoxSizeMode.Zoom;
                    ptbanh.BorderStyle = BorderStyle.FixedSingle;
                }
                else
                {
                    ptbanh.Image = null;
                }
            }
            catch
            {
                ptbanh.Image = null;
            }
        }
        private void ExportToCsv()
        {
            if (dgvlog.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = $"NhatKyHeThong_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var sb = new StringBuilder();
                        // Thêm header
                        var headers = dgvlog.Columns.Cast<DataGridViewColumn>();
                        sb.AppendLine(string.Join(",", headers.Select(column => $"\"{column.HeaderText}\"").ToArray()));

                        // Thêm các dòng
                        foreach (DataGridViewRow row in dgvlog.Rows)
                        {
                            var cells = row.Cells.Cast<DataGridViewCell>();
                            var cellValues = cells.Select(cell =>
                            {
                                string value = (cell.FormattedValue ?? "").ToString();
                                // Escape quotes
                                if (value.Contains("\""))
                                    value = value.Replace("\"", "\"\"");
                                return $"\"{value}\"";
                            });
                            sb.AppendLine(string.Join(",", cellValues));
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show("Xuất dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}

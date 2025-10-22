// File: Forms/Quan_Ly_Ve_Thang.cs (THAY THẾ TOÀN BỘ)
using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Quan_Ly_Ve_Thang : Form
    {
        // SỬA: Dùng BindingList trực tiếp làm nguồn dữ liệu
        private BindingList<MonthlyTicket> _items = new();
        private readonly BindingSource _bs;

        public Quan_Ly_Ve_Thang()
        {
            InitializeComponent();

            // SỬA: Thiết lập BindingSource để hỗ trợ lọc
            _bs = new BindingSource();
            _bs.DataSource = _items;
            dgvquanlyvethang.DataSource = _bs;

            // THÊM: Các phương thức khởi tạo mới
            SetupDataGridView();
            WireEvents();
            InitVehicleTypes();
        }

        private void SetupDataGridView()
        {
            dgvquanlyvethang.AutoGenerateColumns = false;
            dgvquanlyvethang.Columns.Clear();

            // Thêm các cột với DataPropertyName tương ứng
            dgvquanlyvethang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Biển số", DataPropertyName = "BienSo", Name = "colBienSo" });
            dgvquanlyvethang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Chủ xe", DataPropertyName = "ChuXe", Name = "colChuXe" });
            dgvquanlyvethang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại xe", DataPropertyName = "VehicleTypeName", Name = "colLoaiXe" });
            dgvquanlyvethang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày bắt đầu", DataPropertyName = "StartDate", Name = "colStartDate", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            dgvquanlyvethang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày kết thúc", DataPropertyName = "EndDate", Name = "colEndDate", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });

            // Tự động co giãn để lấp đầy
            dgvquanlyvethang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void WireEvents()
        {
            this.Load += Quan_Ly_Ve_Thang_Load;

            btnthem.Click += Btnthem_Click;
            btnsua.Click += Btnsua_Click;
            btnxoa.Click += Btnxoa_Click;
            btnClear.Click += (s, e) => ClearInputs();

            // THÊM: Sự kiện cho chức năng tìm kiếm
            btnSearch.Click += (s, e) => ApplySearchFilter();
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { ApplySearchFilter(); e.SuppressKeyPress = true; } };

            dgvquanlyvethang.SelectionChanged += Dgvquanlyvethang_SelectionChanged;
            tbcccd.KeyPress += (s, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        }

        private void InitVehicleTypes()
        {
            try
            {
                cbbloaixe.DataSource = null;
                cbbloaixe.Items.Clear();
                cbbloaixe.DropDownStyle = ComboBoxStyle.DropDownList;

                var vehicleTypes = new List<dynamic>();
                using (var conn = SqlHelper.GetOpenConnection())
                using (var cmd = new SqlCommand("SELECT VehicleTypeId, TypeName FROM VehicleTypes ORDER BY TypeName", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        vehicleTypes.Add(new
                        {
                            Id = (int)reader["VehicleTypeId"],
                            Name = (string)reader["TypeName"]
                        });
                    }
                }
                cbbloaixe.DataSource = vehicleTypes;
                cbbloaixe.DisplayMember = "Name";
                cbbloaixe.ValueMember = "Id";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải danh sách loại xe: " + ex.Message); }
        }

        private void Quan_Ly_Ve_Thang_Load(object sender, EventArgs e)
        {
            LoadData();
            ClearInputs();
        }

        private void LoadData()
        {
            try
            {
                var list = MonthlyTicketRepo.GetAllActive();
                _items.Clear();
                foreach (var item in list)
                {
                    _items.Add(item);
                }
                _bs.ResetBindings(false);
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi đọc dữ liệu vé tháng.\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgvquanlyvethang_SelectionChanged(object sender, EventArgs e)
        {
            // SỬA: Lấy item từ BindingSource để đảm bảo đúng đối tượng ngay cả khi đang lọc
            if (_bs.Current is MonthlyTicket item)
            {
                tbcccd.Text = item.CCCD;
                tbchuxe.Text = item.ChuXe;
                tbbienso.Text = item.BienSo;
                tbmauxe.Text = item.MauXe;
                cbbloaixe.SelectedValue = item.VehicleTypeId;
            }
            else
            {
                // Nếu không có dòng nào được chọn (ví dụ sau khi xóa), xóa các ô nhập
                ClearInputs();
            }
        }

        // ... Các hàm Btnthem_Click, Btnsua_Click, Btnxoa_Click, TryCollectAndValidate, GetMonthlyFeeForVehicleType giữ nguyên ...
        private void Btnthem_Click(object sender, EventArgs e)
        {
            if (!TryCollectAndValidate(out var data)) return;
            if (MonthlyTicketRepo.ExistsPlate(data.BienSo))
            {
                MessageBox.Show($"Biển số '{data.BienSo}' đã được đăng ký vé tháng.", "Trùng Biển Số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal fee = GetMonthlyFeeForVehicleType(data.VehicleTypeId);
            if (fee <= 0)
            {
                MessageBox.Show("Chưa có cấu hình giá vé tháng cho loại xe này.", "Thiếu Cấu Hình", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime today = DateTime.Today;
                data.StartDate = today;
                int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
                data.EndDate = new DateTime(today.Year, today.Month, daysInMonth);

                var newId = MonthlyTicketRepo.Insert(data);
                data.MonthlyTicketId = newId;

                TransactionRepo.AddMonthlyTicketPayment(data.BienSo, data.VehicleTypeId, fee, newId);

                // THÊM: Lấy lại tên loại xe để hiển thị đúng trên lưới
                data.VehicleTypeName = cbbloaixe.Text;

                _items.Add(data);
                _bs.ResetBindings(false);

                // Di chuyển đến dòng mới thêm
                _bs.Position = _bs.List.IndexOf(data);

                MessageBox.Show($"Thêm vé tháng thành công cho xe {data.BienSo}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi thêm vé tháng.\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Btnsua_Click(object sender, EventArgs e)
        {
            if (_bs.Current is not MonthlyTicket current) { return; }
            if (!TryCollectAndValidate(out var data)) return;
            if (MonthlyTicketRepo.ExistsPlate(data.BienSo, excludeId: current.MonthlyTicketId))
            {
                MessageBox.Show($"Biển số '{data.BienSo}' đã được đăng ký vé tháng.", "Trùng Biển Số", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                current.CCCD = data.CCCD;
                current.ChuXe = data.ChuXe;
                current.BienSo = data.BienSo;
                current.MauXe = data.MauXe;
                current.VehicleTypeId = data.VehicleTypeId;
                current.VehicleTypeName = cbbloaixe.Text; // THÊM: Cập nhật tên loại xe

                MonthlyTicketRepo.Update(current);
                _bs.ResetCurrentItem(); // SỬA: Dùng ResetCurrentItem để cập nhật hiệu quả hơn
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi cập nhật vé tháng.\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Btnxoa_Click(object sender, EventArgs e)
        {
            if (_bs.Current is not MonthlyTicket current) { return; }
            var confirm = MessageBox.Show($"Bạn chắc muốn xoá vé của xe '{current.BienSo}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            try
            {
                MonthlyTicketRepo.Delete(current.MonthlyTicketId, soft: true);
                _items.Remove(current); // Xóa khỏi danh sách gốc
                _bs.ResetBindings(false); // Cập nhật lại toàn bộ
                ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi xoá vé tháng.\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private bool TryCollectAndValidate(out MonthlyTicket data)
        {
            data = null;
            string cccd = tbcccd.Text.Trim();
            string chuxe = tbchuxe.Text.Trim();
            string bienso = tbbienso.Text.Trim();
            string mauxe = tbmauxe.Text.Trim();

            if (cbbloaixe.SelectedValue == null) { MessageBox.Show("Vui lòng chọn loại xe."); return false; }
            int vehicleTypeId = (int)cbbloaixe.SelectedValue;

            if (string.IsNullOrWhiteSpace(cccd) || string.IsNullOrWhiteSpace(chuxe) || string.IsNullOrWhiteSpace(bienso))
            {
                MessageBox.Show("Vui lòng nhập đủ CCCD, Chủ xe, Biển số.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            data = new MonthlyTicket
            {
                CCCD = cccd,
                ChuXe = chuxe,
                BienSo = bienso,
                MauXe = mauxe,
                VehicleTypeId = vehicleTypeId,
                VehicleTypeName = cbbloaixe.Text // THÊM: Lấy luôn tên loại xe
            };
            return true;
        }

        private void ClearInputs()
        {
            tbcccd.Clear();
            tbchuxe.Clear();
            tbbienso.Clear();
            tbmauxe.Clear();
            if (cbbloaixe.Items.Count > 0) cbbloaixe.SelectedIndex = -1; // SỬA: -1 để xóa lựa chọn
            dgvquanlyvethang.ClearSelection();
            tbcccd.Focus(); // Đưa con trỏ về ô đầu tiên
        }

        private decimal GetMonthlyFeeForVehicleType(int vehicleTypeId)
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand("SELECT Price FROM MonthlyTicketFees WHERE VehicleTypeId = @VehicleTypeId AND IsActive = 1", conn);
                cmd.Parameters.AddWithValue("@VehicleTypeId", vehicleTypeId);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value) return Convert.ToDecimal(result);
            }
            catch { }
            return 0;
        }

        // THÊM: Phương thức lọc dữ liệu
        private void ApplySearchFilter()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                _bs.RemoveFilter();
            }
            else
            {
                // Sử dụng cú pháp của BindingSource Filter
                string filter = string.Format("BienSo LIKE '%{0}%' OR ChuXe LIKE '%{0}%'", keyword.Replace("'", "''"));
                _bs.Filter = filter;
            }
        }
    }
}
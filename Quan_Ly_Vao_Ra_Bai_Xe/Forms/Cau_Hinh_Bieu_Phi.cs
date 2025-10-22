// File: Forms/Cau_Hinh_Bieu_Phi.cs (ĐÃ SỬA)
using Newtonsoft.Json;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Cau_Hinh_Bieu_Phi : Form
    {
        private List<BieuPhi> bieuphiList = new List<BieuPhi>();
        private int? _selectedKhungId = null;

        public Cau_Hinh_Bieu_Phi()
        {
            InitializeComponent();
            this.Load += Cau_Hinh_Bieu_Phi_Load;
        }
        private void Cau_Hinh_Bieu_Phi_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "SlotId", Width = 60 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại xe", DataPropertyName = "VehicleTypeName", Width = 120 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Từ", DataPropertyName = "StartTime", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = @"hh\:mm" } });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đến", DataPropertyName = "EndTime", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = @"hh\:mm" } });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giá (VNĐ/giờ)", DataPropertyName = "PricePerHour", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });

            LoadVehicleTypesIntoComboBoxes();
            LoadMonthlyFeesFromDb();
            UpdateGrid();
            RefreshKhungGioGrid();
            ApplyMode();
        }

        private void LoadVehicleTypesIntoComboBoxes()
        {
            try
            {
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

                cbbLoaiXe.DataSource = new List<dynamic>(vehicleTypes);
                cbbLoaiXe.DisplayMember = "Name";
                cbbLoaiXe.ValueMember = "Id";

                cbbloaixekg.DataSource = new List<dynamic>(vehicleTypes);
                cbbloaixekg.DisplayMember = "Name";
                cbbloaixekg.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách loại xe: " + ex.Message);
            }
        }

        #region === Cấu hình vé tháng (SQL) & CRUD ===

        public class BieuPhiThang
        {
            public int Id { get; set; }
            public int VehicleTypeId { get; set; }
            public string LoaiXeName { get; set; }
            public decimal Gia { get; set; }
        }

        private List<BieuPhiThang> bieuphiThangList = new List<BieuPhiThang>();

        private void LoadMonthlyFeesFromDb()
        {
            bieuphiThangList = new List<BieuPhiThang>();
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand(@"
                    SELECT f.FeeId AS Id, f.VehicleTypeId, vt.TypeName AS LoaiXeName, f.Price AS Gia
                    FROM MonthlyTicketFees f
                    JOIN VehicleTypes vt ON f.VehicleTypeId = vt.VehicleTypeId
                    WHERE f.IsActive = 1 ORDER BY vt.TypeName;", conn);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    bieuphiThangList.Add(new BieuPhiThang
                    {
                        Id = rd.GetInt32(rd.GetOrdinal("Id")),
                        VehicleTypeId = rd.GetInt32(rd.GetOrdinal("VehicleTypeId")),
                        LoaiXeName = rd["LoaiXeName"]?.ToString(),
                        Gia = Convert.ToDecimal(rd["Gia"])
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải cấu hình giá vé tháng từ CSDL.\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddMonthlyFee(BieuPhiThang item)
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand("INSERT INTO MonthlyTicketFees (VehicleTypeId, Price) VALUES (@VehicleTypeId, @Gia);", conn);
                cmd.Parameters.AddWithValue("@VehicleTypeId", item.VehicleTypeId);
                cmd.Parameters.AddWithValue("@Gia", item.Gia);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show($"Loại xe '{item.LoaiXeName}' đã có trong cấu hình.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm giá vé tháng vào CSDL.\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateMonthlyFee(BieuPhiThang item)
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand("UPDATE MonthlyTicketFees SET VehicleTypeId=@VehicleTypeId, Price=@Gia, UpdatedAt=SYSUTCDATETIME() WHERE FeeId=@Id;", conn);
                cmd.Parameters.AddWithValue("@VehicleTypeId", item.VehicleTypeId);
                cmd.Parameters.AddWithValue("@Gia", item.Gia);
                cmd.Parameters.AddWithValue("@Id", item.Id);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show($"Loại xe '{item.LoaiXeName}' đã có trong cấu hình.", "Lỗi trùng lặp", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật giá vé tháng trong CSDL.\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteMonthlyFee(int id)
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand("UPDATE MonthlyTicketFees SET IsActive=0, UpdatedAt=SYSUTCDATETIME() WHERE FeeId=@Id;", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xoá giá vé tháng trong CSDL.\n" + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateGrid()
        {
            if (dgvBieuPhi.Columns.Contains("ThoiGian"))
            {
                dgvBieuPhi.Columns.Remove("ThoiGian");
            }
            dgvBieuPhi.DataSource = null;
            dgvBieuPhi.DataSource = bieuphiThangList;
        }

        private void ClearInput()
        {
            cbbLoaiXe.SelectedIndex = -1;
            numGia.Value = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!radioButton2.Checked) return;
            if (cbbLoaiXe.SelectedValue == null || numGia.Value <= 0)
            {
                MessageBox.Show("Vui lòng chọn loại xe và nhập giá hợp lệ (lớn hơn 0).", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var newItem = new BieuPhiThang
            {
                VehicleTypeId = (int)cbbLoaiXe.SelectedValue,
                LoaiXeName = cbbLoaiXe.Text, // Lấy tên để hiển thị lỗi nếu có
                Gia = numGia.Value
            };
            AddMonthlyFee(newItem);
            LoadMonthlyFeesFromDb();
            UpdateGrid();
            ClearInput();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!radioButton2.Checked) return;

            // FIX: Thêm thông báo lỗi
            if (dgvBieuPhi.CurrentRow?.DataBoundItem is not BieuPhiThang item)
            {
                MessageBox.Show("Vui lòng chọn một cấu hình vé tháng để sửa.", "Chưa chọn mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbbLoaiXe.SelectedValue == null || numGia.Value <= 0)
            {
                MessageBox.Show("Vui lòng chọn loại xe và nhập giá hợp lệ (lớn hơn 0).", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.VehicleTypeId = (int)cbbLoaiXe.SelectedValue;
            item.LoaiXeName = cbbLoaiXe.Text;
            item.Gia = numGia.Value;
            UpdateMonthlyFee(item);
            LoadMonthlyFeesFromDb();
            UpdateGrid();
            ClearInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!radioButton2.Checked) { MessageBox.Show("Vui lòng chuyển sang chế độ 'Cấu hình vé tháng'."); return; }
            if (dgvBieuPhi.CurrentRow?.DataBoundItem is not BieuPhiThang item)
            {
                MessageBox.Show("Chọn một dòng để xóa!", "Chưa chọn mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show($"Bạn chắc chắn xoá cấu hình giá cho '{item.LoaiXeName}'?", "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
            DeleteMonthlyFee(item.Id);
            LoadMonthlyFeesFromDb();
            UpdateGrid();
            ClearInput();
        }

        private void DgvBieuPhi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBieuPhi.Rows[e.RowIndex].DataBoundItem is BieuPhiThang item)
            {
                cbbLoaiXe.SelectedValue = item.VehicleTypeId;
                numGia.Value = item.Gia;
            }
        }
        #endregion

        #region === Khung giờ: bind + CRUD (SQL qua TimeSlotFeeService) ===
        private void RefreshKhungGioGrid()
        {
            var data = TimeSlotFeeService.GetAll();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = data;
            _selectedKhungId = null;
        }

        private void ClearKhungInputs()
        {
            cbbloaixekg.SelectedIndex = -1;
            numgiakg.Value = 0;
            dtpfrom.Value = DateTime.Today.AddHours(6);
            dtpto.Value = DateTime.Today.AddHours(12);
            _selectedKhungId = null;
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is FeeTimeSlotRow item)
            {
                _selectedKhungId = item.SlotId;
                cbbloaixekg.SelectedValue = item.VehicleTypeId;
                numgiakg.Value = item.PricePerHour;
                dtpfrom.Value = DateTime.Today + item.StartTime;
                dtpto.Value = DateTime.Today + item.EndTime;
            }
        }

        private void Btnthemkg_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked) return;
            if (cbbloaixekg.SelectedValue == null || numgiakg.Value <= 0)
            {
                MessageBox.Show("Vui lòng chọn loại xe và nhập giá hợp lệ (lớn hơn 0).", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int vehicleTypeId = (int)cbbloaixekg.SelectedValue;
            var gia = numgiakg.Value;
            var start = dtpfrom.Value.TimeOfDay;
            var end = dtpto.Value.TimeOfDay;

            if (TimeSlotFeeService.IsOverlapped(vehicleTypeId, start, end))
            {
                MessageBox.Show("Khung giờ bạn nhập bị trùng lặp với một khung giờ khác đã tồn tại cho cùng loại xe.", "Trùng lặp khung giờ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TimeSlotFeeService.Add(new FeeTimeSlotRow
            {
                VehicleTypeId = vehicleTypeId,
                StartTime = start,
                EndTime = end,
                PricePerHour = gia
            });
            RefreshKhungGioGrid();
            ClearKhungInputs();
        }

        private void Btnsuakg_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked) return;

            // FIX: Thêm các thông báo lỗi chi tiết
            if (_selectedKhungId == null)
            {
                MessageBox.Show("Vui lòng chọn một khung giờ để sửa.", "Chưa chọn mục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbbloaixekg.SelectedValue == null || numgiakg.Value <= 0)
            {
                MessageBox.Show("Vui lòng chọn loại xe và nhập giá hợp lệ (lớn hơn 0).", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int vehicleTypeId = (int)cbbloaixekg.SelectedValue;
            var gia = numgiakg.Value;
            var start = dtpfrom.Value.TimeOfDay;
            var end = dtpto.Value.TimeOfDay;

            if (TimeSlotFeeService.IsOverlapped(vehicleTypeId, start, end, _selectedKhungId))
            {
                MessageBox.Show("Khung giờ bạn nhập bị trùng lặp với một khung giờ khác đã tồn tại cho cùng loại xe.", "Trùng lặp khung giờ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TimeSlotFeeService.Update(new FeeTimeSlotRow
            {
                SlotId = _selectedKhungId.Value,
                VehicleTypeId = vehicleTypeId,
                StartTime = start,
                EndTime = end,
                PricePerHour = gia
            });
            RefreshKhungGioGrid();
            ClearKhungInputs();
        }

        private void Btnxoakg_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked) { MessageBox.Show("Vui lòng chuyển sang chế độ 'khung giờ' để thực hiện."); return; }
            if (_selectedKhungId == null) { MessageBox.Show("Chọn một khung giờ để xoá!", "Chưa chọn mục", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var confirm = MessageBox.Show($"Bạn chắc chắn xoá khung giờ có Id={_selectedKhungId.Value}?",
                    "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            TimeSlotFeeService.Delete(_selectedKhungId.Value, softDelete: true);
            RefreshKhungGioGrid();
            ClearKhungInputs();
        }
        #endregion

        #region === Chuyển chế độ UI ===
        private void RadioChanged(object sender, EventArgs e) => ApplyMode();

        private void ApplyMode()
        {
            bool useKhung = radioButton1.Checked;
            panelbieuphitheokhunggio.Enabled = useKhung;
            panelbieuphitheokhunggio.Visible = useKhung;

            panelbieuphitheogio.Enabled = !useKhung;
            panelbieuphitheogio.Visible = !useKhung;
        }
        #endregion
    }
}
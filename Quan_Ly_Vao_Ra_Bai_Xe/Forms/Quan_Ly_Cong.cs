using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using static Quan_Ly_Vao_Ra_Bai_Xe.Forms.Dang_Nhap;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Quan_Ly_Cong : Form
    {
        private DataTable _gatesTable;
        private BindingSource _bindingSource;
        private AppConfig _currentAppConfig;

        public Quan_Ly_Cong()
        {
            InitializeComponent();
            LoadCurrentConfig();
            SetupControls();
            LoadData();
            WireEvents();
        }

        private void SetupControls()
        {
            cbbHuong.Items.Clear();
            cbbHuong.Items.AddRange(new object[] { "Vào", "Ra" });
            cbbHuong.SelectedIndex = 0;

            // #-- THÊM --# : Tải danh sách loại xe từ DB
            LoadVehicleTypesIntoComboBox();

            txtMaCong.ReadOnly = true;
            txtTenHienThi.ReadOnly = true;
        }

        private void LoadVehicleTypesIntoComboBox()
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
                cbbLoaiXe.DataSource = vehicleTypes;
                cbbLoaiXe.DisplayMember = "Name";
                cbbLoaiXe.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách loại xe: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                // #-- SỬA LỖI --# : Dùng JOIN để lấy TypeName thay vì cột cũ
                var selectCommand = new SqlCommand(@"
                    SELECT g.GateId, g.GateName, g.DisplayName, 
                           vt.TypeName AS DefaultVehicleTypeName, g.DefaultVehicleTypeId, g.IsActive
                    FROM Gates g
                    LEFT JOIN VehicleTypes vt ON g.DefaultVehicleTypeId = vt.VehicleTypeId
                    ORDER BY g.GateId", conn);
                var _dataAdapter = new SqlDataAdapter(selectCommand);

                _gatesTable = new DataTable();
                _dataAdapter.Fill(_gatesTable);

                _bindingSource = new BindingSource { DataSource = _gatesTable };
                dgvGates.DataSource = _bindingSource;

                // Cấu hình hiển thị cột
                if (dgvGates.Columns["GateId"] != null) dgvGates.Columns["GateId"].Visible = false;
                if (dgvGates.Columns["DefaultVehicleTypeId"] != null) dgvGates.Columns["DefaultVehicleTypeId"].Visible = false;
                if (dgvGates.Columns["GateName"] != null) dgvGates.Columns["GateName"].HeaderText = "Mã Cổng";
                if (dgvGates.Columns["DisplayName"] != null) dgvGates.Columns["DisplayName"].HeaderText = "Tên Hiển Thị";
                if (dgvGates.Columns["DefaultVehicleTypeName"] != null) dgvGates.Columns["DefaultVehicleTypeName"].HeaderText = "Loại Xe Mặc Định";
                if (dgvGates.Columns["IsActive"] != null) dgvGates.Columns["IsActive"].HeaderText = "Hoạt Động";

                if (!dgvGates.Columns.Contains("StatusColumn"))
                {
                    var statusColumn = new DataGridViewTextBoxColumn { Name = "StatusColumn", HeaderText = "Trạng Thái", ReadOnly = true };
                    dgvGates.Columns.Add(statusColumn);
                }

                dgvGates.ClearSelection();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu cổng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadCurrentConfig()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            if (!File.Exists(configPath))
            {
                _currentAppConfig = new AppConfig();
                return;
            }
            try
            {
                string json = File.ReadAllText(configPath);
                _currentAppConfig = JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
            }
            catch { _currentAppConfig = new AppConfig(); }
        }

        private void UpdateStatusColumn()
        {
            foreach (DataGridViewRow row in dgvGates.Rows)
            {
                if (row.DataBoundItem is DataRowView rowView)
                {
                    string gateName = rowView["GateName"].ToString();
                    if (gateName == _currentAppConfig.GateInName || gateName == _currentAppConfig.GateOutName)
                    {
                        row.Cells["StatusColumn"].Value = "Đang sử dụng";
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                    }
                    else
                    {
                        row.Cells["StatusColumn"].Value = "";
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    }
                }
            }
        }

        private void WireEvents()
        {
            dgvGates.SelectionChanged += (s, e) => DisplayCurrentRow();
            dgvGates.DataBindingComplete += DgvGates_DataBindingComplete;
            cbbHuong.SelectedIndexChanged += (s, e) => GenerateNames();
            cbbLoaiXe.SelectedIndexChanged += (s, e) => GenerateNames();
            numSoCong.ValueChanged += (s, e) => GenerateNames();
            btnAdd.Click += BtnAdd_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        // === HÀM SỰ KIỆN MỚI ===
        private void DgvGates_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            UpdateStatusColumn();
        }

        // Các hàm khác giữ nguyên...
        #region Các hàm không đổi
        private void DisplayCurrentRow()
        {
            if (dgvGates.SelectedRows.Count == 0 || dgvGates.SelectedRows[0].DataBoundItem is not DataRowView rowView)
            {
                ClearInputs();
                return;
            }
            var row = rowView.Row;
            string gateName = row["GateName"]?.ToString() ?? "";

            // #-- SỬA --# : Lấy ID để chọn ComboBox
            if (row["DefaultVehicleTypeId"] != DBNull.Value)
            {
                cbbLoaiXe.SelectedValue = row["DefaultVehicleTypeId"];
            }

            var parts = gateName.Split('_');
            if (parts.Length == 4)
            {
                cbbHuong.SelectedItem = parts[1] == "vao" ? "Vào" : "Ra";
                if (int.TryParse(parts[3], out int num))
                {
                    numSoCong.Value = num;
                }
            }

            chkHoatDong.Checked = Convert.ToBoolean(row["IsActive"]);
        }

        private void ClearInputs()
        {
            dgvGates.ClearSelection();
            if (cbbHuong.Items.Count > 0) cbbHuong.SelectedIndex = 0;
            if (cbbLoaiXe.Items.Count > 0) cbbLoaiXe.SelectedIndex = 0;
            numSoCong.Value = 1;
            chkHoatDong.Checked = true;
            GenerateNames();
        }

        private void GenerateNames()
        {
            if (cbbHuong.SelectedItem == null || cbbLoaiXe.SelectedValue == null) return;
            string huong = cbbHuong.SelectedItem.ToString();
            string loaiXeText = cbbLoaiXe.Text;
            decimal soCong = numSoCong.Value;
            string loaiXeCode = RemoveDiacritics(loaiXeText).ToLower().Replace(" ", "");
            string huongCode = huong == "Vào" ? "vao" : "ra";
            txtMaCong.Text = $"Cong_{huongCode}_{loaiXeCode}_{soCong}";
            txtTenHienThi.Text = $"Cổng {huong} {loaiXeText} {soCong}";
        }

        // File: Forms/Quan_Ly_Cong.cs
        // THAY THẾ TOÀN BỘ HÀM NÀY

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cbbLoaiXe.SelectedValue == null) { MessageBox.Show("Vui lòng chọn loại xe."); return; }

            string gateName1 = txtMaCong.Text;
            string displayName1 = txtTenHienThi.Text;
            int vehicleTypeId = (int)cbbLoaiXe.SelectedValue;
            bool isActive = chkHoatDong.Checked;
            string huong1 = cbbHuong.SelectedItem.ToString();
            decimal soCong = numSoCong.Value;

            if (_gatesTable.AsEnumerable().Any(row => row.Field<string>("GateName") == gateName1))
            {
                MessageBox.Show($"Mã cổng '{gateName1}' đã tồn tại. Vui lòng chọn số cổng khác.", "Trùng Mã Cổng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string oppositeHuong = (huong1 == "Vào") ? "Ra" : "Vào";
            var result = MessageBox.Show($"Bạn có muốn tạo luôn cổng '{oppositeHuong}' tương ứng không?",
                                         "Tạo Cổng Tương Ứng",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            bool createOpposite = (result == DialogResult.Yes);

            using (var conn = SqlHelper.GetOpenConnection())
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    InsertGate(gateName1, displayName1, vehicleTypeId, isActive, transaction);

                    if (createOpposite)
                    {
                        // #-- SỬA LỖI --# : Bắt đầu sửa từ đây
                        // 1. Lấy TÊN loại xe, không phải ID
                        string loaiXeText = cbbLoaiXe.Text;

                        // 2. Tạo mã loại xe từ TÊN (giống hệt hàm GenerateNames)
                        string loaiXeCode = RemoveDiacritics(loaiXeText).ToLower().Replace(" ", "");

                        // 3. Lấy mã hướng
                        string huongCode2 = oppositeHuong == "Vào" ? "vao" : "ra";

                        // 4. Tạo ra tên và tên hiển thị chính xác
                        string gateName2 = $"Cong_{huongCode2}_{loaiXeCode}_{soCong}";
                        string displayName2 = $"Cổng {oppositeHuong} {loaiXeText} {soCong}";
                        // #-- KẾT THÚC SỬA LỖI --#

                        if (_gatesTable.AsEnumerable().Any(row => row.Field<string>("GateName") == gateName2))
                        {
                            MessageBox.Show($"Đã tạo cổng chính '{gateName1}'.\nCổng tương ứng '{gateName2}' đã tồn tại nên được bỏ qua.",
                                            "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Truyền vehicleTypeId (vẫn là số) vào DB
                            InsertGate(gateName2, displayName2, vehicleTypeId, isActive, transaction);
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Thao tác thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi thêm cổng mới: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            LoadData();
        }

        private void InsertGate(string gateName, string displayName, int vehicleTypeId, bool isActive, SqlTransaction transaction)
        {
            using (var cmd = new SqlCommand(
                @"INSERT INTO Gates(GateName, DisplayName, DefaultVehicleTypeId, IsActive)
                  VALUES(@GateName, @DisplayName, @TypeId, @Active)", transaction.Connection, transaction))
            {
                cmd.Parameters.AddWithValue("@GateName", gateName);
                cmd.Parameters.AddWithValue("@DisplayName", displayName);
                cmd.Parameters.AddWithValue("@TypeId", vehicleTypeId);
                cmd.Parameters.AddWithValue("@Active", isActive);
                cmd.ExecuteNonQuery();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (dgvGates.SelectedRows.Count == 0 || dgvGates.SelectedRows[0].DataBoundItem is not DataRowView selectedRowView)
            {
                MessageBox.Show("Vui lòng chọn một cổng trên lưới để cập nhật.", "Chưa chọn cổng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var currentRow = selectedRowView.Row;
            int gateId1 = Convert.ToInt32(currentRow["GateId"]);
            bool newIsActive = chkHoatDong.Checked;

            var correspondingRow = FindCorrespondingGateRow(currentRow);

            if (correspondingRow == null)
            {
                UpdateGateStatus(gateId1, newIsActive);
                LoadData();
                return;
            }

            var result = MessageBox.Show("Bạn có muốn áp dụng thay đổi trạng thái này cho cả cổng tương ứng không?",
                                         "Cập Nhật Cổng Tương Ứng",
                                         MessageBoxButtons.YesNoCancel,
                                         MessageBoxIcon.Question);

            if (result == DialogResult.Cancel) return;

            if (result == DialogResult.Yes)
            {
                int gateId2 = Convert.ToInt32(correspondingRow["GateId"]);
                UpdateGateStatus(gateId1, newIsActive, gateId2, newIsActive);
            }
            else
            {
                UpdateGateStatus(gateId1, newIsActive);
            }
            LoadData();
        }

        private void UpdateGateStatus(int gateId, bool isActive)
        {
            try
            {
                using (var conn = SqlHelper.GetOpenConnection())
                {
                    using (var cmd = new SqlCommand(@"UPDATE Gates SET IsActive = @Active WHERE GateId = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Active", isActive);
                        cmd.Parameters.AddWithValue("@Id", gateId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Cập nhật thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật cổng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateGateStatus(int gateId1, bool isActive1, int gateId2, bool isActive2)
        {
            using (var conn = SqlHelper.GetOpenConnection())
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd1 = new SqlCommand(@"UPDATE Gates SET IsActive = @Active WHERE GateId = @Id", conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Active", isActive1);
                        cmd1.Parameters.AddWithValue("@Id", gateId1);
                        cmd1.ExecuteNonQuery();
                    }
                    using (var cmd2 = new SqlCommand(@"UPDATE Gates SET IsActive = @Active WHERE GateId = @Id", conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@Active", isActive2);
                        cmd2.Parameters.AddWithValue("@Id", gateId2);
                        cmd2.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    MessageBox.Show("Cập nhật cả 2 cổng thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi cập nhật 2 cổng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGates.SelectedRows.Count == 0 || dgvGates.SelectedRows[0].DataBoundItem is not DataRowView selectedRowView)
            {
                MessageBox.Show("Vui lòng chọn một cổng để xóa.", "Chưa chọn cổng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var currentRow = selectedRowView.Row;
            int gateId1 = Convert.ToInt32(currentRow["GateId"]);
            string gateName1 = currentRow["GateName"].ToString();

            if (gateName1 == _currentAppConfig.GateInName || gateName1 == _currentAppConfig.GateOutName)
            {
                MessageBox.Show($"Không thể xóa cổng '{gateName1}' vì nó đang được cấu hình để sử dụng.\nVui lòng vào 'Cấu Hình Cổng' ở menu chính để chọn cổng khác trước khi xóa.",
                                "Thao tác bị từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa cổng '{gateName1}' không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var correspondingRow = FindCorrespondingGateRow(currentRow);
            int? gateId2 = null;

            if (correspondingRow != null)
            {
                string gateName2 = correspondingRow["GateName"].ToString();

                var result = MessageBox.Show($"Tìm thấy cổng tương ứng '{gateName2}'. Bạn có muốn xóa luôn cổng này không?",
                                             "Xóa Cổng Tương Ứng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (gateName2 == _currentAppConfig.GateInName || gateName2 == _currentAppConfig.GateOutName)
                    {
                        MessageBox.Show($"Không thể xóa cổng tương ứng '{gateName2}' vì nó đang được cấu hình để sử dụng.",
                                        "Thao tác bị từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    gateId2 = Convert.ToInt32(correspondingRow["GateId"]);
                }
            }

            using (var conn = SqlHelper.GetOpenConnection())
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    DeleteGateById(gateId1, conn, transaction);
                    if (gateId2.HasValue)
                    {
                        DeleteGateById(gateId2.Value, conn, transaction);
                    }
                    transaction.Commit();
                    MessageBox.Show("Thao tác xóa thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi khi xóa cổng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            LoadData();
        }

        private void DeleteGateById(int gateId, SqlConnection conn, SqlTransaction transaction)
        {
            using (var cmd = new SqlCommand(@"DELETE FROM Gates WHERE GateId = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", gateId);
                cmd.ExecuteNonQuery();
            }
        }

        private DataRow FindCorrespondingGateRow(DataRow sourceRow)
        {
            string sourceGateName = sourceRow["GateName"].ToString();
            var parts = sourceGateName.Split('_');
            if (parts.Length != 4) return null;

            string sourceHuongCode = parts[1];
            string oppositeHuongCode = (sourceHuongCode == "vao") ? "ra" : "vao";

            string oppositeGateName = $"Cong_{oppositeHuongCode}_{parts[2]}_{parts[3]}";

            return _gatesTable.AsEnumerable()
                              .FirstOrDefault(row => row.Field<string>("GateName") == oppositeGateName);
        }

        public static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
        #endregion
    }
}
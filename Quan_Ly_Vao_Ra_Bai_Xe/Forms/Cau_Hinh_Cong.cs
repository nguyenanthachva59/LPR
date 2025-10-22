using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using System.Linq;
using static Quan_Ly_Vao_Ra_Bai_Xe.Forms.Dang_Nhap;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Cau_Hinh_Cong : Form
    {
        private DataTable _gatesTable;
        private string _configPath;
        private bool _isAutoSelecting = false;

        private ComboBox cbbCongVao;
        private ComboBox cbbCongRa;
        private Label lblCongVao;
        private Label lblCongRa;
        private Button btnLuu;
        private Button btnQuanLyCong;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public Cau_Hinh_Cong()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            InitializeComponent();

            this.Text = "Cấu Hình Cổng Hoạt Động";
            this.Size = new System.Drawing.Size(420, 260);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

            BuildLayout();

            // === SỬA LỖI: Thay đổi thứ tự gọi hàm ===
            // 1. Tải dữ liệu vào ComboBox
            LoadAllGates();
            // 2. Nạp cấu hình đã lưu (việc này sẽ chọn item trong ComboBox)
            LoadCurrentConfig();
            // 3. BÂY GIỜ MỚI GẮN SỰ KIỆN để theo dõi thao tác của người dùng
            WireEvents();
            // 4. Kiểm tra xem có cần mở trang quản lý cổng không
            CheckForEmptyGates();
        }

        private void BuildLayout()
        {
            this.Controls.Clear();

            lblCongVao = new Label { Text = "Chọn cổng VÀO:", Location = new System.Drawing.Point(20, 25), AutoSize = true };
            cbbCongVao = new ComboBox { Location = new System.Drawing.Point(160, 20), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            lblCongRa = new Label { Text = "Chọn cổng RA:", Location = new System.Drawing.Point(20, 65), AutoSize = true };
            cbbCongRa = new ComboBox { Location = new System.Drawing.Point(160, 60), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

            btnQuanLyCong = new Button { Text = "Quản lý danh sách cổng...", Location = new System.Drawing.Point(160, 110), Width = 220, Height = 30 };
            btnLuu = new Button { Text = "Lưu và Tiếp Tục", Location = new System.Drawing.Point(160, 155), Width = 220, Height = 40 };

            this.Controls.Add(lblCongVao);
            this.Controls.Add(cbbCongVao);
            this.Controls.Add(lblCongRa);
            this.Controls.Add(cbbCongRa);
            this.Controls.Add(btnQuanLyCong);
            this.Controls.Add(btnLuu);
        }

        private void WireEvents()
        {
            btnQuanLyCong.Click += btnQuanLyCong_Click;
            btnLuu.Click += btnLuu_Click;

            cbbCongVao.SelectedIndexChanged += CbbCongVao_SelectedIndexChanged;
            cbbCongRa.SelectedIndexChanged += CbbCongRa_SelectedIndexChanged;
        }

        private void LoadAllGates()
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand(
                    "SELECT GateName, DisplayName FROM Gates WHERE IsActive=1", conn);

                using var da = new SqlDataAdapter(cmd);
                _gatesTable = new DataTable();
                da.Fill(_gatesTable);

                // Lọc danh sách cổng VÀO và RA
                var inGatesView = new DataView(_gatesTable, "GateName LIKE '%_vao_%'", "GateName ASC", DataViewRowState.CurrentRows);
                var outGatesView = new DataView(_gatesTable, "GateName LIKE '%_ra_%'", "GateName ASC", DataViewRowState.CurrentRows);

                cbbCongVao.DataSource = inGatesView;
                cbbCongVao.DisplayMember = "DisplayName";
                cbbCongVao.ValueMember = "GateName";

                cbbCongRa.DataSource = outGatesView;
                cbbCongRa.DisplayMember = "DisplayName";
                cbbCongRa.ValueMember = "GateName";

                cbbCongVao.SelectedIndex = -1;
                cbbCongRa.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách cổng: " + ex.Message);
                _gatesTable = new DataTable();
            }
        }

        private void LoadCurrentConfig()
        {
            if (!File.Exists(_configPath)) return;
            try
            {
                var json = File.ReadAllText(_configPath);
                var config = JsonSerializer.Deserialize<AppConfig>(json);
                if (config != null)
                {
                    if (!string.IsNullOrEmpty(config.GateInName)) cbbCongVao.SelectedValue = config.GateInName;
                    if (!string.IsNullOrEmpty(config.GateOutName)) cbbCongRa.SelectedValue = config.GateOutName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file config: " + ex.Message);
            }
        }

        private void CbbCongVao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isAutoSelecting || cbbCongVao.SelectedValue == null) return;

            string selectedGateIn = cbbCongVao.SelectedValue.ToString();
            string correspondingGateOut = FindCorrespondingGateName(selectedGateIn);

            if (!string.IsNullOrEmpty(correspondingGateOut) && cbbCongRa.Items.Count > 0)
            {
                var dataSource = (DataView)cbbCongRa.DataSource;
                if (dataSource.Table.AsEnumerable().Any(r => r.Field<string>("GateName") == correspondingGateOut))
                {
                    var result = MessageBox.Show($"Bạn có muốn tự động chọn cổng RA tương ứng không?",
                                                "Gợi ý cấu hình", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        _isAutoSelecting = true;
                        cbbCongRa.SelectedValue = correspondingGateOut;
                        _isAutoSelecting = false;
                    }
                }
            }
        }

        private void CbbCongRa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isAutoSelecting || cbbCongRa.SelectedValue == null) return;

            string selectedGateOut = cbbCongRa.SelectedValue.ToString();
            string correspondingGateIn = FindCorrespondingGateName(selectedGateOut);

            if (!string.IsNullOrEmpty(correspondingGateIn) && cbbCongVao.Items.Count > 0)
            {
                var dataSource = (DataView)cbbCongVao.DataSource;
                if (dataSource.Table.AsEnumerable().Any(r => r.Field<string>("GateName") == correspondingGateIn))
                {
                    var result = MessageBox.Show($"Bạn có muốn tự động chọn cổng VÀO tương ứng không?",
                                                 "Gợi ý cấu hình", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        _isAutoSelecting = true;
                        cbbCongVao.SelectedValue = correspondingGateIn;
                        _isAutoSelecting = false;
                    }
                }
            }
        }

        private string FindCorrespondingGateName(string sourceGateName)
        {
            if (string.IsNullOrEmpty(sourceGateName)) return null;

            var parts = sourceGateName.Split('_');
            if (parts.Length != 4) return null;

            if (parts[1] == "vao")
            {
                return sourceGateName.Replace("_vao_", "_ra_");
            }
            if (parts[1] == "ra")
            {
                return sourceGateName.Replace("_ra_", "_vao_");
            }
            return null;
        }

        #region Các hàm không đổi
        private void CheckForEmptyGates()
        {
            if (_gatesTable.Rows.Count == 0)
            {
                var result = MessageBox.Show("Hiện không có cổng nào được cấu hình trong hệ thống.\n\nBạn có muốn mở trang quản lý để thêm cổng mới không?",
                                             "Chưa có cổng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    OpenGateManagement();
                }
            }
        }

        private void btnQuanLyCong_Click(object sender, EventArgs e)
        {
            OpenGateManagement();
        }

        private void OpenGateManagement()
        {
            using (var qlCongForm = new Quan_Ly_Cong())
            {
                qlCongForm.ShowDialog();
            }

            cbbCongVao.SelectedIndexChanged -= CbbCongVao_SelectedIndexChanged;
            cbbCongRa.SelectedIndexChanged -= CbbCongRa_SelectedIndexChanged;

            LoadAllGates();
            LoadCurrentConfig();

            cbbCongVao.SelectedIndexChanged += CbbCongVao_SelectedIndexChanged;
            cbbCongRa.SelectedIndexChanged += CbbCongRa_SelectedIndexChanged;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedGateIn = cbbCongVao.SelectedValue?.ToString();
                var selectedGateOut = cbbCongRa.SelectedValue?.ToString();

                if (string.IsNullOrEmpty(selectedGateIn) || string.IsNullOrEmpty(selectedGateOut))
                {
                    MessageBox.Show("Vui lòng chọn cả cổng vào và cổng ra!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (selectedGateIn == selectedGateOut)
                {
                    MessageBox.Show("Cổng vào và cổng ra không được trùng nhau!", "Cấu hình không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var config = new AppConfig
                {
                    GateInName = selectedGateIn,
                    GateOutName = selectedGateOut
                };

                var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_configPath, json);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu cấu hình: " + ex.Message);
            }
        }
        #endregion
    }
}
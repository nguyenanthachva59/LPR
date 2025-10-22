// File: Forms/Quan_Ly_Xe_Trong_Bai.cs

using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Quan_Ly_Xe_Trong_Bai : Form
    {
        private List<ParkedVehicleInfo> _allVehicles = new List<ParkedVehicleInfo>();
        private BindingList<ParkedVehicleInfo> _bindingList;

        public Quan_Ly_Xe_Trong_Bai()
        {
            InitializeComponent();
            this.Text = "Danh Sách Xe Hiện Tại Trong Bãi";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1024, 600);
            InitGrid();
            WireEvents();
            this.Shown += (s, e) => LoadData();
        }

        private void InitGrid()
        {
            dgvXeTrongBai.AutoGenerateColumns = false;
            dgvXeTrongBai.AllowUserToAddRows = false;
            dgvXeTrongBai.ReadOnly = true;
            dgvXeTrongBai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXeTrongBai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXeTrongBai.RowHeadersVisible = false;

            dgvXeTrongBai.Columns.Clear(); // Đảm bảo làm sạch cột cũ trước khi thêm
            dgvXeTrongBai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Biển Số", DataPropertyName = "Plate", Name = "colPlate" });
            dgvXeTrongBai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thời Gian Vào", DataPropertyName = "TimeIn", Name = "colTimeIn", DefaultCellStyle = new DataGridViewCellStyle { Format = "HH:mm:ss dd/MM/yyyy" } });
            dgvXeTrongBai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cổng Vào", DataPropertyName = "GateIn", Name = "colGateIn" });
            dgvXeTrongBai.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Loại Vé", DataPropertyName = "TicketType", Name = "colTicketType" });
        }

        private void WireEvents()
        {
            btnLamMoi.Click += (s, e) => LoadData();
            txtTimKiem.TextChanged += TxtTimKiem_TextChanged;
            dgvXeTrongBai.SelectionChanged += DgvXeTrongBai_SelectionChanged;
        }

        private void LoadData()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                _allVehicles = TransactionRepo.GetAllOpenSessions();
                _bindingList = new BindingList<ParkedVehicleInfo>(_allVehicles);
                dgvXeTrongBai.DataSource = _bindingList;

                lblTongSoXe.Text = $"Tổng số xe: {_allVehicles.Count}";
                ptbAnhVao.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách xe trong bãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToUpper();

            var filteredList = string.IsNullOrEmpty(keyword)
                ? _allVehicles
                : _allVehicles.Where(v => v.Plate != null && v.Plate.ToUpper().Contains(keyword)).ToList();

            _bindingList = new BindingList<ParkedVehicleInfo>(filteredList);
            dgvXeTrongBai.DataSource = _bindingList;
        }

        private void DgvXeTrongBai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvXeTrongBai.CurrentRow?.DataBoundItem is ParkedVehicleInfo selectedVehicle)
            {
                ptbAnhVao.Image = null;
                string relativeImagePath = selectedVehicle.ImageInPath;

                // SỬA LỖI: Chuyển đường dẫn tương đối thành đường dẫn tuyệt đối
                string absoluteImagePath = LogService.ToAbsolute(relativeImagePath);

                // Kiểm tra sự tồn tại của file bằng đường dẫn tuyệt đối
                if (!string.IsNullOrEmpty(absoluteImagePath) && File.Exists(absoluteImagePath))
                {
                    try
                    {
                        using (var bmpTemp = new Bitmap(absoluteImagePath))
                        {
                            ptbAnhVao.Image = new Bitmap(bmpTemp);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Không thể tải ảnh: {ex.Message}");
                        ptbAnhVao.Image = null;
                    }
                }
            }
        }
    }
}
//
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Quan_Ly_Tai_Khoan : Form
    {
        private BindingList<UserRow> _users = new BindingList<UserRow>();
        private BindingSource _bs = new BindingSource();

        public Quan_Ly_Tai_Khoan()
        {
            InitializeComponent();

            // SỬA LỖI: Xóa hàm SetupCustomControls() vì các control đã có trong designer.

            // Nút
            btnthem.Click += btnthem_Click;
            btnsua.Click += btnsua_Click; // SỬA LỖI: Gắn sự kiện cho nút Sửa từ designer
            btnxoa.Click += btnxoa_Click;
            btnlammoi.Click += btnlammoi_Click; // CẢI TIẾN: Gắn sự kiện cho nút Làm mới

            // Lưới & textbox
            dgvquanlytaikhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvquanlytaikhoan.MultiSelect = false;
            dgvquanlytaikhoan.ReadOnly = true;
            dgvquanlytaikhoan.AllowUserToAddRows = false;
            dgvquanlytaikhoan.AutoGenerateColumns = false;

            tbmatkhau.UseSystemPasswordChar = true;
            // SỬA LỖI: Xóa dòng tbtaikhoan.ReadOnly = true; ở đây

            // ComboBox quyền
            cbbphanquyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbphanquyen.Items.Clear();
            cbbphanquyen.Items.AddRange(Roles.All);
            cbbphanquyen.SelectedIndex = Array.IndexOf(Roles.All, Roles.NhanVien);

            // Bind
            _bs.DataSource = _users;
            dgvquanlytaikhoan.DataSource = _bs;

            SetupColumns();
            dgvquanlytaikhoan.SelectionChanged += Dgvquanlytaikhoan_SelectionChanged;

            Load += Quan_Ly_Tai_Khoan_Load;
        }

        // CẢI TIẾN: Thêm sự kiện cho nút Làm mới
        private void btnlammoi_Click(object sender, EventArgs e)
        {
            ClearInputsAndSetStateForAdding();
        }

        private void SetupColumns()
        {
            dgvquanlytaikhoan.Columns.Clear();
            dgvquanlytaikhoan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "UserId", Name = "colId", Width = 50 });
            dgvquanlytaikhoan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tài khoản", DataPropertyName = "Username", Name = "colUsername", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvquanlytaikhoan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Họ và Tên", DataPropertyName = "FullName", Name = "colFullName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvquanlytaikhoan.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Phân quyền", DataPropertyName = "Role", Name = "colRole" });
            dgvquanlytaikhoan.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Kích hoạt", DataPropertyName = "IsActive", Name = "colIsActive", Width = 80 });
        }

        private void Dgvquanlytaikhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvquanlytaikhoan.CurrentRow?.DataBoundItem is UserRow u)
            {
                // Điền thông tin vào các ô
                tbtaikhoan.Text = u.Username;
                tbhoten.Text = u.FullName;
                tbmatkhau.Clear();
                var idx = Array.FindIndex(Roles.All, r => string.Equals(r, u.Role ?? "", StringComparison.OrdinalIgnoreCase));
                cbbphanquyen.SelectedIndex = idx >= 0 ? idx : Array.IndexOf(Roles.All, Roles.NhanVien);

                // Chuyển sang "Chế độ Sửa"
                tbtaikhoan.ReadOnly = true; // Không cho sửa username
                btnthem.Enabled = false;
                btnsua.Enabled = true;
                btnxoa.Enabled = true;
            }
        }

        private void ClearInputsAndSetStateForAdding()
        {
            // Xóa dữ liệu trên các ô nhập
            tbtaikhoan.Clear();
            tbhoten.Clear();
            tbmatkhau.Clear();
            cbbphanquyen.SelectedIndex = Array.IndexOf(Roles.All, Roles.NhanVien);
            dgvquanlytaikhoan.ClearSelection(); // Bỏ chọn dòng đang chọn

            // Chuyển sang "Chế độ Thêm"
            tbtaikhoan.ReadOnly = false; // CHO PHÉP nhập username
            btnthem.Enabled = true;
            btnsua.Enabled = false;
            btnxoa.Enabled = false;
        }

        private void Quan_Ly_Tai_Khoan_Load(object sender, EventArgs e)
        {
            try
            {
                _users.Clear();
                var list = UserRepository.GetAll();
                foreach (var user in list) _users.Add(user);
                _bs.ResetBindings(false);

                // Đặt form ở trạng thái Thêm mới khi vừa tải xong
                ClearInputsAndSetStateForAdding();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể đọc Users từ CSDL.\n{ex.Message}", "Lỗi đọc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string username = tbtaikhoan.Text.Trim();
            string password = tbmatkhau.Text.Trim();
            string role = cbbphanquyen.SelectedItem?.ToString() ?? Roles.NhanVien;
            string fullName = tbhoten.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản, Mật khẩu và Họ tên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (UserRepository.IsUsernameExists(username))
            {
                MessageBox.Show("Tên tài khoản đã tồn tại.", "Trùng tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                UserRepository.CreateUser(username, password, role, fullName, isActive: true);
                Quan_Ly_Tai_Khoan_Load(null, null); // Tải lại dữ liệu và reset form
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể thêm tài khoản.\n{ex.Message}", "Lỗi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            if (dgvquanlytaikhoan.CurrentRow?.DataBoundItem is not UserRow selected)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để sửa.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fullName = tbhoten.Text.Trim();
            string role = cbbphanquyen.SelectedItem?.ToString() ?? Roles.NhanVien;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Họ tên không được để trống.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UserRepository.UpdateUser(selected.UserId, fullName, role, selected.IsActive);

                string newPassword = tbmatkhau.Text.Trim();
                if (!string.IsNullOrEmpty(newPassword))
                {
                    UserRepository.ResetPassword(selected.UserId, newPassword);
                }

                Quan_Ly_Tai_Khoan_Load(null, null);
                MessageBox.Show("Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể sửa tài khoản.\n{ex.Message}", "Lỗi sửa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dgvquanlytaikhoan.CurrentRow?.DataBoundItem is not UserRow selected)
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xoá.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn khoá tài khoản '{selected.Username}' không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                UserRepository.DeleteUserById(selected.UserId, softDelete: true);
                Quan_Ly_Tai_Khoan_Load(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xoá/khoá tài khoản.\n{ex.Message}", "Lỗi xoá", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
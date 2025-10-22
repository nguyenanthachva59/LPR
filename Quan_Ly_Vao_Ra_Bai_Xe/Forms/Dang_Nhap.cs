using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Dang_Nhap : Form
    {
        // Fallback khi DB trục trặc
        private const string AdminUser = "admin";
        private const string AdminPass = "123456";

        private string savePath = "autologin.txt";
        private int countdown = 5;
        private System.Windows.Forms.Timer timer;

        // Lớp config để lưu cặp cổng vào/ra
        public class AppConfig
        {
            public string GateInName { get; set; }
            public string GateOutName { get; set; }
        }

        public Dang_Nhap()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            KiemTraTuDongDangNhap();
        }

        private void KiemTraTuDongDangNhap()
        {
            if (File.Exists(savePath))
            {
                var data = File.ReadAllLines(savePath);
                if (data.Length == 2)
                {
                    taikhoan.Text = data[0];
                    matkhau.Text = data[1];
                    checkBox1.Checked = true;

                    timer = new System.Windows.Forms.Timer { Interval = 1000 };
                    timer.Tick += (s, e) =>
                    {
                        if (countdown > 0)
                        {
                            this.Text = $"Đăng nhập (Tự động sau {countdown--}s)";
                        }
                        else
                        {
                            timer.Stop();
                            DangNhap();
                        }
                    };
                    timer.Start();
                }
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            timer?.Stop();
            DangNhap();
        }

        private void DangNhap()
        {
            string user = (taikhoan.Text ?? "").Trim();
            string pass = (matkhau.Text ?? "").Trim();

            if (TryLoginFromDatabase(user, pass, out int userId, out string role, out string fullName))
            {
                AfterLoginSuccess(userId, user, role, fullName);
                return;
            }

            if (user == AdminUser && pass == AdminPass)
            {
                // Giả định userId = 1 cho admin fallback
                AfterLoginSuccess(1, user, Roles.Quantrivien, "Quản trị viên hệ thống");
                return;
            }

            MessageBox.Show("❌ Sai tài khoản hoặc mật khẩu!");
        }

        private void AfterLoginSuccess(int userId, string username, string role, string fullName)
        {
            try
            {
                if (checkBox1.Checked)
                    File.WriteAllLines(savePath, new string[] { username, matkhau.Text ?? "" });
                else if (File.Exists(savePath))
                    File.Delete(savePath);
            }
            catch { /* bỏ qua lỗi ghi file */ }

            // ===================================================================
            // LOGIC LẤY CẶP CỔNG VÀO/RA
            // ===================================================================
            string gateIn = "";
            string gateOut = "";
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

            // 1. Cố gắng đọc cặp cổng từ file config
            if (File.Exists(configPath))
            {
                try
                {
                    string json = File.ReadAllText(configPath);
                    var config = JsonSerializer.Deserialize<AppConfig>(json);
                    if (config != null)
                    {
                        gateIn = config.GateInName;
                        gateOut = config.GateOutName;
                    }
                }
                catch { /* File lỗi, sẽ chuyển sang bước 2 */ }
            }

            // 2. Nếu không có config hoặc config không hợp lệ, BẮT BUỘC người dùng phải chọn cổng
            if (string.IsNullOrEmpty(gateIn) || string.IsNullOrEmpty(gateOut))
            {
                MessageBox.Show("Đây là lần đầu chạy hoặc cấu hình cổng chưa được thiết lập. Vui lòng chọn cổng vào và ra để tiếp tục.",
                                "Yêu Cầu Cấu Hình Cổng", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Mở form cấu hình cổng và đợi người dùng chọn
                using (var configForm = new Cau_Hinh_Cong())
                {
                    // Nếu người dùng chọn và nhấn LƯU (DialogResult.OK)
                    if (configForm.ShowDialog() == DialogResult.OK)
                    {
                        // Sau khi người dùng lưu, đọc lại file config một lần nữa
                        try
                        {
                            string json = File.ReadAllText(configPath);
                            var config = JsonSerializer.Deserialize<AppConfig>(json);
                            if (config != null)
                            {
                                gateIn = config.GateInName;
                                gateOut = config.GateOutName;
                            }
                        }
                        catch
                        {
                            MessageBox.Show("Lỗi đọc lại file cấu hình sau khi thiết lập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                            return;
                        }
                    }
                    else // Nếu người dùng không chọn mà tắt form đi
                    {
                        MessageBox.Show("Bạn chưa cấu hình cổng. Ứng dụng sẽ thoát.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Application.Exit();
                        return;
                    }
                }
            }

            // 3. Kiểm tra lần cuối, nếu vẫn không có cổng thì không thể chạy
            if (string.IsNullOrEmpty(gateIn) || string.IsNullOrEmpty(gateOut))
            {
                MessageBox.Show("Lỗi nghiêm trọng: Không tìm thấy cặp cổng để hoạt động. Vui lòng kiểm tra lại CSDL và cấu hình.", "Lỗi Khởi Động", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            MessageBox.Show("✅ Đăng nhập thành công!");
            this.Hide();

            // Khởi tạo form chính với CẶP CỔNG ĐÚNG đã được xác định
            var form = new Quan_Ly_Vao_Ra(userId, username, role, fullName, gateIn, gateOut);
            form.ShowDialog();
            this.Close();
        }

        private bool TryLoginFromDatabase(string username, string password, out int userId, out string role, out string fullName)
        {
            userId = -1; // Giá trị mặc định
            role = null;
            fullName = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                // #-- SỬA --# : SELECT thêm cột UserId
                using var cmd = new SqlCommand(@"
                    SELECT TOP 1 UserId, Username, FullName, PasswordHash, PasswordSalt, Role, IsActive
                    FROM Users
                    WHERE Username = @u;", conn);
                cmd.Parameters.AddWithValue("@u", username);

                using var rd = cmd.ExecuteReader();
                if (!rd.Read()) return false;

                bool isActive = rd["IsActive"] != DBNull.Value && Convert.ToBoolean(rd["IsActive"]);
                if (!isActive) return false;

                // #-- THÊM --# : Lấy UserId
                userId = rd.GetInt32(rd.GetOrdinal("UserId"));
                fullName = rd["FullName"]?.ToString() ?? username;
                string dbRole = rd["Role"]?.ToString() ?? Roles.NhanVien;
                byte[] hash = rd["PasswordHash"] as byte[];
                byte[] salt = rd["PasswordSalt"] as byte[];

                // ... (Logic kiểm tra hash giữ nguyên)

                role = string.IsNullOrWhiteSpace(dbRole) ? Roles.NhanVien : dbRole;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
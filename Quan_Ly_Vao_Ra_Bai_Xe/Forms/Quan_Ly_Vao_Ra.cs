using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;              // <-- cần cho NewSessionId
using System.Net.Http;
using System.Windows.Forms;
using AForge.Video;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Forms
{
    public partial class Quan_Ly_Vao_Ra : Form
    {
        private Label lblStatusIn;
        private Label lblStatusOut;
        private readonly int _userId;
        private readonly string _username;
        private readonly string _role;
        private readonly string _fullName;
        private bool _isRestarting = false;
        private readonly int _gateInId;
        private readonly int _gateOutId;
        private readonly int _defaultVehicleTypeIdIn;
        private readonly int _defaultVehicleTypeIdOut;
        private readonly string _gateInName;
        private readonly string _gateOutName;
        private MJPEGStream _streamIn;
        private MJPEGStream _streamOut;
        private Bitmap _currentFrameIn;
        private Bitmap _currentFrameOut;
        private System.Windows.Forms.Timer _timerCheckPhotoIn;
        private System.Windows.Forms.Timer _timerCheckPhotoOut;
        private string _lastPhotoHashIn;
        private string _lastPhotoHashOut;
        public Quan_Ly_Vao_Ra(int userId, string username, string role, string fullName, string gateInName, string gateOutName)
        {
            _userId = userId;
            _username = username;
                _role = role ?? Roles.NhanVien;
                _fullName = fullName;
                _gateInName = gateInName;
                _gateOutName = gateOutName;

                // Lấy ID từ Name
                _gateInId = GetGateIdFromName(gateInName);
                _gateOutId = GetGateIdFromName(gateOutName);

                InitializeComponent();
                SetupReadOnlyTextBoxes();
                BuildLayout();
                ReloadParkingState();

                // UI Tweaks
                this.StartPosition = FormStartPosition.CenterScreen;
                this.WindowState = FormWindowState.Maximized;
                this.MinimumSize = new Size(1024, 720);
                this.DoubleBuffered = true;
                this.KeyPreview = true;
                this.KeyDown += (s, e) => { if (e.KeyCode == Keys.F11) { this.WindowState = this.WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized; } };

                ApplyMenuPermissions();
                this.FormClosed += Quan_Ly_Vao_Ra_FormClosed;

            // #-- SỬA LỖI: Lấy ID loại xe mặc định cho TỪNG CỔNG --#
                _defaultVehicleTypeIdIn = GetDefaultVehicleTypeId(_gateInId);
                _defaultVehicleTypeIdOut = GetDefaultVehicleTypeId(_gateOutId);

                this.Shown += (s, e) =>
                {
                    StartCameraIn("http://192.168.21.29:8080/video");
                    StartCameraOut("http://192.168.21.29:8080/video");
                };

                // Gắn sự kiện nút
                anhvao.Click += async (_, __) => await CaptureOnceIn("http://192.168.21.29:8080/photo.jpg");
                anhra.Click += async (_, __) => await CaptureOnceOut("http://192.168.21.29:8080/photo.jpg");
                chonAnhVao.Click += async (_, __) => await ChooseImageIn();
                chonAnhRa.Click += async (_, __) => await ChooseImageOut();
            }
        private int GetGateIdFromName(string gateName)
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "SELECT TOP 1 GateId FROM Gates WHERE GateName=@name", conn);
                cmd.Parameters.AddWithValue("@name", gateName);
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
            catch { return -1; }
        }
        private void ReloadParkingState()
        {
            try
            {
                Console.WriteLine("Bắt đầu khôi phục trạng thái bãi xe...");

                // ### SỬA LỖI: Gọi hàm mới để lấy TẤT CẢ xe ###
                var openTransactions = TransactionRepo.GetAllOpenTransactions();

                if (openTransactions.Any())
                {
                    foreach (var tx in openTransactions)
                    {
                        VehicleCache.ReloadVehicle(tx.Plate, tx.TimeIn, tx.ImagePath, tx.ImageInCropBytes);
                    }
                    // Sửa lại câu thông báo cho chính xác
                    MessageBox.Show($"Đã khôi phục trạng thái của {openTransactions.Count} xe (vé lượt và vé tháng) đang trong bãi.", "Khôi phục thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Console.WriteLine($"Đã khôi phục thành công {openTransactions.Count} xe.");
                }
                else
                {
                    Console.WriteLine("Không có xe nào trong bãi cần khôi phục.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi khôi phục trạng thái bãi xe.\n" + ex.Message, "Lỗi Khôi Phục", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        // ====== Helper chung ======
        private void SetupReadOnlyTextBoxes()
        {
            // Nhóm tất cả các TextBox cần khóa lại vào một mảng
            var readOnlyTextBoxes = new[]
            {
                tbthoigianvao, tbloaivevao, biensoxevao,
                tbthoigianra, tbloaivera, biensoxera, tongtien,
                tbthoigianvao_check, tbbienso_check, tbloaive_check
            };

            // Duyệt qua mảng và thiết lập thuộc tính cho từng TextBox
            foreach (var tb in readOnlyTextBoxes)
            {
                if (tb != null)
                {
                    // Thuộc tính quan trọng nhất: không cho phép sửa
                    tb.ReadOnly = true;

                    // Thay đổi giao diện để người dùng biết đây là ô chỉ đọc
                    tb.BackColor = SystemColors.ControlLight;
                    tb.ForeColor = Color.Black;
                    tb.Font = new Font(tb.Font, FontStyle.Bold); // In đậm chữ cho dễ nhìn
                }
            }
        }
        private void LogInEvent(Bitmap bmpSource, string plate, bool lprOk, List<string> anomalies, string note = "", TicketType ticketType = TicketType.unknown)
        {
            try
            {
                string sessionId = $"sess_{DateTime.Now:yyyyMMdd_HHmmssfff}_{plate ?? "unk"}";
                using var tmp = new Bitmap(bmpSource);
                var imgInfo = LogService.SaveImageWithThumb(tmp, Direction.IN, sessionId);
                var logType = (lprOk && (anomalies == null || anomalies.Count == 0)) ? LogType.EVENT : LogType.ALERT;

                LogService.WriteEvent(new EventLog
                {
                    Ts = DateTime.Now,
                    Type = logType,
                    Direction = Direction.IN,
                    SessionId = sessionId,
                    Plate = plate ?? "",
                    PlateRead = plate ?? "",
                    LprOk = lprOk,
                    Fee = 0,
                    Image = imgInfo,
                    Anomalies = anomalies ?? new(),
                    Note = string.IsNullOrEmpty(note) ? "IN event" : note,

                    // -- Dữ liệu đã chuẩn hóa --
                    GateId = _gateInId,
                    VehicleTypeId = _defaultVehicleTypeIdIn,
                    EmployeeId = _userId,
                    TicketType = ticketType
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ghi log IN lỗi: " + ex.Message);
            }
        }
        private void ProcessVehicleIn(string plate, string imagePath, byte[] cropBytes, Bitmap fullImage)
        {
            // --- BƯỚC 1: Kiểm tra xe trùng lặp (cho CẢ vé tháng và vé lượt) ---
            // (Đây là logic được di chuyển từ nhánh 'else' lên đầu)
            var existingVehicle = VehicleCache.FindByPlate(plate);
            if (existingVehicle != null)
            {
                var anomalies = new List<string> { "DUPLICATE_ENTRY" };
                LogInEvent(fullImage, plate, true, anomalies, "Duplicate IN event detected");
                lblStatusIn.Text = "Cảnh báo: Xe đã ở trong bãi!";
                lblStatusIn.ForeColor = Color.Red;
                MessageBox.Show($"CẢNH BÁO: Xe biển số [{plate}] đã được ghi nhận trong bãi.", "Phát Hiện Xe Trùng Lặp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng xử lý ngay lập tức
            }

            // --- BƯỚC 2: Nếu không trùng, xác định loại vé và thông tin ---
            bool isMonthly = MonthlyTicketService.IsMonthlyPlate(plate, out _);
            string cardType = isMonthly ? "monthly" : "hourly";
            TicketType ticketType = isMonthly ? TicketType.monthly : TicketType.hourly;
            string note = isMonthly ? "IN event (monthly)" : "IN event (hourly)";
            string cardTypeText = isMonthly ? "Vé tháng" : "Vé lượt";

            // --- BƯỚC 3: Thêm vào DB (Sessions) ---
            TransactionRepo.AddOnEntry(plate, DateTime.Now, _gateInId, cardType, _defaultVehicleTypeIdIn, imagePath, cropBytes);

            // --- BƯỚC 4: Thêm vào Cache (Quan trọng!) ---
            // (Thao tác này áp dụng cho CẢ vé tháng và vé lượt để
            // có thể phát hiện trùng lặp ở BƯỚC 1 cho lần sau)
            VehicleCache.AddVehicle(plate, imagePath, cropBytes);

            // --- BƯỚC 5: Cập nhật giao diện ---
            tbloaivevao.Text = cardTypeText;
            tbthoigianvao.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            lblStatusIn.Text = isMonthly ? "Xe vé tháng vào" : "Xe vào hợp lệ";
            lblStatusIn.ForeColor = Color.Green;

            // --- BƯỚC 6: Ghi log sự kiện ---
            LogInEvent(fullImage, plate, true, null, note, ticketType);
        }
        private void LogOutEvent(Bitmap bmpSource, string plate, string plateRead, TicketType ticketType, bool lprOk, int fee, int vehicleTypeId, List<string> anomalies, string note = "")
        {
            try
            {
                string sessionId = $"sess_{DateTime.Now:yyyyMMdd_HHmmssfff}_{plate ?? plateRead}";
                using var tmp = new Bitmap(bmpSource);
                var imgInfo = LogService.SaveImageWithThumb(tmp, Direction.OUT, sessionId);

                LogService.WriteEvent(new EventLog
                {
                    Ts = DateTime.Now,
                    Type = (anomalies != null && anomalies.Count > 0) ? LogType.ALERT : LogType.EVENT,
                    Direction = Direction.OUT,
                    SessionId = sessionId,
                    Plate = plate ?? "",
                    PlateRead = plateRead ?? "",
                    LprOk = lprOk,
                    Fee = fee,
                    Anomalies = anomalies ?? new(),
                    Image = imgInfo,
                    Note = string.IsNullOrEmpty(note) ? "OUT event" : note,

                    // -- Dữ liệu đã chuẩn hóa --
                    GateId = _gateOutId,
                    VehicleTypeId = vehicleTypeId,
                    EmployeeId = _userId,
                    TicketType = ticketType
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ghi log OUT lỗi: " + ex.Message);
            }
        }
        private async System.Threading.Tasks.Task HandleVehicleOut(Bitmap bmp, string plateOut, byte[] cropBytesOut)
        {
            biensoxera.Text = plateOut;
            tbthoigianra.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            if (cropBytesOut != null)
            {
                using var msOut = new MemoryStream(cropBytesOut);
                anhbienxera.Image = Image.FromStream(msOut);
            }

            if (MonthlyTicketService.IsMonthlyPlate(plateOut, out _))
            {
                tongtien.Text = "0";
                tbloaivera.Text = "Vé tháng";
                lblStatusOut.Text = "Xe vé tháng hợp lệ";
                lblStatusOut.ForeColor = Color.Green;

                var matchedMonthly = VehicleCache.FindByPlate(plateOut);
                if (matchedMonthly != null)
                {
                    tbbienso_check.Text = matchedMonthly.Plate;
                    tbthoigianvao_check.Text = matchedMonthly.TimeIn.ToString("HH:mm:ss dd/MM/yyyy");
                    tbloaive_check.Text = "Vé tháng";

                    // ### SỬA LỖI: THÊM LOGIC TẢI ẢNH VÀO ĐÂY ###
                    try
                    {
                        // Tải ảnh toàn cảnh VÀO (đã lưu)
                        if (!string.IsNullOrEmpty(matchedMonthly.ImagePath) && File.Exists(matchedMonthly.ImagePath))
                        {
                            anhxecheck.Image = new Bitmap(matchedMonthly.ImagePath);
                        }

                        // Tải ảnh biển số VÀO (đã lưu)
                        if (matchedMonthly.CropBytes != null && matchedMonthly.CropBytes.Length > 0)
                        {
                            using var msCrop = new MemoryStream(matchedMonthly.CropBytes);
                            anhbienxecheck.Image = Image.FromStream(msCrop);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Lỗi tải ảnh check (vé tháng): " + ex.Message);
                        anhxecheck.Image = null;
                        anhbienxecheck.Image = null;
                    }
                    // ### HẾT SỬA LỖI ###
                }

                LogOutEvent(bmp, plateOut, plateOut, TicketType.monthly, true, 0, _defaultVehicleTypeIdOut, new(), "OUT monthly");

                // ### THÊM: Đóng session cho vé tháng ###
                // (Giả định vé tháng cũng cần đóng session trong DB)
                try
                {
                    // (Bạn có thể tính phí là 0 cho vé tháng)
                    TransactionRepo.CloseLatestOpenByPlate(plateOut, DateTime.Now, 0, _gateOutId, _defaultVehicleTypeIdOut);
                    VehicleCache.Remove(matchedMonthly.Id, out _); // Xóa khỏi cache
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi đóng session vé tháng: " + ex.Message);
                    // Có thể không tìm thấy session nếu vé tháng không được 'AddOnEntry'
                }

                return;
            }

            // (Khối 'else' cho vé lượt giữ nguyên)
            var matched = VehicleCache.FindByPlate(plateOut);
            if (matched != null)
            {
                DateTime timeOut = DateTime.Now;
                decimal fee = FeeService.CalculateFee(_defaultVehicleTypeIdOut, matched.TimeIn, timeOut);

                tongtien.Text = fee.ToString("N0");
                tbloaivera.Text = "Vé lượt";
                lblStatusOut.Text = "Xe ra hợp lệ";
                lblStatusOut.ForeColor = Color.Green;

                tbthoigianvao_check.Text = matched.TimeIn.ToString("HH:mm:ss dd/MM/yyyy");
                tbloaive_check.Text = "Vé lượt";
                tbbienso_check.Text = matched.Plate;

                try
                {
                    if (!string.IsNullOrEmpty(matched.ImagePath) && File.Exists(matched.ImagePath))
                    {
                        anhxecheck.Image = new Bitmap(matched.ImagePath);
                    }
                    if (matched.CropBytes != null && matched.CropBytes.Length > 0)
                    {
                        using var msCrop = new MemoryStream(matched.CropBytes);
                        anhbienxecheck.Image = Image.FromStream(msCrop);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi tải ảnh check (vé lượt): " + ex.Message);
                    anhxecheck.Image = null;
                    anhbienxecheck.Image = null;
                }

                VehicleCache.Remove(matched.Id, out _);
                TransactionRepo.CloseLatestOpenByPlate(plateOut, timeOut, fee, _gateOutId, _defaultVehicleTypeIdOut);
                LogOutEvent(bmp, matched.Plate, plateOut, TicketType.hourly, true, (int)fee, _defaultVehicleTypeIdOut, new(), "OUT hourly matched");
            }
            else
            {
                lblStatusOut.Text = "Cảnh báo: Không tìm thấy xe vào";
                lblStatusOut.ForeColor = Color.Red;
                LogOutEvent(bmp, plateOut, plateOut, TicketType.unknown, true, 0, _defaultVehicleTypeIdOut, new() { "NO_MATCH_IN" }, "OUT no match");
            }
        }
        // ============== RUNTIME RESPONSIVE LAYOUT ==============
        // File: Quan_Ly_Vao_Ra.cs

        // THAY THẾ HOÀN TOÀN phương thức BuildLayout() cũ bằng code này
        private void BuildLayout()
        {
            // === SỬA LỖI: Khởi tạo các label trạng thái ngay tại đây ===
            lblStatusIn = new Label { Text = "...", TextAlign = ContentAlignment.MiddleCenter, Font = new Font(this.Font, FontStyle.Bold), ForeColor = Color.Blue, Dock = DockStyle.Fill };
            lblStatusOut = new Label { Text = "...", TextAlign = ContentAlignment.MiddleCenter, Font = new Font(this.Font, FontStyle.Bold), ForeColor = Color.Blue, Dock = DockStyle.Fill };
            // ==========================================================

            // Thiết lập chung cho các PictureBox
            // THÊM CÁC PICTUREBOX MỚI VÀO DANH SÁCH NÀY
            foreach (var pb in new[] { camtoancanhvao, camtoancanhra, anhtoancanhxevao, anhbienxevao, anhxecheck, anhbienxecheck, anhtoancanhxera, anhbienxera })
            {
                if (pb == null) continue;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.BorderStyle = BorderStyle.FixedSingle;
            }

            var savedMenu = menu;
            Controls.Clear();

            // ---- BỐ CỤC CHÍNH (MAIN GRID) ----
            var mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                ColumnCount = 5, // THAY ĐỔI: 4 -> 5
                RowCount = 3
            };

            // THAY ĐỔI: 25F -> 20F
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F)); // Cột CHECK mới
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

            mainGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            mainGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));

            // ---- HÀNG 1: CÁC KHUNG ẢNH ----
            mainGrid.Controls.Add(MakeSquareCell("Camera Toàn Cảnh Xe Vào", camtoancanhvao), 0, 0);

            var inImagesStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            inImagesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            inImagesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            inImagesStack.Controls.Add(MakeSquareCell("Ảnh Chụp Xe Vào", anhtoancanhxevao), 0, 0);
            inImagesStack.Controls.Add(MakeSquareCell("Ảnh Biển Xe Vào", anhbienxevao), 0, 1);
            mainGrid.Controls.Add(inImagesStack, 1, 0);

            // ---- THÊM CỘT ẢNH CHECK MỚI ----
            var checkImagesStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            checkImagesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            checkImagesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            checkImagesStack.Controls.Add(MakeSquareCell("Ảnh Xe Vào (Check)", anhxecheck), 0, 0);
            checkImagesStack.Controls.Add(MakeSquareCell("Ảnh Biển Số (Check)", anhbienxecheck), 0, 1);
            mainGrid.Controls.Add(checkImagesStack, 2, 0); // Thêm vào cột 2
                                                           // ------------------------------------

            var outImagesStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            outImagesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            outImagesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            outImagesStack.Controls.Add(MakeSquareCell("Ảnh Chụp Xe Ra", anhtoancanhxera), 0, 0);
            outImagesStack.Controls.Add(MakeSquareCell("Ảnh Biển Xe Ra", anhbienxera), 0, 1);
            mainGrid.Controls.Add(outImagesStack, 3, 0); // Dời sang cột 3

            mainGrid.Controls.Add(MakeSquareCell("Camera Toàn Cảnh Xe Ra", camtoancanhra), 4, 0); // Dời sang cột 4


            // ---- HÀNG 2: THÔNG TIN TEXTBOX ----
            // THAY ĐỔI: ColumnCount 2 -> 3
            var infoContainer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(0, 10, 0, 10), AutoSize = true };
            infoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            infoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); // Cột CHECK mới
            infoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

            // Panel thông tin VÀO (không đổi)
            var inInfoPanel = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = new Padding(20, 0, 20, 0), RowCount = 4 };
            inInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            inInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inInfoPanel.Controls.Add(new Label { Text = "Thời gian vào:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
            inInfoPanel.Controls.Add(tbthoigianvao, 1, 0);
            inInfoPanel.Controls.Add(new Label { Text = "Loại vé:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
            inInfoPanel.Controls.Add(tbloaivevao, 1, 1);
            inInfoPanel.Controls.Add(new Label { Text = "Biển số:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 2);
            inInfoPanel.Controls.Add(biensoxevao, 1, 2);
            inInfoPanel.Controls.Add(lblStatusIn, 0, 3);
            inInfoPanel.SetColumnSpan(lblStatusIn, 2);
            tbthoigianvao.Dock = DockStyle.Fill;
            tbloaivevao.Dock = DockStyle.Fill;
            biensoxevao.Dock = DockStyle.Fill;

            // ---- THÊM PANEL THÔNG TIN CHECK MỚI ----
            var checkInfoPanel = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = new Padding(20, 0, 20, 0), RowCount = 3 }; // Chỉ 3 hàng, không cần status
            checkInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            checkInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            checkInfoPanel.Controls.Add(new Label { Text = "TG Vào (Check):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
            checkInfoPanel.Controls.Add(tbthoigianvao_check, 1, 0);
            checkInfoPanel.Controls.Add(new Label { Text = "Loại vé (Check):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
            checkInfoPanel.Controls.Add(tbloaive_check, 1, 1);
            checkInfoPanel.Controls.Add(new Label { Text = "Biển số (Check):", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 2);
            checkInfoPanel.Controls.Add(tbbienso_check, 1, 2);
            tbthoigianvao_check.Dock = DockStyle.Fill;
            tbloaive_check.Dock = DockStyle.Fill;
            tbbienso_check.Dock = DockStyle.Fill;
            // -----------------------------------------

            // Panel thông tin RA (không đổi)
            var outInfoPanel = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = new Padding(20, 0, 20, 0), RowCount = 5 };
            outInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            outInfoPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            outInfoPanel.Controls.Add(new Label { Text = "Thời gian ra:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
            outInfoPanel.Controls.Add(tbthoigianra, 1, 0);
            outInfoPanel.Controls.Add(new Label { Text = "Loại vé:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
            outInfoPanel.Controls.Add(tbloaivera, 1, 1);
            outInfoPanel.Controls.Add(new Label { Text = "Biển số:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 2);
            outInfoPanel.Controls.Add(biensoxera, 1, 2);
            outInfoPanel.Controls.Add(new Label { Text = "Tổng tiền:", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 3);
            outInfoPanel.Controls.Add(tongtien, 1, 3);
            outInfoPanel.Controls.Add(lblStatusOut, 0, 4);
            outInfoPanel.SetColumnSpan(lblStatusOut, 2);
            tbthoigianra.Dock = DockStyle.Fill;
            tbloaivera.Dock = DockStyle.Fill;
            biensoxera.Dock = DockStyle.Fill;
            tongtien.Dock = DockStyle.Fill;

            infoContainer.Controls.Add(inInfoPanel, 0, 0);
            infoContainer.Controls.Add(checkInfoPanel, 1, 0); // Thêm panel check vào cột 1
            infoContainer.Controls.Add(outInfoPanel, 2, 0);  // Dời panel ra sang cột 2
            mainGrid.Controls.Add(infoContainer, 0, 1);
            mainGrid.SetColumnSpan(infoContainer, 5); // THAY ĐỔI: 4 -> 5

            // ---- HÀNG 3: CÁC NÚT BẤM ----
            var buttonPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            var inButtonsFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Anchor = AnchorStyles.None };
            inButtonsFlow.Controls.Add(chonAnhVao);
            inButtonsFlow.Controls.Add(anhvao);
            var outButtonsFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Anchor = AnchorStyles.None };
            outButtonsFlow.Controls.Add(chonAnhRa);
            outButtonsFlow.Controls.Add(anhra);
            buttonPanel.Controls.Add(inButtonsFlow, 0, 0);
            buttonPanel.Controls.Add(outButtonsFlow, 1, 0);
            mainGrid.Controls.Add(buttonPanel, 0, 2);
            mainGrid.SetColumnSpan(buttonPanel, 5); // THAY ĐỔI: 4 -> 5

            // ---- GHÉP GIAO DIỆN CHÍNH ----
            Controls.Add(mainGrid);
            Controls.Add(savedMenu);
        }
        private void ResetCheckInfo()
        {
            // Cột CHECK (dữ liệu VÀO đã lưu)
            tbthoigianvao_check.Text = "";
            tbbienso_check.Text = "";
            tbloaive_check.Text = "";
            anhxecheck.Image?.Dispose();
            anhxecheck.Image = null;
            anhbienxecheck.Image?.Dispose();
            anhbienxecheck.Image = null;
        }
        private static Label MakeTitle(string text) => new Label
        {
            Text = text,
            AutoSize = false,
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Height = 26,
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(0, 4, 0, 0)
        };
        private bool IsValidPlateFormat(string plate, out string warningMessage)
        {
            if (string.IsNullOrEmpty(plate))
            {
                warningMessage = "Cảnh báo: Không nhận diện được biển";
                return false;
            }
            if (plate.Length < 7)
            {
                warningMessage = "Cảnh báo: Biển số dưới 7 ký tự";
                return false;
            }
            if (plate.Count(char.IsLetter) > 2)
            {
                warningMessage = "Cảnh báo: Biển số có quá 2 chữ cái";
                return false;
            }
            if (plate.Length >= 4 && plate.Substring(plate.Length - 4).Any(char.IsLetter))
            {
                warningMessage = "Cảnh báo: Có chữ trong 4 ký tự cuối";
                return false;
            }
            warningMessage = "";
            return true;
        }
        private static Panel CreateSquareHostFor(PictureBox pb)
        {
            var host = new Panel { Dock = DockStyle.Fill, BackColor = SystemColors.Control };
            pb.Dock = DockStyle.None;
            host.Resize += (s, e) =>
            {
                int side = Math.Min(host.ClientSize.Width, host.ClientSize.Height);
                pb.Size = new Size(side, side);
                pb.Location = new Point((host.ClientSize.Width - side) / 2, (host.ClientSize.Height - side) / 2);
            };
            host.Controls.Add(pb);
            host.PerformLayout();
            return host;
        }

        private Control MakeSquareCell(string title, PictureBox pb)
        {
            var cell = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(4)
            };
            cell.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            cell.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
            var host = CreateSquareHostFor(pb);
            var lbl = MakeTitle(title);
            cell.Controls.Add(host, 0, 0);
            cell.Controls.Add(lbl, 0, 1);
            return cell;
        }
        // =====================================================
        // ======================  IN  =========================
        private async System.Threading.Tasks.Task ChooseImageIn()
        {
            using var ofd = new OpenFileDialog { Title = "Chọn ảnh VÀO để test", Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                ResetInInfo();
                using var bmp = new Bitmap(ofd.FileName);
                anhtoancanhxevao.Image = (Bitmap)bmp.Clone();

                var (plate, cropBytes) = await PlateApiService.CallApi(ofd.FileName);
                biensoxevao.Text = plate;
                if (cropBytes != null)
                {
                    using var msCrop = new MemoryStream(cropBytes);
                    anhbienxevao.Image = Image.FromStream(msCrop);
                }
                if (!IsValidPlateFormat(plate, out string warning))
                {
                    lblStatusIn.Text = warning;
                    lblStatusIn.ForeColor = Color.Red;
                    LogInEvent(bmp, plate, false, new() { "INVALID_PLATE_FORMAT" }, warning);
                    return;
                }
                ProcessVehicleIn(plate, ofd.FileName, cropBytes, bmp);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi mở/nhận diện ảnh vào: " + ex.Message); }
        }

        // ======================  OUT  ========================
        private async System.Threading.Tasks.Task ChooseImageOut()
        {
            using var ofd = new OpenFileDialog { Title = "Chọn ảnh RA để test", Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                ResetOutInfo();
                using var bmp = new Bitmap(ofd.FileName);
                anhtoancanhxera.Image = (Bitmap)bmp.Clone();
                var (plateOut, cropBytesOut) = await PlateApiService.CallApi(ofd.FileName);

                if (string.IsNullOrEmpty(plateOut))
                {
                    biensoxera.Text = "Không nhận diện được";
                    lblStatusOut.Text = "Lỗi: Không đọc được biển số";
                    lblStatusOut.ForeColor = Color.Red;
                    LogOutEvent(bmp, "", "", TicketType.unknown, false, 0, _defaultVehicleTypeIdOut, new() { "PLATE_UNREADABLE" }, "OUT OCR fail");
                    return;
                }
                await HandleVehicleOut(bmp, plateOut, cropBytesOut);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xử lý ảnh ra: " + ex.Message); }
        }

        // ================== SNAPSHOT (Camera) ==================
        private async System.Threading.Tasks.Task CaptureOnceIn(string url)
        {
            try
            {
                ResetInInfo();
                using var client = new HttpClient();
                var bytes = await client.GetByteArrayAsync(url);
                using var ms = new MemoryStream(bytes);
                using var bmp = new Bitmap(ms);

                anhtoancanhxevao.Image = (Bitmap)bmp.Clone();
                string tempFile = Path.GetTempFileName() + ".jpg";
                bmp.Save(tempFile, System.Drawing.Imaging.ImageFormat.Jpeg);

                var (plate, cropBytes) = await PlateApiService.CallApi(tempFile);
                biensoxevao.Text = plate;
                if (cropBytes != null)
                {
                    using var msCrop = new MemoryStream(cropBytes);
                    anhbienxevao.Image = Image.FromStream(msCrop);
                }
                if (!IsValidPlateFormat(plate, out string warning))
                {
                    lblStatusIn.Text = warning;
                    lblStatusIn.ForeColor = Color.Red;
                    LogInEvent(bmp, plate, false, new() { "INVALID_PLATE_FORMAT" }, warning);
                    return;
                }
                ProcessVehicleIn(plate, tempFile, cropBytes, bmp);
            }
            catch (Exception ex) { Console.WriteLine("Lỗi chụp ảnh vào: " + ex.Message); }
        }
        private async System.Threading.Tasks.Task CaptureOnceOut(string url)
        {
            try
            {
                ResetOutInfo();
                using var client = new HttpClient();
                var bytes = await client.GetByteArrayAsync(url);
                using var ms = new MemoryStream(bytes);
                using var bmp = new Bitmap(ms);

                anhtoancanhxera.Image = (Bitmap)bmp.Clone();
                string tempFile = Path.GetTempFileName() + ".jpg";
                bmp.Save(tempFile, System.Drawing.Imaging.ImageFormat.Jpeg);
                var (plateOut, cropBytesOut) = await PlateApiService.CallApi(tempFile);

                if (string.IsNullOrEmpty(plateOut))
                {
                    biensoxera.Text = "Không nhận diện được";
                    lblStatusOut.Text = "Lỗi: Không đọc được biển số";
                    lblStatusOut.ForeColor = Color.Red;
                    LogOutEvent(bmp, "", "", TicketType.unknown, false, 0, _defaultVehicleTypeIdOut, new() { "PLATE_UNREADABLE" }, "OUT OCR fail");
                    return;
                }
                await HandleVehicleOut(bmp, plateOut, cropBytesOut);
            }
            catch (Exception ex) { Console.WriteLine("Lỗi chụp ảnh ra: " + ex.Message); }
        }

        // ================== CAMERA STREAM ==================
        private void StartCameraIn(string url)
        {
            _streamIn = new MJPEGStream(url)
            {
                RequestTimeout = 8000,
                SeparateConnectionGroup = true
            };

            _streamIn.NewFrame += (s, e) =>
            {
                var frame = (Bitmap)e.Frame.Clone();

                // lưu tạm current frame nếu muốn chụp nhanh
                _currentFrameIn?.Dispose();
                _currentFrameIn = (Bitmap)frame.Clone();

                if (camtoancanhvao?.IsHandleCreated == true)
                {
                    camtoancanhvao.BeginInvoke(new Action(() =>
                    {
                        var old = camtoancanhvao.Image;
                        camtoancanhvao.Image = frame;
                        camtoancanhvao.SizeMode = PictureBoxSizeMode.Zoom;
                        old?.Dispose();
                    }));
                }
                else frame.Dispose();
            };

            _streamIn.VideoSourceError += (s, ev) =>
            {
                System.Diagnostics.Debug.WriteLine("[IN] VideoSourceError: " + ev.Description);
            };

            _streamIn.PlayingFinished += (s, reason) =>
            {
                System.Diagnostics.Debug.WriteLine("[IN] PlayingFinished: " + reason.ToString());
            };

            _streamIn.Start();
        }
        private void StartCameraOut(string url)
        {
            _streamOut = new MJPEGStream(url)
            {
                RequestTimeout = 8000,
                SeparateConnectionGroup = true
            };

            _streamOut.NewFrame += (s, e) =>
            {
                var frame = (Bitmap)e.Frame.Clone();

                _currentFrameOut?.Dispose();
                _currentFrameOut = (Bitmap)frame.Clone();

                if (camtoancanhra?.IsHandleCreated == true)
                {
                    camtoancanhra.BeginInvoke(new Action(() =>
                    {
                        var old = camtoancanhra.Image;
                        camtoancanhra.Image = frame;
                        camtoancanhra.SizeMode = PictureBoxSizeMode.Zoom;
                        old?.Dispose();
                    }));
                }
                else frame.Dispose();
            };

            _streamOut.VideoSourceError += (s, ev) =>
            {
                System.Diagnostics.Debug.WriteLine("[OUT] VideoSourceError: " + ev.Description);
            };
            _streamOut.PlayingFinished += (s, reason) =>
            {
                System.Diagnostics.Debug.WriteLine("[OUT] PlayingFinished: " + reason.ToString());
            };

            _streamOut.Start();
        }

        // ================== MENU ==================
        private void quảnLýBiểuPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Cau_Hinh_Bieu_Phi();
            form.Show();
        }
        private void quảnLýTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Quan_Ly_Tai_Khoan();
            form.Show();
        }
        private void quảnLýDoanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Thong_Ke_Bao_Cao();
            form.Show();
        }
        private void quảnLýVéThángToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Quan_Ly_Ve_Thang();
            form.Show();
        }
        private void anhtoancanhxecheck_Click(object sender, EventArgs e)
        {
            // mở xem lớn, tuỳ bạn xử lý thêm
        }
        private void ApplyMenuPermissions()
        {
            if (menu == null) return;
            menu.Visible = true;

            // 1. Lấy trạng thái của TẤT CẢ các mục menu
            bool hasQLTK = quảnLýTàiKhoảnToolStripMenuItem != null;
            bool hasBieuPhi = quảnLýBiểuPhíToolStripMenuItem != null;
            bool hasDoanhThu = quảnLýDoanhThuToolStripMenuItem != null;
            bool hasVeThang = quảnLýVéThángToolStripMenuItem != null;
            bool hasNhatKy = nhậtKýHệThốngToolStripMenuItem != null;
            bool hasXeTrongBai = quảnLýXeTrongBãiToolStripMenuItem != null;
            bool hasQLCong = quảnLýCổngToolStripMenuItem != null;
            bool hasCauHinhCong = cấuHìnhCổngToolStripMenuItem != null;

            // 2. Ẩn tất cả theo mặc định (nguyên tắc an toàn: "deny by default")
            if (hasQLTK) quảnLýTàiKhoảnToolStripMenuItem.Visible = false;
            if (hasBieuPhi) quảnLýBiểuPhíToolStripMenuItem.Visible = false;
            if (hasDoanhThu) quảnLýDoanhThuToolStripMenuItem.Visible = false;
            if (hasVeThang) quảnLýVéThángToolStripMenuItem.Visible = false;
            if (hasNhatKy) nhậtKýHệThốngToolStripMenuItem.Visible = false;
            if (hasXeTrongBai) quảnLýXeTrongBãiToolStripMenuItem.Visible = false;
            if (hasQLCong) quảnLýCổngToolStripMenuItem.Visible = false;
            if (hasCauHinhCong) cấuHìnhCổngToolStripMenuItem.Visible = false;

            // 3. Phân quyền dựa trên vai trò
            if (string.Equals(_role, Roles.Quantrivien, StringComparison.OrdinalIgnoreCase))
            {
                if (hasQLTK) quảnLýTàiKhoảnToolStripMenuItem.Visible = true;
                if (hasBieuPhi) quảnLýBiểuPhíToolStripMenuItem.Visible = true;
                if (hasDoanhThu) quảnLýDoanhThuToolStripMenuItem.Visible = true;
                if (hasVeThang) quảnLýVéThángToolStripMenuItem.Visible = true;
                if (hasNhatKy) nhậtKýHệThốngToolStripMenuItem.Visible = true;
                if (hasXeTrongBai) quảnLýXeTrongBãiToolStripMenuItem.Visible = true;
                if (hasQLCong) quảnLýCổngToolStripMenuItem.Visible = true;
                if (hasCauHinhCong) cấuHìnhCổngToolStripMenuItem.Visible = true;
            }
            else if (string.Equals(_role, Roles.Quanlyvethang, StringComparison.OrdinalIgnoreCase))
            {
                if (hasBieuPhi) quảnLýBiểuPhíToolStripMenuItem.Visible = true;
                if (hasDoanhThu) quảnLýDoanhThuToolStripMenuItem.Visible = true;
                if (hasVeThang) quảnLýVéThángToolStripMenuItem.Visible = true;
                if (hasXeTrongBai) quảnLýXeTrongBãiToolStripMenuItem.Visible = true;
                if (hasNhatKy) nhậtKýHệThốngToolStripMenuItem.Visible = true;
            }
            else if (string.Equals(_role, Roles.NhanVien, StringComparison.OrdinalIgnoreCase))
            {
                if (hasXeTrongBai) quảnLýXeTrongBãiToolStripMenuItem.Visible = true;
                if (hasNhatKy) nhậtKýHệThốngToolStripMenuItem.Visible = true;
            }
            else
            {
                // Các vai trò khác hoặc không xác định: Ẩn toàn bộ menu
                menu.Visible = false;
            }
        }
        private int GetDefaultVehicleTypeId(int gateId)
        {
            if (gateId <= 0) return 1; // Fallback an toàn nếu ID cổng không hợp lệ
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "SELECT TOP 1 DefaultVehicleTypeId FROM Gates WHERE GateId=@id AND IsActive=1", conn);
                cmd.Parameters.AddWithValue("@id", gateId);
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 1; // Giả định ID 1 (Xe máy) là fallback
            }
            catch (Exception ex)
            {
                Console.WriteLine("Không thể đọc DefaultVehicleTypeId: " + ex.Message);
                return 1;
            }
        }
        private void Quan_Ly_Vao_Ra_FormClosed(object sender, FormClosedEventArgs e)
        {
            _streamIn?.SignalToStop();
            _streamOut?.SignalToStop();
            if (!_isRestarting) // <-- THÊM ĐIỀU KIỆN IF NÀY
            {
                Application.Restart();
            }
        }
        private void nhậtKýHệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Nhat_Ky_He_Thong();
            form.Show();
        }
        private void quảnLýCổngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Quan_Ly_Cong();
            form.Show();
        }
        private void cấuHìnhCổngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Cau_Hinh_Cong();

            // Dùng ShowDialog() để đợi người dùng thao tác xong
            // và kiểm tra xem họ có nhấn LƯU hay không
            if (form.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Cấu hình cổng đã được thay đổi. Ứng dụng sẽ khởi động lại.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _isRestarting = true;
                Application.Restart(); // Dòng này sẽ tự động khởi động lại ứng dụng
            }
            else
            {
                // Nếu người dùng không lưu mà chỉ tắt form, khởi động lại camera
                if (_streamIn?.IsRunning == false) _streamIn.Start();
                if (_streamOut?.IsRunning == false) _streamOut.Start();
            }
        }
        private void ResetOutInfo()
        {
            // Cột RA
            biensoxera.Text = "";
            tongtien.Text = "";
            tbloaivera.Text = "";
            tbthoigianra.Text = "";
            anhtoancanhxera.Image?.Dispose();
            anhtoancanhxera.Image = null;
            anhbienxera.Image?.Dispose();
            anhbienxera.Image = null;
            lblStatusOut.Text = "...";
            lblStatusOut.ForeColor = Color.Blue;

            // Cột VÀO (khi hiển thị thông tin xe khớp)
            //tbthoigianvao.Text = "";
            //tbloaivevao.Text = "";
            ResetCheckInfo();
        }
        private void ResetInInfo()
        {
            biensoxevao.Text = "";
            tbthoigianvao.Text = "";
            tbloaivevao.Text = "";
            anhtoancanhxevao.Image?.Dispose();
            anhtoancanhxevao.Image = null;
            anhbienxevao.Image?.Dispose();
            anhbienxevao.Image = null;
            lblStatusIn.Text = "...";
            lblStatusIn.ForeColor = Color.Blue;
        }
        private void quảnLýXeTrongBãiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new Quan_Ly_Xe_Trong_Bai();
            form.Show();
        }
    }
}   
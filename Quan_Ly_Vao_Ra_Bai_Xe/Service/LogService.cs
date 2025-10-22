using Newtonsoft.Json;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class LogService
    {
        private static readonly object _lock = new();
        private static readonly string LogDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        private static readonly string ImgDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

        // chỉ dán thay thế 2 hàm dưới trong LogService.cs

        public static void WriteEvent(EventLog e)
        {
            try
            {
                EventLogRepo.Insert(e);
            }
            catch
            {
                Directory.CreateDirectory(LogDir);
                var path = Path.Combine(LogDir, $"event_{DateTime.Now:yyyy-MM-dd}.jsonl");
                AppendLine(path, e);
            }
        }

        public static void WriteAudit(AuditLog a)
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                // Lưu các trường tường minh theo schema mới: Ts, Username, Action, Details
                var details = JsonConvert.SerializeObject(new
                {
                    a.Entity,
                    a.Before,
                    a.After,
                    a.Reason
                }, Formatting.None);

                using var cmd = new SqlCommand(@"
            INSERT INTO AuditLogs (Ts, Username, Action, Details)
            VALUES (@Ts, @User, @Action, @Details);", conn);
                cmd.Parameters.AddWithValue("@Ts", a?.Ts == default ? DateTime.Now : a.Ts);
                cmd.Parameters.AddWithValue("@User", (object?)a?.User ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Action", (object?)a?.Action ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Details", (object?)details ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                Directory.CreateDirectory(LogDir);
                var path = Path.Combine(LogDir, $"audit_{DateTime.Now:yyyy-MM-dd}.jsonl");
                AppendLine(path, a);
            }
        }

        private static void AppendLine(string path, object obj)
        {
            var line = JsonConvert.SerializeObject(obj, Formatting.None);
            lock (_lock)
                File.AppendAllText(path, line + Environment.NewLine, Encoding.UTF8);
        }

        /// <summary>
        /// Lưu ảnh gốc vào images/{in|out}/yyyy-MM-dd/xxx.jpg và tạo thumbnail 320px
        /// </summary>
        public static ImageInfo SaveImageWithThumb(Bitmap bmp, Direction dir, string fileStem /*không kèm đuôi*/)
        {
            var dayFolder = Path.Combine(ImgDir, dir == Direction.IN ? "in" : "out", DateTime.Now.ToString("yyyy-MM-dd"));
            Directory.CreateDirectory(dayFolder);

            string path = Path.Combine(dayFolder, $"{fileStem}.jpg");
            string thumb = Path.Combine(dayFolder, $"{fileStem}_thumb.jpg");

            // Lưu ảnh gốc
            bmp.Save(path, ImageFormat.Jpeg);

            // Tạo thumbnail ~320px theo cạnh dài
            using var resized = ResizeKeepRatio(bmp, 320);
            resized.Save(thumb, ImageFormat.Jpeg);

            // Chuẩn hoá thành đường dẫn tương đối để hiển thị an toàn
            string rel(string abs) => abs.Replace(AppDomain.CurrentDomain.BaseDirectory, "").TrimStart(Path.DirectorySeparatorChar);

            return new ImageInfo { Path = rel(path), Thumb = rel(thumb) };
        }

        private static Bitmap ResizeKeepRatio(Image src, int targetLongSide)
        {
            int w = src.Width, h = src.Height;
            double scale = (w >= h) ? (targetLongSide / (double)w) : (targetLongSide / (double)h);
            if (scale > 1.0) scale = 1.0; // không phóng to

            int nw = Math.Max(1, (int)Math.Round(w * scale));
            int nh = Math.Max(1, (int)Math.Round(h * scale));

            var bmp = new Bitmap(nw, nh);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, 0, 0, nw, nh);
            return bmp;
        }

        /// <summary>
        /// Trả về đường dẫn tuyệt đối từ đường dẫn tương đối đã lưu trong log
        /// </summary>
        public static string ToAbsolute(string relative)
        {
            if (string.IsNullOrWhiteSpace(relative)) return null;
            var abs = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relative);
            return abs;
        }
    }
}

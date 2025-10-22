using System;
using System.Collections.Concurrent;
using System.Linq;
using Quan_Ly_Vao_Ra_Bai_Xe.Models; // <-- Thêm dòng này để nhận diện CacheItem

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class VehicleCache
    {
        private static int _idCounter = 0;
        private static readonly ConcurrentDictionary<int, CacheItem> _cache = new();

        public static int AddVehicle(string plate, string imagePath, byte[] cropBytes)
        {
            // Sử dụng Interlocked để tăng biến đếm một cách an toàn trong môi trường đa luồng
            int newId = System.Threading.Interlocked.Increment(ref _idCounter);
            _cache[newId] = new CacheItem
            {
                Id = newId,
                Plate = plate,
                ImagePath = imagePath,
                CropBytes = cropBytes,
                TimeIn = DateTime.Now
            };
            return newId;
        }

        // ### BƯỚC 3.4: SỬA HÀM RELOAD ĐỂ NHẬN CROPBYTES ###
        /// <summary>
        /// Nạp lại thông tin xe từ database vào cache khi khởi động.
        /// PHIÊN BẢN ĐÃ SỬA LỖI
        /// </summary>
        /// <param name="plate">Biển số xe.</param>
        /// <param name="timeIn">Thời gian vào gốc từ database.</param>
        /// <param name="imagePath">Đường dẫn ảnh gốc.</param>
        /// <param name="cropBytes">Ảnh crop biển số từ database.</param>
        public static void ReloadVehicle(string plate, DateTime timeIn, string imagePath, byte[] cropBytes)
        {
            // Kiểm tra xem xe đã tồn tại trong cache chưa, dựa trên biển số đã được chuẩn hóa
            if (_cache.Values.Any(v => NormalizePlate(v.Plate) == NormalizePlate(plate)))
            {
                return; // Tránh thêm trùng lặp nếu có lỗi logic
            }

            // Lấy ID mới một cách an toàn
            var newId = System.Threading.Interlocked.Increment(ref _idCounter);

            // Tạo một đối tượng CacheItem mới và thêm vào _cache
            var vehicle = new CacheItem
            {
                Id = newId,
                Plate = plate,
                TimeIn = timeIn, // <-- Sử dụng thời gian vào từ database
                ImagePath = imagePath,
                // ### BƯỚC 3.5: LƯU CROPBYTES VÀO CACHE ###
                CropBytes = cropBytes // Nạp lại ảnh crop từ DB
            };
            _cache.TryAdd(newId, vehicle);
        }

        public static CacheItem FindByPlate(string plate)
        {
            if (string.IsNullOrEmpty(plate)) return null;

            string normalized = NormalizePlate(plate);
            // Tìm kiếm trong dictionary một cách hiệu quả hơn
            return _cache.Values.FirstOrDefault(c => NormalizePlate(c.Plate) == normalized);
        }

        public static bool Remove(int id, out CacheItem item)
        {
            return _cache.TryRemove(id, out item);
        }

        private static string NormalizePlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return string.Empty;

            var sb = new System.Text.StringBuilder(plate.Length);
            foreach (var ch in plate)
            {
                if (char.IsLetterOrDigit(ch))
                {
                    sb.Append(char.ToUpperInvariant(ch));
                }
            }
            return sb.ToString();
        }
    }
}
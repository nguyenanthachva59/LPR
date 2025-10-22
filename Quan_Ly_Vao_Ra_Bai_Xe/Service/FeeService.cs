// File: Service/FeeService.cs (THAY THẾ TOÀN BỘ)
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient; // Thêm using này

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public class BieuPhi
    {
        public int Id { get; set; }
        // #-- SỬA --#
        public int VehicleTypeId { get; set; }
        public string ThoiGian { get; set; } = "";
        public decimal Gia { get; set; }
    }

    public static class FeeService
    {
        private static List<BieuPhi> _fees = new();
        static FeeService() { LoadFees(); }

        public static void LoadFees()
        {
            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                // #-- SỬA --# : Lấy về VehicleTypeId
                var cmd = new SqlCommand(@"
                    SELECT FeeId AS Id, VehicleTypeId, TimeBand AS ThoiGian, Price AS Gia
                    FROM FeesPerHour WHERE IsActive = 1;", conn);
                using var reader = cmd.ExecuteReader();
                var list = new List<BieuPhi>();
                while (reader.Read())
                {
                    var item = new BieuPhi
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        // #-- SỬA --# : Đọc ID
                        VehicleTypeId = reader.GetInt32(reader.GetOrdinal("VehicleTypeId")),
                        ThoiGian = reader["ThoiGian"]?.ToString() ?? string.Empty,
                        Gia = reader.GetDecimal(reader.GetOrdinal("Gia"))
                    };
                    list.Add(item);
                }
                _fees = list;
            }
            catch { _fees = new List<BieuPhi>(); }
        }

        /// <summary>
        /// Tính phí gửi xe với logic mới, sử dụng ID loại xe.
        /// </summary>
        // #-- SỬA --# : Thay đổi chữ ký hàm từ string sang int
        public static decimal CalculateFee(int vehicleTypeId, DateTime timeIn, DateTime timeOut)
        {
            if (timeOut <= timeIn) return 0;

            var totalDuration = timeOut - timeIn;

            // --- TRƯỜNG HỢP 1: Gửi xe dưới hoặc bằng 24 giờ ---
            if (totalDuration.TotalHours <= 24)
            {
                decimal maxRateFound = 0;
                DateTime cursor = timeIn;

                while (cursor < timeOut)
                {
                    // #-- SỬA --# : Truyền ID vào TimeSlotFeeService
                    // Lưu ý: Bro cũng cần sửa TimeSlotFeeService.GetRateFor để nhận ID
                    decimal? currentRate = TimeSlotFeeService.GetRateFor(vehicleTypeId, cursor.TimeOfDay);

                    if (currentRate.HasValue && currentRate.Value > maxRateFound)
                    {
                        maxRateFound = currentRate.Value;
                    }
                    cursor = cursor.AddMinutes(30);
                }

                if (maxRateFound == 0)
                {
                    LoadFees();
                    // #-- SỬA --# : So sánh bằng VehicleTypeId
                    var ruleLuot = _fees.FirstOrDefault(r => r.VehicleTypeId == vehicleTypeId &&
                                                            (r.ThoiGian ?? "").Trim().ToLowerInvariant().Contains("lượt"));
                    if (ruleLuot != null) return ruleLuot.Gia;
                }

                return maxRateFound;
            }
            // --- TRƯỜNG HỢP 2: Gửi xe trên 24 giờ ---
            else
            {
                // #-- SỬA --# : Lọc theo VehicleTypeId
                var allRatesForVehicle = TimeSlotFeeService.GetAll()
                                            .Where(s => s.VehicleTypeId == vehicleTypeId && s.IsActive)
                                            .Select(s => s.PricePerHour)
                                            .ToList();

                if (!allRatesForVehicle.Any())
                {
                    LoadFees();
                    var ruleLuot = _fees.FirstOrDefault(r => r.VehicleTypeId == vehicleTypeId &&
                                                            (r.ThoiGian ?? "").Trim().ToLowerInvariant().Contains("lượt"));
                    return ruleLuot?.Gia ?? 0;
                }

                decimal maxDailyRate = allRatesForVehicle.Max();
                int fullDays = (int)Math.Floor(totalDuration.TotalDays);
                decimal feeForFullDays = fullDays * maxDailyRate;

                DateTime remainingTimeStart = timeIn.AddDays(fullDays);
                decimal feeForRemainingTime = 0;

                if (remainingTimeStart < timeOut)
                {
                    // Gọi đệ quy với ID
                    feeForRemainingTime = CalculateFee(vehicleTypeId, remainingTimeStart, timeOut);
                }

                return feeForFullDays + feeForRemainingTime;
            }
        }
    }
}
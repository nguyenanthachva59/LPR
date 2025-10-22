using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public class FeeTimeSlotRow
    {
        public int SlotId { get; set; }
        // #-- SỬA --# : Chuyển sang ID
        public int VehicleTypeId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal PricePerHour { get; set; }
        public bool IsActive { get; set; } = true;

        // Thuộc tính để hiển thị tên, lấy từ JOIN
        public string VehicleTypeName { get; set; } = "";
    }

    public static class TimeSlotFeeService
    {
        private static List<FeeTimeSlotRow> _slots = new();

        static TimeSlotFeeService() { Load(); }

        public static List<FeeTimeSlotRow> GetAll(bool includeInactive = false)
        {
            Load();
            var q = includeInactive ? _slots : _slots.Where(x => x.IsActive);
            return q.OrderBy(x => x.VehicleTypeName)
                    .ThenBy(x => x.StartTime)
                    .ToList();
        }

        public static void Load()
        {
            var list = new List<FeeTimeSlotRow>();
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : Thêm JOIN để lấy TypeName
            using var cmd = new SqlCommand(
                @"SELECT f.SlotId, f.VehicleTypeId, vt.TypeName AS VehicleTypeName, f.StartTime, f.EndTime, f.PricePerHour, f.IsActive
                  FROM FeeTimeSlots f
                  LEFT JOIN VehicleTypes vt ON f.VehicleTypeId = vt.VehicleTypeId", conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new FeeTimeSlotRow
                {
                    SlotId = rd.GetInt32(rd.GetOrdinal("SlotId")),
                    // #-- SỬA --# : Đọc ID và Name
                    VehicleTypeId = rd.GetInt32(rd.GetOrdinal("VehicleTypeId")),
                    VehicleTypeName = rd["VehicleTypeName"]?.ToString() ?? "",
                    StartTime = (TimeSpan)rd["StartTime"],
                    EndTime = (TimeSpan)rd["EndTime"],
                    PricePerHour = Convert.ToDecimal(rd["PricePerHour"]),
                    IsActive = Convert.ToBoolean(rd["IsActive"]),
                });
            }
            _slots = list;
        }

        public static int Add(FeeTimeSlotRow item)
        {
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : INSERT vào cột VehicleTypeId
            using var cmd = new SqlCommand(
                @"INSERT INTO FeeTimeSlots (VehicleTypeId, StartTime, EndTime, PricePerHour, IsActive)
                  VALUES (@VehicleTypeId, @StartTime, @EndTime, @PricePerHour, 1);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

            cmd.Parameters.AddWithValue("@VehicleTypeId", item.VehicleTypeId);
            cmd.Parameters.AddWithValue("@StartTime", item.StartTime);
            cmd.Parameters.AddWithValue("@EndTime", item.EndTime);
            cmd.Parameters.AddWithValue("@PricePerHour", item.PricePerHour);

            var newId = (int)cmd.ExecuteScalar();
            Load(); // Nạp lại cache
            return newId;
        }

        public static void Update(FeeTimeSlotRow item)
        {
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : UPDATE cột VehicleTypeId
            using var cmd = new SqlCommand(
                @"UPDATE FeeTimeSlots
                  SET VehicleTypeId=@VehicleTypeId, StartTime=@StartTime, EndTime=@EndTime,
                      PricePerHour=@PricePerHour, UpdatedAt=SYSUTCDATETIME()
                  WHERE SlotId=@SlotId;", conn);

            cmd.Parameters.AddWithValue("@VehicleTypeId", item.VehicleTypeId);
            cmd.Parameters.AddWithValue("@StartTime", item.StartTime);
            cmd.Parameters.AddWithValue("@EndTime", item.EndTime);
            cmd.Parameters.AddWithValue("@PricePerHour", item.PricePerHour);
            cmd.Parameters.AddWithValue("@SlotId", item.SlotId);

            cmd.ExecuteNonQuery();
            Load(); // Nạp lại cache
        }

        public static void Delete(int slotId, bool softDelete = true)
        {
            using var conn = SqlHelper.GetOpenConnection();
            if (softDelete)
            {
                using var cmd = new SqlCommand(
                    @"UPDATE FeeTimeSlots
                      SET IsActive=0, UpdatedAt=SYSUTCDATETIME()
                      WHERE SlotId=@SlotId;", conn);
                cmd.Parameters.AddWithValue("@SlotId", slotId);
                cmd.ExecuteNonQuery();

                var exist = _slots.FirstOrDefault(x => x.SlotId == slotId);
                if (exist != null) exist.IsActive = false;
            }
            else
            {
                using var cmd = new SqlCommand("DELETE FROM FeeTimeSlots WHERE SlotId=@SlotId;", conn);
                cmd.Parameters.AddWithValue("@SlotId", slotId);
                cmd.ExecuteNonQuery();

                _slots.RemoveAll(x => x.SlotId == slotId);
            }
        }

        public static bool IsOverlapped(int vehicleTypeId, TimeSpan newStart, TimeSpan newEnd, int? ignoreSlotId = null)
        {
            Load();
            // #-- SỬA --# : So sánh bằng VehicleTypeId
            var sameType = _slots.Where(s =>
                s.IsActive &&
                s.VehicleTypeId == vehicleTypeId &&
                (!ignoreSlotId.HasValue || s.SlotId != ignoreSlotId.Value));

            foreach (var s in sameType)
            {
                if (IsRangeOverlap(newStart, newEnd, s.StartTime, s.EndTime))
                    return true;
            }
            return false;
        }
        private static bool IsRangeOverlap(TimeSpan s1, TimeSpan e1, TimeSpan s2, TimeSpan e2)
        {
            static IEnumerable<(TimeSpan A, TimeSpan B)> Expand(TimeSpan s, TimeSpan e)
            {
                // Nếu là khoảng thời gian bình thường trong ngày (VD: 06:00 -> 18:00)
                if (s < e)
                {
                    yield return (s, e);
                }
                // Nếu là khoảng qua đêm (VD: 22:00 -> 06:00)
                else if (s > e)
                {
                    // Khúc 1: Từ lúc bắt đầu đến nửa đêm
                    yield return (s, TimeSpan.FromDays(1));

                    // Khúc 2: Từ nửa đêm đến lúc kết thúc.
                    // FIX: Chỉ tạo khúc này nếu thời gian kết thúc > 0,
                    //      tránh tạo ra khoảng rỗng (00:00 -> 00:00) gây lỗi.
                    if (e > TimeSpan.Zero)
                    {
                        yield return (TimeSpan.Zero, e);
                    }
                }
                // Nếu s == e, đây là một khoảng rỗng, không cần làm gì cả.
            }

            static bool SegOverlap((TimeSpan A, TimeSpan B) u, (TimeSpan A, TimeSpan B) v)
            {
                // Logic kiểm tra trùng lặp cho 2 khoảng thời gian đơn giản
                // Trùng nhau khi điểm bắt đầu của khoảng này nằm trước điểm kết thúc của khoảng kia
                return u.A < v.B && v.A < u.B;
            }

            // Áp dụng logic kiểm tra cho tất cả các "khúc" thời gian đã được tách ra
            foreach (var seg1 in Expand(s1, e1))
            {
                foreach (var seg2 in Expand(s2, e2))
                {
                    if (SegOverlap(seg1, seg2))
                    {
                        return true; // Tìm thấy trùng lặp
                    }
                }
            }

            return false; // Không có trùng lặp
        }

        public static decimal? GetRateFor(int vehicleTypeId, TimeSpan timeOfDay)
        {
            Load();
            // #-- SỬA --# : So sánh bằng VehicleTypeId
            var rules = _slots.Where(s => s.IsActive && s.VehicleTypeId == vehicleTypeId).ToList();
            foreach (var r in rules)
            {
                if (IsPointInRange(timeOfDay, r.StartTime, r.EndTime))
                    return r.PricePerHour;
            }
            return null;
        }

        private static bool IsPointInRange(TimeSpan t, TimeSpan s, TimeSpan e)
        {
            return s <= e ? (t >= s && t < e) : (t >= s || t < e);
        }
    }
}

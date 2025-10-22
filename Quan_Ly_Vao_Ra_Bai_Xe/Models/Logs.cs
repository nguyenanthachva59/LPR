using System;
using System.Collections.Generic;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Models
{
    public enum LogType { EVENT, ALERT, AUDIT }
    public enum Direction { IN, OUT }
    public enum TicketType { monthly, hourly, free, unknown }
    // Ghi chú: Enum VehicleType không còn được dùng trực tiếp trong EventLog nữa.

    public class ImageInfo
    {
        public string Path { get; set; }
        public string Thumb { get; set; }
    }

    // Nhật ký sự kiện vào/ra (EVENT/ALERT)
    public class EventLog
    {
        // --- CÁC CỘT LƯU TRONG DATABASE ---
        public DateTime Ts { get; set; }
        public LogType Type { get; set; }
        public Direction Direction { get; set; }
        public string SessionId { get; set; }
        public string Plate { get; set; }
        public string PlateRead { get; set; }
        public bool LprOk { get; set; }
        public int Fee { get; set; }
        public string Note { get; set; }
        public ImageInfo Image { get; set; }
        public List<string> Anomalies { get; set; } = new();

        // #-- SỬA --# : Thay thế các chuỗi/enum bằng các khóa ngoại (ID)
        public int? VehicleTypeId { get; set; }
        public int? GateId { get; set; }
        public int? EmployeeId { get; set; }
        public TicketType TicketType { get; set; } // Giữ lại enum vì đây là loại vé, không phải bảng danh mục

        // --- CÁC THUỘC TÍNH CHỈ DÙNG ĐỂ HIỂN THỊ (LẤY TỪ LỆNH JOIN) ---
        public string VehicleTypeName { get; set; }
        public string GateName { get; set; }
        public string EmployeeName { get; set; }
    }

    // Nhật ký audit (thao tác người dùng)
    public class AuditLog
    {
        public DateTime Ts { get; set; }
        public LogType Type { get; set; } = LogType.AUDIT;
        public string User { get; set; }
        public string Action { get; set; }
        public string Entity { get; set; }
        public object Before { get; set; }
        public object After { get; set; }
        public string Reason { get; set; }
    }
}

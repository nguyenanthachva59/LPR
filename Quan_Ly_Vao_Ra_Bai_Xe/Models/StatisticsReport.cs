// File: Models/StatisticsReport.cs
using System.Collections.Generic;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Models
{
    // Dùng để hiển thị chi tiết trong các DataGridView
    public class VehicleStats
    {
        public string LoaiXe { get; set; }
        public int SoLuotVao { get; set; }
        public int SoLuotRa { get; set; }
        public decimal DoanhThu { get; set; } // Sẽ chỉ chứa doanh thu vé lượt
    }

    // Model chính chứa tất cả các chỉ số cho báo cáo
    public class StatisticsReport
    {
        // KPI cho vé lượt
        public decimal TongDoanhThuVeLuot { get; set; }
        public int TongLuotVao { get; set; }
        public int TongLuotRa { get; set; }

        // KPI cho vé tháng
        public decimal TongDoanhThuVeThang { get; set; }
        public int SoVeThangMoi { get; set; }

        // KPI chung
        public int XeDangTrongBai { get; set; }
        public decimal TongDoanhThu => TongDoanhThuVeLuot + TongDoanhThuVeThang; // Tự tính tổng

        // Dữ liệu chi tiết cho các bảng
        public List<VehicleStats> ThongKeTheoLoaiXe { get; set; } = new();
    }
}
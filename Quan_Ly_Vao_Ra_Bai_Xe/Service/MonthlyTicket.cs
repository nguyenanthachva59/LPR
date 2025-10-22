// File: Models/MonthlyTicket.cs (TẠO MỚI HOẶC THAY THẾ)
using System;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Models
{
    public class MonthlyTicket
    {
        public int MonthlyTicketId { get; set; }
        public string CCCD { get; set; }
        public string ChuXe { get; set; }
        public string BienSo { get; set; }
        public string MauXe { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }

        // #-- SỬA --# : Chuyển từ string sang int
        public int VehicleTypeId { get; set; }

        // Thuộc tính để hiển thị tên trên DataGridView
        public string VehicleTypeName { get; set; }
    }
}
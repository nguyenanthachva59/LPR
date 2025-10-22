// Models/RevenueRecord.cs
using System;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Models
{
    public class RevenueRecord
    {
        public DateTime Time { get; set; }   // mốc thời gian gộp (giờ/ngày)
        public int Count { get; set; }       // số lượt xe
        public decimal Total { get; set; }   // tổng doanh thu
    }
}

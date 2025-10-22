// File: Service/MonthlyTicketService.cs (THAY THẾ TOÀN BỘ)
using Quan_Ly_Vao_Ra_Bai_Xe.Models; // #-- THÊM --# : Thêm using này
using System;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class MonthlyTicketService
    {
        public static bool IsMonthlyPlate(string plate, out MonthlyTicket ticket)
        {
            ticket = null;
            if (string.IsNullOrWhiteSpace(plate)) return false;

            var t = MonthlyTicketRepo.FindActiveByPlate(plate);
            if (t == null || !t.IsActive) return false;

            // Nếu bạn dùng hạn vé: StartDate/EndDate
            var now = DateTime.Today;
            if (t.StartDate.HasValue && t.StartDate.Value.Date > now) return false;
            if (t.EndDate.HasValue && t.EndDate.Value.Date < now) return false;

            ticket = t;
            return true;
        }
    }
}
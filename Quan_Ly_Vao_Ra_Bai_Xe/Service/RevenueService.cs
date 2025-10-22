// File: Services/RevenueService.cs (THAY THẾ TOÀN BỘ)
using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Services
{
    public class RevenueService
    {
        // Giả định TransactionService tồn tại, nếu không có thì có thể xóa đi
        private readonly TransactionService _tx;

        public RevenueService(TransactionService tx)
        {
            _tx = tx;
        }

        public StatisticsReport GetStatistics(DateTime from, DateTime to)
        {
            var report = new StatisticsReport();
            to = to.Date.AddDays(1).AddTicks(-1);

            string query = @"
                -- 1. Tính toán cho VÉ LƯỢT (dùng VehicleTypeId)
                SELECT VehicleTypeId, COUNT(*) AS SoLuotRa, SUM(Fee) AS DoanhThuLuot
                INTO #ThongKeRa_Luot
                FROM Transactions
                WHERE ExitTime BETWEEN @from AND @to AND VehicleTypeId IS NOT NULL AND CardType <> 'monthly'
                GROUP BY VehicleTypeId;

                SELECT VehicleTypeId, COUNT(*) AS SoLuotVao
                INTO #ThongKeVao_Luot
                FROM Transactions
                WHERE EntryTime BETWEEN @from AND @to AND VehicleTypeId IS NOT NULL AND CardType <> 'monthly'
                GROUP BY VehicleTypeId;

                -- #-- SỬA LỖI --# : Đọc doanh thu vé tháng từ bảng MonthlyTicketPayments
                -- 2. Tính toán cho VÉ THÁNG
                SELECT COUNT(*) AS SoVeThangMoi, ISNULL(SUM(Fee), 0) AS DoanhThuThang
                INTO #ThongKe_Thang
                FROM MonthlyTicketPayments -- <-- THAY ĐỔI BẢNG TỪ Transactions
                WHERE PaymentDate BETWEEN @from AND @to; -- <-- THAY ĐỔI CỘT TỪ ExitTime

                -- 3. Trả về bảng chi tiết (JOIN với VehicleTypes để lấy TÊN)
                SELECT
                    vt.TypeName AS LoaiXe,
                    ISNULL(V.SoLuotVao, 0) AS SoLuotVao,
                    ISNULL(R.SoLuotRa, 0) AS SoLuotRa,
                    ISNULL(R.DoanhThuLuot, 0) AS DoanhThu
                FROM #ThongKeRa_Luot R 
                FULL OUTER JOIN #ThongKeVao_Luot V ON R.VehicleTypeId = V.VehicleTypeId
                LEFT JOIN VehicleTypes vt ON vt.VehicleTypeId = ISNULL(R.VehicleTypeId, V.VehicleTypeId)
                WHERE vt.TypeName IS NOT NULL;

                -- 4. Trả về các chỉ số KPI tổng hợp (không đổi)
                SELECT
                    (SELECT ISNULL(SUM(SoLuotVao), 0) FROM #ThongKeVao_Luot) AS TongLuotVao,
                    (SELECT ISNULL(SUM(SoLuotRa), 0) FROM #ThongKeRa_Luot) AS TongLuotRa,
                    (SELECT ISNULL(SUM(DoanhThuLuot), 0) FROM #ThongKeRa_Luot) AS TongDoanhThuVeLuot,
                    (SELECT SoVeThangMoi FROM #ThongKe_Thang) AS SoVeThangMoi,
                    (SELECT DoanhThuThang FROM #ThongKe_Thang) AS TongDoanhThuVeThang;
                
                -- 5. Trả về số xe đang trong bãi (không đổi)
                SELECT COUNT(*) AS XeDangTrongBai FROM Sessions WHERE Status = 'Open';

                -- Dọn dẹp
                DROP TABLE #ThongKeRa_Luot;
                DROP TABLE #ThongKeVao_Luot;
                DROP TABLE #ThongKe_Thang;";

            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);

                using var reader = cmd.ExecuteReader();

                // Đọc kết quả 3: Bảng chi tiết vé lượt
                while (reader.Read())
                {
                    report.ThongKeTheoLoaiXe.Add(new VehicleStats
                    {
                        LoaiXe = reader["LoaiXe"].ToString(),
                        SoLuotVao = Convert.ToInt32(reader["SoLuotVao"]),
                        SoLuotRa = Convert.ToInt32(reader["SoLuotRa"]),
                        DoanhThu = Convert.ToDecimal(reader["DoanhThu"])
                    });
                }

                // Đọc kết quả 4: Các chỉ số KPI tổng
                if (reader.NextResult() && reader.Read())
                {
                    report.TongLuotVao = Convert.ToInt32(reader["TongLuotVao"]);
                    report.TongLuotRa = Convert.ToInt32(reader["TongLuotRa"]);
                    report.TongDoanhThuVeLuot = Convert.ToDecimal(reader["TongDoanhThuVeLuot"]);
                    report.SoVeThangMoi = Convert.ToInt32(reader["SoVeThangMoi"]);
                    report.TongDoanhThuVeThang = Convert.ToDecimal(reader["TongDoanhThuVeThang"]);
                }

                // Đọc kết quả 5: Số xe trong bãi
                if (reader.NextResult() && reader.Read())
                {
                    report.XeDangTrongBai = Convert.ToInt32(reader["XeDangTrongBai"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nghiêm trọng khi truy vấn dữ liệu thống kê: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return report;
        }

        // --- CÁC HÀM BÊN DƯỚI GIỮ NGUYÊN ---
        public List<RevenueRecord> ByHour(DateTime date)
        {
            var list = _tx.GetByDate(date);
            var grouped = list
                .GroupBy(t => new DateTime(t.exitTime.Year, t.exitTime.Month, t.exitTime.Day, t.exitTime.Hour, 0, 0))
                .OrderBy(g => g.Key)
                .Select(g => new RevenueRecord
                {
                    Time = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(x => x.fee)
                })
                .ToList();
            return grouped;
        }

        public List<RevenueRecord> ByDay(int year, int month)
        {
            var list = _tx.GetByMonth(year, month);
            var grouped = list
                .GroupBy(t => t.exitTime.Date)
                .OrderBy(g => g.Key)
                .Select(g => new RevenueRecord
                {
                    Time = g.Key,
                    Count = g.Count(),
                    Total = g.Sum(x => x.fee)
                })
                .ToList();
            return grouped;
        }

        public decimal TotalOfDate(DateTime date) => _tx.GetByDate(date).Sum(x => x.fee);

        public decimal TotalOfMonth(int year, int month) => _tx.GetByMonth(year, month).Sum(x => x.fee);

        public List<Transaction> Search(IEnumerable<Transaction> source, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return source.ToList();
            keyword = keyword.Trim().ToLowerInvariant();
            return source.Where(t =>
                    (!string.IsNullOrEmpty(t.plate) && t.plate.ToLowerInvariant().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(t.plate) && t.plate.ToLowerInvariant().Contains(keyword))
                ).ToList();
        }
    }
}
// Services/TransactionService.cs  — SQL-first, no JsonRepository
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;
using Quan_Ly_Vao_Ra_Bai_Xe.Service;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Services
{
    public class TransactionService
    {
        // Mở file: TransactionService.cs

        public List<Transaction> GetAll() // Hoặc GetByDate, GetByMonth
        {
            var transactions = new List<Transaction>();
            try
            {
                using var conn = SqlHelper.GetOpenConnection();

                // SỬA CÂU LỆNH SQL: Chỉ lấy dữ liệu từ bảng Transactions,
                // không JOIN với bảng Gates ở đây.
                const string query = @"
            SELECT 
                TransactionId, 
                IdCode, 
                Plate, 
                CardType, 
                EntryTime, 
                ExitTime, 
                GateIn, 
                GateOut, 
                Fee 
            FROM Transactions";

                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var transaction = new Transaction
                    {
                        // Đảm bảo rằng bạn đang đọc đúng các cột từ bảng Transactions
                        id = reader["IdCode"]?.ToString(),
                        plate = reader["Plate"].ToString(),
                        cardType = reader["CardType"].ToString(),
                        entryTime = Convert.ToDateTime(reader["EntryTime"]),
                        exitTime = Convert.ToDateTime(reader["ExitTime"]),
                        gateIn = reader["GateIn"]?.ToString(),     // Lấy đúng GateName
                        gateOut = reader["GateOut"]?.ToString(),   // Lấy đúng GateName
                        fee = Convert.ToDecimal(reader["Fee"])
                    };
                    transactions.Add(transaction);
                }
            }
            catch (Exception ex)
            {
                // Ghi lại lỗi hoặc hiển thị thông báo
                MessageBox.Show("Lỗi khi tải dữ liệu giao dịch: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return transactions;
        }

        // Các hàm GetByDate và GetByMonth sẽ gọi hàm GetAll() này và lọc bằng Linq
        public List<Transaction> GetByDate(DateTime date)
        {
            var all = GetAll();
            return all.Where(t => t.exitTime.Date == date.Date).ToList();
        }

        public List<Transaction> GetByMonth(int year, int month)
        {
            var all = GetAll();
            return all.Where(t => t.exitTime.Year == year && t.exitTime.Month == month).ToList();
        }

        // helpers cũ (nếu nơi khác còn gọi)
        public static (DateTime Start, DateTime End) DayRange(DateTime date)
            => (date.Date, date.Date.AddDays(1));
        public static (DateTime Start, DateTime End) MonthRange(int year, int month)
            => (new DateTime(year, month, 1), new DateTime(year, month, 1).AddMonths(1));
    }
}

// File: Service/TransactionRepo.cs (ĐÃ SỬA LỖI)
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public class OpenTransaction
    {
        public string Plate { get; set; }
        public DateTime TimeIn { get; set; }
        public string ImagePath { get; set; }
        // ### BƯỚC 3.1: THÊM THUỘC TÍNH ĐỂ NẠP LẠI ###
        public byte[] ImageInCropBytes { get; set; }
    }

    public class ParkedVehicleInfo
    {
        public string Plate { get; set; }
        public DateTime TimeIn { get; set; }
        public string GateIn { get; set; }
        public string TicketType { get; set; }
        public string ImageInPath { get; set; }
    }

    public static class TransactionRepo
    {
        // ### BƯỚC 2.1: SỬA HÀM ĐỂ LƯU CROPBYTES ###
        // Thêm tham số cuối: byte[] cropBytes
        public static void AddOnEntry(string plate, DateTime timeIn, int gateInId, string cardType, int vehicleTypeId, string imagePath, byte[] cropBytes)
        {
            // Thêm ImageInCropBytes vào INSERT
            string query = @"
                INSERT INTO Sessions (
                    SessionCode, PlateIn, TimeIn, GateInId, EmployeeIn, 
                    TicketType, LprOkIn, Status, ImageInPath, VehicleTypeId,
                    ImageInCropBytes 
                ) VALUES (
                    @code, @plateIn, @timeIn, @gateInId, NULL, 
                    @ticketType, @lprOkIn, 'Open', @imageInPath, @vehicleTypeId,
                    @imageInCropBytes
                );";

            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@code", (object)BuildSessionCode(plate) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@plateIn", (object)plate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@timeIn", timeIn);
            cmd.Parameters.AddWithValue("@gateInId", gateInId > 0 ? (object)gateInId : DBNull.Value);
            cmd.Parameters.AddWithValue("@ticketType", (object)(cardType ?? "hourly"));
            cmd.Parameters.AddWithValue("@lprOkIn", string.IsNullOrWhiteSpace(plate) ? (object)DBNull.Value : 1);
            cmd.Parameters.AddWithValue("@imageInPath", (object)imagePath ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@vehicleTypeId", vehicleTypeId > 0 ? (object)vehicleTypeId : DBNull.Value);

            // Thêm tham số cho cropBytes
            cmd.Parameters.AddWithValue("@imageInCropBytes", (object)cropBytes ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // #-- SỬA --# : Thay đổi chữ ký hàm để nhận các ID
        public static void CloseLatestOpenByPlate(string plate, DateTime timeOut, decimal fee, int gateOutId, int vehicleTypeId)
        {
            using var conn = SqlHelper.GetOpenConnection();
            using var tran = conn.BeginTransaction();

            try
            {
                long sessionId = GetLatestOpenSessionIdByPlate(conn, tran, plate);

                using (var cmd = new SqlCommand(@"
                    UPDATE TOP(1) Sessions
                    SET PlateOut=@plateOut, TimeOut=@timeOut, GateOutId=@gateOutId,
                        Fee=@fee, Status='Closed', VehicleTypeId=@vehicleTypeIdOut
                    WHERE SessionId=@sid;", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@plateOut", (object)plate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@timeOut", timeOut);
                    cmd.Parameters.AddWithValue("@gateOutId", gateOutId > 0 ? (object)gateOutId : DBNull.Value);
                    cmd.Parameters.AddWithValue("@fee", fee);
                    cmd.Parameters.AddWithValue("@sid", sessionId);
                    cmd.Parameters.AddWithValue("@vehicleTypeIdOut", vehicleTypeId > 0 ? (object)vehicleTypeId : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqlCommand(@"
                    INSERT INTO Transactions (
                        SessionId, IdCode, Plate, CardType, EntryTime, ExitTime, 
                        GateInId, GateOutId, Fee, VehicleTypeId
                    )
                    SELECT
                        s.SessionId, s.SessionCode, COALESCE(s.PlateOut, s.PlateIn), s.TicketType,
                        s.TimeIn, s.TimeOut, s.GateInId, s.GateOutId, s.Fee, s.VehicleTypeId
                    FROM Sessions s
                    WHERE s.SessionId=@sid;", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@sid", sessionId);
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        // #-- SỬA --# : Thay đổi chữ ký hàm để nhận VehicleTypeId
        public static void AddMonthlyTicketPayment(string plate, int vehicleTypeId, decimal fee, int monthlyTicketId)
        {
            string query = @"
        INSERT INTO MonthlyTicketPayments (
            MonthlyTicketId, Plate, VehicleTypeId, Fee, PaymentDate
        ) VALUES (
            @MonthlyTicketId, @Plate, @VehicleTypeId, @Fee, SYSUTCDATETIME()
        );";

            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@MonthlyTicketId", monthlyTicketId);
            cmd.Parameters.AddWithValue("@Plate", plate);
            cmd.Parameters.AddWithValue("@VehicleTypeId", vehicleTypeId);
            cmd.Parameters.AddWithValue("@Fee", fee);

            cmd.ExecuteNonQuery();
        }

        public static List<ParkedVehicleInfo> GetAllOpenSessions()
        {
            var parkedVehicles = new List<ParkedVehicleInfo>();
            // #-- SỬA --# : Thêm JOIN để lấy tên cổng
            const string query = @"
                SELECT s.PlateIn, s.TimeIn, g.DisplayName AS GateIn, s.TicketType, s.ImageInPath 
                FROM Sessions s
                LEFT JOIN Gates g ON s.GateInId = g.GateId
                WHERE s.Status = 'Open'
                ORDER BY s.TimeIn ASC;";

            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    parkedVehicles.Add(new ParkedVehicleInfo
                    {
                        Plate = reader["PlateIn"]?.ToString(),
                        TimeIn = Convert.ToDateTime(reader["TimeIn"]),
                        GateIn = reader["GateIn"]?.ToString(),
                        TicketType = reader["TicketType"]?.ToString(),
                        ImageInPath = reader["ImageInPath"]?.ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy danh sách xe trong bãi: " + ex.Message);
                throw;
            }
            return parkedVehicles;
        }

        // ... Các hàm helper còn lại (GetLatestOpenSessionIdByPlate...) giữ nguyên ...
        #region // --- Các hàm helper không đổi ---
        public static List<OpenTransaction> GetAllOpenTransactions()
        {
            var openTransactions = new List<OpenTransaction>();

            // ### SỬA LỖI: Bỏ điều kiện "AND TicketType = 'hourly'" để lấy CẢ VÉ THÁNG ###
            const string query = @"
        SELECT PlateIn, TimeIn, ImageInPath, ImageInCropBytes
        FROM Sessions 
        WHERE Status = 'Open'"; // <-- Đã bỏ 'AND TicketType = 'hourly'

            try
            {
                using var conn = SqlHelper.GetOpenConnection();
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    openTransactions.Add(new OpenTransaction
                    {
                        Plate = reader["PlateIn"].ToString(),
                        TimeIn = Convert.ToDateTime(reader["TimeIn"]),
                        ImagePath = reader["ImageInPath"]?.ToString(),
                        ImageInCropBytes = reader["ImageInCropBytes"] as byte[]
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tải lại các giao dịch đang mở: " + ex.Message);
            }
            return openTransactions;
        }
        private static long GetLatestOpenSessionIdByPlate(SqlConnection conn, SqlTransaction tran, string plate)
        {
            using var cmd = new SqlCommand(@"
                SELECT TOP 1 SessionId FROM Sessions
                WHERE Status='Open' AND PlateIn = @p
                ORDER BY TimeIn DESC;", conn, tran);

            cmd.Parameters.AddWithValue("@p", plate);
            var obj = cmd.ExecuteScalar();
            if (obj == null) throw new InvalidOperationException($"Không tìm thấy phiên làm việc (session) đang mở cho biển số '{plate}'.");
            return Convert.ToInt64(obj);
        }
        private static string BuildSessionCode(string plate)
        {
            string p = string.IsNullOrEmpty(plate) ? "unk" : NormPlate(plate);
            return $"sess_{DateTime.Now:yyyyMMdd_HHmmssfff}_{p}";
        }
        private static string NormPlate(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            return new string(s.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }
        #endregion
    }
}
// File: Service/MonthlyTicketRepo.cs (THAY THẾ TOÀN BỘ)
using Microsoft.Data.SqlClient;
using Quan_Ly_Vao_Ra_Bai_Xe.Models; // #-- THÊM --# : Thêm using này để nhận diện MonthlyTicket
using System;
using System.Collections.Generic;
using System.Linq;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class MonthlyTicketRepo
    {
        public static string NormPlate(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return string.Empty;
            return new string(s.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        }

        public static bool ExistsPlate(string plate, int? excludeId = null)
        {
            using var conn = SqlHelper.GetOpenConnection();
            string query = "SELECT COUNT(1) FROM MonthlyTickets WHERE Plate = @Plate AND IsActive=1";
            if (excludeId.HasValue) query += " AND MonthlyTicketId <> @ExcludeId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Plate", plate);
            if (excludeId.HasValue) cmd.Parameters.AddWithValue("@ExcludeId", excludeId.Value);

            return (int)cmd.ExecuteScalar() > 0;
        }

        public static List<MonthlyTicket> GetAllActive()
        {
            var list = new List<MonthlyTicket>();
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : Thêm JOIN để lấy VehicleTypeName
            using var cmd = new SqlCommand(@"
                SELECT mt.*, vt.TypeName AS VehicleTypeName
                FROM MonthlyTickets mt
                JOIN VehicleTypes vt ON mt.VehicleTypeId = vt.VehicleTypeId
                WHERE mt.IsActive=1 ORDER BY mt.CreatedAt DESC", conn);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new MonthlyTicket
                {
                    MonthlyTicketId = (int)rd["MonthlyTicketId"],
                    CCCD = rd["CCCD"].ToString(),
                    ChuXe = rd["OwnerName"].ToString(),
                    BienSo = rd["Plate"].ToString(),
                    MauXe = rd["VehicleColor"]?.ToString(),
                    StartDate = rd["StartDate"] as DateTime?,
                    EndDate = rd["EndDate"] as DateTime?,
                    IsActive = (bool)rd["IsActive"],
                    // #-- SỬA --# : Đọc cả ID và Name
                    VehicleTypeId = (int)rd["VehicleTypeId"],
                    VehicleTypeName = rd["VehicleTypeName"].ToString()
                });
            }
            return list;
        }

        public static MonthlyTicket FindActiveByPlate(string plate)
        {
            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT TOP 1 mt.*, vt.TypeName AS VehicleTypeName
                FROM MonthlyTickets mt
                JOIN VehicleTypes vt ON mt.VehicleTypeId = vt.VehicleTypeId
                WHERE mt.IsActive=1 AND mt.Plate = @Plate;", conn);
            cmd.Parameters.AddWithValue("@Plate", plate);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;
            return new MonthlyTicket
            {
                MonthlyTicketId = (int)rd["MonthlyTicketId"],
                CCCD = rd["CCCD"].ToString(),
                ChuXe = rd["OwnerName"].ToString(),
                BienSo = rd["Plate"].ToString(),
                MauXe = rd["VehicleColor"]?.ToString(),
                StartDate = rd["StartDate"] as DateTime?,
                EndDate = rd["EndDate"] as DateTime?,
                IsActive = (bool)rd["IsActive"],
                VehicleTypeId = (int)rd["VehicleTypeId"],
                VehicleTypeName = rd["VehicleTypeName"].ToString()
            };
        }

        public static int Insert(MonthlyTicket item)
        {
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : INSERT vào các cột mới (OwnerName, VehicleColor, VehicleTypeId)
            using var cmd = new SqlCommand(@"
                INSERT INTO MonthlyTickets (CCCD, OwnerName, Plate, VehicleColor, VehicleTypeId, StartDate, EndDate)
                OUTPUT INSERTED.MonthlyTicketId
                VALUES (@CCCD, @OwnerName, @Plate, @VehicleColor, @VehicleTypeId, @StartDate, @EndDate);", conn);

            cmd.Parameters.AddWithValue("@CCCD", item.CCCD);
            cmd.Parameters.AddWithValue("@OwnerName", item.ChuXe);
            cmd.Parameters.AddWithValue("@Plate", item.BienSo);
            cmd.Parameters.AddWithValue("@VehicleColor", (object)item.MauXe ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@VehicleTypeId", item.VehicleTypeId);
            cmd.Parameters.AddWithValue("@StartDate", (object)item.StartDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", (object)item.EndDate ?? DBNull.Value);

            return (int)cmd.ExecuteScalar();
        }

        public static void Update(MonthlyTicket item)
        {
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : UPDATE các cột mới
            using var cmd = new SqlCommand(@"
                UPDATE MonthlyTickets
                SET CCCD=@CCCD, OwnerName=@OwnerName, Plate=@Plate, VehicleColor=@VehicleColor,
                    VehicleTypeId=@VehicleTypeId, UpdatedAt=SYSUTCDATETIME()
                WHERE MonthlyTicketId=@Id;", conn);

            cmd.Parameters.AddWithValue("@CCCD", item.CCCD);
            cmd.Parameters.AddWithValue("@OwnerName", item.ChuXe);
            cmd.Parameters.AddWithValue("@Plate", item.BienSo);
            cmd.Parameters.AddWithValue("@VehicleColor", (object)item.MauXe ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@VehicleTypeId", item.VehicleTypeId);
            cmd.Parameters.AddWithValue("@Id", item.MonthlyTicketId);

            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id, bool soft = true)
        {
            using var conn = SqlHelper.GetOpenConnection();
            string query = soft
                ? "UPDATE MonthlyTickets SET IsActive=0, UpdatedAt=SYSUTCDATETIME() WHERE MonthlyTicketId=@Id"
                : "DELETE FROM MonthlyTickets WHERE MonthlyTicketId=@Id";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
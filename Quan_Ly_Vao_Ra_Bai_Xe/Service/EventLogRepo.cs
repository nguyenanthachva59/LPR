using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using Quan_Ly_Vao_Ra_Bai_Xe.Models;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class EventLogRepo
    {
        private static string ToDbTicket(TicketType t) => t.ToString().ToLowerInvariant();  // monthly/hourly/...

        public static long Insert(EventLog e)
        {
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : Cập nhật câu lệnh INSERT cho các cột ID mới
            using var cmd = new SqlCommand(@"
                INSERT INTO EventLogs
                (Ts, Type, Direction, SessionId, Plate, PlateRead, TicketType, LprOk, Fee, Note,
                 ImagePath, ThumbPath, VehicleTypeId, GateId, EmployeeId)
                OUTPUT INSERTED.EventLogId
                VALUES
                (@Ts, @Type, @Dir, @SessionId, @Plate, @PlateRead, @TicketType, @LprOk, @Fee, @Note,
                 @ImgPath, @ThumbPath, @VehicleTypeId, @GateId, @EmployeeId);", conn);

            cmd.Parameters.AddWithValue("@Ts", e.Ts == default ? DateTime.Now : e.Ts);
            cmd.Parameters.AddWithValue("@Type", e.Type.ToString().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@Dir", e.Direction.ToString().ToUpperInvariant());
            cmd.Parameters.AddWithValue("@TicketType", ToDbTicket(e.TicketType));

            // Các tham số có thể là NULL
            cmd.Parameters.AddWithValue("@SessionId", (object)e.SessionId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Plate", (object)e.Plate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PlateRead", (object)e.PlateRead ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LprOk", (object)e.LprOk ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Fee", e.Fee);
            cmd.Parameters.AddWithValue("@Note", (object)e.Note ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ImgPath", (object)e.Image?.Path ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ThumbPath", (object)e.Image?.Thumb ?? DBNull.Value);

            // #-- SỬA --# : Thêm các tham số ID
            cmd.Parameters.AddWithValue("@VehicleTypeId", (object)e.VehicleTypeId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GateId", (object)e.GateId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmployeeId", (object)e.EmployeeId ?? DBNull.Value);

            var id = Convert.ToInt64(cmd.ExecuteScalar());
            if (e.Anomalies != null && e.Anomalies.Count > 0)
                InsertAnomalies(conn, id, e.Anomalies);
            return id;
        }

        private static void InsertAnomalies(SqlConnection conn, long eventLogId, IEnumerable<string> codes)
        {
            foreach (var c in codes.Where(s => !string.IsNullOrWhiteSpace(s)))
            {
                using var cmd = new SqlCommand(@"
                    INSERT INTO EventLogAnomalies (EventLogId, Code)
                    VALUES (@Id, @Code);", conn);
                cmd.Parameters.AddWithValue("@Id", eventLogId);
                cmd.Parameters.AddWithValue("@Code", c.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        public static List<EventLog> ReadRange(DateTime from, DateTime to)
        {
            var dict = new Dictionary<long, EventLog>();
            using var conn = SqlHelper.GetOpenConnection();
            // #-- SỬA --# : Thêm LEFT JOIN để lấy tên hiển thị
            using var cmd = new SqlCommand(@"
                SELECT e.EventLogId, e.Ts, e.Type, e.Direction, e.SessionId, e.Plate, e.PlateRead,
                       e.LprOk, e.Fee, e.Note, e.ImagePath, e.ThumbPath, e.TicketType,
                       e.VehicleTypeId, e.GateId, e.EmployeeId,
                       vt.TypeName AS VehicleTypeName,
                       g.DisplayName AS GateName,
                       u.FullName AS EmployeeName,
                       a.Code AS AnomalyCode
                FROM EventLogs e
                LEFT JOIN EventLogAnomalies a ON a.EventLogId = e.EventLogId
                LEFT JOIN VehicleTypes vt ON e.VehicleTypeId = vt.VehicleTypeId
                LEFT JOIN Gates g ON e.GateId = g.GateId
                LEFT JOIN Users u ON e.EmployeeId = u.UserId
                WHERE e.Ts BETWEEN @From AND @To
                ORDER BY e.Ts DESC;", conn);
            cmd.Parameters.AddWithValue("@From", from);
            cmd.Parameters.AddWithValue("@To", to);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                long id = Convert.ToInt64(rd["EventLogId"]);
                if (!dict.TryGetValue(id, out var ev))
                {
                    ev = new EventLog
                    {
                        Ts = (DateTime)rd["Ts"],
                        Type = Enum.TryParse<LogType>(rd["Type"]?.ToString(), true, out var lt) ? lt : LogType.EVENT,
                        Direction = Enum.TryParse<Direction>(rd["Direction"]?.ToString(), true, out var d) ? d : Direction.IN,
                        TicketType = Enum.TryParse<TicketType>(rd["TicketType"]?.ToString(), true, out var tt) ? tt : TicketType.unknown,
                        SessionId = rd["SessionId"]?.ToString(),
                        Plate = rd["Plate"]?.ToString(),
                        PlateRead = rd["PlateRead"]?.ToString(),
                        LprOk = rd["LprOk"] != DBNull.Value && Convert.ToBoolean(rd["LprOk"]),
                        Fee = rd["Fee"] != DBNull.Value ? Convert.ToInt32(rd["Fee"]) : 0,
                        Note = rd["Note"]?.ToString(),
                        Image = new ImageInfo
                        {
                            Path = rd["ImagePath"]?.ToString(),
                            Thumb = rd["ThumbPath"]?.ToString()
                        },
                        Anomalies = new List<string>(),

                        // #-- SỬA --# : Đọc cả ID và Tên từ kết quả JOIN
                        VehicleTypeId = rd["VehicleTypeId"] as int?,
                        GateId = rd["GateId"] as int?,
                        EmployeeId = rd["EmployeeId"] as int?,
                        VehicleTypeName = rd["VehicleTypeName"]?.ToString(),
                        GateName = rd["GateName"]?.ToString(),
                        EmployeeName = rd["EmployeeName"]?.ToString()
                    };
                    dict[id] = ev;
                }

                var code = rd["AnomalyCode"]?.ToString();
                if (!string.IsNullOrWhiteSpace(code))
                    ev.Anomalies.Add(code);
            }
            return dict.Values.ToList();
        }
    }
}

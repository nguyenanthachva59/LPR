//
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public class UserRow
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; }
        public string Role { get; set; } = Roles.NhanVien;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    // SỬA LỖI: Xóa class PasswordHasher bị trùng lặp ở đây

    public static class UserRepository
    {
        public static List<UserRow> GetAll()
        {
            var list = new List<UserRow>();
            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(@"
                SELECT UserId, Username, FullName, Role, IsActive, CreatedAt, UpdatedAt
                FROM Users
                ORDER BY UserId DESC;", conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new UserRow
                {
                    UserId = rd.GetInt32(rd.GetOrdinal("UserId")),
                    Username = rd["Username"]?.ToString() ?? "",
                    FullName = rd["FullName"]?.ToString(),
                    Role = rd["Role"]?.ToString() ?? Roles.NhanVien,
                    IsActive = rd["IsActive"] != DBNull.Value && Convert.ToBoolean(rd["IsActive"]),
                    CreatedAt = (DateTime)rd["CreatedAt"],
                    UpdatedAt = rd["UpdatedAt"] == DBNull.Value ? (DateTime?)null : (DateTime)rd["UpdatedAt"]
                });
            }
            return list;
        }

        public static bool IsUsernameExists(string username)
        {
            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand("SELECT 1 FROM Users WHERE Username=@u;", conn);
            cmd.Parameters.AddWithValue("@u", username ?? "");
            return cmd.ExecuteScalar() != null;
        }

        public static int CreateUser(string username, string rawPassword, string role, string fullName, bool isActive = true)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(rawPassword))
                throw new ArgumentException("Username, FullName, and Password are required");

            // SỬA LỖI: Gọi class PasswordHasher đúng
            (byte[] salt, byte[] hash) = PasswordHasher.Hash(rawPassword);

            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(@"
                INSERT INTO Users (Username, FullName, PasswordHash, PasswordSalt, Role, IsActive, CreatedAt)
                VALUES (@u, @fullName, @h, @s, @r, @active, SYSUTCDATETIME());
                SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);

            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@fullName", fullName);
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.Parameters.AddWithValue("@s", salt);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@active", isActive);

            return (int)cmd.ExecuteScalar();
        }

        public static void UpdateUser(int userId, string fullName, string role, bool isActive)
        {
            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(@"
                UPDATE Users 
                SET FullName = @fullName, Role = @role, IsActive = @isActive, UpdatedAt = SYSUTCDATETIME()
                WHERE UserId = @id;", conn);

            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@fullName", fullName);
            cmd.Parameters.AddWithValue("@role", role);
            cmd.Parameters.AddWithValue("@isActive", isActive);

            cmd.ExecuteNonQuery();
        }

        public static void DeleteUserById(int userId, bool softDelete = true)
        {
            using var conn = SqlHelper.GetOpenConnection();
            if (softDelete)
            {
                using var cmd = new SqlCommand("UPDATE Users SET IsActive=0, UpdatedAt=SYSUTCDATETIME() WHERE UserId=@id;", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
            else
            {
                using var cmd = new SqlCommand("DELETE FROM Users WHERE UserId=@id;", conn);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void ResetPassword(int userId, string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword)) return;

            // SỬA LỖI: Gọi class PasswordHasher đúng
            (byte[] salt, byte[] hash) = PasswordHasher.Hash(newPassword);

            using var conn = SqlHelper.GetOpenConnection();
            using var cmd = new SqlCommand(@"
                UPDATE Users
                SET PasswordHash=@h, PasswordSalt=@s, UpdatedAt=SYSUTCDATETIME()
                WHERE UserId=@id;", conn);
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.Parameters.AddWithValue("@s", salt);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }
    }
}
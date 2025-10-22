using System;
using System.Linq;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public static class Roles
    {
        public const string Quantrivien = "Quantrivien";
        public const string Quanlyvethang = "Quanlyvethang";
        public const string NhanVien = "NhanVien";

        public static readonly string[] All = { Quantrivien, Quanlyvethang, NhanVien };

        public static bool IsValid(string role)
            => All.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
    }
}

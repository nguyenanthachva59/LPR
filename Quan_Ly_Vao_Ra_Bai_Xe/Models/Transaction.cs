// Models/Transaction.cs
using System;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Models
{
    public class Transaction
    {
        public string id { get; set; }
        public string plate { get; set; }
        public string cardType { get; set; } // "Luot" | "Thang"
        public DateTime entryTime { get; set; }
        public DateTime exitTime { get; set; }
        public decimal fee { get; set; }
        public string gateIn { get; set; }
        public string gateOut { get; set; }
    }
}

using System;

namespace Quan_Ly_Vao_Ra_Bai_Xe.Service
{
    public class CacheItem
    {
        public int Id { get; set; }
        public string Plate { get; set; }
        public string ImagePath { get; set; }
        public byte[] CropBytes { get; set; }
        public DateTime TimeIn { get; set; }
    }
}

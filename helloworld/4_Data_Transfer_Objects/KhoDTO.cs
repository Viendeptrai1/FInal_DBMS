using System;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng kho
    /// </summary>
    public class KhoDTO
    {
        public int Id { get; set; }
        public string MaKho { get; set; }
        public string TenKho { get; set; }
        public string DiaChi { get; set; }
        public bool TrangThai { get; set; }

        public KhoDTO()
        {
            TrangThai = true; // Mặc định là hoạt động
        }

        public KhoDTO(int id, string maKho, string tenKho, string diaChi = null, bool trangThai = true)
        {
            Id = id;
            MaKho = maKho;
            TenKho = tenKho;
            DiaChi = diaChi;
            TrangThai = trangThai;
        }

        public override string ToString()
        {
            return $"{MaKho} - {TenKho}";
        }
    }
}

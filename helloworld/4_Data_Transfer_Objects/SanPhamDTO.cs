using System;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng san_pham
    /// </summary>
    public class SanPhamDTO
    {
        public int Id { get; set; }
        public string MaSp { get; set; }
        public string TenSp { get; set; }
        public string DonViTinh { get; set; }
        public string NhomSp { get; set; }
        public decimal GiaNhap { get; set; }
        public bool TrangThai { get; set; }

        public SanPhamDTO()
        {
            GiaNhap = 0;
            TrangThai = true; // Mặc định là hoạt động
        }

        public SanPhamDTO(int id, string maSp, string tenSp, string donViTinh, 
                         string nhomSp = null, decimal giaNhap = 0, bool trangThai = true)
        {
            Id = id;
            MaSp = maSp;
            TenSp = tenSp;
            DonViTinh = donViTinh;
            NhomSp = nhomSp;
            GiaNhap = giaNhap;
            TrangThai = trangThai;
        }

        public override string ToString()
        {
            return $"{MaSp} - {TenSp} ({DonViTinh})";
        }
    }
}

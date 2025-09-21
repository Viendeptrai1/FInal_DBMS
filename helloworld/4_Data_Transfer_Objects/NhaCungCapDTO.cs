using System;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng nha_cung_cap
    /// </summary>
    public class NhaCungCapDTO
    {
        public int Id { get; set; }
        public string MaNcc { get; set; }
        public string TenNcc { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public bool TrangThai { get; set; }

        public NhaCungCapDTO()
        {
            TrangThai = true; // Mặc định là hoạt động
        }

        public NhaCungCapDTO(int id, string maNcc, string tenNcc, string diaChi = null, 
                            string soDienThoai = null, string email = null, bool trangThai = true)
        {
            Id = id;
            MaNcc = maNcc;
            TenNcc = tenNcc;
            DiaChi = diaChi;
            SoDienThoai = soDienThoai;
            Email = email;
            TrangThai = trangThai;
        }

        public override string ToString()
        {
            return $"{MaNcc} - {TenNcc}";
        }
    }
}

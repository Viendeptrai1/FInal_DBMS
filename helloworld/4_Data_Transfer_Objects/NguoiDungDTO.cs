using System;
using System.Collections.Generic;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng nguoi_dung
    /// </summary>
    public class NguoiDungDTO
    {
        public int Id { get; set; }
        public string MaNv { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public List<VaiTroDTO> DanhSachVaiTro { get; set; }

        public NguoiDungDTO()
        {
            TrangThai = true;
            NgayTao = DateTime.Now;
            DanhSachVaiTro = new List<VaiTroDTO>();
        }

        public NguoiDungDTO(int id, string maNv, string tenDangNhap, string matKhau, 
                           string hoTen, string email = null, bool trangThai = true, DateTime? ngayTao = null)
        {
            Id = id;
            MaNv = maNv;
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            HoTen = hoTen;
            Email = email;
            TrangThai = trangThai;
            NgayTao = ngayTao ?? DateTime.Now;
            DanhSachVaiTro = new List<VaiTroDTO>();
        }

        public override string ToString()
        {
            return $"{MaNv} - {HoTen} ({TenDangNhap})";
        }
    }

    /// <summary>
    /// Data Transfer Object cho bảng vai_tro
    /// </summary>
    public class VaiTroDTO
    {
        public int Id { get; set; }
        public string MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public string MoTa { get; set; }
        public bool TrangThai { get; set; }

        public VaiTroDTO()
        {
            TrangThai = true;
        }

        public VaiTroDTO(int id, string maVaiTro, string tenVaiTro, string moTa = null, bool trangThai = true)
        {
            Id = id;
            MaVaiTro = maVaiTro;
            TenVaiTro = tenVaiTro;
            MoTa = moTa;
            TrangThai = trangThai;
        }

        public override string ToString()
        {
            return $"{MaVaiTro} - {TenVaiTro}";
        }
    }

    /// <summary>
    /// Data Transfer Object cho bảng nguoi_dung_vai_tro
    /// </summary>
    public class NguoiDungVaiTroDTO
    {
        public int Id { get; set; }
        public int IdNguoiDung { get; set; }
        public int IdVaiTro { get; set; }
        public DateTime NgayGan { get; set; }

        public NguoiDungVaiTroDTO()
        {
            NgayGan = DateTime.Now;
        }

        public NguoiDungVaiTroDTO(int id, int idNguoiDung, int idVaiTro, DateTime? ngayGan = null)
        {
            Id = id;
            IdNguoiDung = idNguoiDung;
            IdVaiTro = idVaiTro;
            NgayGan = ngayGan ?? DateTime.Now;
        }
    }
}

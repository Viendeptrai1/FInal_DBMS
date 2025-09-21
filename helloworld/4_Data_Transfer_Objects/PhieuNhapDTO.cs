using System;
using System.Collections.Generic;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng phieu_nhap
    /// </summary>
    public class PhieuNhapDTO
    {
        public int Id { get; set; }
        public string MaPhieu { get; set; }
        public int IdDdh { get; set; }
        public string MaDdh { get; set; } // Thông tin đơn đặt hàng
        public int IdKho { get; set; }
        public string TenKho { get; set; } // Thông tin kho
        public DateTime NgayNhap { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }
        public decimal TongGiaTri { get; set; }
        public List<ChiTietPhieuNhapDTO> ChiTietPhieuNhap { get; set; }

        public PhieuNhapDTO()
        {
            NgayNhap = DateTime.Now;
            TrangThai = "NHAP";
            TongGiaTri = 0;
            ChiTietPhieuNhap = new List<ChiTietPhieuNhapDTO>();
        }

        public PhieuNhapDTO(int id, string maPhieu, int idDdh, int idKho, DateTime ngayNhap,
                           string ghiChu = null, string trangThai = "NHAP", decimal tongGiaTri = 0)
        {
            Id = id;
            MaPhieu = maPhieu;
            IdDdh = idDdh;
            IdKho = idKho;
            NgayNhap = ngayNhap;
            GhiChu = ghiChu;
            TrangThai = trangThai;
            TongGiaTri = tongGiaTri;
            ChiTietPhieuNhap = new List<ChiTietPhieuNhapDTO>();
        }

        public override string ToString()
        {
            return $"{MaPhieu} - {TenKho} ({NgayNhap:dd/MM/yyyy})";
        }
    }

    /// <summary>
    /// Data Transfer Object cho bảng ct_phieu_nhap
    /// </summary>
    public class ChiTietPhieuNhapDTO
    {
        public int Id { get; set; }
        public int IdPhieuNhap { get; set; }
        public int IdSp { get; set; }
        public string MaSp { get; set; } // Thông tin sản phẩm
        public string TenSp { get; set; }
        public string DonViTinh { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietPhieuNhapDTO()
        {
            SoLuongNhap = 1;
            DonGia = 0;
            ThanhTien = 0;
        }

        public ChiTietPhieuNhapDTO(int id, int idPhieuNhap, int idSp, int soLuongNhap, decimal donGia)
        {
            Id = id;
            IdPhieuNhap = idPhieuNhap;
            IdSp = idSp;
            SoLuongNhap = soLuongNhap;
            DonGia = donGia;
            ThanhTien = soLuongNhap * donGia;
        }

        public void TinhThanhTien()
        {
            ThanhTien = SoLuongNhap * DonGia;
        }

        public override string ToString()
        {
            return $"{MaSp} - {TenSp} x{SoLuongNhap} = {ThanhTien:C}";
        }
    }
}

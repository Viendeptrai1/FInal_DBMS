using System;
using System.Collections.Generic;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho phiếu nhập
    /// </summary>
    public class PhieuNhapDTO
    {
        public int Id { get; set; }
        public string MaPhieu { get; set; }
        public int DonDatHangId { get; set; }
        public string MaDonHang { get; set; } // Để hiển thị
        public int KhoId { get; set; }
        public string TenKho { get; set; } // Để hiển thị
        public DateTime NgayNhap { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; } // NHAP, HOAN_THANH, HUY
        public decimal TongGiaTri { get; set; }
        public int NguoiTaoId { get; set; }
        public string TenNguoiTao { get; set; } // Để hiển thị
        
        // Danh sách chi tiết phiếu nhập
        public List<ChiTietPhieuNhapDTO> ChiTietPhieuNhap { get; set; }

        public PhieuNhapDTO()
        {
            NgayNhap = DateTime.Now;
            TrangThai = "NHAP";
            TongGiaTri = 0;
            ChiTietPhieuNhap = new List<ChiTietPhieuNhapDTO>();
        }

        public PhieuNhapDTO(int id, string maPhieu, int donDatHangId, int khoId, DateTime ngayNhap,
            string ghiChu = null, string trangThai = "NHAP", decimal tongGiaTri = 0)
        {
            Id = id;
            MaPhieu = maPhieu;
            DonDatHangId = donDatHangId;
            KhoId = khoId;
            NgayNhap = ngayNhap;
            GhiChu = ghiChu;
            TrangThai = trangThai;
            TongGiaTri = tongGiaTri;
            ChiTietPhieuNhap = new List<ChiTietPhieuNhapDTO>();
        }

        public override string ToString()
        {
            return $"{MaPhieu} - {TenKho}";
        }
    }

    /// <summary>
    /// Data Transfer Object cho chi tiết phiếu nhập
    /// </summary>
    public class ChiTietPhieuNhapDTO
    {
        public int Id { get; set; }
        public int PhieuNhapId { get; set; }
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } // Để hiển thị
        public string DonViTinh { get; set; } // Để hiển thị
        public int SoLuongNhap { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietPhieuNhapDTO()
        {
            SoLuongNhap = 0;
            DonGia = 0;
            ThanhTien = 0;
        }

        public ChiTietPhieuNhapDTO(int id, int phieuNhapId, int sanPhamId, int soLuongNhap, 
            decimal donGia, decimal thanhTien)
        {
            Id = id;
            PhieuNhapId = phieuNhapId;
            SanPhamId = sanPhamId;
            SoLuongNhap = soLuongNhap;
            DonGia = donGia;
            ThanhTien = thanhTien;
        }

        /// <summary>
        /// Tính thành tiền
        /// </summary>
        /// <returns>Thành tiền</returns>
        public decimal TinhThanhTien()
        {
            return SoLuongNhap * DonGia;
        }

        public override string ToString()
        {
            return $"{TenSanPham} - {SoLuongNhap} {DonViTinh}";
        }
    }
}
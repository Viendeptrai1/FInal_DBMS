using System;
using System.Collections.Generic;

namespace helloworld.DTOs
{
    /// <summary>
    /// Data Transfer Object cho bảng don_dat_hang
    /// </summary>
    public class DonDatHangDTO
    {
        public int Id { get; set; }
        public string MaDonHang { get; set; }
        public int NhaCungCapId { get; set; }
        public string TenNhaCungCap { get; set; } // Để hiển thị
        public DateTime NgayDat { get; set; }
        public DateTime? NgayGiao { get; set; }
        public string DiaChiGiao { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; } // PENDING, CONFIRMED, DELIVERED, CANCELLED
        public decimal TongTien { get; set; }
        public int NguoiTaoId { get; set; }
        public string TenNguoiTao { get; set; } // Để hiển thị

        public DonDatHangDTO()
        {
            NgayDat = DateTime.Now;
            TrangThai = "PENDING";
            TongTien = 0;
        }

        public DonDatHangDTO(int id, string maDonHang, int nhaCungCapId, DateTime ngayDat, 
            DateTime? ngayGiao = null, string diaChiGiao = null, string ghiChu = null, 
            string trangThai = "PENDING", decimal tongTien = 0, int nguoiTaoId = 0)
        {
            Id = id;
            MaDonHang = maDonHang;
            NhaCungCapId = nhaCungCapId;
            NgayDat = ngayDat;
            NgayGiao = ngayGiao;
            DiaChiGiao = diaChiGiao;
            GhiChu = ghiChu;
            TrangThai = trangThai;
            TongTien = tongTien;
            NguoiTaoId = nguoiTaoId;
        }

        public override string ToString()
        {
            return $"{MaDonHang} - {TenNhaCungCap}";
        }
    }

    /// <summary>
    /// Data Transfer Object cho bảng ct_dat_hang (chi tiết đơn đặt hàng)
    /// </summary>
    public class ChiTietDonDatHangDTO
    {
        public int Id { get; set; }
        public int DonDatHangId { get; set; }
        public int SanPhamId { get; set; }
        public string MaSanPham { get; set; } // Để hiển thị
        public string TenSanPham { get; set; } // Để hiển thị
        public string DonViTinh { get; set; } // Để hiển thị
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietDonDatHangDTO()
        {
            SoLuong = 1;
            DonGia = 0;
            ThanhTien = 0;
        }

        public ChiTietDonDatHangDTO(int id, int donDatHangId, int sanPhamId, int soLuong, 
            decimal donGia, decimal thanhTien = 0)
        {
            Id = id;
            DonDatHangId = donDatHangId;
            SanPhamId = sanPhamId;
            SoLuong = soLuong;
            DonGia = donGia;
            ThanhTien = thanhTien;
        }

        public void TinhThanhTien()
        {
            ThanhTien = SoLuong * DonGia;
        }
    }
}
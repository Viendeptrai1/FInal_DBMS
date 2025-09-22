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
        public string GhiChu { get; set; }
        public string TrangThai { get; set; } // PENDING, CONFIRMED, DELIVERED, CANCELLED
        public decimal TongTien { get; set; }
        public int NguoiTaoId { get; set; }
        public string TenNguoiTao { get; set; } // Để hiển thị
        public bool IsDeleted { get; set; }
        
        // Danh sách chi tiết đơn đặt hàng
        public List<ChiTietDonDatHangDTO> ChiTietDonHang { get; set; }

        public DonDatHangDTO()
        {
            NgayDat = DateTime.Now;
            TrangThai = "CHUA_DUYET";
            TongTien = 0;
            IsDeleted = false;
            ChiTietDonHang = new List<ChiTietDonDatHangDTO>();
        }

        public DonDatHangDTO(int id, string maDonHang, int nhaCungCapId, DateTime ngayDat, 
            string ghiChu = null, string trangThai = "CHUA_DUYET", decimal tongTien = 0)
        {
            Id = id;
            MaDonHang = maDonHang;
            NhaCungCapId = nhaCungCapId;
            NgayDat = ngayDat;
            GhiChu = ghiChu;
            TrangThai = trangThai;
            TongTien = tongTien;
            IsDeleted = false;
            ChiTietDonHang = new List<ChiTietDonDatHangDTO>();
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

        /// <summary>
        /// Tính thành tiền
        /// </summary>
        public void TinhThanhTien()
        {
            ThanhTien = SoLuong * DonGia;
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
    }
}
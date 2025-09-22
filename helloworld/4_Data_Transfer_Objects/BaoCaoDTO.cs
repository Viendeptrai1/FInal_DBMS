using System;

namespace helloworld.DTOs
{
    /// <summary>
    /// DTO cho báo cáo tồn kho
    /// </summary>
    public class BaoCaoTonKhoDTO
    {
        public int SanPhamId { get; set; }
        public string MaSp { get; set; }
        public string TenSp { get; set; }
        public string NhomSp { get; set; }
        public string DonViTinh { get; set; }
        public int KhoId { get; set; }
        public string TenKho { get; set; }
        public int SoLuongTon { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaTriTonKho { get; set; }
        public DateTime NgayCapNhat { get; set; }
    }

    /// <summary>
    /// DTO cho báo cáo doanh thu
    /// </summary>
    public class BaoCaoDoanhThuDTO
    {
        public DateTime Ngay { get; set; }
        public int SoDonHang { get; set; }
        public decimal TongGiaTri { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoSanPham { get; set; }
    }

    /// <summary>
    /// DTO cho báo cáo sản phẩm bán chạy
    /// </summary>
    public class BaoCaoSanPhamBanChayDTO
    {
        public int SanPhamId { get; set; }
        public string MaSp { get; set; }
        public string TenSp { get; set; }
        public string NhomSp { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoDonHang { get; set; }
        public decimal TyLeBan { get; set; }
    }

    /// <summary>
    /// DTO cho báo cáo đơn hàng
    /// </summary>
    public class BaoCaoDonHangDTO
    {
        public int DonHangId { get; set; }
        public string MaDonHang { get; set; }
        public string TenNhaCungCap { get; set; }
        public DateTime NgayDat { get; set; }
        public string TrangThai { get; set; }
        public decimal TongTien { get; set; }
        public int SoSanPham { get; set; }
        public string GhiChu { get; set; }
    }

    /// <summary>
    /// DTO cho thống kê tổng quan
    /// </summary>
    public class ThongKeTongQuanDTO
    {
        public int TongSoSanPham { get; set; }
        public int TongSoKho { get; set; }
        public int TongSoNhaCungCap { get; set; }
        public int TongSoDonHang { get; set; }
        public int TongSoPhieuNhap { get; set; }
        public decimal TongGiaTriTonKho { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int SoDonHangChuaDuyet { get; set; }
        public int SoDonHangDaDuyet { get; set; }
        public int SoDonHangHuy { get; set; }
    }

    /// <summary>
    /// DTO cho báo cáo theo thời gian
    /// </summary>
    public class BaoCaoTheoThoiGianDTO
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public int SoDonHang { get; set; }
        public int SoPhieuNhap { get; set; }
        public decimal TongGiaTriDonHang { get; set; }
        public decimal TongGiaTriPhieuNhap { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoSanPhamNhap { get; set; }
        public int SoSanPhamXuat { get; set; }
    }
}

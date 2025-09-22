using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho báo cáo và thống kê
    /// </summary>
    public class BaoCaoDAL
    {
        private readonly DatabaseHelper _dbHelper;

        public BaoCaoDAL()
        {
            _dbHelper = new DatabaseHelper();
        }

        #region Báo cáo tồn kho
        /// <summary>
        /// Lấy báo cáo tồn kho theo kho
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKho(int? khoId = null)
        {
            var danhSach = new List<BaoCaoTonKhoDTO>();
            
            try
            {
                string sql = @"
                    SELECT 
                        sp.id as SanPhamId,
                        sp.ma_sp as MaSp,
                        sp.ten_sp as TenSp,
                        sp.nhom_sp as NhomSp,
                        sp.don_vi_tinh as DonViTinh,
                        k.id as KhoId,
                        k.ten_kho as TenKho,
                        ISNULL(tk.so_luong_ton, 0) as SoLuongTon,
                        sp.gia_nhap as GiaNhap,
                        ISNULL(tk.so_luong_ton * sp.gia_nhap, 0) as GiaTriTonKho,
                        GETDATE() as NgayCapNhat
                    FROM san_pham sp
                    CROSS JOIN kho k
                    LEFT JOIN ton_kho tk ON sp.id = tk.id_sp AND k.id = tk.id_kho
                    WHERE (@khoId IS NULL OR k.id = @khoId)
                    AND sp.trang_thai = 1
                    ORDER BY k.ten_kho, sp.ten_sp";

                using (var reader = _dbHelper.ExecuteReader(sql, new SqlParameter("@khoId", khoId ?? (object)DBNull.Value)))
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapBaoCaoTonKho(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo tồn kho: {ex.Message}");
            }

            return danhSach;
        }
        #endregion

        #region Báo cáo doanh thu
        /// <summary>
        /// Lấy báo cáo doanh thu theo ngày
        /// </summary>
        public List<BaoCaoDoanhThuDTO> LayBaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            var danhSach = new List<BaoCaoDoanhThuDTO>();
            
            try
            {
                string sql = @"
                    SELECT 
                        CAST(ddh.ngay_dat as DATE) as Ngay,
                        COUNT(*) as SoDonHang,
                        SUM(ddh.tong_gia_tri) as TongGiaTri,
                        SUM(ddh.tong_gia_tri) as DoanhThu,
                        ISNULL(SUM(ct.so_luong), 0) as SoSanPham
                    FROM don_dat_hang ddh
                    LEFT JOIN ct_dat_hang ct ON ddh.id = ct.id_ddh
                    WHERE ddh.ngay_dat BETWEEN @tuNgay AND @denNgay
                    AND ddh.trang_thai = 'DA_DUYET'
                    GROUP BY CAST(ddh.ngay_dat as DATE)
                    ORDER BY Ngay";

                using (var reader = _dbHelper.ExecuteReader(sql, 
                    new SqlParameter("@tuNgay", tuNgay.Date),
                    new SqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1))))
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapBaoCaoDoanhThu(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo doanh thu: {ex.Message}");
            }

            return danhSach;
        }
        #endregion

        #region Báo cáo sản phẩm bán chạy
        /// <summary>
        /// Lấy báo cáo sản phẩm bán chạy
        /// </summary>
        public List<BaoCaoSanPhamBanChayDTO> LayBaoCaoSanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top = 10)
        {
            var danhSach = new List<BaoCaoSanPhamBanChayDTO>();
            
            try
            {
                string sql = @"
                    SELECT TOP (@top)
                        sp.id as SanPhamId,
                        sp.ma_sp as MaSp,
                        sp.ten_sp as TenSp,
                        sp.nhom_sp as NhomSp,
                        SUM(ct.so_luong) as SoLuongBan,
                        SUM(ct.so_luong * ct.don_gia) as DoanhThu,
                        COUNT(DISTINCT ddh.id) as SoDonHang,
                        CAST(SUM(ct.so_luong) * 100.0 / (SELECT ISNULL(SUM(ct2.so_luong), 1) FROM ct_dat_hang ct2 
                             INNER JOIN don_dat_hang ddh2 ON ct2.id_ddh = ddh2.id 
                             WHERE ddh2.ngay_dat BETWEEN @tuNgay AND @denNgay 
                             AND ddh2.trang_thai = 'DA_DUYET') as DECIMAL(5,2)) as TyLeBan
                    FROM san_pham sp
                    INNER JOIN ct_dat_hang ct ON sp.id = ct.id_sp
                    INNER JOIN don_dat_hang ddh ON ct.id_ddh = ddh.id
                    WHERE ddh.ngay_dat BETWEEN @tuNgay AND @denNgay
                    AND ddh.trang_thai = 'DA_DUYET'
                    GROUP BY sp.id, sp.ma_sp, sp.ten_sp, sp.nhom_sp
                    ORDER BY SoLuongBan DESC";

                using (var reader = _dbHelper.ExecuteReader(sql, 
                    new SqlParameter("@top", top),
                    new SqlParameter("@tuNgay", tuNgay.Date),
                    new SqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1))))
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapBaoCaoSanPhamBanChay(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo sản phẩm bán chạy: {ex.Message}");
            }

            return danhSach;
        }
        #endregion

        #region Báo cáo đơn hàng
        /// <summary>
        /// Lấy báo cáo đơn hàng theo thời gian
        /// </summary>
        public List<BaoCaoDonHangDTO> LayBaoCaoDonHang(DateTime tuNgay, DateTime denNgay, string trangThai = null)
        {
            var danhSach = new List<BaoCaoDonHangDTO>();
            
            try
            {
                string sql = @"
                    SELECT 
                        ddh.id as DonHangId,
                        ddh.ma_ddh as MaDonHang,
                        ncc.ten_ncc as TenNhaCungCap,
                        ddh.ngay_dat as NgayDat,
                        ddh.trang_thai as TrangThai,
                        ddh.tong_gia_tri as TongTien,
                        ISNULL(COUNT(ct.id), 0) as SoSanPham,
                        ddh.ghi_chu as GhiChu
                    FROM don_dat_hang ddh
                    INNER JOIN nha_cung_cap ncc ON ddh.id_ncc = ncc.id
                    LEFT JOIN ct_dat_hang ct ON ddh.id = ct.id_ddh
                    WHERE ddh.ngay_dat BETWEEN @tuNgay AND @denNgay
                    AND (@trangThai IS NULL OR ddh.trang_thai = @trangThai)
                    GROUP BY ddh.id, ddh.ma_ddh, ncc.ten_ncc, ddh.ngay_dat, ddh.trang_thai, ddh.tong_gia_tri, ddh.ghi_chu
                    ORDER BY ddh.ngay_dat DESC";

                using (var reader = _dbHelper.ExecuteReader(sql, 
                    new SqlParameter("@tuNgay", tuNgay.Date),
                    new SqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1)),
                    new SqlParameter("@trangThai", trangThai ?? (object)DBNull.Value)))
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapBaoCaoDonHang(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo đơn hàng: {ex.Message}");
            }

            return danhSach;
        }
        #endregion

        #region Thống kê tổng quan
        /// <summary>
        /// Lấy thống kê tổng quan
        /// </summary>
        public ThongKeTongQuanDTO LayThongKeTongQuan()
        {
            var thongKe = new ThongKeTongQuanDTO();
            
            try
            {
                string sql = @"
                    SELECT 
                        (SELECT COUNT(*) FROM san_pham WHERE trang_thai = 1) as TongSoSanPham,
                        (SELECT COUNT(*) FROM kho) as TongSoKho,
                        (SELECT COUNT(*) FROM nha_cung_cap WHERE trang_thai = 1) as TongSoNhaCungCap,
                        (SELECT COUNT(*) FROM don_dat_hang) as TongSoDonHang,
                        (SELECT COUNT(*) FROM phieu_nhap) as TongSoPhieuNhap,
                        (SELECT ISNULL(SUM(tk.so_luong_ton * sp.gia_nhap), 0) FROM ton_kho tk 
                         INNER JOIN san_pham sp ON tk.id_sp = sp.id) as TongGiaTriTonKho,
                        (SELECT ISNULL(SUM(tong_gia_tri), 0) FROM don_dat_hang 
                         WHERE trang_thai = 'DA_DUYET') as TongDoanhThu,
                        (SELECT COUNT(*) FROM don_dat_hang WHERE trang_thai = 'CHUA_DUYET') as SoDonHangChuaDuyet,
                        (SELECT COUNT(*) FROM don_dat_hang WHERE trang_thai = 'DA_DUYET') as SoDonHangDaDuyet,
                        (SELECT COUNT(*) FROM don_dat_hang WHERE trang_thai = 'HUY') as SoDonHangHuy";

                using (var reader = _dbHelper.ExecuteReader(sql))
                {
                    if (reader.Read())
                    {
                        thongKe = MapThongKeTongQuan(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy thống kê tổng quan: {ex.Message}");
            }

            return thongKe;
        }
        #endregion

        #region Báo cáo theo thời gian
        /// <summary>
        /// Lấy báo cáo theo thời gian
        /// </summary>
        public BaoCaoTheoThoiGianDTO LayBaoCaoTheoThoiGian(DateTime tuNgay, DateTime denNgay)
        {
            var baoCao = new BaoCaoTheoThoiGianDTO
            {
                TuNgay = tuNgay,
                DenNgay = denNgay
            };
            
            try
            {
                string sql = @"
                    SELECT 
                        (SELECT COUNT(*) FROM don_dat_hang 
                         WHERE ngay_dat BETWEEN @tuNgay AND @denNgay) as SoDonHang,
                        (SELECT COUNT(*) FROM phieu_nhap 
                         WHERE ngay_nhap BETWEEN @tuNgay AND @denNgay) as SoPhieuNhap,
                        (SELECT ISNULL(SUM(tong_gia_tri), 0) FROM don_dat_hang 
                         WHERE ngay_dat BETWEEN @tuNgay AND @denNgay) as TongGiaTriDonHang,
                        (SELECT ISNULL(SUM(tong_gia_tri), 0) FROM phieu_nhap 
                         WHERE ngay_nhap BETWEEN @tuNgay AND @denNgay) as TongGiaTriPhieuNhap,
                        (SELECT ISNULL(SUM(tong_gia_tri), 0) FROM don_dat_hang 
                         WHERE ngay_dat BETWEEN @tuNgay AND @denNgay 
                         AND trang_thai = 'DA_DUYET') as DoanhThu,
                        (SELECT ISNULL(SUM(ct.so_luong_nhap), 0) FROM ct_phieu_nhap ct
                         INNER JOIN phieu_nhap pn ON ct.id_phieu_nhap = pn.id
                         WHERE pn.ngay_nhap BETWEEN @tuNgay AND @denNgay) as SoSanPhamNhap,
                        (SELECT ISNULL(SUM(ct.so_luong), 0) FROM ct_dat_hang ct
                         INNER JOIN don_dat_hang ddh ON ct.id_ddh = ddh.id
                         WHERE ddh.ngay_dat BETWEEN @tuNgay AND @denNgay 
                         AND ddh.trang_thai = 'DA_DUYET') as SoSanPhamXuat";

                using (var reader = _dbHelper.ExecuteReader(sql, 
                    new SqlParameter("@tuNgay", tuNgay.Date),
                    new SqlParameter("@denNgay", denNgay.Date.AddDays(1).AddSeconds(-1))))
                {
                    if (reader.Read())
                    {
                        baoCao.SoDonHang = reader.GetInt32(0);
                        baoCao.SoPhieuNhap = reader.GetInt32(1);
                        baoCao.TongGiaTriDonHang = reader.GetDecimal(2);
                        baoCao.TongGiaTriPhieuNhap = reader.GetDecimal(3);
                        baoCao.DoanhThu = reader.GetDecimal(4);
                        baoCao.SoSanPhamNhap = reader.GetInt32(5);
                        baoCao.SoSanPhamXuat = reader.GetInt32(6);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo theo thời gian: {ex.Message}");
            }

            return baoCao;
        }
        #endregion

        #region Mapping Methods
        private BaoCaoTonKhoDTO MapBaoCaoTonKho(SqlDataReader reader)
        {
            return new BaoCaoTonKhoDTO
            {
                SanPhamId = reader.GetInt32(0),
                MaSp = reader.GetString(1),
                TenSp = reader.GetString(2),
                NhomSp = reader.IsDBNull(3) ? "" : reader.GetString(3),
                DonViTinh = reader.GetString(4),
                KhoId = reader.GetInt32(5),
                TenKho = reader.GetString(6),
                SoLuongTon = reader.GetInt32(7),
                GiaNhap = reader.GetDecimal(8),
                GiaTriTonKho = reader.GetDecimal(9),
                NgayCapNhat = reader.GetDateTime(10)
            };
        }

        private BaoCaoDoanhThuDTO MapBaoCaoDoanhThu(SqlDataReader reader)
        {
            return new BaoCaoDoanhThuDTO
            {
                Ngay = reader.GetDateTime(0),
                SoDonHang = reader.GetInt32(1),
                TongGiaTri = reader.GetDecimal(2),
                DoanhThu = reader.GetDecimal(3),
                SoSanPham = reader.GetInt32(4)
            };
        }

        private BaoCaoSanPhamBanChayDTO MapBaoCaoSanPhamBanChay(SqlDataReader reader)
        {
            return new BaoCaoSanPhamBanChayDTO
            {
                SanPhamId = reader.GetInt32(0),
                MaSp = reader.GetString(1),
                TenSp = reader.GetString(2),
                NhomSp = reader.IsDBNull(3) ? "" : reader.GetString(3),
                SoLuongBan = reader.GetInt32(4),
                DoanhThu = reader.GetDecimal(5),
                SoDonHang = reader.GetInt32(6),
                TyLeBan = reader.GetDecimal(7)
            };
        }

        private BaoCaoDonHangDTO MapBaoCaoDonHang(SqlDataReader reader)
        {
            return new BaoCaoDonHangDTO
            {
                DonHangId = reader.GetInt32(0),
                MaDonHang = reader.GetString(1),
                TenNhaCungCap = reader.GetString(2),
                NgayDat = reader.GetDateTime(3),
                TrangThai = reader.GetString(4),
                TongTien = reader.GetDecimal(5),
                SoSanPham = reader.GetInt32(6),
                GhiChu = reader.IsDBNull(7) ? "" : reader.GetString(7)
            };
        }

        private ThongKeTongQuanDTO MapThongKeTongQuan(SqlDataReader reader)
        {
            return new ThongKeTongQuanDTO
            {
                TongSoSanPham = reader.GetInt32(0),
                TongSoKho = reader.GetInt32(1),
                TongSoNhaCungCap = reader.GetInt32(2),
                TongSoDonHang = reader.GetInt32(3),
                TongSoPhieuNhap = reader.GetInt32(4),
                TongGiaTriTonKho = reader.GetDecimal(5),
                TongDoanhThu = reader.GetDecimal(6),
                SoDonHangChuaDuyet = reader.GetInt32(7),
                SoDonHangDaDuyet = reader.GetInt32(8),
                SoDonHangHuy = reader.GetInt32(9)
            };
        }
        #endregion

        #region Báo cáo tồn kho nâng cao
        /// <summary>
        /// Lấy báo cáo sản phẩm sắp hết hàng
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKhoSapHetHang(int ngưỡng)
        {
            var danhSach = new List<BaoCaoTonKhoDTO>();
            
            try
            {
                string sql = @"
                    SELECT 
                        sp.id as SanPhamId,
                        sp.ma_sp as MaSp,
                        sp.ten_sp as TenSp,
                        sp.nhom_sp as NhomSp,
                        sp.don_vi_tinh as DonViTinh,
                        k.id as KhoId,
                        k.ten_kho as TenKho,
                        ISNULL(tk.so_luong_ton, 0) as SoLuongTon,
                        sp.gia_nhap as GiaNhap,
                        ISNULL(tk.so_luong_ton * sp.gia_nhap, 0) as GiaTriTonKho,
                        GETDATE() as NgayCapNhat
                    FROM san_pham sp
                    CROSS JOIN kho k
                    LEFT JOIN ton_kho tk ON sp.id = tk.id_sp AND k.id = tk.id_kho
                    WHERE sp.trang_thai = 1
                    AND ISNULL(tk.so_luong_ton, 0) > 0
                    AND ISNULL(tk.so_luong_ton, 0) <= @ngưỡng
                    ORDER BY k.ten_kho, sp.ten_sp";

                using (var reader = _dbHelper.ExecuteReader(sql, new SqlParameter("@ngưỡng", ngưỡng)))
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapBaoCaoTonKho(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo sản phẩm sắp hết hàng: {ex.Message}");
            }

            return danhSach;
        }

        /// <summary>
        /// Lấy báo cáo sản phẩm hết hàng
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKhoHetHang()
        {
            var danhSach = new List<BaoCaoTonKhoDTO>();
            
            try
            {
                string sql = @"
                    SELECT 
                        sp.id as SanPhamId,
                        sp.ma_sp as MaSp,
                        sp.ten_sp as TenSp,
                        sp.nhom_sp as NhomSp,
                        sp.don_vi_tinh as DonViTinh,
                        k.id as KhoId,
                        k.ten_kho as TenKho,
                        ISNULL(tk.so_luong_ton, 0) as SoLuongTon,
                        sp.gia_nhap as GiaNhap,
                        ISNULL(tk.so_luong_ton * sp.gia_nhap, 0) as GiaTriTonKho,
                        GETDATE() as NgayCapNhat
                    FROM san_pham sp
                    CROSS JOIN kho k
                    LEFT JOIN ton_kho tk ON sp.id = tk.id_sp AND k.id = tk.id_kho
                    WHERE sp.trang_thai = 1
                    AND ISNULL(tk.so_luong_ton, 0) = 0
                    ORDER BY k.ten_kho, sp.ten_sp";

                using (var reader = _dbHelper.ExecuteReader(sql))
                {
                    while (reader.Read())
                    {
                        danhSach.Add(MapBaoCaoTonKho(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo sản phẩm hết hàng: {ex.Message}");
            }

            return danhSach;
        }
        #endregion

        public void Dispose()
        {
            _dbHelper?.Dispose();
        }
    }
}
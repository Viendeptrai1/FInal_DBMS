using System;
using System.Collections.Generic;
using helloworld.DAL;
using helloworld.DTOs;

namespace helloworld.BLL
{
    /// <summary>
    /// Business Logic Layer cho báo cáo và thống kê
    /// </summary>
    public class BaoCaoBLL
    {
        private readonly BaoCaoDAL _baoCaoDAL;

        public BaoCaoBLL()
        {
            _baoCaoDAL = new BaoCaoDAL();
        }

        #region Báo cáo tồn kho
        /// <summary>
        /// Lấy báo cáo tồn kho
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKho(int? khoId = null)
        {
            try
            {
                return _baoCaoDAL.LayBaoCaoTonKho(khoId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo tồn kho: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo tồn kho theo nhóm sản phẩm
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKhoTheoNhom(string nhomSp)
        {
            try
            {
                var danhSach = _baoCaoDAL.LayBaoCaoTonKho();
                return danhSach.FindAll(x => x.NhomSp == nhomSp);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo tồn kho theo nhóm: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo tồn kho sắp hết hàng (số lượng < ngưỡng)
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKhoSapHetHang(int ngưỡng = 10)
        {
            try
            {
                var danhSach = _baoCaoDAL.LayBaoCaoTonKho();
                return danhSach.FindAll(x => x.SoLuongTon < ngưỡng && x.SoLuongTon > 0);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo tồn kho sắp hết hàng: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo tồn kho hết hàng
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKhoHetHang()
        {
            try
            {
                var danhSach = _baoCaoDAL.LayBaoCaoTonKho();
                return danhSach.FindAll(x => x.SoLuongTon == 0);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo tồn kho hết hàng: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo tồn kho chỉ hiển thị sản phẩm có tồn kho thực tế
        /// </summary>
        public List<BaoCaoTonKhoDTO> LayBaoCaoTonKhoCoHang(int? khoId = null)
        {
            try
            {
                return _baoCaoDAL.LayBaoCaoTonKhoCoHang(khoId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo tồn kho có hàng: {ex.Message}");
            }
        }
        #endregion

        #region Báo cáo doanh thu
        /// <summary>
        /// Lấy báo cáo doanh thu theo ngày
        /// </summary>
        public List<BaoCaoDoanhThuDTO> LayBaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                if (tuNgay > denNgay)
                    throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");

                return _baoCaoDAL.LayBaoCaoDoanhThu(tuNgay, denNgay);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo doanh thu: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo tháng
        /// </summary>
        public List<BaoCaoDoanhThuDTO> LayBaoCaoDoanhThuTheoThang(int nam, int thang)
        {
            try
            {
                var tuNgay = new DateTime(nam, thang, 1);
                var denNgay = tuNgay.AddMonths(1).AddDays(-1);
                return LayBaoCaoDoanhThu(tuNgay, denNgay);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo doanh thu theo tháng: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo năm
        /// </summary>
        public List<BaoCaoDoanhThuDTO> LayBaoCaoDoanhThuTheoNam(int nam)
        {
            try
            {
                var tuNgay = new DateTime(nam, 1, 1);
                var denNgay = new DateTime(nam, 12, 31);
                return LayBaoCaoDoanhThu(tuNgay, denNgay);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo doanh thu theo năm: {ex.Message}");
            }
        }
        #endregion

        #region Báo cáo sản phẩm bán chạy
        /// <summary>
        /// Lấy báo cáo sản phẩm bán chạy
        /// </summary>
        public List<BaoCaoSanPhamBanChayDTO> LayBaoCaoSanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top = 10)
        {
            try
            {
                if (tuNgay > denNgay)
                    throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");

                if (top <= 0)
                    throw new ArgumentException("Số lượng top phải lớn hơn 0");

                return _baoCaoDAL.LayBaoCaoSanPhamBanChay(tuNgay, denNgay, top);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo sản phẩm bán chạy: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo sản phẩm bán chạy theo tháng
        /// </summary>
        public List<BaoCaoSanPhamBanChayDTO> LayBaoCaoSanPhamBanChayTheoThang(int nam, int thang, int top = 10)
        {
            try
            {
                var tuNgay = new DateTime(nam, thang, 1);
                var denNgay = tuNgay.AddMonths(1).AddDays(-1);
                return LayBaoCaoSanPhamBanChay(tuNgay, denNgay, top);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo sản phẩm bán chạy theo tháng: {ex.Message}");
            }
        }
        #endregion

        #region Báo cáo đơn hàng
        /// <summary>
        /// Lấy báo cáo đơn hàng
        /// </summary>
        public List<BaoCaoDonHangDTO> LayBaoCaoDonHang(DateTime tuNgay, DateTime denNgay, string trangThai = null)
        {
            try
            {
                if (tuNgay > denNgay)
                    throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");

                return _baoCaoDAL.LayBaoCaoDonHang(tuNgay, denNgay, trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo đơn hàng: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo đơn hàng chưa duyệt
        /// </summary>
        public List<BaoCaoDonHangDTO> LayBaoCaoDonHangChuaDuyet(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                return LayBaoCaoDonHang(tuNgay, denNgay, "CHUA_DUYET");
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo đơn hàng chưa duyệt: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy báo cáo đơn hàng đã duyệt
        /// </summary>
        public List<BaoCaoDonHangDTO> LayBaoCaoDonHangDaDuyet(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                return LayBaoCaoDonHang(tuNgay, denNgay, "DA_DUYET");
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo đơn hàng đã duyệt: {ex.Message}");
            }
        }
        #endregion

        #region Thống kê tổng quan
        /// <summary>
        /// Lấy thống kê tổng quan
        /// </summary>
        public ThongKeTongQuanDTO LayThongKeTongQuan()
        {
            try
            {
                return _baoCaoDAL.LayThongKeTongQuan();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy thống kê tổng quan: {ex.Message}");
            }
        }
        #endregion

        #region Báo cáo theo thời gian
        /// <summary>
        /// Lấy báo cáo theo thời gian
        /// </summary>
        public BaoCaoTheoThoiGianDTO LayBaoCaoTheoThoiGian(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                if (tuNgay > denNgay)
                    throw new ArgumentException("Từ ngày không được lớn hơn đến ngày");

                return _baoCaoDAL.LayBaoCaoTheoThoiGian(tuNgay, denNgay);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy báo cáo theo thời gian: {ex.Message}");
            }
        }
        #endregion

        #region Utility Methods
        /// <summary>
        /// Tính tổng doanh thu trong khoảng thời gian
        /// </summary>
        public decimal TinhTongDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var baoCao = LayBaoCaoTheoThoiGian(tuNgay, denNgay);
                return baoCao.DoanhThu;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi tính tổng doanh thu: {ex.Message}");
            }
        }

        /// <summary>
        /// Tính tỷ lệ tăng trưởng doanh thu
        /// </summary>
        public decimal TinhTyLeTangTruongDoanhThu(DateTime thangTruoc, DateTime thangNay)
        {
            try
            {
                var doanhThuThangTruoc = TinhTongDoanhThu(thangTruoc, thangTruoc.AddMonths(1).AddDays(-1));
                var doanhThuThangNay = TinhTongDoanhThu(thangNay, thangNay.AddMonths(1).AddDays(-1));

                if (doanhThuThangTruoc == 0)
                    return doanhThuThangNay > 0 ? 100 : 0;

                return Math.Round((doanhThuThangNay - doanhThuThangTruoc) / doanhThuThangTruoc * 100, 2);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi tính tỷ lệ tăng trưởng doanh thu: {ex.Message}");
            }
        }
        #endregion


        public void Dispose()
        {
            _baoCaoDAL?.Dispose();
        }
    }
}

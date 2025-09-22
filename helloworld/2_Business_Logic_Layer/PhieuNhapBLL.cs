using System;
using System.Collections.Generic;
using System.Linq;
using helloworld.DTOs;
using helloworld.DAL;

namespace helloworld.BLL
{
    /// <summary>
    /// Business Logic Layer cho quản lý phiếu nhập
    /// </summary>
    public class PhieuNhapBLL
    {
        private readonly PhieuNhapDAL _phieuNhapDAL;

        public PhieuNhapBLL()
        {
            _phieuNhapDAL = new PhieuNhapDAL();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả phiếu nhập
        /// </summary>
        /// <returns>Danh sách phiếu nhập</returns>
        public List<PhieuNhapDTO> LayDanhSachPhieuNhap()
        {
            try
            {
                return _phieuNhapDAL.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy danh sách phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Lấy phiếu nhập theo ID
        /// </summary>
        /// <param name="id">ID phiếu nhập</param>
        /// <returns>Phiếu nhập</returns>
        public PhieuNhapDTO LayPhieuNhapTheoId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            try
            {
                return _phieuNhapDAL.SelectById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy phiếu nhập ID {id}", ex);
            }
        }

        /// <summary>
        /// Lấy phiếu nhập theo mã phiếu
        /// </summary>
        /// <param name="maPhieu">Mã phiếu</param>
        /// <returns>Phiếu nhập</returns>
        public PhieuNhapDTO LayPhieuNhapTheoMaPhieu(string maPhieu)
        {
            if (string.IsNullOrWhiteSpace(maPhieu))
                throw new ArgumentException("Mã phiếu không được để trống");

            try
            {
                return _phieuNhapDAL.SelectByMaPhieu(maPhieu);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy phiếu nhập theo mã {maPhieu}", ex);
            }
        }

        /// <summary>
        /// Thêm phiếu nhập mới
        /// </summary>
        /// <param name="phieuNhap">Thông tin phiếu nhập</param>
        /// <returns>ID phiếu nhập mới</returns>
        public int ThemPhieuNhap(PhieuNhapDTO phieuNhap)
        {
            ValidatePhieuNhap(phieuNhap);

            // Kiểm tra mã phiếu đã tồn tại chưa
            if (_phieuNhapDAL.IsMaPhieuExists(phieuNhap.MaPhieu))
                throw new Exception("Mã phiếu đã tồn tại");

            try
            {
                return _phieuNhapDAL.Insert(phieuNhap);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Cập nhật phiếu nhập
        /// </summary>
        /// <param name="phieuNhap">Thông tin phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int CapNhatPhieuNhap(PhieuNhapDTO phieuNhap)
        {
            if (phieuNhap.Id <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            ValidatePhieuNhap(phieuNhap);

            // Kiểm tra mã phiếu đã tồn tại chưa (trừ phiếu hiện tại)
            if (_phieuNhapDAL.IsMaPhieuExists(phieuNhap.MaPhieu, phieuNhap.Id))
                throw new Exception("Mã phiếu đã tồn tại");

            try
            {
                return _phieuNhapDAL.Update(phieuNhap);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi cập nhật phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Xóa phiếu nhập
        /// </summary>
        /// <param name="id">ID phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaPhieuNhap(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            try
            {
                return _phieuNhapDAL.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa phiếu nhập ID {id}", ex);
            }
        }

        /// <summary>
        /// Lấy chi tiết phiếu nhập
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        /// <returns>Danh sách chi tiết phiếu nhập</returns>
        public List<ChiTietPhieuNhapDTO> LayChiTietPhieuNhap(int phieuNhapId)
        {
            if (phieuNhapId <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            try
            {
                return _phieuNhapDAL.SelectChiTietPhieuNhapByPhieuId(phieuNhapId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy chi tiết phiếu nhập ID {phieuNhapId}", ex);
            }
        }

        /// <summary>
        /// Thêm chi tiết phiếu nhập
        /// </summary>
        /// <param name="chiTiet">Thông tin chi tiết phiếu nhập</param>
        /// <returns>ID chi tiết mới</returns>
        public int ThemChiTietPhieuNhap(ChiTietPhieuNhapDTO chiTiet)
        {
            ValidateChiTietPhieuNhap(chiTiet);

            try
            {
                return _phieuNhapDAL.InsertChiTietPhieuNhap(chiTiet);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm chi tiết phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết phiếu nhập
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaTatCaChiTietPhieuNhap(int phieuNhapId)
        {
            if (phieuNhapId <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            try
            {
                return _phieuNhapDAL.DeleteChiTietPhieuNhapByPhieuId(phieuNhapId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa chi tiết phiếu nhập ID {phieuNhapId}", ex);
            }
        }

        /// <summary>
        /// Tạo phiếu nhập từ đơn đặt hàng
        /// </summary>
        /// <param name="donDatHangId">ID đơn đặt hàng</param>
        /// <param name="khoId">ID kho</param>
        /// <param name="maPhieu">Mã phiếu</param>
        /// <param name="ghiChu">Ghi chú</param>
        /// <returns>ID phiếu nhập mới</returns>
        public int TaoPhieuNhapTuDonHang(int donDatHangId, int khoId, string maPhieu, string ghiChu = null)
        {
            if (donDatHangId <= 0)
                throw new ArgumentException("ID đơn đặt hàng không hợp lệ");
            if (khoId <= 0)
                throw new ArgumentException("ID kho không hợp lệ");
            if (string.IsNullOrWhiteSpace(maPhieu))
                throw new ArgumentException("Mã phiếu không được để trống");

            // Kiểm tra mã phiếu đã tồn tại chưa
            if (_phieuNhapDAL.IsMaPhieuExists(maPhieu))
                throw new Exception("Mã phiếu đã tồn tại");

            try
            {
                var phieuNhap = new PhieuNhapDTO
                {
                    MaPhieu = maPhieu,
                    DonDatHangId = donDatHangId,
                    KhoId = khoId,
                    NgayNhap = DateTime.Now,
                    GhiChu = ghiChu,
                    TrangThai = "NHAP",
                    TongGiaTri = 0
                };

                return _phieuNhapDAL.Insert(phieuNhap);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi tạo phiếu nhập từ đơn hàng", ex);
            }
        }

        /// <summary>
        /// Xác nhận hoàn thành phiếu nhập
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XacNhanHoanThanhPhieuNhap(int phieuNhapId)
        {
            if (phieuNhapId <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            try
            {
                var phieuNhap = _phieuNhapDAL.SelectById(phieuNhapId);
                if (phieuNhap == null)
                    throw new Exception("Không tìm thấy phiếu nhập");

                if (phieuNhap.TrangThai == "HOAN_THANH")
                    throw new Exception("Phiếu nhập đã được hoàn thành");

                phieuNhap.TrangThai = "HOAN_THANH";
                return _phieuNhapDAL.Update(phieuNhap);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xác nhận hoàn thành phiếu nhập ID {phieuNhapId}", ex);
            }
        }

        /// <summary>
        /// Tính tổng giá trị phiếu nhập
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        /// <returns>Tổng giá trị</returns>
        public decimal TinhTongGiaTriPhieuNhap(int phieuNhapId)
        {
            try
            {
                var chiTietList = _phieuNhapDAL.SelectChiTietPhieuNhapByPhieuId(phieuNhapId);
                return chiTietList.Sum(ct => ct.ThanhTien);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi tính tổng giá trị phiếu nhập ID {phieuNhapId}", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Validate thông tin phiếu nhập
        /// </summary>
        /// <param name="phieuNhap">Phiếu nhập</param>
        private void ValidatePhieuNhap(PhieuNhapDTO phieuNhap)
        {
            if (phieuNhap == null)
                throw new ArgumentNullException(nameof(phieuNhap));

            if (string.IsNullOrWhiteSpace(phieuNhap.MaPhieu))
                throw new ArgumentException("Mã phiếu không được để trống");

            if (phieuNhap.DonDatHangId <= 0)
                throw new ArgumentException("Đơn đặt hàng không hợp lệ");

            if (phieuNhap.KhoId <= 0)
                throw new ArgumentException("Kho không hợp lệ");

            if (string.IsNullOrWhiteSpace(phieuNhap.TrangThai))
                throw new ArgumentException("Trạng thái không được để trống");
        }

        /// <summary>
        /// Validate thông tin chi tiết phiếu nhập
        /// </summary>
        /// <param name="chiTiet">Chi tiết phiếu nhập</param>
        private void ValidateChiTietPhieuNhap(ChiTietPhieuNhapDTO chiTiet)
        {
            if (chiTiet == null)
                throw new ArgumentNullException(nameof(chiTiet));

            if (chiTiet.PhieuNhapId <= 0)
                throw new ArgumentException("ID phiếu nhập không hợp lệ");

            if (chiTiet.SanPhamId <= 0)
                throw new ArgumentException("Sản phẩm không hợp lệ");

            if (chiTiet.SoLuongNhap <= 0)
                throw new ArgumentException("Số lượng nhập phải lớn hơn 0");

            if (chiTiet.DonGia < 0)
                throw new ArgumentException("Đơn giá không được âm");
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            _phieuNhapDAL?.Dispose();
        }
        #endregion
    }
}

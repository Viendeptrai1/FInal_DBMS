using System;
using System.Collections.Generic;
using System.Linq;
using helloworld.DTOs;
using helloworld.DAL;

namespace helloworld.BLL
{
    /// <summary>
    /// Business Logic Layer cho quản lý đơn đặt hàng
    /// </summary>
    public class DonDatHangBLL : IDisposable
    {
        private DonDatHangDAL _donDatHangDAL;

        public DonDatHangBLL()
        {
            _donDatHangDAL = new DonDatHangDAL();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả đơn đặt hàng
        /// </summary>
        /// <returns>Danh sách đơn đặt hàng</returns>
        public List<DonDatHangDTO> LayTatCaDonDatHang()
        {
            try
            {
                return _donDatHangDAL.SelectAll();
            }
            catch (Exception ex)
            {
                throw new BusinessException("Lỗi lấy danh sách đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Lấy đơn đặt hàng theo ID
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Đơn đặt hàng</returns>
        public DonDatHangDTO LayDonDatHangTheoId(int id)
        {
            try
            {
                return _donDatHangDAL.SelectById(id);
            }
            catch (Exception ex)
            {
                throw new BusinessException($"Lỗi lấy đơn đặt hàng ID {id}", ex);
            }
        }

        /// <summary>
        /// Lấy đơn đặt hàng theo mã đơn hàng
        /// </summary>
        /// <param name="maDonHang">Mã đơn hàng</param>
        /// <returns>Đơn đặt hàng</returns>
        public DonDatHangDTO LayDonDatHangTheoMa(string maDonHang)
        {
            try
            {
                return _donDatHangDAL.SelectByMaDonHang(maDonHang);
            }
            catch (Exception ex)
            {
                throw new BusinessException($"Lỗi lấy đơn đặt hàng mã {maDonHang}", ex);
            }
        }

        /// <summary>
        /// Thêm đơn đặt hàng mới
        /// </summary>
        /// <param name="donDatHang">Thông tin đơn đặt hàng</param>
        /// <returns>ID đơn đặt hàng mới</returns>
        public int ThemDonDatHang(DonDatHangDTO donDatHang)
        {
            try
            {
                // Validation
                ValidateDonDatHang(donDatHang);

                // Kiểm tra mã đơn hàng đã tồn tại chưa
                if (_donDatHangDAL.IsMaDonHangExists(donDatHang.MaDonHang))
                {
                    throw new BusinessException("Mã đơn hàng đã tồn tại!");
                }

                // Tạo mã đơn hàng tự động nếu chưa có
                if (string.IsNullOrWhiteSpace(donDatHang.MaDonHang))
                {
                    donDatHang.MaDonHang = TaoMaDonHangTuDong();
                }

                // Tính tổng tiền
                TinhTongTien(donDatHang);

                return _donDatHangDAL.Insert(donDatHang);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException("Lỗi thêm đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Cập nhật đơn đặt hàng
        /// </summary>
        /// <param name="donDatHang">Thông tin đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int CapNhatDonDatHang(DonDatHangDTO donDatHang)
        {
            try
            {
                // Validation
                ValidateDonDatHang(donDatHang);

                // Kiểm tra mã đơn hàng đã tồn tại chưa (trừ chính nó)
                if (_donDatHangDAL.IsMaDonHangExists(donDatHang.MaDonHang, donDatHang.Id))
                {
                    throw new BusinessException("Mã đơn hàng đã tồn tại!");
                }

                // Tính tổng tiền
                TinhTongTien(donDatHang);

                return _donDatHangDAL.Update(donDatHang);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException("Lỗi cập nhật đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa đơn đặt hàng
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaDonDatHang(int id)
        {
            try
            {
                // Kiểm tra đơn đặt hàng có tồn tại không
                var donDatHang = _donDatHangDAL.SelectById(id);
                if (donDatHang == null)
                {
                    throw new BusinessException("Đơn đặt hàng không tồn tại!");
                }

                // Kiểm tra trạng thái đơn hàng
                if (donDatHang.TrangThai == "DELIVERED")
                {
                    throw new BusinessException("Không thể xóa đơn hàng đã giao!");
                }

                return _donDatHangDAL.Delete(id);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException("Lỗi xóa đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn đơn đặt hàng
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaVinhVienDonDatHang(int id)
        {
            try
            {
                return _donDatHangDAL.DeletePermanent(id);
            }
            catch (Exception ex)
            {
                throw new BusinessException("Lỗi xóa vĩnh viễn đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Lấy chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donDatHangId">ID đơn đặt hàng</param>
        /// <returns>Danh sách chi tiết</returns>
        public List<ChiTietDonDatHangDTO> LayChiTietDonDatHang(int donDatHangId)
        {
            try
            {
                return _donDatHangDAL.GetChiTietDonDatHang(donDatHangId);
            }
            catch (Exception ex)
            {
                throw new BusinessException($"Lỗi lấy chi tiết đơn đặt hàng {donDatHangId}", ex);
            }
        }

        /// <summary>
        /// Thêm chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="chiTiet">Chi tiết đơn đặt hàng</param>
        /// <returns>ID chi tiết mới</returns>
        public int ThemChiTietDonDatHang(ChiTietDonDatHangDTO chiTiet)
        {
            try
            {
                // Validation
                ValidateChiTietDonDatHang(chiTiet);

                // Tính thành tiền
                chiTiet.TinhThanhTien();

                return _donDatHangDAL.InsertChiTiet(chiTiet);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException("Lỗi thêm chi tiết đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="id">ID chi tiết</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaChiTietDonDatHang(int id)
        {
            try
            {
                return _donDatHangDAL.DeleteChiTiet(id);
            }
            catch (Exception ex)
            {
                throw new BusinessException("Lỗi xóa chi tiết đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donDatHangId">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaTatCaChiTietDonDatHang(int donDatHangId)
        {
            try
            {
                return _donDatHangDAL.DeleteAllChiTiet(donDatHangId);
            }
            catch (Exception ex)
            {
                throw new BusinessException("Lỗi xóa tất cả chi tiết đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Cập nhật trạng thái đơn đặt hàng
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <param name="trangThai">Trạng thái mới</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int CapNhatTrangThai(int id, string trangThai)
        {
            try
            {
                var donDatHang = _donDatHangDAL.SelectById(id);
                if (donDatHang == null)
                {
                    throw new BusinessException("Đơn đặt hàng không tồn tại!");
                }

                donDatHang.TrangThai = trangThai;
                return _donDatHangDAL.Update(donDatHang);
            }
            catch (Exception ex)
            {
                if (ex is BusinessException)
                    throw;
                throw new BusinessException("Lỗi cập nhật trạng thái đơn đặt hàng", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Validation đơn đặt hàng
        /// </summary>
        /// <param name="donDatHang">Đơn đặt hàng</param>
        private void ValidateDonDatHang(DonDatHangDTO donDatHang)
        {
            if (donDatHang == null)
                throw new BusinessException("Thông tin đơn đặt hàng không hợp lệ!");

            if (string.IsNullOrWhiteSpace(donDatHang.MaDonHang))
                throw new BusinessException("Mã đơn hàng không được để trống!");

            if (donDatHang.NhaCungCapId <= 0)
                throw new BusinessException("Nhà cung cấp không hợp lệ!");

            if (donDatHang.NgayDat == DateTime.MinValue)
                throw new BusinessException("Ngày đặt không hợp lệ!");

            if (donDatHang.NgayGiao.HasValue && donDatHang.NgayGiao < donDatHang.NgayDat)
                throw new BusinessException("Ngày giao không được nhỏ hơn ngày đặt!");
        }

        /// <summary>
        /// Validation chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="chiTiet">Chi tiết đơn đặt hàng</param>
        private void ValidateChiTietDonDatHang(ChiTietDonDatHangDTO chiTiet)
        {
            if (chiTiet == null)
                throw new BusinessException("Thông tin chi tiết không hợp lệ!");

            if (chiTiet.DonDatHangId <= 0)
                throw new BusinessException("ID đơn đặt hàng không hợp lệ!");

            if (chiTiet.SanPhamId <= 0)
                throw new BusinessException("Sản phẩm không hợp lệ!");

            if (chiTiet.SoLuong <= 0)
                throw new BusinessException("Số lượng phải lớn hơn 0!");

            if (chiTiet.DonGia < 0)
                throw new BusinessException("Đơn giá không được âm!");
        }

        /// <summary>
        /// Tạo mã đơn hàng tự động
        /// </summary>
        /// <returns>Mã đơn hàng</returns>
        private string TaoMaDonHangTuDong()
        {
            string prefix = "DDH";
            string dateStr = DateTime.Now.ToString("yyyyMMdd");
            string timeStr = DateTime.Now.ToString("HHmmss");
            return $"{prefix}{dateStr}{timeStr}";
        }

        /// <summary>
        /// Tính tổng tiền đơn đặt hàng
        /// </summary>
        /// <param name="donDatHang">Đơn đặt hàng</param>
        private void TinhTongTien(DonDatHangDTO donDatHang)
        {
            try
            {
                var chiTietList = _donDatHangDAL.GetChiTietDonDatHang(donDatHang.Id);
                donDatHang.TongTien = chiTietList.Sum(ct => ct.ThanhTien);
            }
            catch
            {
                // Nếu chưa có chi tiết, tổng tiền = 0
                donDatHang.TongTien = 0;
            }
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            _donDatHangDAL?.Dispose();
        }
        #endregion
    }

    /// <summary>
    /// Exception cho Business Logic Layer
    /// </summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
        public BusinessException(string message, Exception innerException) : base(message, innerException) { }
    }
}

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
                throw new Exception("Lỗi lấy danh sách đơn đặt hàng", ex);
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
                throw new Exception($"Lỗi lấy đơn đặt hàng ID {id}", ex);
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
                throw new Exception($"Lỗi lấy đơn đặt hàng theo mã {maDonHang}", ex);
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
                ValidateDonDatHang(donDatHang);

                // Kiểm tra mã đơn hàng đã tồn tại chưa
                if (_donDatHangDAL.IsMaDonHangExists(donDatHang.MaDonHang))
                {
                    throw new Exception("Mã đơn hàng đã tồn tại!");
                }

                // Tính tổng tiền
                TinhTongTien(donDatHang);

                return _donDatHangDAL.Insert(donDatHang);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm đơn đặt hàng", ex);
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
                ValidateDonDatHang(donDatHang);

                // Kiểm tra mã đơn hàng đã tồn tại chưa (trừ chính nó)
                if (_donDatHangDAL.IsMaDonHangExists(donDatHang.MaDonHang, donDatHang.Id))
                {
                    throw new Exception("Mã đơn hàng đã tồn tại!");
                }

                // Tính tổng tiền
                TinhTongTien(donDatHang);

                return _donDatHangDAL.Update(donDatHang);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi cập nhật đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa đơn đặt hàng (xóa mềm)
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaDonDatHang(int id)
        {
            try
            {
                return _donDatHangDAL.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa đơn đặt hàng ID {id}", ex);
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
                throw new Exception($"Lỗi xóa vĩnh viễn đơn đặt hàng ID {id}", ex);
            }
        }

        /// <summary>
        /// Tìm kiếm đơn đặt hàng
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <returns>Danh sách đơn đặt hàng phù hợp</returns>
        public List<DonDatHangDTO> TimKiemDonDatHang(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return LayTatCaDonDatHang();

                var allDonHang = LayTatCaDonDatHang();
                return allDonHang.Where(dh =>
                    dh.MaDonHang.ToLower().Contains(keyword.ToLower()) ||
                    (dh.TenNhaCungCap != null && dh.TenNhaCungCap.ToLower().Contains(keyword.ToLower())) ||
                    dh.TrangThai.ToLower().Contains(keyword.ToLower())
                ).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi tìm kiếm đơn đặt hàng", ex);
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
                    throw new Exception("Không tìm thấy đơn đặt hàng");

                donDatHang.TrangThai = trangThai;
                return _donDatHangDAL.Update(donDatHang);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi cập nhật trạng thái đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Lấy chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donHangId">ID đơn hàng</param>
        /// <returns>Danh sách chi tiết</returns>
        public List<ChiTietDonDatHangDTO> LayChiTietDonDatHang(int donHangId)
        {
            try
            {
                return _donDatHangDAL.SelectChiTietDonHangByMaDonHang(donHangId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy chi tiết đơn hàng: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thêm chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="chiTiet">Chi tiết đơn hàng</param>
        /// <returns>ID chi tiết mới</returns>
        public int ThemChiTietDonDatHang(ChiTietDonDatHangDTO chiTiet)
        {
            try
            {
                return _donDatHangDAL.InsertChiTietDonHang(chiTiet);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi thêm chi tiết đơn hàng: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donHangId">ID đơn hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaTatCaChiTietDonDatHang(int donHangId)
        {
            try
            {
                return _donDatHangDAL.DeleteChiTietDonHangByMaDonHang(donHangId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa chi tiết đơn hàng: {ex.Message}", ex);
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
            if (string.IsNullOrWhiteSpace(donDatHang.MaDonHang))
                throw new Exception("Mã đơn hàng không được để trống");
            if (donDatHang.MaDonHang.Length > 50)
                throw new Exception("Mã đơn hàng không được quá 50 ký tự");

            if (donDatHang.NgayDat == default(DateTime))
                throw new Exception("Ngày đặt không hợp lệ");

            if (donDatHang.NhaCungCapId <= 0)
                throw new Exception("Vui lòng chọn nhà cung cấp");

            if (string.IsNullOrWhiteSpace(donDatHang.TrangThai))
                throw new Exception("Trạng thái đơn hàng không được để trống");
            if (donDatHang.TrangThai.Length > 50)
                throw new Exception("Trạng thái đơn hàng không được quá 50 ký tự");

            if (donDatHang.GhiChu != null && donDatHang.GhiChu.Length > 500)
                throw new Exception("Ghi chú không được quá 500 ký tự");
        }

        /// <summary>
        /// Tính tổng tiền cho đơn đặt hàng
        /// </summary>
        /// <param name="donDatHang">Đơn đặt hàng</param>
        private void TinhTongTien(DonDatHangDTO donDatHang)
        {
            if (donDatHang.ChiTietDonHang != null && donDatHang.ChiTietDonHang.Count > 0)
            {
                donDatHang.TongTien = donDatHang.ChiTietDonHang.Sum(ct => ct.ThanhTien);
            }
            else
            {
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
}
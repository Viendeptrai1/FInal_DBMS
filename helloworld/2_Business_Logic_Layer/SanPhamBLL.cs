using System;
using System.Collections.Generic;
using System.Linq;
using helloworld.DTOs;
using helloworld.DAL;

namespace helloworld.BLL
{
    /// <summary>
    /// Business Logic Layer cho quản lý sản phẩm
    /// </summary>
    public class SanPhamBLL : IDisposable
    {
        private SanPhamDAL _sanPhamDAL;

        public SanPhamBLL()
        {
            _sanPhamDAL = new SanPhamDAL();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả sản phẩm
        /// </summary>
        /// <returns>Danh sách sản phẩm</returns>
        public List<SanPhamDTO> LayTatCaSanPham()
        {
            try
            {
                return _sanPhamDAL.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy danh sách sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// </summary>
        /// <param name="id">ID sản phẩm</param>
        /// <returns>Sản phẩm</returns>
        public SanPhamDTO LaySanPhamTheoId(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID sản phẩm không hợp lệ");

                return _sanPhamDAL.SelectById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy sản phẩm theo ID: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy sản phẩm theo mã sản phẩm
        /// </summary>
        /// <param name="maSp">Mã sản phẩm</param>
        /// <returns>Sản phẩm</returns>
        public SanPhamDTO LaySanPhamTheoMa(string maSp)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maSp))
                    throw new ArgumentException("Mã sản phẩm không được để trống");

                return _sanPhamDAL.SelectByMaSp(maSp);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy sản phẩm theo mã: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thêm sản phẩm mới
        /// </summary>
        /// <param name="sanPham">Thông tin sản phẩm</param>
        /// <returns>ID sản phẩm mới</returns>
        public int ThemSanPham(SanPhamDTO sanPham)
        {
            try
            {
                // Validation
                ValidateSanPham(sanPham);

                // Kiểm tra mã sản phẩm trùng lặp
                if (_sanPhamDAL.IsMaSpExists(sanPham.MaSp))
                    throw new InvalidOperationException($"Mã sản phẩm '{sanPham.MaSp}' đã tồn tại");

                return _sanPhamDAL.Insert(sanPham);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi thêm sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Cập nhật sản phẩm
        /// </summary>
        /// <param name="sanPham">Thông tin sản phẩm</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public bool CapNhatSanPham(SanPhamDTO sanPham)
        {
            try
            {
                // Validation
                ValidateSanPham(sanPham);

                if (sanPham.Id <= 0)
                    throw new ArgumentException("ID sản phẩm không hợp lệ");

                // Kiểm tra sản phẩm có tồn tại không
                var existingSanPham = _sanPhamDAL.SelectById(sanPham.Id);
                if (existingSanPham == null)
                    throw new InvalidOperationException("Sản phẩm không tồn tại");

                // Kiểm tra mã sản phẩm trùng lặp (trừ chính nó)
                if (_sanPhamDAL.IsMaSpExists(sanPham.MaSp, sanPham.Id))
                    throw new InvalidOperationException($"Mã sản phẩm '{sanPham.MaSp}' đã tồn tại");

                return _sanPhamDAL.Update(sanPham) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi cập nhật sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa sản phẩm (soft delete)
        /// </summary>
        /// <param name="id">ID sản phẩm</param>
        /// <returns>True nếu thành công</returns>
        public bool XoaSanPham(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID sản phẩm không hợp lệ");

                // Kiểm tra sản phẩm có tồn tại không
                var existingSanPham = _sanPhamDAL.SelectById(id);
                if (existingSanPham == null)
                    throw new InvalidOperationException("Sản phẩm không tồn tại");

                return _sanPhamDAL.Delete(id) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn sản phẩm
        /// </summary>
        /// <param name="id">ID sản phẩm</param>
        /// <returns>True nếu thành công</returns>
        public bool XoaVinhVienSanPham(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID sản phẩm không hợp lệ");

                return _sanPhamDAL.DeletePermanent(id) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa vĩnh viễn sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tìm kiếm sản phẩm
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <returns>Danh sách sản phẩm</returns>
        public List<SanPhamDTO> TimKiemSanPham(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return LayTatCaSanPham();

                var allSanPham = LayTatCaSanPham();
                return allSanPham.Where(sp => 
                    sp.MaSp.ToLower().Contains(keyword.ToLower()) ||
                    sp.TenSp.ToLower().Contains(keyword.ToLower()) ||
                    (sp.NhomSp != null && sp.NhomSp.ToLower().Contains(keyword.ToLower())) ||
                    sp.DonViTinh.ToLower().Contains(keyword.ToLower())
                ).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi tìm kiếm sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy danh sách nhóm sản phẩm
        /// </summary>
        /// <returns>Danh sách nhóm sản phẩm</returns>
        public List<string> LayDanhSachNhomSp()
        {
            try
            {
                return _sanPhamDAL.GetDistinctNhomSp();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy danh sách nhóm sản phẩm: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Đếm số lượng sản phẩm
        /// </summary>
        /// <returns>Số lượng sản phẩm</returns>
        public int DemSoLuongSanPham()
        {
            try
            {
                return _sanPhamDAL.Count();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi đếm số lượng sản phẩm: {ex.Message}", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Validate thông tin sản phẩm
        /// </summary>
        /// <param name="sanPham">Sản phẩm cần validate</param>
        private void ValidateSanPham(SanPhamDTO sanPham)
        {
            if (sanPham == null)
                throw new ArgumentNullException(nameof(sanPham), "Thông tin sản phẩm không được null");

            if (string.IsNullOrWhiteSpace(sanPham.MaSp))
                throw new ArgumentException("Mã sản phẩm không được để trống");

            if (string.IsNullOrWhiteSpace(sanPham.TenSp))
                throw new ArgumentException("Tên sản phẩm không được để trống");

            if (string.IsNullOrWhiteSpace(sanPham.DonViTinh))
                throw new ArgumentException("Đơn vị tính không được để trống");

            if (sanPham.GiaNhap < 0)
                throw new ArgumentException("Giá nhập phải lớn hơn hoặc bằng 0");

            // Validate độ dài
            if (sanPham.MaSp.Length > 20)
                throw new ArgumentException("Mã sản phẩm không được quá 20 ký tự");

            if (sanPham.TenSp.Length > 100)
                throw new ArgumentException("Tên sản phẩm không được quá 100 ký tự");

            if (sanPham.DonViTinh.Length > 20)
                throw new ArgumentException("Đơn vị tính không được quá 20 ký tự");

            if (sanPham.NhomSp != null && sanPham.NhomSp.Length > 50)
                throw new ArgumentException("Nhóm sản phẩm không được quá 50 ký tự");
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            _sanPhamDAL?.Dispose();
        }
        #endregion
    }
}

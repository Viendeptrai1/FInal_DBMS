using System;
using System.Collections.Generic;
using System.Linq;
using helloworld.DTOs;
using helloworld.DAL;

namespace helloworld.BLL
{
    /// <summary>
    /// Business Logic Layer cho quản lý kho
    /// </summary>
    public class KhoBLL : IDisposable
    {
        private KhoDAL _khoDAL;

        public KhoBLL()
        {
            _khoDAL = new KhoDAL();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả kho
        /// </summary>
        /// <returns>Danh sách kho</returns>
        public List<KhoDTO> LayTatCaKho()
        {
            try
            {
                return _khoDAL.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy danh sách kho: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy kho theo ID
        /// </summary>
        /// <param name="id">ID kho</param>
        /// <returns>Kho</returns>
        public KhoDTO LayKhoTheoId(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID kho không hợp lệ");

                return _khoDAL.SelectById(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy kho theo ID: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lấy kho theo mã kho
        /// </summary>
        /// <param name="maKho">Mã kho</param>
        /// <returns>Kho</returns>
        public KhoDTO LayKhoTheoMa(string maKho)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(maKho))
                    throw new ArgumentException("Mã kho không được để trống");

                return _khoDAL.SelectByMaKho(maKho);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi lấy kho theo mã: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thêm kho mới
        /// </summary>
        /// <param name="kho">Thông tin kho</param>
        /// <returns>ID kho mới</returns>
        public int ThemKho(KhoDTO kho)
        {
            try
            {
                // Validation
                ValidateKho(kho);

                // Kiểm tra mã kho trùng lặp
                if (_khoDAL.IsMaKhoExists(kho.MaKho))
                    throw new InvalidOperationException($"Mã kho '{kho.MaKho}' đã tồn tại");

                return _khoDAL.Insert(kho);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi thêm kho: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Cập nhật kho
        /// </summary>
        /// <param name="kho">Thông tin kho</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public bool CapNhatKho(KhoDTO kho)
        {
            try
            {
                // Validation
                ValidateKho(kho);

                if (kho.Id <= 0)
                    throw new ArgumentException("ID kho không hợp lệ");

                // Kiểm tra kho có tồn tại không
                var existingKho = _khoDAL.SelectById(kho.Id);
                if (existingKho == null)
                    throw new InvalidOperationException("Kho không tồn tại");

                // Kiểm tra mã kho trùng lặp (trừ chính nó)
                if (_khoDAL.IsMaKhoExists(kho.MaKho, kho.Id))
                    throw new InvalidOperationException($"Mã kho '{kho.MaKho}' đã tồn tại");

                return _khoDAL.Update(kho) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi cập nhật kho: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa kho (soft delete)
        /// </summary>
        /// <param name="id">ID kho</param>
        /// <returns>True nếu thành công</returns>
        public bool XoaKho(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID kho không hợp lệ");

                // Kiểm tra kho có tồn tại không
                var existingKho = _khoDAL.SelectById(id);
                if (existingKho == null)
                    throw new InvalidOperationException("Kho không tồn tại");

                return _khoDAL.Delete(id) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa kho: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn kho
        /// </summary>
        /// <param name="id">ID kho</param>
        /// <returns>True nếu thành công</returns>
        public bool XoaVinhVienKho(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID kho không hợp lệ");

                return _khoDAL.DeletePermanent(id) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi xóa vĩnh viễn kho: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Tìm kiếm kho
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        /// <returns>Danh sách kho</returns>
        public List<KhoDTO> TimKiemKho(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return LayTatCaKho();

                var allKho = LayTatCaKho();
                return allKho.Where(k => 
                    k.MaKho.ToLower().Contains(keyword.ToLower()) ||
                    k.TenKho.ToLower().Contains(keyword.ToLower()) ||
                    (k.DiaChi != null && k.DiaChi.ToLower().Contains(keyword.ToLower()))
                ).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi tìm kiếm kho: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Đếm số lượng kho
        /// </summary>
        /// <returns>Số lượng kho</returns>
        public int DemSoLuongKho()
        {
            try
            {
                return _khoDAL.Count();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi đếm số lượng kho: {ex.Message}", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Validate thông tin kho
        /// </summary>
        /// <param name="kho">Kho cần validate</param>
        private void ValidateKho(KhoDTO kho)
        {
            if (kho == null)
                throw new ArgumentNullException(nameof(kho), "Thông tin kho không được null");

            if (string.IsNullOrWhiteSpace(kho.MaKho))
                throw new ArgumentException("Mã kho không được để trống");

            if (string.IsNullOrWhiteSpace(kho.TenKho))
                throw new ArgumentException("Tên kho không được để trống");

            // Validate độ dài
            if (kho.MaKho.Length > 20)
                throw new ArgumentException("Mã kho không được quá 20 ký tự");

            if (kho.TenKho.Length > 100)
                throw new ArgumentException("Tên kho không được quá 100 ký tự");

            if (kho.DiaChi != null && kho.DiaChi.Length > 200)
                throw new ArgumentException("Địa chỉ không được quá 200 ký tự");

        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            _khoDAL?.Dispose();
        }
        #endregion
    }
}

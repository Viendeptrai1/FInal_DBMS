using System;
using System.Collections.Generic;
using helloworld.DTOs;
using helloworld.DAL;

namespace helloworld.BLL
{
    /// <summary>
    /// Business Logic Layer cho nhà cung cấp
    /// Chứa các quy tắc nghiệp vụ và xử lý logic
    /// </summary>
    public class NhaCungCapBLL
    {
        private readonly NhaCungCapDAL _nhaCungCapDAL;

        public NhaCungCapBLL()
        {
            _nhaCungCapDAL = new NhaCungCapDAL();
        }

        public NhaCungCapBLL(string connectionString)
        {
            _nhaCungCapDAL = new NhaCungCapDAL(connectionString);
        }

        #region Business Logic Methods
        /// <summary>
        /// Lấy danh sách tất cả nhà cung cấp đang hoạt động
        /// </summary>
        /// <returns>Danh sách nhà cung cấp</returns>
        public List<NhaCungCapDTO> LayDanhSachNhaCungCap()
        {
            try
            {
                return _nhaCungCapDAL.SelectAll();
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi lấy danh sách nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Lấy nhà cung cấp theo ID
        /// </summary>
        /// <param name="id">ID nhà cung cấp</param>
        /// <returns>Nhà cung cấp hoặc null</returns>
        public NhaCungCapDTO LayNhaCungCapTheoId(int id)
        {
            if (id <= 0)
                throw new BusinessLogicException("ID nhà cung cấp không hợp lệ");

            try
            {
                return _nhaCungCapDAL.SelectById(id);
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi lấy nhà cung cấp theo ID", ex);
            }
        }

        /// <summary>
        /// Thêm nhà cung cấp mới với validation
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp</param>
        /// <returns>ID của nhà cung cấp vừa thêm</returns>
        public int ThemNhaCungCap(NhaCungCapDTO nhaCungCap)
        {
            // Validation
            ValidateNhaCungCap(nhaCungCap);

            // Kiểm tra mã nhà cung cấp đã tồn tại chưa
            if (_nhaCungCapDAL.IsMaNccExists(nhaCungCap.MaNcc))
            {
                throw new BusinessLogicException($"Mã nhà cung cấp '{nhaCungCap.MaNcc}' đã tồn tại");
            }

            try
            {
                return _nhaCungCapDAL.Insert(nhaCungCap);
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi thêm nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Cập nhật nhà cung cấp với validation
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp cần cập nhật</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int CapNhatNhaCungCap(NhaCungCapDTO nhaCungCap)
        {
            // Validation
            ValidateNhaCungCap(nhaCungCap);

            // Kiểm tra ID hợp lệ
            if (nhaCungCap.Id <= 0)
                throw new BusinessLogicException("ID nhà cung cấp không hợp lệ");

            // Kiểm tra nhà cung cấp có tồn tại không
            var existingNcc = _nhaCungCapDAL.SelectById(nhaCungCap.Id);
            if (existingNcc == null)
                throw new BusinessLogicException("Nhà cung cấp không tồn tại");

            // Kiểm tra mã nhà cung cấp có bị trùng không (loại trừ chính nó)
            if (_nhaCungCapDAL.IsMaNccExists(nhaCungCap.MaNcc, nhaCungCap.Id))
            {
                throw new BusinessLogicException($"Mã nhà cung cấp '{nhaCungCap.MaNcc}' đã tồn tại");
            }

            try
            {
                return _nhaCungCapDAL.Update(nhaCungCap);
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi cập nhật nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Xóa nhà cung cấp (vô hiệu hóa)
        /// </summary>
        /// <param name="id">ID nhà cung cấp</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaNhaCungCap(int id)
        {
            if (id <= 0)
                throw new BusinessLogicException("ID nhà cung cấp không hợp lệ");

            // Kiểm tra nhà cung cấp có tồn tại không
            var nhaCungCap = _nhaCungCapDAL.SelectById(id);
            if (nhaCungCap == null)
                throw new BusinessLogicException("Nhà cung cấp không tồn tại");

            // Kiểm tra có đơn đặt hàng đang chờ duyệt không
            if (CoDonHangChoDuyet(id))
            {
                throw new BusinessLogicException("Không thể xóa nhà cung cấp vì còn đơn đặt hàng chờ duyệt");
            }

            try
            {
                return _nhaCungCapDAL.Delete(id);
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi xóa nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Tìm kiếm nhà cung cấp theo tên
        /// </summary>
        /// <param name="tenNcc">Tên nhà cung cấp (có thể là một phần)</param>
        /// <returns>Danh sách nhà cung cấp tìm được</returns>
        public List<NhaCungCapDTO> TimKiemNhaCungCap(string tenNcc)
        {
            if (string.IsNullOrWhiteSpace(tenNcc))
                return LayDanhSachNhaCungCap();

            try
            {
                var allNcc = _nhaCungCapDAL.SelectAll();
                var result = new List<NhaCungCapDTO>();

                foreach (var ncc in allNcc)
                {
                    if (ncc.TenNcc.ToLower().Contains(tenNcc.ToLower()) ||
                        ncc.MaNcc.ToLower().Contains(tenNcc.ToLower()))
                    {
                        result.Add(ncc);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi tìm kiếm nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Lấy thống kê nhà cung cấp
        /// </summary>
        /// <returns>Thông tin thống kê</returns>
        public NhaCungCapThongKeDTO LayThongKeNhaCungCap()
        {
            try
            {
                var allNcc = _nhaCungCapDAL.SelectAll();
                var tongSo = allNcc.Count;
                var dangHoatDong = allNcc.FindAll(n => n.TrangThai).Count;
                var daVoHieuHoa = tongSo - dangHoatDong;

                return new NhaCungCapThongKeDTO
                {
                    TongSoNhaCungCap = tongSo,
                    DangHoatDong = dangHoatDong,
                    DaVoHieuHoa = daVoHieuHoa
                };
            }
            catch (Exception ex)
            {
                throw new BusinessLogicException("Lỗi lấy thống kê nhà cung cấp", ex);
            }
        }
        #endregion

        #region Validation Methods
        /// <summary>
        /// Validate thông tin nhà cung cấp
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp</param>
        private void ValidateNhaCungCap(NhaCungCapDTO nhaCungCap)
        {
            if (nhaCungCap == null)
                throw new BusinessLogicException("Thông tin nhà cung cấp không được để trống");

            if (string.IsNullOrWhiteSpace(nhaCungCap.MaNcc))
                throw new BusinessLogicException("Mã nhà cung cấp không được để trống");

            if (nhaCungCap.MaNcc.Length > 20)
                throw new BusinessLogicException("Mã nhà cung cấp không được quá 20 ký tự");

            if (string.IsNullOrWhiteSpace(nhaCungCap.TenNcc))
                throw new BusinessLogicException("Tên nhà cung cấp không được để trống");

            if (nhaCungCap.TenNcc.Length > 255)
                throw new BusinessLogicException("Tên nhà cung cấp không được quá 255 ký tự");

            if (!string.IsNullOrEmpty(nhaCungCap.Email) && !IsValidEmail(nhaCungCap.Email))
                throw new BusinessLogicException("Email không hợp lệ");

            if (!string.IsNullOrEmpty(nhaCungCap.SoDienThoai) && !IsValidPhoneNumber(nhaCungCap.SoDienThoai))
                throw new BusinessLogicException("Số điện thoại không hợp lệ");
        }

        /// <summary>
        /// Kiểm tra email hợp lệ
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Kiểm tra số điện thoại hợp lệ
        /// </summary>
        /// <param name="phoneNumber">Số điện thoại cần kiểm tra</param>
        /// <returns>True nếu hợp lệ</returns>
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            // Kiểm tra chỉ chứa số, dấu +, dấu - và khoảng trắng
            return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^[\d\s\+\-\(\)]+$");
        }
        #endregion

        #region Business Rules
        /// <summary>
        /// Kiểm tra nhà cung cấp có đơn đặt hàng chờ duyệt không
        /// </summary>
        /// <param name="idNcc">ID nhà cung cấp</param>
        /// <returns>True nếu có đơn chờ duyệt</returns>
        private bool CoDonHangChoDuyet(int idNcc)
        {
            // TODO: Implement logic kiểm tra đơn đặt hàng chờ duyệt
            // Có thể gọi DonDatHangDAL để kiểm tra
            return false; // Tạm thời return false
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            _nhaCungCapDAL?.Dispose();
        }
        #endregion
    }

    /// <summary>
    /// DTO cho thống kê nhà cung cấp
    /// </summary>
    public class NhaCungCapThongKeDTO
    {
        public int TongSoNhaCungCap { get; set; }
        public int DangHoatDong { get; set; }
        public int DaVoHieuHoa { get; set; }
    }

    /// <summary>
    /// Exception tùy chỉnh cho business logic
    /// </summary>
    public class BusinessLogicException : Exception
    {
        public BusinessLogicException(string message) : base(message) { }
        public BusinessLogicException(string message, Exception innerException) : base(message, innerException) { }
    }
}

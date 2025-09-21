using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho bảng nha_cung_cap
    /// Chứa tất cả các thao tác CRUD với database
    /// </summary>
    public class NhaCungCapDAL
    {
        private readonly DatabaseHelper _dbHelper;

        public NhaCungCapDAL()
        {
            _dbHelper = new DatabaseHelper();
        }

        public NhaCungCapDAL(string connectionString)
        {
            _dbHelper = new DatabaseHelper(connectionString);
        }

        #region CRUD Operations
        /// <summary>
        /// Lấy tất cả nhà cung cấp
        /// </summary>
        /// <returns>Danh sách nhà cung cấp</returns>
        public List<NhaCungCapDTO> SelectAll()
        {
            var list = new List<NhaCungCapDTO>();
            string sql = "SELECT * FROM nha_cung_cap WHERE trang_thai = 1 ORDER BY ten_ncc";

            try
            {
                using (var reader = _dbHelper.ExecuteReader(sql))
                {
                    while (reader.Read())
                    {
                        list.Add(MapDataReaderToDTO(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi lấy danh sách nhà cung cấp", ex);
            }

            return list;
        }

        /// <summary>
        /// Lấy nhà cung cấp theo ID
        /// </summary>
        /// <param name="id">ID nhà cung cấp</param>
        /// <returns>Nhà cung cấp hoặc null</returns>
        public NhaCungCapDTO SelectById(int id)
        {
            string sql = "SELECT * FROM nha_cung_cap WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                using (var reader = _dbHelper.ExecuteReader(sql, parameter))
                {
                    if (reader.Read())
                    {
                        return MapDataReaderToDTO(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi lấy nhà cung cấp theo ID", ex);
            }

            return null;
        }

        /// <summary>
        /// Lấy nhà cung cấp theo mã
        /// </summary>
        /// <param name="maNcc">Mã nhà cung cấp</param>
        /// <returns>Nhà cung cấp hoặc null</returns>
        public NhaCungCapDTO SelectByMaNcc(string maNcc)
        {
            string sql = "SELECT * FROM nha_cung_cap WHERE ma_ncc = @ma_ncc";
            var parameter = DatabaseHelper.CreateParameter("@ma_ncc", maNcc);

            try
            {
                using (var reader = _dbHelper.ExecuteReader(sql, parameter))
                {
                    if (reader.Read())
                    {
                        return MapDataReaderToDTO(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi lấy nhà cung cấp theo mã", ex);
            }

            return null;
        }

        /// <summary>
        /// Thêm nhà cung cấp mới
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp</param>
        /// <returns>ID của nhà cung cấp vừa thêm</returns>
        public int Insert(NhaCungCapDTO nhaCungCap)
        {
            string sql = @"
                INSERT INTO nha_cung_cap (ma_ncc, ten_ncc, dia_chi, so_dien_thoai, email, trang_thai) 
                VALUES (@ma_ncc, @ten_ncc, @dia_chi, @so_dien_thoai, @email, @trang_thai);
                SELECT SCOPE_IDENTITY();";

            var parameters = new SqlParameter[]
            {
                DatabaseHelper.CreateParameter("@ma_ncc", nhaCungCap.MaNcc),
                DatabaseHelper.CreateParameter("@ten_ncc", nhaCungCap.TenNcc),
                DatabaseHelper.CreateParameter("@dia_chi", nhaCungCap.DiaChi),
                DatabaseHelper.CreateParameter("@so_dien_thoai", nhaCungCap.SoDienThoai),
                DatabaseHelper.CreateParameter("@email", nhaCungCap.Email),
                DatabaseHelper.CreateParameter("@trang_thai", nhaCungCap.TrangThai)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi thêm nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Cập nhật nhà cung cấp
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp cần cập nhật</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Update(NhaCungCapDTO nhaCungCap)
        {
            string sql = @"
                UPDATE nha_cung_cap 
                SET ma_ncc = @ma_ncc, ten_ncc = @ten_ncc, dia_chi = @dia_chi, 
                    so_dien_thoai = @so_dien_thoai, email = @email, trang_thai = @trang_thai 
                WHERE id = @id";

            var parameters = new SqlParameter[]
            {
                DatabaseHelper.CreateParameter("@id", nhaCungCap.Id),
                DatabaseHelper.CreateParameter("@ma_ncc", nhaCungCap.MaNcc),
                DatabaseHelper.CreateParameter("@ten_ncc", nhaCungCap.TenNcc),
                DatabaseHelper.CreateParameter("@dia_chi", nhaCungCap.DiaChi),
                DatabaseHelper.CreateParameter("@so_dien_thoai", nhaCungCap.SoDienThoai),
                DatabaseHelper.CreateParameter("@email", nhaCungCap.Email),
                DatabaseHelper.CreateParameter("@trang_thai", nhaCungCap.TrangThai)
            };

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi cập nhật nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Xóa nhà cung cấp (vô hiệu hóa)
        /// </summary>
        /// <param name="id">ID nhà cung cấp</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Delete(int id)
        {
            string sql = "UPDATE nha_cung_cap SET trang_thai = 0 WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi xóa nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn nhà cung cấp
        /// </summary>
        /// <param name="id">ID nhà cung cấp</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeletePermanent(int id)
        {
            string sql = "DELETE FROM nha_cung_cap WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi xóa vĩnh viễn nhà cung cấp", ex);
            }
        }
        #endregion

        #region Stored Procedure Operations
        /// <summary>
        /// Sử dụng stored procedure để thêm nhà cung cấp
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int InsertUsingSP(NhaCungCapDTO nhaCungCap)
        {
            var parameters = new SqlParameter[]
            {
                DatabaseHelper.CreateParameter("@ma_ncc", nhaCungCap.MaNcc),
                DatabaseHelper.CreateParameter("@ten_ncc", nhaCungCap.TenNcc),
                DatabaseHelper.CreateParameter("@dia_chi", nhaCungCap.DiaChi),
                DatabaseHelper.CreateParameter("@so_dien_thoai", nhaCungCap.SoDienThoai),
                DatabaseHelper.CreateParameter("@email", nhaCungCap.Email)
            };

            try
            {
                return _dbHelper.ExecuteStoredProcedure("SP_ThemNhaCungCap", parameters);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi thêm nhà cung cấp bằng stored procedure", ex);
            }
        }

        /// <summary>
        /// Sử dụng stored procedure để cập nhật nhà cung cấp
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int UpdateUsingSP(NhaCungCapDTO nhaCungCap)
        {
            var parameters = new SqlParameter[]
            {
                DatabaseHelper.CreateParameter("@id", nhaCungCap.Id),
                DatabaseHelper.CreateParameter("@ma_ncc", nhaCungCap.MaNcc),
                DatabaseHelper.CreateParameter("@ten_ncc", nhaCungCap.TenNcc),
                DatabaseHelper.CreateParameter("@dia_chi", nhaCungCap.DiaChi),
                DatabaseHelper.CreateParameter("@so_dien_thoai", nhaCungCap.SoDienThoai),
                DatabaseHelper.CreateParameter("@email", nhaCungCap.Email)
            };

            try
            {
                return _dbHelper.ExecuteStoredProcedure("SP_CapNhatNhaCungCap", parameters);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi cập nhật nhà cung cấp bằng stored procedure", ex);
            }
        }

        /// <summary>
        /// Sử dụng stored procedure để vô hiệu hóa nhà cung cấp
        /// </summary>
        /// <param name="id">ID nhà cung cấp</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeleteUsingSP(int id)
        {
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteStoredProcedure("SP_VoHieuHoaNhaCungCap", parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi vô hiệu hóa nhà cung cấp bằng stored procedure", ex);
            }
        }
        #endregion

        #region Utility Methods
        /// <summary>
        /// Kiểm tra mã nhà cung cấp có tồn tại không
        /// </summary>
        /// <param name="maNcc">Mã nhà cung cấp</param>
        /// <param name="excludeId">ID cần loại trừ (khi cập nhật)</param>
        /// <returns>True nếu tồn tại</returns>
        public bool IsMaNccExists(string maNcc, int? excludeId = null)
        {
            string sql = "SELECT COUNT(*) FROM nha_cung_cap WHERE ma_ncc = @ma_ncc";
            var parameters = new List<SqlParameter>
            {
                DatabaseHelper.CreateParameter("@ma_ncc", maNcc)
            };

            if (excludeId.HasValue)
            {
                sql += " AND id != @exclude_id";
                parameters.Add(DatabaseHelper.CreateParameter("@exclude_id", excludeId.Value));
            }

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters.ToArray());
                return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi kiểm tra mã nhà cung cấp", ex);
            }
        }

        /// <summary>
        /// Đếm số nhà cung cấp
        /// </summary>
        /// <returns>Số lượng nhà cung cấp</returns>
        public int Count()
        {
            string sql = "SELECT COUNT(*) FROM nha_cung_cap WHERE trang_thai = 1";

            try
            {
                object result = _dbHelper.ExecuteScalar(sql);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi đếm số nhà cung cấp", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Map dữ liệu từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>NhaCungCapDTO</returns>
        private NhaCungCapDTO MapDataReaderToDTO(SqlDataReader reader)
        {
            return new NhaCungCapDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                MaNcc = reader.GetString(reader.GetOrdinal("ma_ncc")),
                TenNcc = reader.GetString(reader.GetOrdinal("ten_ncc")),
                DiaChi = reader.IsDBNull(reader.GetOrdinal("dia_chi")) ? null : reader.GetString(reader.GetOrdinal("dia_chi")),
                SoDienThoai = reader.IsDBNull(reader.GetOrdinal("so_dien_thoai")) ? null : reader.GetString(reader.GetOrdinal("so_dien_thoai")),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString(reader.GetOrdinal("email")),
                TrangThai = reader.GetBoolean(reader.GetOrdinal("trang_thai"))
            };
        }
        #endregion

        #region IDisposable
        public void Dispose()
        {
            _dbHelper?.Dispose();
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho quản lý kho
    /// </summary>
    public class KhoDAL : IDisposable
    {
        private DatabaseHelper _dbHelper;

        public KhoDAL()
        {
            _dbHelper = new DatabaseHelper();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả kho
        /// </summary>
        /// <returns>Danh sách kho</returns>
        public List<KhoDTO> SelectAll()
        {
            string sql = "SELECT * FROM kho WHERE trang_thai = 1 ORDER BY ten_kho";
            var list = new List<KhoDTO>();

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
                throw new DatabaseException("Lỗi lấy danh sách kho", ex);
            }
            return list;
        }

        /// <summary>
        /// Lấy kho theo ID
        /// </summary>
        /// <param name="id">ID kho</param>
        /// <returns>Kho</returns>
        public KhoDTO SelectById(int id)
        {
            string sql = "SELECT * FROM kho WHERE id = @id";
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
                throw new DatabaseException($"Lỗi lấy kho theo ID {id}", ex);
            }
            return null;
        }

        /// <summary>
        /// Lấy kho theo mã kho
        /// </summary>
        /// <param name="maKho">Mã kho</param>
        /// <returns>Kho</returns>
        public KhoDTO SelectByMaKho(string maKho)
        {
            string sql = "SELECT * FROM kho WHERE ma_kho = @ma_kho";
            var parameter = DatabaseHelper.CreateParameter("@ma_kho", maKho);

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
                throw new DatabaseException($"Lỗi lấy kho theo mã {maKho}", ex);
            }
            return null;
        }

        /// <summary>
        /// Thêm kho mới
        /// </summary>
        /// <param name="kho">Thông tin kho</param>
        /// <returns>ID kho mới</returns>
        public int Insert(KhoDTO kho)
        {
            string sql = @"INSERT INTO kho (ma_kho, ten_kho, dia_chi, trang_thai) 
                          VALUES (@ma_kho, @ten_kho, @dia_chi, @trang_thai);
                          SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_kho", kho.MaKho),
                DatabaseHelper.CreateParameter("@ten_kho", kho.TenKho),
                DatabaseHelper.CreateParameter("@dia_chi", kho.DiaChi),
                DatabaseHelper.CreateParameter("@trang_thai", kho.TrangThai)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi thêm kho", ex);
            }
        }

        /// <summary>
        /// Cập nhật kho
        /// </summary>
        /// <param name="kho">Thông tin kho</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Update(KhoDTO kho)
        {
            string sql = @"UPDATE kho SET 
                          ma_kho = @ma_kho, 
                          ten_kho = @ten_kho, 
                          dia_chi = @dia_chi, 
                          trang_thai = @trang_thai 
                          WHERE id = @id";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@id", kho.Id),
                DatabaseHelper.CreateParameter("@ma_kho", kho.MaKho),
                DatabaseHelper.CreateParameter("@ten_kho", kho.TenKho),
                DatabaseHelper.CreateParameter("@dia_chi", kho.DiaChi),
                DatabaseHelper.CreateParameter("@trang_thai", kho.TrangThai)
            };

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi cập nhật kho", ex);
            }
        }

        /// <summary>
        /// Xóa kho (soft delete)
        /// </summary>
        /// <param name="id">ID kho</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Delete(int id)
        {
            string sql = "UPDATE kho SET trang_thai = 0 WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa kho ID {id}", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn kho
        /// </summary>
        /// <param name="id">ID kho</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeletePermanent(int id)
        {
            string sql = "DELETE FROM kho WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa vĩnh viễn kho ID {id}", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mã kho có tồn tại không
        /// </summary>
        /// <param name="maKho">Mã kho</param>
        /// <param name="excludeId">ID cần loại trừ (dùng khi cập nhật)</param>
        /// <returns>True nếu tồn tại</returns>
        public bool IsMaKhoExists(string maKho, int? excludeId = null)
        {
            string sql = "SELECT COUNT(*) FROM kho WHERE ma_kho = @ma_kho";
            var parameters = new List<SqlParameter>
            {
                DatabaseHelper.CreateParameter("@ma_kho", maKho)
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
                throw new DatabaseException("Lỗi kiểm tra mã kho", ex);
            }
        }

        /// <summary>
        /// Đếm số lượng kho
        /// </summary>
        /// <returns>Số lượng kho</returns>
        public int Count()
        {
            string sql = "SELECT COUNT(*) FROM kho WHERE trang_thai = 1";

            try
            {
                object result = _dbHelper.ExecuteScalar(sql);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi đếm số kho", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Map dữ liệu từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>KhoDTO</returns>
        private KhoDTO MapDataReaderToDTO(SqlDataReader reader)
        {
            return new KhoDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                MaKho = reader.GetString(reader.GetOrdinal("ma_kho")),
                TenKho = reader.GetString(reader.GetOrdinal("ten_kho")),
                DiaChi = reader.IsDBNull(reader.GetOrdinal("dia_chi")) ? null : reader.GetString(reader.GetOrdinal("dia_chi")),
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

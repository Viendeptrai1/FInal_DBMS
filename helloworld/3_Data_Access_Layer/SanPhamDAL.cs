using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho bảng san_pham
    /// </summary>
    public class SanPhamDAL
    {
        private readonly DatabaseHelper _dbHelper;

        public SanPhamDAL()
        {
            _dbHelper = new DatabaseHelper();
        }

        public SanPhamDAL(string connectionString)
        {
            _dbHelper = new DatabaseHelper(connectionString);
        }

        #region CRUD Operations
        /// <summary>
        /// Lấy tất cả sản phẩm
        /// </summary>
        /// <returns>Danh sách sản phẩm</returns>
        public List<SanPhamDTO> SelectAll()
        {
            var list = new List<SanPhamDTO>();
            string sql = "SELECT * FROM san_pham WHERE trang_thai = 1 ORDER BY ten_sp";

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
                throw new DatabaseException("Lỗi lấy danh sách sản phẩm", ex);
            }

            return list;
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// </summary>
        /// <param name="id">ID sản phẩm</param>
        /// <returns>Sản phẩm hoặc null</returns>
        public SanPhamDTO SelectById(int id)
        {
            string sql = "SELECT * FROM san_pham WHERE id = @id";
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
                throw new DatabaseException("Lỗi lấy sản phẩm theo ID", ex);
            }

            return null;
        }

        /// <summary>
        /// Lấy sản phẩm theo mã
        /// </summary>
        /// <param name="maSp">Mã sản phẩm</param>
        /// <returns>Sản phẩm hoặc null</returns>
        public SanPhamDTO SelectByMaSp(string maSp)
        {
            string sql = "SELECT * FROM san_pham WHERE ma_sp = @ma_sp";
            var parameter = DatabaseHelper.CreateParameter("@ma_sp", maSp);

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
                throw new DatabaseException("Lỗi lấy sản phẩm theo mã", ex);
            }

            return null;
        }

        /// <summary>
        /// Thêm sản phẩm mới
        /// </summary>
        /// <param name="sanPham">Thông tin sản phẩm</param>
        /// <returns>ID của sản phẩm vừa thêm</returns>
        public int Insert(SanPhamDTO sanPham)
        {
            string sql = @"
                INSERT INTO san_pham (ma_sp, ten_sp, don_vi_tinh, nhom_sp, gia_nhap, trang_thai) 
                VALUES (@ma_sp, @ten_sp, @don_vi_tinh, @nhom_sp, @gia_nhap, @trang_thai);
                SELECT SCOPE_IDENTITY();";

            var parameters = new SqlParameter[]
            {
                DatabaseHelper.CreateParameter("@ma_sp", sanPham.MaSp),
                DatabaseHelper.CreateParameter("@ten_sp", sanPham.TenSp),
                DatabaseHelper.CreateParameter("@don_vi_tinh", sanPham.DonViTinh),
                DatabaseHelper.CreateParameter("@nhom_sp", sanPham.NhomSp),
                DatabaseHelper.CreateParameter("@gia_nhap", sanPham.GiaNhap),
                DatabaseHelper.CreateParameter("@trang_thai", sanPham.TrangThai)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi thêm sản phẩm", ex);
            }
        }

        /// <summary>
        /// Cập nhật sản phẩm
        /// </summary>
        /// <param name="sanPham">Thông tin sản phẩm cần cập nhật</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Update(SanPhamDTO sanPham)
        {
            string sql = @"
                UPDATE san_pham 
                SET ma_sp = @ma_sp, ten_sp = @ten_sp, don_vi_tinh = @don_vi_tinh, 
                    nhom_sp = @nhom_sp, gia_nhap = @gia_nhap, trang_thai = @trang_thai 
                WHERE id = @id";

            var parameters = new SqlParameter[]
            {
                DatabaseHelper.CreateParameter("@id", sanPham.Id),
                DatabaseHelper.CreateParameter("@ma_sp", sanPham.MaSp),
                DatabaseHelper.CreateParameter("@ten_sp", sanPham.TenSp),
                DatabaseHelper.CreateParameter("@don_vi_tinh", sanPham.DonViTinh),
                DatabaseHelper.CreateParameter("@nhom_sp", sanPham.NhomSp),
                DatabaseHelper.CreateParameter("@gia_nhap", sanPham.GiaNhap),
                DatabaseHelper.CreateParameter("@trang_thai", sanPham.TrangThai)
            };

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi cập nhật sản phẩm", ex);
            }
        }

        /// <summary>
        /// Xóa sản phẩm (vô hiệu hóa)
        /// </summary>
        /// <param name="id">ID sản phẩm</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Delete(int id)
        {
            string sql = "UPDATE san_pham SET trang_thai = 0 WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi xóa sản phẩm", ex);
            }
        }
        #endregion

        #region Utility Methods
        /// <summary>
        /// Kiểm tra mã sản phẩm có tồn tại không
        /// </summary>
        /// <param name="maSp">Mã sản phẩm</param>
        /// <param name="excludeId">ID cần loại trừ (khi cập nhật)</param>
        /// <returns>True nếu tồn tại</returns>
        public bool IsMaSpExists(string maSp, int? excludeId = null)
        {
            string sql = "SELECT COUNT(*) FROM san_pham WHERE ma_sp = @ma_sp";
            var parameters = new List<SqlParameter>
            {
                DatabaseHelper.CreateParameter("@ma_sp", maSp)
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
                throw new DatabaseException("Lỗi kiểm tra mã sản phẩm", ex);
            }
        }

        /// <summary>
        /// Lấy danh sách nhóm sản phẩm
        /// </summary>
        /// <returns>Danh sách nhóm sản phẩm</returns>
        public List<string> LayDanhSachNhomSp()
        {
            var list = new List<string>();
            string sql = "SELECT DISTINCT nhom_sp FROM san_pham WHERE nhom_sp IS NOT NULL AND nhom_sp != '' ORDER BY nhom_sp";

            try
            {
                using (var reader = _dbHelper.ExecuteReader(sql))
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(reader.GetOrdinal("nhom_sp")));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi lấy danh sách nhóm sản phẩm", ex);
            }

            return list;
        }

        /// <summary>
        /// Đếm số sản phẩm
        /// </summary>
        /// <returns>Số lượng sản phẩm</returns>
        public int Count()
        {
            string sql = "SELECT COUNT(*) FROM san_pham WHERE trang_thai = 1";

            try
            {
                object result = _dbHelper.ExecuteScalar(sql);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi đếm số sản phẩm", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn sản phẩm
        /// </summary>
        /// <param name="id">ID sản phẩm</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeletePermanent(int id)
        {
            string sql = "DELETE FROM san_pham WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa vĩnh viễn sản phẩm ID {id}", ex);
            }
        }

        /// <summary>
        /// Lấy danh sách nhóm sản phẩm duy nhất
        /// </summary>
        /// <returns>Danh sách nhóm sản phẩm</returns>
        public List<string> GetDistinctNhomSp()
        {
            string sql = "SELECT DISTINCT nhom_sp FROM san_pham WHERE nhom_sp IS NOT NULL AND nhom_sp != '' ORDER BY nhom_sp";
            var list = new List<string>();

            try
            {
                using (var reader = _dbHelper.ExecuteReader(sql))
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(reader.GetOrdinal("nhom_sp")));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi lấy danh sách nhóm sản phẩm", ex);
            }
            return list;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Map dữ liệu từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>SanPhamDTO</returns>
        private SanPhamDTO MapDataReaderToDTO(SqlDataReader reader)
        {
            return new SanPhamDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                MaSp = reader.GetString(reader.GetOrdinal("ma_sp")),
                TenSp = reader.GetString(reader.GetOrdinal("ten_sp")),
                DonViTinh = reader.GetString(reader.GetOrdinal("don_vi_tinh")),
                NhomSp = reader.IsDBNull(reader.GetOrdinal("nhom_sp")) ? null : reader.GetString(reader.GetOrdinal("nhom_sp")),
                GiaNhap = reader.GetDecimal(reader.GetOrdinal("gia_nhap")),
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

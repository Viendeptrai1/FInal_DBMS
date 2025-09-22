using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho đơn đặt hàng
    /// </summary>
    public class DonDatHangDAL : IDisposable
    {
        private readonly DatabaseHelper _dbHelper;

        public DonDatHangDAL()
        {
            _dbHelper = new DatabaseHelper();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả đơn đặt hàng
        /// </summary>
        /// <returns>Danh sách đơn đặt hàng</returns>
        public List<DonDatHangDTO> SelectAll()
        {
            string sql = @"SELECT ddh.*, ncc.ten_ncc
                          FROM don_dat_hang ddh
                          LEFT JOIN nha_cung_cap ncc ON ddh.id_ncc = ncc.id
                          ORDER BY ddh.ngay_dat DESC";
            var list = new List<DonDatHangDTO>();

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
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi lấy danh sách đơn đặt hàng", ex);
            }
            return list;
        }

        /// <summary>
        /// Lấy đơn đặt hàng theo ID
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Đơn đặt hàng</returns>
        public DonDatHangDTO SelectById(int id)
        {
            string sql = @"SELECT ddh.*, ncc.ten_ncc
                          FROM don_dat_hang ddh
                          LEFT JOIN nha_cung_cap ncc ON ddh.id_ncc = ncc.id
                          WHERE ddh.id = @id";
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
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi lấy đơn đặt hàng ID {id}", ex);
            }
            return null;
        }

        /// <summary>
        /// Lấy đơn đặt hàng theo mã đơn hàng
        /// </summary>
        /// <param name="maDonHang">Mã đơn hàng</param>
        /// <returns>Đơn đặt hàng</returns>
        public DonDatHangDTO SelectByMaDonHang(string maDonHang)
        {
            string sql = @"SELECT ddh.*, ncc.ten_ncc
                          FROM don_dat_hang ddh
                          LEFT JOIN nha_cung_cap ncc ON ddh.id_ncc = ncc.id
                          WHERE ddh.ma_ddh = @ma_ddh";
            var parameter = DatabaseHelper.CreateParameter("@ma_ddh", maDonHang);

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
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi lấy đơn đặt hàng theo mã {maDonHang}", ex);
            }
            return null;
        }

        /// <summary>
        /// Thêm đơn đặt hàng mới
        /// </summary>
        /// <param name="donDatHang">Thông tin đơn đặt hàng</param>
        /// <returns>ID đơn đặt hàng mới</returns>
        public int Insert(DonDatHangDTO donDatHang)
        {
            string sql = @"INSERT INTO don_dat_hang (ma_ddh, id_ncc, ngay_dat, ghi_chu, trang_thai, tong_gia_tri)
                          VALUES (@ma_ddh, @id_ncc, @ngay_dat, @ghi_chu, @trang_thai, @tong_gia_tri);
                          SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_ddh", donDatHang.MaDonHang),
                DatabaseHelper.CreateParameter("@id_ncc", donDatHang.NhaCungCapId),
                DatabaseHelper.CreateParameter("@ngay_dat", donDatHang.NgayDat),
                DatabaseHelper.CreateParameter("@ghi_chu", donDatHang.GhiChu ?? (object)DBNull.Value),
                DatabaseHelper.CreateParameter("@trang_thai", donDatHang.TrangThai),
                DatabaseHelper.CreateParameter("@tong_gia_tri", donDatHang.TongTien)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi thêm đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Cập nhật đơn đặt hàng
        /// </summary>
        /// <param name="donDatHang">Thông tin đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Update(DonDatHangDTO donDatHang)
        {
            string sql = @"UPDATE don_dat_hang 
                          SET ma_ddh = @ma_ddh, id_ncc = @id_ncc, ngay_dat = @ngay_dat, 
                              ghi_chu = @ghi_chu, trang_thai = @trang_thai, tong_gia_tri = @tong_gia_tri
                          WHERE id = @id";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@id", donDatHang.Id),
                DatabaseHelper.CreateParameter("@ma_ddh", donDatHang.MaDonHang),
                DatabaseHelper.CreateParameter("@id_ncc", donDatHang.NhaCungCapId),
                DatabaseHelper.CreateParameter("@ngay_dat", donDatHang.NgayDat),
                DatabaseHelper.CreateParameter("@ghi_chu", donDatHang.GhiChu ?? (object)DBNull.Value),
                DatabaseHelper.CreateParameter("@trang_thai", donDatHang.TrangThai),
                DatabaseHelper.CreateParameter("@tong_gia_tri", donDatHang.TongTien)
            };

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi cập nhật đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa đơn đặt hàng (soft delete)
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Delete(int id)
        {
            string sql = "DELETE FROM don_dat_hang WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi xóa đơn đặt hàng ID {id}", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mã đơn hàng đã tồn tại chưa
        /// </summary>
        /// <param name="maDonHang">Mã đơn hàng</param>
        /// <param name="excludeId">ID đơn hàng cần loại trừ (khi cập nhật)</param>
        /// <returns>True nếu đã tồn tại</returns>
        public bool KiemTraMaDonHangTonTai(string maDonHang, int excludeId = 0)
        {
            string sql = "SELECT COUNT(*) FROM don_dat_hang WHERE ma_ddh = @ma_ddh AND id != @exclude_id";
            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_ddh", maDonHang),
                DatabaseHelper.CreateParameter("@exclude_id", excludeId)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi kiểm tra mã đơn hàng", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mã đơn hàng đã tồn tại chưa (alias cho BLL)
        /// </summary>
        /// <param name="maDonHang">Mã đơn hàng</param>
        /// <param name="excludeId">ID đơn hàng cần loại trừ (khi cập nhật)</param>
        /// <returns>True nếu đã tồn tại</returns>
        public bool IsMaDonHangExists(string maDonHang, int excludeId = 0)
        {
            return KiemTraMaDonHangTonTai(maDonHang, excludeId);
        }

        /// <summary>
        /// Xóa vĩnh viễn đơn đặt hàng
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeletePermanent(int id)
        {
            return Delete(id);
        }

        /// <summary>
        /// Lấy chi tiết đơn đặt hàng theo mã đơn hàng
        /// </summary>
        /// <param name="maDonHangId">ID đơn đặt hàng</param>
        /// <returns>Danh sách chi tiết đơn đặt hàng</returns>
        public List<ChiTietDonDatHangDTO> SelectChiTietDonHangByMaDonHang(int maDonHangId)
        {
            string sql = @"
                SELECT ctdh.*, sp.ten_sp, sp.don_vi_tinh
                FROM ct_dat_hang ctdh
                JOIN san_pham sp ON ctdh.id_sp = sp.id
                WHERE ctdh.id_ddh = @id_ddh";
            var parameter = DatabaseHelper.CreateParameter("@id_ddh", maDonHangId);
            var list = new List<ChiTietDonDatHangDTO>();

            try
            {
                using (var reader = _dbHelper.ExecuteReader(sql, parameter))
                {
                    while (reader.Read())
                    {
                        list.Add(MapChiTietDataReaderToDTO(reader));
                    }
                }
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi lấy chi tiết đơn đặt hàng cho đơn hàng ID {maDonHangId}", ex);
            }
            return list;
        }

        /// <summary>
        /// Thêm chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="chiTiet">Thông tin chi tiết đơn đặt hàng</param>
        /// <returns>ID chi tiết mới</returns>
        public int InsertChiTietDonHang(ChiTietDonDatHangDTO chiTiet)
        {
            string sql = @"
                INSERT INTO ct_dat_hang (id_ddh, id_sp, so_luong, don_gia)
                VALUES (@id_ddh, @id_sp, @so_luong, @don_gia);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@id_ddh", chiTiet.DonDatHangId),
                DatabaseHelper.CreateParameter("@id_sp", chiTiet.SanPhamId),
                DatabaseHelper.CreateParameter("@so_luong", chiTiet.SoLuong),
                DatabaseHelper.CreateParameter("@don_gia", chiTiet.DonGia)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi thêm chi tiết đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết đơn đặt hàng của một đơn hàng
        /// </summary>
        /// <param name="maDonHangId">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeleteChiTietDonHangByMaDonHang(int maDonHangId)
        {
            string sql = "DELETE FROM ct_dat_hang WHERE id_ddh = @id_ddh";
            var parameter = DatabaseHelper.CreateParameter("@id_ddh", maDonHangId);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi xóa chi tiết đơn đặt hàng cho đơn hàng ID {maDonHangId}", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Map dữ liệu từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>DonDatHangDTO</returns>
        private DonDatHangDTO MapDataReaderToDTO(SqlDataReader reader)
        {
            return new DonDatHangDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                MaDonHang = reader.GetString(reader.GetOrdinal("ma_ddh")),
                NhaCungCapId = reader.GetInt32(reader.GetOrdinal("id_ncc")),
                TenNhaCungCap = reader.IsDBNull(reader.GetOrdinal("ten_ncc")) ? null : reader.GetString(reader.GetOrdinal("ten_ncc")),
                NgayDat = reader.GetDateTime(reader.GetOrdinal("ngay_dat")),
                GhiChu = reader.IsDBNull(reader.GetOrdinal("ghi_chu")) ? null : reader.GetString(reader.GetOrdinal("ghi_chu")),
                TrangThai = reader.GetString(reader.GetOrdinal("trang_thai")),
                TongTien = reader.GetDecimal(reader.GetOrdinal("tong_gia_tri")),
                IsDeleted = false,
                ChiTietDonHang = new List<ChiTietDonDatHangDTO>()
            };
        }

        /// <summary>
        /// Map dữ liệu chi tiết từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>ChiTietDonDatHangDTO</returns>
        private ChiTietDonDatHangDTO MapChiTietDataReaderToDTO(SqlDataReader reader)
        {
            return new ChiTietDonDatHangDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                DonDatHangId = reader.GetInt32(reader.GetOrdinal("id_ddh")),
                SanPhamId = reader.GetInt32(reader.GetOrdinal("id_sp")),
                TenSanPham = reader.IsDBNull(reader.GetOrdinal("ten_sp")) ? null : reader.GetString(reader.GetOrdinal("ten_sp")),
                DonViTinh = reader.IsDBNull(reader.GetOrdinal("don_vi_tinh")) ? null : reader.GetString(reader.GetOrdinal("don_vi_tinh")),
                SoLuong = reader.GetInt32(reader.GetOrdinal("so_luong")),
                DonGia = reader.GetDecimal(reader.GetOrdinal("don_gia")),
                ThanhTien = reader.GetDecimal(reader.GetOrdinal("thanh_tien"))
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
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho quản lý đơn đặt hàng
    /// </summary>
    public class DonDatHangDAL : IDisposable
    {
        private DatabaseHelper _dbHelper;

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
            string sql = @"SELECT ddh.*, ncc.ten_ncc, nd.ten_nguoi_dung
                          FROM don_dat_hang ddh
                          LEFT JOIN nha_cung_cap ncc ON ddh.nha_cung_cap_id = ncc.id
                          LEFT JOIN nguoi_dung nd ON ddh.nguoi_tao_id = nd.id
                          WHERE ddh.trang_thai != 'DELETED'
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
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi lấy danh sách đơn đặt hàng", ex);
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
            string sql = @"SELECT ddh.*, ncc.ten_ncc, nd.ten_nguoi_dung
                          FROM don_dat_hang ddh
                          LEFT JOIN nha_cung_cap ncc ON ddh.nha_cung_cap_id = ncc.id
                          LEFT JOIN nguoi_dung nd ON ddh.nguoi_tao_id = nd.id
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
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi lấy đơn đặt hàng theo ID {id}", ex);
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
            string sql = @"SELECT ddh.*, ncc.ten_ncc, nd.ten_nguoi_dung
                          FROM don_dat_hang ddh
                          LEFT JOIN nha_cung_cap ncc ON ddh.nha_cung_cap_id = ncc.id
                          LEFT JOIN nguoi_dung nd ON ddh.nguoi_tao_id = nd.id
                          WHERE ddh.ma_don_hang = @ma_don_hang";
            var parameter = DatabaseHelper.CreateParameter("@ma_don_hang", maDonHang);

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
                throw new DatabaseException($"Lỗi lấy đơn đặt hàng theo mã {maDonHang}", ex);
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
            string sql = @"INSERT INTO don_dat_hang (ma_don_hang, nha_cung_cap_id, ngay_dat, ngay_giao, 
                          dia_chi_giao, ghi_chu, trang_thai, tong_tien, nguoi_tao_id) 
                          VALUES (@ma_don_hang, @nha_cung_cap_id, @ngay_dat, @ngay_giao, 
                          @dia_chi_giao, @ghi_chu, @trang_thai, @tong_tien, @nguoi_tao_id);
                          SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_don_hang", donDatHang.MaDonHang),
                DatabaseHelper.CreateParameter("@nha_cung_cap_id", donDatHang.NhaCungCapId),
                DatabaseHelper.CreateParameter("@ngay_dat", donDatHang.NgayDat),
                DatabaseHelper.CreateParameter("@ngay_giao", donDatHang.NgayGiao),
                DatabaseHelper.CreateParameter("@dia_chi_giao", donDatHang.DiaChiGiao),
                DatabaseHelper.CreateParameter("@ghi_chu", donDatHang.GhiChu),
                DatabaseHelper.CreateParameter("@trang_thai", donDatHang.TrangThai),
                DatabaseHelper.CreateParameter("@tong_tien", donDatHang.TongTien),
                DatabaseHelper.CreateParameter("@nguoi_tao_id", donDatHang.NguoiTaoId)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi thêm đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Cập nhật đơn đặt hàng
        /// </summary>
        /// <param name="donDatHang">Thông tin đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Update(DonDatHangDTO donDatHang)
        {
            string sql = @"UPDATE don_dat_hang SET 
                          ma_don_hang = @ma_don_hang, 
                          nha_cung_cap_id = @nha_cung_cap_id, 
                          ngay_dat = @ngay_dat, 
                          ngay_giao = @ngay_giao, 
                          dia_chi_giao = @dia_chi_giao, 
                          ghi_chu = @ghi_chu, 
                          trang_thai = @trang_thai, 
                          tong_tien = @tong_tien 
                          WHERE id = @id";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@id", donDatHang.Id),
                DatabaseHelper.CreateParameter("@ma_don_hang", donDatHang.MaDonHang),
                DatabaseHelper.CreateParameter("@nha_cung_cap_id", donDatHang.NhaCungCapId),
                DatabaseHelper.CreateParameter("@ngay_dat", donDatHang.NgayDat),
                DatabaseHelper.CreateParameter("@ngay_giao", donDatHang.NgayGiao),
                DatabaseHelper.CreateParameter("@dia_chi_giao", donDatHang.DiaChiGiao),
                DatabaseHelper.CreateParameter("@ghi_chu", donDatHang.GhiChu),
                DatabaseHelper.CreateParameter("@trang_thai", donDatHang.TrangThai),
                DatabaseHelper.CreateParameter("@tong_tien", donDatHang.TongTien)
            };

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi cập nhật đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa đơn đặt hàng (soft delete)
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Delete(int id)
        {
            string sql = "UPDATE don_dat_hang SET trang_thai = 'DELETED' WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa đơn đặt hàng ID {id}", ex);
            }
        }

        /// <summary>
        /// Xóa vĩnh viễn đơn đặt hàng
        /// </summary>
        /// <param name="id">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeletePermanent(int id)
        {
            string sql = "DELETE FROM don_dat_hang WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa vĩnh viễn đơn đặt hàng ID {id}", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mã đơn hàng đã tồn tại chưa
        /// </summary>
        /// <param name="maDonHang">Mã đơn hàng</param>
        /// <param name="excludeId">ID cần loại trừ (khi sửa)</param>
        /// <returns>True nếu đã tồn tại</returns>
        public bool IsMaDonHangExists(string maDonHang, int excludeId = 0)
        {
            string sql = "SELECT COUNT(*) FROM don_dat_hang WHERE ma_don_hang = @ma_don_hang AND id != @exclude_id";
            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_don_hang", maDonHang),
                DatabaseHelper.CreateParameter("@exclude_id", excludeId)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi kiểm tra mã đơn hàng", ex);
            }
        }

        /// <summary>
        /// Lấy chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donDatHangId">ID đơn đặt hàng</param>
        /// <returns>Danh sách chi tiết</returns>
        public List<ChiTietDonDatHangDTO> GetChiTietDonDatHang(int donDatHangId)
        {
            string sql = @"SELECT ctdh.*, sp.ma_sp, sp.ten_sp, sp.don_vi_tinh
                          FROM ct_dat_hang ctdh
                          LEFT JOIN san_pham sp ON ctdh.san_pham_id = sp.id
                          WHERE ctdh.don_dat_hang_id = @don_dat_hang_id
                          ORDER BY ctdh.id";
            var parameter = DatabaseHelper.CreateParameter("@don_dat_hang_id", donDatHangId);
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
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi lấy chi tiết đơn đặt hàng {donDatHangId}", ex);
            }
            return list;
        }

        /// <summary>
        /// Thêm chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="chiTiet">Chi tiết đơn đặt hàng</param>
        /// <returns>ID chi tiết mới</returns>
        public int InsertChiTiet(ChiTietDonDatHangDTO chiTiet)
        {
            string sql = @"INSERT INTO ct_dat_hang (don_dat_hang_id, san_pham_id, so_luong, don_gia, thanh_tien) 
                          VALUES (@don_dat_hang_id, @san_pham_id, @so_luong, @don_gia, @thanh_tien);
                          SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@don_dat_hang_id", chiTiet.DonDatHangId),
                DatabaseHelper.CreateParameter("@san_pham_id", chiTiet.SanPhamId),
                DatabaseHelper.CreateParameter("@so_luong", chiTiet.SoLuong),
                DatabaseHelper.CreateParameter("@don_gia", chiTiet.DonGia),
                DatabaseHelper.CreateParameter("@thanh_tien", chiTiet.ThanhTien)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Lỗi thêm chi tiết đơn đặt hàng", ex);
            }
        }

        /// <summary>
        /// Xóa chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="id">ID chi tiết</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeleteChiTiet(int id)
        {
            string sql = "DELETE FROM ct_dat_hang WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa chi tiết đơn đặt hàng ID {id}", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết của đơn đặt hàng
        /// </summary>
        /// <param name="donDatHangId">ID đơn đặt hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeleteAllChiTiet(int donDatHangId)
        {
            string sql = "DELETE FROM ct_dat_hang WHERE don_dat_hang_id = @don_dat_hang_id";
            var parameter = DatabaseHelper.CreateParameter("@don_dat_hang_id", donDatHangId);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (Exception ex)
            {
                throw new DatabaseException($"Lỗi xóa tất cả chi tiết đơn đặt hàng {donDatHangId}", ex);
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
                MaDonHang = reader.GetString(reader.GetOrdinal("ma_don_hang")),
                NhaCungCapId = reader.GetInt32(reader.GetOrdinal("nha_cung_cap_id")),
                TenNhaCungCap = reader.IsDBNull(reader.GetOrdinal("ten_ncc")) ? null : reader.GetString(reader.GetOrdinal("ten_ncc")),
                NgayDat = reader.GetDateTime(reader.GetOrdinal("ngay_dat")),
                NgayGiao = reader.IsDBNull(reader.GetOrdinal("ngay_giao")) ? null : (DateTime?)reader.GetDateTime(reader.GetOrdinal("ngay_giao")),
                DiaChiGiao = reader.IsDBNull(reader.GetOrdinal("dia_chi_giao")) ? null : reader.GetString(reader.GetOrdinal("dia_chi_giao")),
                GhiChu = reader.IsDBNull(reader.GetOrdinal("ghi_chu")) ? null : reader.GetString(reader.GetOrdinal("ghi_chu")),
                TrangThai = reader.GetString(reader.GetOrdinal("trang_thai")),
                TongTien = reader.GetDecimal(reader.GetOrdinal("tong_tien")),
                NguoiTaoId = reader.GetInt32(reader.GetOrdinal("nguoi_tao_id")),
                TenNguoiTao = reader.IsDBNull(reader.GetOrdinal("ten_nguoi_dung")) ? null : reader.GetString(reader.GetOrdinal("ten_nguoi_dung"))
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
                DonDatHangId = reader.GetInt32(reader.GetOrdinal("don_dat_hang_id")),
                SanPhamId = reader.GetInt32(reader.GetOrdinal("san_pham_id")),
                MaSanPham = reader.IsDBNull(reader.GetOrdinal("ma_sp")) ? null : reader.GetString(reader.GetOrdinal("ma_sp")),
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

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using helloworld.DTOs;

namespace helloworld.DAL
{
    /// <summary>
    /// Data Access Layer cho phiếu nhập
    /// </summary>
    public class PhieuNhapDAL : IDisposable
    {
        private readonly DatabaseHelper _dbHelper;

        public PhieuNhapDAL()
        {
            _dbHelper = new DatabaseHelper();
        }

        #region Public Methods
        /// <summary>
        /// Lấy tất cả phiếu nhập
        /// </summary>
        /// <returns>Danh sách phiếu nhập</returns>
        public List<PhieuNhapDTO> SelectAll()
        {
            string sql = @"SELECT pn.*, k.ten_kho, ddh.ma_ddh
                          FROM phieu_nhap pn
                          LEFT JOIN kho k ON pn.id_kho = k.id
                          LEFT JOIN don_dat_hang ddh ON pn.id_ddh = ddh.id
                          ORDER BY pn.ngay_nhap DESC";
            var list = new List<PhieuNhapDTO>();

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
                throw new System.Exception("Lỗi lấy danh sách phiếu nhập", ex);
            }
            return list;
        }

        /// <summary>
        /// Lấy phiếu nhập theo ID
        /// </summary>
        /// <param name="id">ID phiếu nhập</param>
        /// <returns>Phiếu nhập</returns>
        public PhieuNhapDTO SelectById(int id)
        {
            string sql = @"SELECT pn.*, k.ten_kho, ddh.ma_ddh
                          FROM phieu_nhap pn
                          LEFT JOIN kho k ON pn.id_kho = k.id
                          LEFT JOIN don_dat_hang ddh ON pn.id_ddh = ddh.id
                          WHERE pn.id = @id";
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
                throw new System.Exception($"Lỗi lấy phiếu nhập ID {id}", ex);
            }
            return null;
        }

        /// <summary>
        /// Lấy phiếu nhập theo mã phiếu
        /// </summary>
        /// <param name="maPhieu">Mã phiếu</param>
        /// <returns>Phiếu nhập</returns>
        public PhieuNhapDTO SelectByMaPhieu(string maPhieu)
        {
            string sql = @"SELECT pn.*, k.ten_kho, ddh.ma_ddh
                          FROM phieu_nhap pn
                          LEFT JOIN kho k ON pn.id_kho = k.id
                          LEFT JOIN don_dat_hang ddh ON pn.id_ddh = ddh.id
                          WHERE pn.ma_phieu = @ma_phieu";
            var parameter = DatabaseHelper.CreateParameter("@ma_phieu", maPhieu);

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
                throw new System.Exception($"Lỗi lấy phiếu nhập theo mã {maPhieu}", ex);
            }
            return null;
        }

        /// <summary>
        /// Thêm phiếu nhập mới
        /// </summary>
        /// <param name="phieuNhap">Thông tin phiếu nhập</param>
        /// <returns>ID phiếu nhập mới</returns>
        public int Insert(PhieuNhapDTO phieuNhap)
        {
            string sql = @"INSERT INTO phieu_nhap (ma_phieu, id_ddh, id_kho, ngay_nhap, ghi_chu, trang_thai, tong_gia_tri)
                          VALUES (@ma_phieu, @id_ddh, @id_kho, @ngay_nhap, @ghi_chu, @trang_thai, @tong_gia_tri);
                          SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_phieu", phieuNhap.MaPhieu),
                DatabaseHelper.CreateParameter("@id_ddh", phieuNhap.DonDatHangId),
                DatabaseHelper.CreateParameter("@id_kho", phieuNhap.KhoId),
                DatabaseHelper.CreateParameter("@ngay_nhap", phieuNhap.NgayNhap),
                DatabaseHelper.CreateParameter("@ghi_chu", phieuNhap.GhiChu ?? (object)DBNull.Value),
                DatabaseHelper.CreateParameter("@trang_thai", phieuNhap.TrangThai),
                DatabaseHelper.CreateParameter("@tong_gia_tri", phieuNhap.TongGiaTri)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi thêm phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Cập nhật phiếu nhập
        /// </summary>
        /// <param name="phieuNhap">Thông tin phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Update(PhieuNhapDTO phieuNhap)
        {
            string sql = @"UPDATE phieu_nhap 
                          SET ma_phieu = @ma_phieu, id_ddh = @id_ddh, id_kho = @id_kho, 
                              ngay_nhap = @ngay_nhap, ghi_chu = @ghi_chu, trang_thai = @trang_thai, 
                              tong_gia_tri = @tong_gia_tri
                          WHERE id = @id";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@id", phieuNhap.Id),
                DatabaseHelper.CreateParameter("@ma_phieu", phieuNhap.MaPhieu),
                DatabaseHelper.CreateParameter("@id_ddh", phieuNhap.DonDatHangId),
                DatabaseHelper.CreateParameter("@id_kho", phieuNhap.KhoId),
                DatabaseHelper.CreateParameter("@ngay_nhap", phieuNhap.NgayNhap),
                DatabaseHelper.CreateParameter("@ghi_chu", phieuNhap.GhiChu ?? (object)DBNull.Value),
                DatabaseHelper.CreateParameter("@trang_thai", phieuNhap.TrangThai),
                DatabaseHelper.CreateParameter("@tong_gia_tri", phieuNhap.TongGiaTri)
            };

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameters);
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi cập nhật phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Xóa phiếu nhập
        /// </summary>
        /// <param name="id">ID phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int Delete(int id)
        {
            string sql = "DELETE FROM phieu_nhap WHERE id = @id";
            var parameter = DatabaseHelper.CreateParameter("@id", id);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi xóa phiếu nhập ID {id}", ex);
            }
        }

        /// <summary>
        /// Kiểm tra mã phiếu đã tồn tại chưa
        /// </summary>
        /// <param name="maPhieu">Mã phiếu</param>
        /// <param name="excludeId">ID phiếu cần loại trừ (khi cập nhật)</param>
        /// <returns>True nếu đã tồn tại</returns>
        public bool IsMaPhieuExists(string maPhieu, int excludeId = 0)
        {
            string sql = "SELECT COUNT(*) FROM phieu_nhap WHERE ma_phieu = @ma_phieu AND id != @exclude_id";
            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@ma_phieu", maPhieu),
                DatabaseHelper.CreateParameter("@exclude_id", excludeId)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi kiểm tra mã phiếu", ex);
            }
        }

        /// <summary>
        /// Lấy chi tiết phiếu nhập theo ID phiếu
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        /// <returns>Danh sách chi tiết phiếu nhập</returns>
        public List<ChiTietPhieuNhapDTO> SelectChiTietPhieuNhapByPhieuId(int phieuNhapId)
        {
            string sql = @"
                SELECT ctp.*, sp.ten_sp, sp.don_vi_tinh
                FROM ct_phieu_nhap ctp
                JOIN san_pham sp ON ctp.id_sp = sp.id
                WHERE ctp.id_phieu_nhap = @id_phieu_nhap";
            var parameter = DatabaseHelper.CreateParameter("@id_phieu_nhap", phieuNhapId);
            var list = new List<ChiTietPhieuNhapDTO>();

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
                throw new System.Exception($"Lỗi lấy chi tiết phiếu nhập cho phiếu ID {phieuNhapId}", ex);
            }
            return list;
        }

        /// <summary>
        /// Thêm chi tiết phiếu nhập
        /// </summary>
        /// <param name="chiTiet">Thông tin chi tiết phiếu nhập</param>
        /// <returns>ID chi tiết mới</returns>
        public int InsertChiTietPhieuNhap(ChiTietPhieuNhapDTO chiTiet)
        {
            string sql = @"
                INSERT INTO ct_phieu_nhap (id_phieu_nhap, id_sp, so_luong_nhap, don_gia)
                VALUES (@id_phieu_nhap, @id_sp, @so_luong_nhap, @don_gia);
                SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                DatabaseHelper.CreateParameter("@id_phieu_nhap", chiTiet.PhieuNhapId),
                DatabaseHelper.CreateParameter("@id_sp", chiTiet.SanPhamId),
                DatabaseHelper.CreateParameter("@so_luong_nhap", chiTiet.SoLuongNhap),
                DatabaseHelper.CreateParameter("@don_gia", chiTiet.DonGia)
            };

            try
            {
                object result = _dbHelper.ExecuteScalar(sql, parameters);
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("Lỗi thêm chi tiết phiếu nhập", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết phiếu nhập của một phiếu
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int DeleteChiTietPhieuNhapByPhieuId(int phieuNhapId)
        {
            string sql = "DELETE FROM ct_phieu_nhap WHERE id_phieu_nhap = @id_phieu_nhap";
            var parameter = DatabaseHelper.CreateParameter("@id_phieu_nhap", phieuNhapId);

            try
            {
                return _dbHelper.ExecuteNonQuery(sql, parameter);
            }
            catch (System.Exception ex)
            {
                throw new System.Exception($"Lỗi xóa chi tiết phiếu nhập cho phiếu ID {phieuNhapId}", ex);
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Map dữ liệu từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>PhieuNhapDTO</returns>
        private PhieuNhapDTO MapDataReaderToDTO(SqlDataReader reader)
        {
            return new PhieuNhapDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                MaPhieu = reader.GetString(reader.GetOrdinal("ma_phieu")),
                DonDatHangId = reader.GetInt32(reader.GetOrdinal("id_ddh")),
                MaDonHang = reader.IsDBNull(reader.GetOrdinal("ma_ddh")) ? null : reader.GetString(reader.GetOrdinal("ma_ddh")),
                KhoId = reader.GetInt32(reader.GetOrdinal("id_kho")),
                TenKho = reader.IsDBNull(reader.GetOrdinal("ten_kho")) ? null : reader.GetString(reader.GetOrdinal("ten_kho")),
                NgayNhap = reader.GetDateTime(reader.GetOrdinal("ngay_nhap")),
                GhiChu = reader.IsDBNull(reader.GetOrdinal("ghi_chu")) ? null : reader.GetString(reader.GetOrdinal("ghi_chu")),
                TrangThai = reader.GetString(reader.GetOrdinal("trang_thai")),
                TongGiaTri = reader.GetDecimal(reader.GetOrdinal("tong_gia_tri")),
                ChiTietPhieuNhap = new List<ChiTietPhieuNhapDTO>()
            };
        }

        /// <summary>
        /// Map dữ liệu chi tiết từ SqlDataReader sang DTO
        /// </summary>
        /// <param name="reader">SqlDataReader</param>
        /// <returns>ChiTietPhieuNhapDTO</returns>
        private ChiTietPhieuNhapDTO MapChiTietDataReaderToDTO(SqlDataReader reader)
        {
            return new ChiTietPhieuNhapDTO
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                PhieuNhapId = reader.GetInt32(reader.GetOrdinal("id_phieu_nhap")),
                SanPhamId = reader.GetInt32(reader.GetOrdinal("id_sp")),
                TenSanPham = reader.IsDBNull(reader.GetOrdinal("ten_sp")) ? null : reader.GetString(reader.GetOrdinal("ten_sp")),
                DonViTinh = reader.IsDBNull(reader.GetOrdinal("don_vi_tinh")) ? null : reader.GetString(reader.GetOrdinal("don_vi_tinh")),
                SoLuongNhap = reader.GetInt32(reader.GetOrdinal("so_luong_nhap")),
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

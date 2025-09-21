using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace helloworld
{
    /// <summary>
    /// Ví dụ sử dụng DatabaseManager cho các thao tác cơ bản
    /// </summary>
    public class DatabaseManagerExample
    {
        private DatabaseManager _dbManager;

        public DatabaseManagerExample()
        {
            _dbManager = new DatabaseManager();
        }

        #region Ví dụ CRUD Operations
        /// <summary>
        /// Ví dụ thêm nhà cung cấp mới
        /// </summary>
        public bool ThemNhaCungCap(string maNcc, string tenNcc, string diaChi = null, string soDienThoai = null, string email = null)
        {
            try
            {
                string sql = @"
                    INSERT INTO nha_cung_cap (ma_ncc, ten_ncc, dia_chi, so_dien_thoai, email) 
                    VALUES (@ma_ncc, @ten_ncc, @dia_chi, @so_dien_thoai, @email)";

                var parameters = new SqlParameter[]
                {
                    DatabaseManager.CreateParameter("@ma_ncc", maNcc, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@ten_ncc", tenNcc, SqlDbType.NVarChar, 255),
                    DatabaseManager.CreateParameter("@dia_chi", diaChi, SqlDbType.NVarChar, 500),
                    DatabaseManager.CreateParameter("@so_dien_thoai", soDienThoai, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@email", email, SqlDbType.NVarChar, 100)
                };

                int rowsAffected = _dbManager.ExecuteNonQuery(sql, parameters);
                return rowsAffected > 0;
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi thêm nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Ví dụ lấy danh sách nhà cung cấp
        /// </summary>
        public DataTable LayDanhSachNhaCungCap()
        {
            try
            {
                string sql = "SELECT * FROM nha_cung_cap WHERE trang_thai = 1 ORDER BY ten_ncc";
                return _dbManager.ExecuteDataTable(sql);
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi lấy danh sách nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        /// <summary>
        /// Ví dụ cập nhật nhà cung cấp
        /// </summary>
        public bool CapNhatNhaCungCap(int id, string maNcc, string tenNcc, string diaChi = null, string soDienThoai = null, string email = null)
        {
            try
            {
                string sql = @"
                    UPDATE nha_cung_cap 
                    SET ma_ncc = @ma_ncc, ten_ncc = @ten_ncc, dia_chi = @dia_chi, 
                        so_dien_thoai = @so_dien_thoai, email = @email 
                    WHERE id = @id";

                var parameters = new SqlParameter[]
                {
                    DatabaseManager.CreateParameter("@id", id, SqlDbType.Int),
                    DatabaseManager.CreateParameter("@ma_ncc", maNcc, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@ten_ncc", tenNcc, SqlDbType.NVarChar, 255),
                    DatabaseManager.CreateParameter("@dia_chi", diaChi, SqlDbType.NVarChar, 500),
                    DatabaseManager.CreateParameter("@so_dien_thoai", soDienThoai, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@email", email, SqlDbType.NVarChar, 100)
                };

                int rowsAffected = _dbManager.ExecuteNonQuery(sql, parameters);
                return rowsAffected > 0;
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi cập nhật nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Ví dụ xóa nhà cung cấp (vô hiệu hóa)
        /// </summary>
        public bool XoaNhaCungCap(int id)
        {
            try
            {
                string sql = "UPDATE nha_cung_cap SET trang_thai = 0 WHERE id = @id";
                var parameter = DatabaseManager.CreateParameter("@id", id, SqlDbType.Int);
                
                int rowsAffected = _dbManager.ExecuteNonQuery(sql, parameter);
                return rowsAffected > 0;
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi xóa nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region Ví dụ Stored Procedure
        /// <summary>
        /// Ví dụ sử dụng stored procedure để kiểm tra đăng nhập
        /// </summary>
        public DataTable KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    DatabaseManager.CreateParameter("@ten_dang_nhap", tenDangNhap, SqlDbType.NVarChar, 50),
                    DatabaseManager.CreateParameter("@mat_khau", matKhau, SqlDbType.NVarChar, 255)
                };

                return _dbManager.ExecuteStoredProcedureDataTable("SP_KiemTraDangNhap", parameters);
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi kiểm tra đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        /// <summary>
        /// Ví dụ sử dụng stored procedure để thêm sản phẩm
        /// </summary>
        public bool ThemSanPham(string maSp, string tenSp, string donViTinh, string nhomSp = null, decimal giaNhap = 0)
        {
            try
            {
                var parameters = new SqlParameter[]
                {
                    DatabaseManager.CreateParameter("@ma_sp", maSp, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@ten_sp", tenSp, SqlDbType.NVarChar, 255),
                    DatabaseManager.CreateParameter("@don_vi_tinh", donViTinh, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@nhom_sp", nhomSp, SqlDbType.NVarChar, 100),
                    DatabaseManager.CreateParameter("@gia_nhap", giaNhap, SqlDbType.Decimal)
                };

                int rowsAffected = _dbManager.ExecuteStoredProcedure("SP_ThemSanPham", parameters);
                return rowsAffected > 0;
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi thêm sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region Ví dụ Transaction
        /// <summary>
        /// Ví dụ sử dụng transaction để tạo đơn đặt hàng và chi tiết
        /// </summary>
        public bool TaoDonDatHangVoiChiTiet(string maDdh, int idNcc, string ghiChu, DataTable chiTietSanPham)
        {
            try
            {
                _dbManager.BeginTransaction();

                // 1. Tạo đơn đặt hàng
                string sqlDonHang = @"
                    INSERT INTO don_dat_hang (ma_ddh, id_ncc, ghi_chu) 
                    VALUES (@ma_ddh, @id_ncc, @ghi_chu)";

                var parametersDonHang = new SqlParameter[]
                {
                    DatabaseManager.CreateParameter("@ma_ddh", maDdh, SqlDbType.NVarChar, 20),
                    DatabaseManager.CreateParameter("@id_ncc", idNcc, SqlDbType.Int),
                    DatabaseManager.CreateParameter("@ghi_chu", ghiChu, SqlDbType.NVarChar, 500)
                };

                _dbManager.ExecuteNonQuery(sqlDonHang, parametersDonHang);

                // 2. Lấy ID đơn hàng vừa tạo
                string sqlLayId = "SELECT SCOPE_IDENTITY()";
                int idDonHang = Convert.ToInt32(_dbManager.ExecuteScalar(sqlLayId));

                // 3. Thêm chi tiết đơn hàng
                foreach (DataRow row in chiTietSanPham.Rows)
                {
                    string sqlChiTiet = @"
                        INSERT INTO ct_dat_hang (id_ddh, id_sp, so_luong, don_gia) 
                        VALUES (@id_ddh, @id_sp, @so_luong, @don_gia)";

                    var parametersChiTiet = new SqlParameter[]
                    {
                        DatabaseManager.CreateParameter("@id_ddh", idDonHang, SqlDbType.Int),
                        DatabaseManager.CreateParameter("@id_sp", row["id_sp"], SqlDbType.Int),
                        DatabaseManager.CreateParameter("@so_luong", row["so_luong"], SqlDbType.Int),
                        DatabaseManager.CreateParameter("@don_gia", row["don_gia"], SqlDbType.Decimal)
                    };

                    _dbManager.ExecuteNonQuery(sqlChiTiet, parametersChiTiet);
                }

                _dbManager.CommitTransaction();
                return true;
            }
            catch (DatabaseException ex)
            {
                _dbManager.RollbackTransaction();
                MessageBox.Show($"Lỗi tạo đơn đặt hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region Ví dụ View và Báo cáo
        /// <summary>
        /// Ví dụ lấy báo cáo tồn kho chi tiết
        /// </summary>
        public DataTable LayBaoCaoTonKho()
        {
            try
            {
                return _dbManager.ExecuteDataTable("SELECT * FROM V_BaoCaoTonKhoChiTiet ORDER BY ten_sp, ten_kho");
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi lấy báo cáo tồn kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        /// <summary>
        /// Ví dụ lấy danh sách đơn đặt hàng
        /// </summary>
        public DataTable LayDanhSachDonDatHang()
        {
            try
            {
                return _dbManager.ExecuteDataTable("SELECT * FROM V_DanhSachDonDatHang ORDER BY ngay_dat DESC");
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi lấy danh sách đơn đặt hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }

        /// <summary>
        /// Ví dụ lấy thống kê nhập hàng theo nhà cung cấp
        /// </summary>
        public DataTable LayThongKeNhapHangTheoNCC()
        {
            try
            {
                return _dbManager.ExecuteDataTable("SELECT * FROM V_ThongKeNhapHangTheoNCC ORDER BY tong_gia_tri_da_nhap DESC");
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi lấy thống kê nhập hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }
        #endregion

        #region Ví dụ Utility
        /// <summary>
        /// Ví dụ kiểm tra kết nối database
        /// </summary>
        public void KiemTraKetNoi()
        {
            if (_dbManager.TestConnection())
            {
                MessageBox.Show($"Kết nối database thành công!\n{_dbManager.GetServerInfo()}", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không thể kết nối database!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Ví dụ đếm số lượng bản ghi trong bảng
        /// </summary>
        public int DemSoLuongBanGhi(string tenBang)
        {
            try
            {
                string sql = $"SELECT COUNT(*) FROM {tenBang}";
                object result = _dbManager.ExecuteScalar(sql);
                return Convert.ToInt32(result);
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show($"Lỗi đếm số lượng bản ghi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }
        #endregion

        #region Cleanup
        /// <summary>
        /// Giải phóng tài nguyên
        /// </summary>
        public void Dispose()
        {
            _dbManager?.Dispose();
        }
        #endregion
    }
}

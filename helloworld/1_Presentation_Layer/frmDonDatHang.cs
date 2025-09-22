using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using helloworld.BLL;
using helloworld.DTOs;

namespace helloworld.Presentation
{
    /// <summary>
    /// Form quản lý đơn đặt hàng
    /// </summary>
    public partial class frmDonDatHang : Form
    {
        private DonDatHangBLL _donDatHangBLL;
        private NhaCungCapBLL _nhaCungCapBLL;
        private SanPhamBLL _sanPhamBLL;
        private List<DonDatHangDTO> _danhSachDonHang;
        private List<ChiTietDonDatHangDTO> _danhSachChiTiet;
        private DonDatHangDTO _donHangHienTai;
        private string _cheDoHienTai = "XEM"; // XEM, THEM, SUA

        public frmDonDatHang()
        {
            InitializeComponent();
            _donDatHangBLL = new DonDatHangBLL();
            _nhaCungCapBLL = new NhaCungCapBLL();
            _sanPhamBLL = new SanPhamBLL();
            _danhSachDonHang = new List<DonDatHangDTO>();
            _danhSachChiTiet = new List<ChiTietDonDatHangDTO>();
        }

        #region Form Events
        private void frmDonDatHang_Load(object sender, EventArgs e)
        {
            KhoiTaoForm();
            LoadDanhSachDonHang();
            LoadNhaCungCap();
            LoadSanPham();
            SetCheDo("XEM");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SetCheDo("THEM");
            ClearForm();
            txtMaDonHang.Text = TaoMaDonHangTuDong();
            dtpNgayDat.Value = DateTime.Now;
            txtMaDonHang.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDonHang.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn đơn hàng cần sửa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedDonHang = (DonDatHangDTO)dgvDonHang.SelectedRows[0].DataBoundItem;
                if (selectedDonHang == null)
                {
                    MessageBox.Show("Không thể lấy thông tin đơn hàng", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetCheDo("SUA");
                LoadDonHangToForm(selectedDonHang);
                LoadChiTietDonHang(selectedDonHang.Id);
                txtMaDonHang.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDonHang.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn đơn hàng cần xóa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedDonHang = (DonDatHangDTO)dgvDonHang.SelectedRows[0].DataBoundItem;
                if (selectedDonHang == null)
                {
                    MessageBox.Show("Không thể lấy thông tin đơn hàng", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa đơn hàng '{selectedDonHang.MaDonHang}'?", 
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int result = _donDatHangBLL.XoaDonDatHang(selectedDonHang.Id);
                    if (result > 0)
                    {
                        MessageBox.Show("Xóa đơn hàng thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachDonHang();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Xóa đơn hàng thất bại!", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtMaDonHang.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã đơn hàng", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaDonHang.Focus();
                    return;
                }

                if (cboNhaCungCap.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboNhaCungCap.Focus();
                    return;
                }

                // Tạo đối tượng đơn hàng
                var donHang = new DonDatHangDTO
                {
                    MaDonHang = txtMaDonHang.Text.Trim(),
                    NhaCungCapId = Convert.ToInt32(cboNhaCungCap.SelectedValue),
                    NgayDat = dtpNgayDat.Value,
                    TrangThai = cboTrangThai.Text,
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim()
                };

                int result = 0;
                string message = "";

                if (_cheDoHienTai == "THEM")
                {
                    result = _donDatHangBLL.ThemDonDatHang(donHang);
                    message = result > 0 ? "Thêm đơn hàng thành công!" : "Thêm đơn hàng thất bại!";
                    
                    if (result > 0)
                    {
                        // Lưu chi tiết đơn hàng
                        donHang.Id = result;
                        LuuChiTietDonHang(donHang);
                    }
                }
                else if (_cheDoHienTai == "SUA")
                {
                    donHang.Id = _donHangHienTai.Id;
                    result = _donDatHangBLL.CapNhatDonDatHang(donHang);
                    message = result > 0 ? "Cập nhật đơn hàng thành công!" : "Cập nhật đơn hàng thất bại!";
                    
                    if (result > 0)
                    {
                        // Xóa chi tiết cũ và lưu chi tiết mới
                        _donDatHangBLL.XoaTatCaChiTietDonDatHang(donHang.Id);
                        LuuChiTietDonHang(donHang);
                    }
                }

                if (result > 0)
                {
                    MessageBox.Show(message, "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachDonHang();
                    SetCheDo("XEM");
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(message, "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetCheDo("XEM");
            ClearForm();
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboSanPham.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboSanPham.Focus();
                    return;
                }

                if (nudSoLuong.Value <= 0)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudSoLuong.Focus();
                    return;
                }

                if (nudDonGia.Value < 0)
                {
                    MessageBox.Show("Đơn giá không được âm", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudDonGia.Focus();
                    return;
                }

                var chiTiet = new ChiTietDonDatHangDTO
                {
                    SanPhamId = Convert.ToInt32(cboSanPham.SelectedValue),
                    SoLuong = (int)nudSoLuong.Value,
                    DonGia = nudDonGia.Value,
                    DonDatHangId = _donHangHienTai?.Id ?? 0
                };

                chiTiet.TinhThanhTien();

                // Kiểm tra sản phẩm đã có trong chi tiết chưa
                var existingItem = _danhSachChiTiet.FirstOrDefault(ct => ct.SanPhamId == chiTiet.SanPhamId);
                if (existingItem != null)
                {
                    existingItem.SoLuong += chiTiet.SoLuong;
                    existingItem.TinhThanhTien();
                }
                else
                {
                    _danhSachChiTiet.Add(chiTiet);
                }

                LoadChiTietToDataGridView();
                TinhTongTien();
                ClearChiTietForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChiTiet.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn chi tiết cần xóa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedChiTiet = (ChiTietDonDatHangDTO)dgvChiTiet.SelectedRows[0].DataBoundItem;
                if (selectedChiTiet != null)
                {
                    _danhSachChiTiet.Remove(selectedChiTiet);
                    LoadChiTietToDataGridView();
                    TinhTongTien();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemDonHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDanhSachDonHang();
        }

        private void dgvDonHang_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvDonHang.SelectedRows.Count > 0)
                {
                    var selectedDonHang = (DonDatHangDTO)dgvDonHang.SelectedRows[0].DataBoundItem;
                    LoadDonHangToForm(selectedDonHang);
                    LoadChiTietDonHang(selectedDonHang.Id);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chọn đơn hàng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                TimKiemDonHang();
            }
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue != null)
            {
                var sanPhamId = Convert.ToInt32(cboSanPham.SelectedValue);
                var sanPham = _sanPhamBLL.LaySanPhamTheoId(sanPhamId);
                if (sanPham != null)
                {
                    nudDonGia.Value = sanPham.GiaNhap;
                }
            }
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Thiết lập chế độ hiện tại
        /// </summary>
        /// <param name="cheDo">Chế độ: XEM, THEM, SUA</param>
        private void SetCheDo(string cheDo)
        {
            _cheDoHienTai = cheDo;
            
            // Enable/Disable controls dựa trên chế độ
            bool isEditMode = (cheDo == "THEM" || cheDo == "SUA");
            txtMaDonHang.Enabled = isEditMode;
            cboNhaCungCap.Enabled = isEditMode;
            dtpNgayDat.Enabled = isEditMode;
            dtpNgayGiao.Enabled = isEditMode;
            txtDiaChiGiao.Enabled = isEditMode;
            txtGhiChu.Enabled = isEditMode;
            cboTrangThai.Enabled = isEditMode;
            
            // Chi tiết đơn hàng
            cboSanPham.Enabled = isEditMode;
            nudSoLuong.Enabled = isEditMode;
            nudDonGia.Enabled = isEditMode;
            btnThemChiTiet.Enabled = isEditMode;
            btnXoaChiTiet.Enabled = isEditMode && dgvChiTiet.SelectedRows.Count > 0;
            
            // Update button states
            btnThem.Enabled = (cheDo == "XEM");
            btnSua.Enabled = (cheDo == "XEM" && dgvDonHang.SelectedRows.Count > 0);
            btnXoa.Enabled = (cheDo == "XEM" && dgvDonHang.SelectedRows.Count > 0);
            btnLuu.Enabled = isEditMode;
            btnHuy.Enabled = isEditMode;
            
            // Update button text and colors
            switch (cheDo)
            {
                case "XEM":
                    btnLuu.Text = "Lưu";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý đơn đặt hàng - Chế độ: Xem";
                    break;
                case "THEM":
                    btnLuu.Text = "Lưu (Thêm mới)";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý đơn đặt hàng - Chế độ: Thêm mới";
                    break;
                case "SUA":
                    btnLuu.Text = "Lưu (Cập nhật)";
                    btnLuu.BackColor = Color.LightBlue;
                    this.Text = "Quản lý đơn đặt hàng - Chế độ: Cập nhật";
                    break;
            }
        }

        /// <summary>
        /// Khởi tạo form
        /// </summary>
        private void KhoiTaoForm()
        {
            // Thiết lập DataGridView đơn hàng
            dgvDonHang.AutoGenerateColumns = false;
            dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonHang.MultiSelect = false;
            dgvDonHang.AllowUserToAddRows = false;
            dgvDonHang.AllowUserToDeleteRows = false;
            dgvDonHang.ReadOnly = true;

            // Thiết lập DataGridView chi tiết
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ReadOnly = true;

            // Thiết lập ComboBox
            cboTrangThai.Items.AddRange(new[] { "Mới", "Đã xác nhận", "Đã giao", "Đã hủy" });
            cboTrangThai.SelectedIndex = 0;

            // Thiết lập ComboBox sản phẩm
            cboSanPham.DisplayMember = "MaSp";
            cboSanPham.ValueMember = "Id";
        }

        /// <summary>
        /// Load danh sách đơn hàng
        /// </summary>
        private void LoadDanhSachDonHang()
        {
            try
            {
                _danhSachDonHang = _donDatHangBLL.LayTatCaDonDatHang();
                dgvDonHang.DataSource = _danhSachDonHang;
                UpdateTongSo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách đơn hàng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load nhà cung cấp vào ComboBox
        /// </summary>
        private void LoadNhaCungCap()
        {
            try
            {
                var nhaCungCaps = _nhaCungCapBLL.LayDanhSachNhaCungCap();
                cboNhaCungCap.DataSource = nhaCungCaps;
                cboNhaCungCap.DisplayMember = "TenNcc";
                cboNhaCungCap.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải nhà cung cấp: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load sản phẩm vào ComboBox
        /// </summary>
        private void LoadSanPham()
        {
            try
            {
                var sanPhams = _sanPhamBLL.LayTatCaSanPham();
                cboSanPham.DataSource = sanPhams;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load đơn hàng vào form
        /// </summary>
        /// <param name="donHang">Đơn hàng</param>
        private void LoadDonHangToForm(DonDatHangDTO donHang)
        {
            if (donHang == null) return;

            txtMaDonHang.Text = donHang.MaDonHang;
            cboNhaCungCap.SelectedValue = donHang.NhaCungCapId;
            dtpNgayDat.Value = donHang.NgayDat;
            txtGhiChu.Text = donHang.GhiChu ?? "";
            cboTrangThai.Text = donHang.TrangThai;
            lblTongTien.Text = $"Tổng tiền: {donHang.TongTien:N0} VNĐ";
            _donHangHienTai = donHang;
            
            // Cập nhật trạng thái nút khi có đơn hàng được chọn
            if (_cheDoHienTai == "XEM")
            {
                SetCheDo("XEM");
            }
        }

        /// <summary>
        /// Load chi tiết đơn hàng
        /// </summary>
        /// <param name="donHangId">ID đơn hàng</param>
        private void LoadChiTietDonHang(int donHangId)
        {
            try
            {
                _danhSachChiTiet = _donDatHangBLL.LayChiTietDonDatHang(donHangId);
                LoadChiTietToDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải chi tiết đơn hàng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load chi tiết vào DataGridView
        /// </summary>
        private void LoadChiTietToDataGridView()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _danhSachChiTiet;
        }

        /// <summary>
        /// Clear form
        /// </summary>
        private void ClearForm()
        {
            txtMaDonHang.Clear();
            cboNhaCungCap.SelectedIndex = -1;
            dtpNgayDat.Value = DateTime.Now;
            txtGhiChu.Clear();
            cboTrangThai.SelectedIndex = 0;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            _donHangHienTai = null;
            
            _danhSachChiTiet.Clear();
            LoadChiTietToDataGridView();
        }

        /// <summary>
        /// Clear form chi tiết
        /// </summary>
        private void ClearChiTietForm()
        {
            cboSanPham.SelectedIndex = -1;
            nudSoLuong.Value = 1;
            nudDonGia.Value = 0;
        }

        /// <summary>
        /// Tìm kiếm đơn hàng
        /// </summary>
        private void TimKiemDonHang()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    LoadDanhSachDonHang();
                    return;
                }

                var filteredList = _danhSachDonHang.Where(dh =>
                    dh.MaDonHang.ToLower().Contains(keyword.ToLower()) ||
                    (dh.TenNhaCungCap != null && dh.TenNhaCungCap.ToLower().Contains(keyword.ToLower())) ||
                    dh.TrangThai.ToLower().Contains(keyword.ToLower())
                ).ToList();

                dgvDonHang.DataSource = filteredList;
                UpdateTongSo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Cập nhật tổng số
        /// </summary>
        private void UpdateTongSo()
        {
            lblTongSo.Text = $"Tổng số: {_danhSachDonHang.Count} đơn hàng";
        }

        /// <summary>
        /// Tính tổng tiền
        /// </summary>
        private void TinhTongTien()
        {
            decimal tongTien = _danhSachChiTiet.Sum(ct => ct.ThanhTien);
            lblTongTien.Text = $"Tổng tiền: {tongTien:N0} VNĐ";
        }

        /// <summary>
        /// Tạo mã đơn hàng tự động
        /// </summary>
        /// <returns>Mã đơn hàng</returns>
        private string TaoMaDonHangTuDong()
        {
            string prefix = "DDH";
            string dateStr = DateTime.Now.ToString("yyyyMMdd");
            string timeStr = DateTime.Now.ToString("HHmmss");
            return $"{prefix}{dateStr}{timeStr}";
        }

        /// <summary>
        /// Lấy đơn vị tính từ sản phẩm
        /// </summary>
        /// <param name="sanPhamId">ID sản phẩm</param>
        /// <returns>Đơn vị tính</returns>
        private string GetDonViTinhFromSanPham(int sanPhamId)
        {
            try
            {
                var sanPham = _sanPhamBLL.LaySanPhamTheoId(sanPhamId);
                return sanPham?.DonViTinh ?? "";
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// Lấy chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donHangId">ID đơn hàng</param>
        /// <returns>Danh sách chi tiết</returns>
        public List<ChiTietDonDatHangDTO> LayChiTietDonDatHang(int donHangId)
        {
            try
            {
                return _donDatHangBLL.LayChiTietDonDatHang(donHangId);
            }
            catch (Exception ex)
            {
                throw new System.Exception($"Lỗi lấy chi tiết đơn hàng: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Thêm chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="chiTiet">Chi tiết đơn hàng</param>
        /// <returns>ID chi tiết mới</returns>
        public int ThemChiTietDonDatHang(ChiTietDonDatHangDTO chiTiet)
        {
            try
            {
                return _donDatHangBLL.ThemChiTietDonDatHang(chiTiet);
            }
            catch (Exception ex)
            {
                throw new System.Exception($"Lỗi thêm chi tiết đơn hàng: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết đơn đặt hàng
        /// </summary>
        /// <param name="donHangId">ID đơn hàng</param>
        /// <returns>Số dòng bị ảnh hưởng</returns>
        public int XoaTatCaChiTietDonDatHang(int donHangId)
        {
            try
            {
                return _donDatHangBLL.XoaTatCaChiTietDonDatHang(donHangId);
            }
            catch (Exception ex)
            {
                throw new System.Exception($"Lỗi xóa chi tiết đơn hàng: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Lưu chi tiết đơn hàng
        /// </summary>
        /// <param name="donHang">Đơn hàng</param>
        private void LuuChiTietDonHang(DonDatHangDTO donHang)
        {
            try
            {
                foreach (var chiTiet in _danhSachChiTiet)
                {
                    chiTiet.DonDatHangId = donHang.Id;
                    _donDatHangBLL.ThemChiTietDonDatHang(chiTiet);
                }
            }
            catch (Exception ex)
            {
                throw new System.Exception($"Lỗi lưu chi tiết đơn hàng: {ex.Message}", ex);
            }
        }
        #endregion

        #region IDisposable
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                _donDatHangBLL?.Dispose();
                _nhaCungCapBLL?.Dispose();
                _sanPhamBLL?.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }
}

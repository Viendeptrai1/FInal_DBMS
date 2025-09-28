using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using helloworld.DTOs;
using helloworld.BLL;

namespace helloworld
{
    public partial class frmPhieuNhap : Form
    {
        private PhieuNhapBLL _phieuNhapBLL;
        private DonDatHangBLL _donDatHangBLL;
        private KhoBLL _khoBLL;
        private SanPhamBLL _sanPhamBLL;
        
        private string _cheDoHienTai = "XEM"; // XEM, THEM, SUA
        private PhieuNhapDTO _phieuNhapHienTai;
        private List<ChiTietPhieuNhapDTO> _chiTietPhieuNhap;

        public frmPhieuNhap()
        {
            InitializeComponent();
            _phieuNhapBLL = new PhieuNhapBLL();
            _donDatHangBLL = new DonDatHangBLL();
            _khoBLL = new KhoBLL();
            _sanPhamBLL = new SanPhamBLL();
            _chiTietPhieuNhap = new List<ChiTietPhieuNhapDTO>();
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDanhSachPhieuNhap();
            LoadDonDatHang();
            LoadKho();
            LoadSanPham();
            SetCheDo("XEM");
        }

        #region Load Data
        /// <summary>
        /// Load danh sách phiếu nhập
        /// </summary>
        private void LoadDanhSachPhieuNhap()
        {
            try
            {
                var danhSach = _phieuNhapBLL.LayDanhSachPhieuNhap();
                dgvPhieuNhap.DataSource = danhSach;
                
                // Format columns
                if (dgvPhieuNhap.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết
                    if (dgvPhieuNhap.Columns.Contains("Id"))
                        dgvPhieuNhap.Columns["Id"].Visible = false;
                    if (dgvPhieuNhap.Columns.Contains("DonDatHangId"))
                        dgvPhieuNhap.Columns["DonDatHangId"].Visible = false;
                    if (dgvPhieuNhap.Columns.Contains("KhoId"))
                        dgvPhieuNhap.Columns["KhoId"].Visible = false;
                    if (dgvPhieuNhap.Columns.Contains("NguoiTaoId"))
                        dgvPhieuNhap.Columns["NguoiTaoId"].Visible = false;
                    if (dgvPhieuNhap.Columns.Contains("TenNguoiTao"))
                        dgvPhieuNhap.Columns["TenNguoiTao"].Visible = false;
                    if (dgvPhieuNhap.Columns.Contains("ChiTietPhieuNhap"))
                        dgvPhieuNhap.Columns["ChiTietPhieuNhap"].Visible = false;
                    
                    // Đặt header text
                    if (dgvPhieuNhap.Columns.Contains("MaPhieu"))
                        dgvPhieuNhap.Columns["MaPhieu"].HeaderText = "Mã Phiếu";
                    if (dgvPhieuNhap.Columns.Contains("MaDonHang"))
                        dgvPhieuNhap.Columns["MaDonHang"].HeaderText = "Mã Đơn Hàng";
                    if (dgvPhieuNhap.Columns.Contains("TenKho"))
                        dgvPhieuNhap.Columns["TenKho"].HeaderText = "Kho";
                    if (dgvPhieuNhap.Columns.Contains("NgayNhap"))
                        dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                    if (dgvPhieuNhap.Columns.Contains("TrangThai"))
                        dgvPhieuNhap.Columns["TrangThai"].HeaderText = "Trạng Thái";
                    if (dgvPhieuNhap.Columns.Contains("TongGiaTri"))
                        dgvPhieuNhap.Columns["TongGiaTri"].HeaderText = "Tổng Giá Trị";
                    if (dgvPhieuNhap.Columns.Contains("GhiChu"))
                        dgvPhieuNhap.Columns["GhiChu"].HeaderText = "Ghi Chú";
                    
                    // Format dữ liệu
                    if (dgvPhieuNhap.Columns.Contains("TongGiaTri"))
                        dgvPhieuNhap.Columns["TongGiaTri"].DefaultCellStyle.Format = "N0";
                    if (dgvPhieuNhap.Columns.Contains("NgayNhap"))
                        dgvPhieuNhap.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách phiếu nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load danh sách đơn đặt hàng
        /// </summary>
        private void LoadDonDatHang()
        {
            try
            {
                var danhSach = _donDatHangBLL.LayTatCaDonDatHang();
                cboDonDatHang.DataSource = danhSach;
                cboDonDatHang.DisplayMember = "MaDonHang";
                cboDonDatHang.ValueMember = "Id";
                cboDonDatHang.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách đơn đặt hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load danh sách kho
        /// </summary>
        private void LoadKho()
        {
            try
            {
                var danhSach = _khoBLL.LayTatCaKho();
                cboKho.DataSource = danhSach;
                cboKho.DisplayMember = "TenKho";
                cboKho.ValueMember = "Id";
                cboKho.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load danh sách sản phẩm
        /// </summary>
        private void LoadSanPham()
        {
            try
            {
                var danhSach = _sanPhamBLL.LayTatCaSanPham();
                // Hiển thị "Mã - Tên" giống form đơn hàng và cho phép chọn nhanh
                var ds = danhSach.Select(sp => new {
                    Id = sp.Id,
                    DisplayText = $"{sp.MaSp} - {sp.TenSp}",
                    TenSp = sp.TenSp,
                    GiaNhap = sp.GiaNhap
                }).ToList();

                cboSanPham.DataSource = ds;
                cboSanPham.DisplayMember = "DisplayText";
                cboSanPham.ValueMember = "Id";
                cboSanPham.SelectedIndex = -1;
                cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load chi tiết phiếu nhập
        /// </summary>
        /// <param name="phieuNhapId">ID phiếu nhập</param>
        private void LoadChiTietPhieuNhap(int phieuNhapId)
        {
            try
            {
                _chiTietPhieuNhap = _phieuNhapBLL.LayChiTietPhieuNhap(phieuNhapId);
                dgvChiTiet.DataSource = _chiTietPhieuNhap;
                
                // Format columns
                if (dgvChiTiet.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết
                    if (dgvChiTiet.Columns.Contains("Id"))
                        dgvChiTiet.Columns["Id"].Visible = false;
                    if (dgvChiTiet.Columns.Contains("PhieuNhapId"))
                        dgvChiTiet.Columns["PhieuNhapId"].Visible = false;
                    if (dgvChiTiet.Columns.Contains("SanPhamId"))
                        dgvChiTiet.Columns["SanPhamId"].Visible = false;
                    
                    // Đặt header text
                    if (dgvChiTiet.Columns.Contains("TenSanPham"))
                        dgvChiTiet.Columns["TenSanPham"].HeaderText = "Tên Sản Phẩm";
                    if (dgvChiTiet.Columns.Contains("DonViTinh"))
                        dgvChiTiet.Columns["DonViTinh"].HeaderText = "Đơn Vị";
                    if (dgvChiTiet.Columns.Contains("SoLuongNhap"))
                        dgvChiTiet.Columns["SoLuongNhap"].HeaderText = "Số Lượng";
                    if (dgvChiTiet.Columns.Contains("DonGia"))
                        dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn Giá";
                    if (dgvChiTiet.Columns.Contains("ThanhTien"))
                        dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                    
                    // Format dữ liệu
                    if (dgvChiTiet.Columns.Contains("DonGia"))
                        dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    if (dgvChiTiet.Columns.Contains("ThanhTien"))
                        dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                }
                
                TinhTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải chi tiết phiếu nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Button Events
        private void btnThem_Click(object sender, EventArgs e)
        {
            SetCheDo("THEM");
            ClearForm();
            txtMaPhieu.Text = GenerateMaPhieu();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count > 0)
            {
                SetCheDo("SUA");
                LoadPhieuNhapToForm(_phieuNhapHienTai);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này?", "Xác nhận", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = _phieuNhapHienTai.Id;
                        _phieuNhapBLL.XoaPhieuNhap(id);
                        MessageBox.Show("Xóa phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachPhieuNhap();
                        SetCheDo("XEM");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xóa phiếu nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateForm())
                {
                    var phieuNhap = GetPhieuNhapFromForm();
                    
                    if (_cheDoHienTai == "THEM")
                    {
                        int id = _phieuNhapBLL.ThemPhieuNhap(phieuNhap);
                        MessageBox.Show("Thêm phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (_cheDoHienTai == "SUA")
                    {
                        _phieuNhapBLL.CapNhatPhieuNhap(phieuNhap);
                        MessageBox.Show("Cập nhật phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    
                    LoadDanhSachPhieuNhap();
                    SetCheDo("XEM");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu phiếu nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            SetCheDo("XEM");
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            if (ValidateChiTietForm())
            {
                var chiTiet = GetChiTietFromForm();
                _chiTietPhieuNhap.Add(chiTiet);
                dgvChiTiet.DataSource = _chiTietPhieuNhap.ToList();
                TinhTongTien();
                ClearChiTietForm();
            }
        }

        private void btnChonSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                // Lọc danh sách sản phẩm theo đơn đặt hàng hiện chọn (nếu có)
                IEnumerable<SanPhamDTO> dsSanPhamTheoDon = null;
                if (cboDonDatHang.SelectedValue != null)
                {
                    var donHangId = (int)cboDonDatHang.SelectedValue;
                    var chiTietDon = _donDatHangBLL.LayChiTietDonDatHang(donHangId);
                    // Map chi tiết sang danh sách sản phẩm duy nhất
                    var allSanPham = _sanPhamBLL.LayTatCaSanPham();
                    var sanPhamIds = new HashSet<int>(chiTietDon.Select(ct => ct.SanPhamId));
                    dsSanPhamTheoDon = allSanPham.Where(sp => sanPhamIds.Contains(sp.Id)).ToList();
                }

                var frm = dsSanPhamTheoDon != null
                    ? new frmChonSanPham(dsSanPhamTheoDon)
                    : new frmChonSanPham();
                if (frm.ShowDialog() == DialogResult.OK && frm.SanPhamDuocChon != null)
                {
                    var sp = frm.SanPhamDuocChon;
                    // Set selection
                    cboSanPham.SelectedValue = sp.Id;
                    txtSoLuong.Text = "1";
                    txtDonGia.Text = sp.GiaNhap.ToString();
                    txtSoLuong.Focus();
                    txtSoLuong.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chọn sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.SelectedRows.Count > 0)
            {
                int index = dgvChiTiet.SelectedRows[0].Index;
                _chiTietPhieuNhap.RemoveAt(index);
                dgvChiTiet.DataSource = _chiTietPhieuNhap.ToList();
                TinhTongTien();
            }
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            if (_phieuNhapHienTai != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn hoàn thành phiếu nhập này?", "Xác nhận", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _phieuNhapBLL.XacNhanHoanThanhPhieuNhap(_phieuNhapHienTai.Id);
                        MessageBox.Show("Hoàn thành phiếu nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachPhieuNhap();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi hoàn thành phiếu nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion

        #region DataGridView Events
        private void dgvPhieuNhap_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieuNhap.SelectedRows.Count > 0)
            {
                var phieuNhap = (PhieuNhapDTO)dgvPhieuNhap.SelectedRows[0].DataBoundItem;
                _phieuNhapHienTai = phieuNhap;
                LoadPhieuNhapToForm(phieuNhap);
                LoadChiTietPhieuNhap(phieuNhap.Id);
                
                // Cập nhật trạng thái nút khi có phiếu nhập được chọn
                if (_cheDoHienTai == "XEM")
                {
                    SetCheDo("XEM");
                }
            }
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Set chế độ form
        /// </summary>
        /// <param name="cheDo">Chế độ: XEM, THEM, SUA</param>
        private void SetCheDo(string cheDo)
        {
            _cheDoHienTai = cheDo;
            
            bool isView = cheDo == "XEM";
            bool isEdit = cheDo == "THEM" || cheDo == "SUA";
            
            // Enable/Disable controls
            txtMaPhieu.Enabled = isEdit;
            cboDonDatHang.Enabled = isEdit;
            cboKho.Enabled = isEdit;
            dtpNgayNhap.Enabled = isEdit;
            txtGhiChu.Enabled = isEdit;
            cboTrangThai.Enabled = isEdit;
            
            // Chi tiết
            cboSanPham.Enabled = isEdit;
            txtSoLuong.Enabled = isEdit;
            txtDonGia.Enabled = isEdit;
            btnThemChiTiet.Enabled = isEdit;
            btnXoaChiTiet.Enabled = isEdit;
            
            // Buttons
            btnThem.Enabled = isView;
            btnSua.Enabled = isView && dgvPhieuNhap.SelectedRows.Count > 0;
            btnXoa.Enabled = isView && dgvPhieuNhap.SelectedRows.Count > 0;
            btnLuu.Enabled = isEdit;
            btnHuy.Enabled = isEdit;
            btnHoanThanh.Enabled = isView && _phieuNhapHienTai != null && _phieuNhapHienTai.TrangThai != "HOAN_THANH";
            
            // Update button text
            if (isEdit)
            {
                btnLuu.Text = cheDo == "THEM" ? "Lưu" : "Cập nhật";
            }
        }

        /// <summary>
        /// Load phiếu nhập vào form
        /// </summary>
        /// <param name="phieuNhap">Phiếu nhập</param>
        private void LoadPhieuNhapToForm(PhieuNhapDTO phieuNhap)
        {
            if (phieuNhap == null) return;

            txtMaPhieu.Text = phieuNhap.MaPhieu;
            cboDonDatHang.SelectedValue = phieuNhap.DonDatHangId;
            cboKho.SelectedValue = phieuNhap.KhoId;
            dtpNgayNhap.Value = phieuNhap.NgayNhap;
            txtGhiChu.Text = phieuNhap.GhiChu ?? "";
            cboTrangThai.Text = phieuNhap.TrangThai;
            lblTongTien.Text = $"Tổng tiền: {phieuNhap.TongGiaTri:N0} VNĐ";
            _phieuNhapHienTai = phieuNhap;
        }

        /// <summary>
        /// Lấy thông tin phiếu nhập từ form
        /// </summary>
        /// <returns>PhieuNhapDTO</returns>
        private PhieuNhapDTO GetPhieuNhapFromForm()
        {
            return new PhieuNhapDTO
            {
                Id = _phieuNhapHienTai?.Id ?? 0,
                MaPhieu = txtMaPhieu.Text.Trim(),
                DonDatHangId = (int)cboDonDatHang.SelectedValue,
                KhoId = (int)cboKho.SelectedValue,
                NgayNhap = dtpNgayNhap.Value,
                GhiChu = txtGhiChu.Text.Trim(),
                TrangThai = cboTrangThai.Text,
                TongGiaTri = TinhTongTien()
            };
        }

        /// <summary>
        /// Lấy thông tin chi tiết từ form
        /// </summary>
        /// <returns>ChiTietPhieuNhapDTO</returns>
        private ChiTietPhieuNhapDTO GetChiTietFromForm()
        {
            return new ChiTietPhieuNhapDTO
            {
                PhieuNhapId = _phieuNhapHienTai?.Id ?? 0,
                SanPhamId = (int)cboSanPham.SelectedValue,
                TenSanPham = cboSanPham.Text,
                SoLuongNhap = int.Parse(txtSoLuong.Text),
                DonGia = decimal.Parse(txtDonGia.Text),
                ThanhTien = int.Parse(txtSoLuong.Text) * decimal.Parse(txtDonGia.Text)
            };
        }

        /// <summary>
        /// Clear form
        /// </summary>
        private void ClearForm()
        {
            txtMaPhieu.Clear();
            cboDonDatHang.SelectedIndex = -1;
            cboKho.SelectedIndex = -1;
            dtpNgayNhap.Value = DateTime.Now;
            txtGhiChu.Clear();
            cboTrangThai.Text = "NHAP";
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            _phieuNhapHienTai = null;
            _chiTietPhieuNhap.Clear();
            dgvChiTiet.DataSource = null;
        }

        /// <summary>
        /// Clear chi tiết form
        /// </summary>
        private void ClearChiTietForm()
        {
            cboSanPham.SelectedIndex = -1;
            txtSoLuong.Clear();
            txtDonGia.Clear();
        }

        /// <summary>
        /// Validate form
        /// </summary>
        /// <returns>True if valid</returns>
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieu.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phiếu", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPhieu.Focus();
                return false;
            }

            if (cboDonDatHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đơn đặt hàng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDonDatHang.Focus();
                return false;
            }

            if (cboKho.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn kho", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKho.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate chi tiết form
        /// </summary>
        /// <returns>True if valid</returns>
        private bool ValidateChiTietForm()
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboSanPham.Focus();
                return false;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return false;
            }

            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá phải là số không âm", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Tính tổng tiền
        /// </summary>
        /// <returns>Tổng tiền</returns>
        private decimal TinhTongTien()
        {
            decimal tongTien = _chiTietPhieuNhap.Sum(ct => ct.ThanhTien);
            lblTongTien.Text = $"Tổng tiền: {tongTien:N0} VNĐ";
            return tongTien;
        }

        /// <summary>
        /// Generate mã phiếu tự động
        /// </summary>
        /// <returns>Mã phiếu</returns>
        private string GenerateMaPhieu()
        {
            return $"PN{DateTime.Now:yyyyMMddHHmmss}";
        }
        #endregion

        #region IDisposable
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _phieuNhapBLL?.Dispose();
                _donDatHangBLL?.Dispose();
                _khoBLL?.Dispose();
                _sanPhamBLL?.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using helloworld.BLL;
using helloworld.DTOs;

namespace helloworld
{
    /// <summary>
    /// Form quản lý đơn đặt hàng - Phiên bản đơn giản
    /// </summary>
    public partial class frmDonDatHangSimple : Form
    {
        private DonDatHangBLL _donDatHangBLL;
        private NhaCungCapBLL _nhaCungCapBLL;
        private SanPhamBLL _sanPhamBLL;
        private List<DonDatHangDTO> _danhSachDonHang;
        private List<ChiTietDonDatHangDTO> _danhSachChiTiet;
        private DonDatHangDTO _donHangHienTai;
        private string _cheDoHienTai = "XEM"; // XEM, THEM, SUA

        public frmDonDatHangSimple()
        {
            InitializeComponent();
            _donDatHangBLL = new DonDatHangBLL();
            _nhaCungCapBLL = new NhaCungCapBLL();
            _sanPhamBLL = new SanPhamBLL();
            _danhSachDonHang = new List<DonDatHangDTO>();
            _danhSachChiTiet = new List<ChiTietDonDatHangDTO>();
        }

        #region Form Events
        private void frmDonDatHangSimple_Load(object sender, EventArgs e)
        {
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
            if (dgvDonHang.SelectedRows.Count > 0)
            {
                SetCheDo("SUA");
                LoadDonHangToForm(_donHangHienTai);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDonHang.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa đơn hàng này?", "Xác nhận", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        int id = _donHangHienTai.Id;
                        _donDatHangBLL.XoaDonDatHang(id);
                        MessageBox.Show("Xóa đơn hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachDonHang();
                        SetCheDo("XEM");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi xóa đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateForm())
                {
					var donHang = GetDonHangFromForm();
                    
                    if (_cheDoHienTai == "THEM")
                    {
						int id = _donDatHangBLL.ThemDonDatHang(donHang);
						// Lưu chi tiết
						foreach (var ct in _danhSachChiTiet)
						{
							ct.DonDatHangId = id;
							_donDatHangBLL.ThemChiTietDonDatHang(ct);
						}
                        MessageBox.Show("Thêm đơn hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (_cheDoHienTai == "SUA")
                    {
						_donDatHangBLL.CapNhatDonDatHang(donHang);
						// Cập nhật lại toàn bộ chi tiết: xóa cũ, thêm mới
						_donDatHangBLL.XoaTatCaChiTietDonDatHang(donHang.Id);
						foreach (var ct in _danhSachChiTiet)
						{
							ct.DonDatHangId = donHang.Id;
							_donDatHangBLL.ThemChiTietDonDatHang(ct);
						}
                        MessageBox.Show("Cập nhật đơn hàng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    
                    LoadDanhSachDonHang();
                    SetCheDo("XEM");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                _danhSachChiTiet.Add(chiTiet);
                dgvChiTiet.DataSource = _danhSachChiTiet.ToList();
                TinhTongTien();
                ClearChiTietForm();
            }
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.SelectedRows.Count > 0)
            {
                int index = dgvChiTiet.SelectedRows[0].Index;
                _danhSachChiTiet.RemoveAt(index);
                dgvChiTiet.DataSource = _danhSachChiTiet.ToList();
                TinhTongTien();
            }
        }

        private void btnChonSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở form chọn sản phẩm
                var frmChonSanPham = new frmChonSanPham();
                if (frmChonSanPham.ShowDialog() == DialogResult.OK)
                {
                    var sanPham = frmChonSanPham.SanPhamDuocChon;
                    if (sanPham != null)
                    {
                        // Tự động điền thông tin sản phẩm
                        cboSanPham.SelectedValue = sanPham.Id;
                        txtSoLuong.Text = "1";
                        txtDonGia.Text = sanPham.GiaNhap.ToString();
                        
                        // Focus vào số lượng để user có thể sửa
                        txtSoLuong.Focus();
                        txtSoLuong.SelectAll();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form chọn sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region DataGridView Events
        private void dgvDonHang_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDonHang.SelectedRows.Count > 0)
            {
                var donHang = (DonDatHangDTO)dgvDonHang.SelectedRows[0].DataBoundItem;
                _donHangHienTai = donHang;
                LoadDonHangToForm(donHang);
                LoadChiTietDonHang(donHang.Id);
                
                // Cập nhật trạng thái nút khi có đơn hàng được chọn
                if (_cheDoHienTai == "XEM")
                {
                    SetCheDo("XEM");
                }
            }
        }
        #endregion

        #region Load Data
        private void LoadDanhSachDonHang()
        {
            try
            {
                _danhSachDonHang = _donDatHangBLL.LayTatCaDonDatHang();
                dgvDonHang.DataSource = _danhSachDonHang;
                
                // Format columns
                if (dgvDonHang.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết
                    if (dgvDonHang.Columns.Contains("Id"))
                        dgvDonHang.Columns["Id"].Visible = false;
                    if (dgvDonHang.Columns.Contains("NhaCungCapId"))
                        dgvDonHang.Columns["NhaCungCapId"].Visible = false;
                    if (dgvDonHang.Columns.Contains("NguoiTaoId"))
                        dgvDonHang.Columns["NguoiTaoId"].Visible = false;
                    if (dgvDonHang.Columns.Contains("TenNguoiTao"))
                        dgvDonHang.Columns["TenNguoiTao"].Visible = false;
                    if (dgvDonHang.Columns.Contains("ChiTietDonHang"))
                        dgvDonHang.Columns["ChiTietDonHang"].Visible = false;
                    if (dgvDonHang.Columns.Contains("IsDeleted"))
                        dgvDonHang.Columns["IsDeleted"].Visible = false;
                    
                    // Đặt header text
                    if (dgvDonHang.Columns.Contains("MaDonHang"))
                        dgvDonHang.Columns["MaDonHang"].HeaderText = "Mã Đơn Hàng";
                    if (dgvDonHang.Columns.Contains("TenNhaCungCap"))
                        dgvDonHang.Columns["TenNhaCungCap"].HeaderText = "Nhà Cung Cấp";
                    if (dgvDonHang.Columns.Contains("NgayDat"))
                        dgvDonHang.Columns["NgayDat"].HeaderText = "Ngày Đặt";
                    if (dgvDonHang.Columns.Contains("TrangThai"))
                        dgvDonHang.Columns["TrangThai"].HeaderText = "Trạng Thái";
                    if (dgvDonHang.Columns.Contains("TongTien"))
                        dgvDonHang.Columns["TongTien"].HeaderText = "Tổng Tiền";
                    if (dgvDonHang.Columns.Contains("GhiChu"))
                        dgvDonHang.Columns["GhiChu"].HeaderText = "Ghi Chú";
                    
                    // Format dữ liệu
                    if (dgvDonHang.Columns.Contains("TongTien"))
                        dgvDonHang.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    if (dgvDonHang.Columns.Contains("NgayDat"))
                        dgvDonHang.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhaCungCap()
        {
            try
            {
                var danhSach = _nhaCungCapBLL.LayDanhSachNhaCungCap();
                
                // Tạo danh sách hiển thị với format "Mã - Tên"
                var danhSachHienThi = danhSach.Select(ncc => new {
                    Id = ncc.Id,
                    DisplayText = $"{ncc.MaNcc} - {ncc.TenNcc}",
                    TenNcc = ncc.TenNcc
                }).ToList();
                
                cboNhaCungCap.DataSource = danhSachHienThi;
                cboNhaCungCap.DisplayMember = "DisplayText";
                cboNhaCungCap.ValueMember = "Id";
                cboNhaCungCap.SelectedIndex = -1;
                
                // Đảm bảo hiển thị tên thay vì ID
                cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSanPham()
        {
            try
            {
                var danhSach = _sanPhamBLL.LayTatCaSanPham();
                
                // Tạo danh sách hiển thị với format "Mã - Tên"
                var danhSachHienThi = danhSach.Select(sp => new {
                    Id = sp.Id,
                    DisplayText = $"{sp.MaSp} - {sp.TenSp}",
                    TenSp = sp.TenSp,
                    GiaNhap = sp.GiaNhap
                }).ToList();
                
                cboSanPham.DataSource = danhSachHienThi;
                cboSanPham.DisplayMember = "DisplayText";
                cboSanPham.ValueMember = "Id";
                cboSanPham.SelectedIndex = -1;
                
                // Đảm bảo hiển thị tên thay vì ID
                cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietDonHang(int donHangId)
        {
            try
            {
                _danhSachChiTiet = _donDatHangBLL.LayChiTietDonDatHang(donHangId);
                dgvChiTiet.DataSource = _danhSachChiTiet;
                
                // Format columns
                if (dgvChiTiet.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết
                    if (dgvChiTiet.Columns.Contains("Id"))
                        dgvChiTiet.Columns["Id"].Visible = false;
                    if (dgvChiTiet.Columns.Contains("DonDatHangId"))
                        dgvChiTiet.Columns["DonDatHangId"].Visible = false;
                    if (dgvChiTiet.Columns.Contains("SanPhamId"))
                        dgvChiTiet.Columns["SanPhamId"].Visible = false;
                    
                    // Đặt header text
                    if (dgvChiTiet.Columns.Contains("TenSanPham"))
                        dgvChiTiet.Columns["TenSanPham"].HeaderText = "Tên Sản Phẩm";
                    if (dgvChiTiet.Columns.Contains("DonViTinh"))
                        dgvChiTiet.Columns["DonViTinh"].HeaderText = "Đơn Vị";
                    if (dgvChiTiet.Columns.Contains("SoLuong"))
                        dgvChiTiet.Columns["SoLuong"].HeaderText = "Số Lượng";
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
                MessageBox.Show($"Lỗi tải chi tiết đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Helper Methods
        private void SetCheDo(string cheDo)
        {
            _cheDoHienTai = cheDo;
            
            bool isView = cheDo == "XEM";
            bool isEdit = cheDo == "THEM" || cheDo == "SUA";
            
            // Enable/Disable controls
            txtMaDonHang.Enabled = isEdit;
            cboNhaCungCap.Enabled = isEdit;
            dtpNgayDat.Enabled = isEdit;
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
            btnSua.Enabled = isView && dgvDonHang.SelectedRows.Count > 0;
            btnXoa.Enabled = isView && dgvDonHang.SelectedRows.Count > 0;
            btnLuu.Enabled = isEdit;
            btnHuy.Enabled = isEdit;
            
            // Update button text
            if (isEdit)
            {
                btnLuu.Text = cheDo == "THEM" ? "Lưu" : "Cập nhật";
            }
        }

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
        }

        private DonDatHangDTO GetDonHangFromForm()
        {
			return new DonDatHangDTO
            {
                Id = _donHangHienTai?.Id ?? 0,
                MaDonHang = txtMaDonHang.Text.Trim(),
                NhaCungCapId = (int)cboNhaCungCap.SelectedValue,
                NgayDat = dtpNgayDat.Value,
                GhiChu = txtGhiChu.Text.Trim(),
                TrangThai = cboTrangThai.Text,
				TongTien = TinhTongTien(),
				ChiTietDonHang = _danhSachChiTiet.ToList()
            };
        }

        private ChiTietDonDatHangDTO GetChiTietFromForm()
        {
            return new ChiTietDonDatHangDTO
            {
                DonDatHangId = _donHangHienTai?.Id ?? 0,
                SanPhamId = (int)cboSanPham.SelectedValue,
                TenSanPham = cboSanPham.Text,
                SoLuong = int.Parse(txtSoLuong.Text),
                DonGia = decimal.Parse(txtDonGia.Text),
                ThanhTien = int.Parse(txtSoLuong.Text) * decimal.Parse(txtDonGia.Text)
            };
        }

        private void ClearForm()
        {
            txtMaDonHang.Clear();
            cboNhaCungCap.SelectedIndex = -1;
            dtpNgayDat.Value = DateTime.Now;
            txtGhiChu.Clear();
            cboTrangThai.Text = "CHUA_DUYET";
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            _donHangHienTai = null;
            _danhSachChiTiet.Clear();
            dgvChiTiet.DataSource = null;
        }

        private void ClearChiTietForm()
        {
            cboSanPham.SelectedIndex = -1;
            txtSoLuong.Clear();
            txtDonGia.Clear();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtMaDonHang.Text))
            {
                MessageBox.Show("Vui lòng nhập mã đơn hàng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDonHang.Focus();
                return false;
            }

            if (cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhaCungCap.Focus();
                return false;
            }

            return true;
        }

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

        private decimal TinhTongTien()
        {
            decimal tongTien = _danhSachChiTiet.Sum(ct => ct.ThanhTien);
            lblTongTien.Text = $"Tổng tiền: {tongTien:N0} VNĐ";
            return tongTien;
        }

        private string TaoMaDonHangTuDong()
        {
            return $"DDH{DateTime.Now:yyyyMMddHHmmss}";
        }
        #endregion

        #region IDisposable
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _donDatHangBLL?.Dispose();
                _nhaCungCapBLL?.Dispose();
                _sanPhamBLL?.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }
}

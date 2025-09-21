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
    /// Form quản lý sản phẩm
    /// </summary>
    public partial class frmSanPham : Form
    {
        private SanPhamBLL _sanPhamBLL;
        private List<SanPhamDTO> _danhSachSanPham;
        private SanPhamDTO _sanPhamHienTai;
        private string _cheDoHienTai = "XEM"; // XEM, THEM, SUA

        public frmSanPham()
        {
            InitializeComponent();
            _sanPhamBLL = new SanPhamBLL();
            _danhSachSanPham = new List<SanPhamDTO>();
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                // Thiết lập form
                this.Text = "Quản lý sản phẩm";
                this.StartPosition = FormStartPosition.CenterScreen;

                // Load dữ liệu
                LoadDanhSachSanPham();
                LoadNhomSp();
                ClearForm();
                UpdateTongSo();
                SetCheDo("XEM");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo form: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Load Data
        private void LoadDanhSachSanPham()
        {
            try
            {
                _danhSachSanPham = _sanPhamBLL.LayTatCaSanPham();
                BindDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhomSp()
        {
            try
            {
                var nhomSp = _sanPhamBLL.LayDanhSachNhomSp();
                cboNhomSp.Items.Clear();
                cboNhomSp.Items.Add("-- Tất cả --");
                foreach (var nhom in nhomSp)
                {
                    cboNhomSp.Items.Add(nhom);
                }
                
                // Chỉ set SelectedIndex nếu có items
                if (cboNhomSp.Items.Count > 0)
                {
                    cboNhomSp.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải nhóm sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataGridView()
        {
            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = _danhSachSanPham;
            
            // Ẩn cột ID
            if (dgvSanPham.Columns["Id"] != null)
                dgvSanPham.Columns["Id"].Visible = false;

            // Đặt tên cột
            if (dgvSanPham.Columns["MaSp"] != null)
                dgvSanPham.Columns["MaSp"].HeaderText = "Mã SP";
            if (dgvSanPham.Columns["TenSp"] != null)
                dgvSanPham.Columns["TenSp"].HeaderText = "Tên sản phẩm";
            if (dgvSanPham.Columns["DonViTinh"] != null)
                dgvSanPham.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
            if (dgvSanPham.Columns["NhomSp"] != null)
                dgvSanPham.Columns["NhomSp"].HeaderText = "Nhóm SP";
            if (dgvSanPham.Columns["GiaNhap"] != null)
            {
                dgvSanPham.Columns["GiaNhap"].HeaderText = "Giá nhập";
                dgvSanPham.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            }
            if (dgvSanPham.Columns["TrangThai"] != null)
                dgvSanPham.Columns["TrangThai"].HeaderText = "Trạng thái";
        }
        #endregion

        #region Form Operations
        private void SetCheDo(string cheDo)
        {
            _cheDoHienTai = cheDo;
            
            // Enable/Disable controls dựa trên chế độ
            bool isEditMode = (cheDo == "THEM" || cheDo == "SUA");
            txtMaSp.Enabled = isEditMode;
            txtTenSp.Enabled = isEditMode;
            txtDonViTinh.Enabled = isEditMode;
            cboNhomSp.Enabled = isEditMode;
            txtGiaNhap.Enabled = isEditMode;
            chkTrangThai.Enabled = isEditMode;
            
            // Update button states
            btnThem.Enabled = (cheDo == "XEM");
            btnSua.Enabled = (cheDo == "XEM" && dgvSanPham.SelectedRows.Count > 0);
            btnXoa.Enabled = (cheDo == "XEM" && dgvSanPham.SelectedRows.Count > 0);
            btnLuu.Enabled = isEditMode;
            btnHuy.Enabled = isEditMode;
            
            // Update button text and colors
            switch (cheDo)
            {
                case "XEM":
                    btnLuu.Text = "Lưu";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý sản phẩm - Chế độ: Xem";
                    break;
                case "THEM":
                    btnLuu.Text = "Lưu (Thêm mới)";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý sản phẩm - Chế độ: Thêm mới";
                    break;
                case "SUA":
                    btnLuu.Text = "Lưu (Cập nhật)";
                    btnLuu.BackColor = Color.LightBlue;
                    this.Text = "Quản lý sản phẩm - Chế độ: Cập nhật";
                    break;
            }
        }

        private void ClearForm()
        {
            txtMaSp.Clear();
            txtTenSp.Clear();
            txtDonViTinh.Clear();
            
            // Chỉ set SelectedIndex nếu có items
            if (cboNhomSp.Items.Count > 0)
            {
                cboNhomSp.SelectedIndex = 0;
            }
            
            txtGiaNhap.Clear();
            chkTrangThai.Checked = true;
            _sanPhamHienTai = null;
        }

        private void LoadSanPhamToForm(SanPhamDTO sanPham)
        {
            if (sanPham == null) return;

            txtMaSp.Text = sanPham.MaSp;
            txtTenSp.Text = sanPham.TenSp;
            txtDonViTinh.Text = sanPham.DonViTinh;
            
            // Tìm nhóm sản phẩm trong combo box
            if (cboNhomSp.Items.Count > 0)
            {
                int index = cboNhomSp.Items.IndexOf(sanPham.NhomSp ?? "-- Tất cả --");
                if (index >= 0)
                    cboNhomSp.SelectedIndex = index;
                else
                    cboNhomSp.SelectedIndex = 0;
            }

            txtGiaNhap.Text = sanPham.GiaNhap.ToString();
            chkTrangThai.Checked = sanPham.TrangThai;
            _sanPhamHienTai = sanPham;
            
            // Cập nhật trạng thái nút khi có sản phẩm được chọn
            if (_cheDoHienTai == "XEM")
            {
                SetCheDo("XEM");
            }
        }

        private void UpdateTongSo()
        {
            lblTongSo.Text = $"Tổng số: {_danhSachSanPham.Count} sản phẩm";
        }
        #endregion

        #region Event Handlers
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
                _sanPhamHienTai = null;
                SetCheDo("THEM");
                txtMaSp.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSanPham.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần sửa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedSp = (SanPhamDTO)dgvSanPham.SelectedRows[0].DataBoundItem;
                if (selectedSp == null)
                {
                    MessageBox.Show("Không thể lấy thông tin sản phẩm", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetCheDo("SUA");
                LoadSanPhamToForm(selectedSp);
                txtMaSp.Focus();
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
                if (dgvSanPham.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần xóa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedSp = (SanPhamDTO)dgvSanPham.SelectedRows[0].DataBoundItem;
                if (selectedSp == null)
                {
                    MessageBox.Show("Không thể lấy thông tin sản phẩm", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm '{selectedSp.TenSp}'?", 
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (_sanPhamBLL.XoaSanPham(selectedSp.Id))
                    {
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachSanPham();
                        ClearForm();
                        UpdateTongSo();
                    }
                    else
                    {
                        MessageBox.Show("Xóa sản phẩm thất bại!", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtMaSp.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã sản phẩm", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSp.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenSp.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenSp.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDonViTinh.Text))
                {
                    MessageBox.Show("Vui lòng nhập đơn vị tính", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonViTinh.Focus();
                    return;
                }

                if (!decimal.TryParse(txtGiaNhap.Text, out decimal giaNhap) || giaNhap < 0)
                {
                    MessageBox.Show("Giá nhập phải là số dương", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGiaNhap.Focus();
                    return;
                }

                // Tạo đối tượng sản phẩm
                var sanPham = new SanPhamDTO
                {
                    MaSp = txtMaSp.Text.Trim(),
                    TenSp = txtTenSp.Text.Trim(),
                    DonViTinh = txtDonViTinh.Text.Trim(),
                    NhomSp = cboNhomSp.SelectedIndex > 0 ? cboNhomSp.SelectedItem.ToString() : null,
                    GiaNhap = giaNhap,
                    TrangThai = chkTrangThai.Checked
                };

                bool success = false;
                string message = "";

                if (_cheDoHienTai == "THEM")
                {
                    // Thêm mới
                    try
                    {
                        var newId = _sanPhamBLL.ThemSanPham(sanPham);
                        success = newId > 0;
                        message = success ? $"Thêm sản phẩm '{sanPham.TenSp}' thành công!" : "Thêm sản phẩm thất bại!";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi thêm sản phẩm: {ex.Message}", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (_cheDoHienTai == "SUA")
                {
                    // Cập nhật
                    try
                    {
                        sanPham.Id = _sanPhamHienTai.Id;
                        success = _sanPhamBLL.CapNhatSanPham(sanPham);
                        message = success ? $"Cập nhật sản phẩm '{sanPham.TenSp}' thành công!" : "Cập nhật sản phẩm thất bại!";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi cập nhật sản phẩm: {ex.Message}", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn chế độ Thêm hoặc Sửa trước khi lưu", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (success)
                {
                    MessageBox.Show(message, "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachSanPham();
                    ClearForm();
                    _sanPhamHienTai = null;
                    UpdateTongSo();
                    SetCheDo("XEM");
                }
                else
                {
                    MessageBox.Show(message, "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                if (_cheDoHienTai == "THEM")
                {
                    // Nếu đang ở chế độ thêm, clear form và về chế độ xem
                    ClearForm();
                    _sanPhamHienTai = null;
                    SetCheDo("XEM");
                }
                else if (_cheDoHienTai == "SUA")
                {
                    // Nếu đang ở chế độ sửa, load lại dữ liệu sản phẩm hiện tại
                    if (_sanPhamHienTai != null)
                    {
                        LoadSanPhamToForm(_sanPhamHienTai);
                    }
                    SetCheDo("XEM");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDanhSachSanPham();
                ClearForm();
                UpdateTongSo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi làm mới: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                var keyword = txtTimKiem.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    LoadDanhSachSanPham();
                }
                else
                {
                    _danhSachSanPham = _sanPhamBLL.TimKiemSanPham(keyword);
                    BindDataGridView();
                }
                UpdateTongSo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvSanPham.SelectedRows.Count > 0)
                {
                    var selectedSanPham = (SanPhamDTO)dgvSanPham.SelectedRows[0].DataBoundItem;
                    LoadSanPhamToForm(selectedSanPham);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chọn sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
            }
        }
        #endregion

    }
}

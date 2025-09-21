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
    /// Form quản lý kho
    /// </summary>
    public partial class frmKho : Form
    {
        private KhoBLL _khoBLL;
        private List<KhoDTO> _danhSachKho;
        private KhoDTO _khoHienTai;
        private string _cheDoHienTai = "XEM"; // XEM, THEM, SUA

        public frmKho()
        {
            InitializeComponent();
            _khoBLL = new KhoBLL();
            _danhSachKho = new List<KhoDTO>();
        }

        private void frmKho_Load(object sender, EventArgs e)
        {
            try
            {
                // Thiết lập form
                this.Text = "Quản lý kho";
                this.StartPosition = FormStartPosition.CenterScreen;

                // Load dữ liệu
                LoadDanhSachKho();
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
        private void LoadDanhSachKho()
        {
            try
            {
                _danhSachKho = _khoBLL.LayTatCaKho();
                BindDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách kho: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindDataGridView()
        {
            dgvKho.DataSource = null;
            dgvKho.DataSource = _danhSachKho;
            
            // Ẩn cột ID
            if (dgvKho.Columns["Id"] != null)
                dgvKho.Columns["Id"].Visible = false;

            // Đặt tên cột
            if (dgvKho.Columns["MaKho"] != null)
                dgvKho.Columns["MaKho"].HeaderText = "Mã kho";
            if (dgvKho.Columns["TenKho"] != null)
                dgvKho.Columns["TenKho"].HeaderText = "Tên kho";
            if (dgvKho.Columns["DiaChi"] != null)
                dgvKho.Columns["DiaChi"].HeaderText = "Địa chỉ";
            if (dgvKho.Columns["GhiChu"] != null)
                dgvKho.Columns["GhiChu"].HeaderText = "Ghi chú";
            if (dgvKho.Columns["TrangThai"] != null)
                dgvKho.Columns["TrangThai"].HeaderText = "Trạng thái";
        }
        #endregion

        #region Form Operations
        private void SetCheDo(string cheDo)
        {
            _cheDoHienTai = cheDo;
            
            // Enable/Disable controls dựa trên chế độ
            bool isEditMode = (cheDo == "THEM" || cheDo == "SUA");
            txtMaKho.Enabled = isEditMode;
            txtTenKho.Enabled = isEditMode;
            txtDiaChi.Enabled = isEditMode;
            chkTrangThai.Enabled = isEditMode;
            
            // Update button states
            btnThem.Enabled = (cheDo == "XEM");
            btnSua.Enabled = (cheDo == "XEM" && dgvKho.SelectedRows.Count > 0);
            btnXoa.Enabled = (cheDo == "XEM" && dgvKho.SelectedRows.Count > 0);
            btnLuu.Enabled = isEditMode;
            btnHuy.Enabled = isEditMode;
            
            // Update button text and colors
            switch (cheDo)
            {
                case "XEM":
                    btnLuu.Text = "Lưu";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý kho - Chế độ: Xem";
                    break;
                case "THEM":
                    btnLuu.Text = "Lưu (Thêm mới)";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý kho - Chế độ: Thêm mới";
                    break;
                case "SUA":
                    btnLuu.Text = "Lưu (Cập nhật)";
                    btnLuu.BackColor = Color.LightBlue;
                    this.Text = "Quản lý kho - Chế độ: Cập nhật";
                    break;
            }
        }

        private void ClearForm()
        {
            txtMaKho.Clear();
            txtTenKho.Clear();
            txtDiaChi.Clear();
            chkTrangThai.Checked = true;
            _khoHienTai = null;
        }

        private void LoadKhoToForm(KhoDTO kho)
        {
            if (kho == null) return;

            txtMaKho.Text = kho.MaKho;
            txtTenKho.Text = kho.TenKho;
            txtDiaChi.Text = kho.DiaChi ?? "";
            chkTrangThai.Checked = kho.TrangThai;
            _khoHienTai = kho;
            
            // Cập nhật trạng thái nút khi có kho được chọn
            if (_cheDoHienTai == "XEM")
            {
                SetCheDo("XEM");
            }
        }

        private void UpdateTongSo()
        {
            lblTongSo.Text = $"Tổng số: {_danhSachKho.Count} kho";
        }
        #endregion

        #region Event Handlers
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
                _khoHienTai = null;
                SetCheDo("THEM");
                txtMaKho.Focus();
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
                if (dgvKho.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn kho cần sửa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedKho = (KhoDTO)dgvKho.SelectedRows[0].DataBoundItem;
                if (selectedKho == null)
                {
                    MessageBox.Show("Không thể lấy thông tin kho", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetCheDo("SUA");
                txtMaKho.Focus();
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
                if (dgvKho.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn kho cần xóa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedKho = (KhoDTO)dgvKho.SelectedRows[0].DataBoundItem;
                if (selectedKho == null)
                {
                    MessageBox.Show("Không thể lấy thông tin kho", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa kho '{selectedKho.TenKho}'?", 
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (_khoBLL.XoaKho(selectedKho.Id))
                    {
                        MessageBox.Show("Xóa kho thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachKho();
                        ClearForm();
                        UpdateTongSo();
                    }
                    else
                    {
                        MessageBox.Show("Xóa kho thất bại!", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa kho: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtMaKho.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã kho", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaKho.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenKho.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên kho", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKho.Focus();
                    return;
                }

                // Tạo đối tượng kho
                var kho = new KhoDTO
                {
                    MaKho = txtMaKho.Text.Trim(),
                    TenKho = txtTenKho.Text.Trim(),
                    DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim(),
                    TrangThai = chkTrangThai.Checked
                };

                bool success = false;
                string message = "";

                if (_cheDoHienTai == "THEM")
                {
                    // Thêm mới
                    try
                    {
                        var newId = _khoBLL.ThemKho(kho);
                        success = newId > 0;
                        message = success ? $"Thêm kho '{kho.TenKho}' thành công!" : "Thêm kho thất bại!";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi thêm kho: {ex.Message}", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else if (_cheDoHienTai == "SUA")
                {
                    // Cập nhật
                    try
                    {
                        kho.Id = _khoHienTai.Id;
                        success = _khoBLL.CapNhatKho(kho);
                        message = success ? $"Cập nhật kho '{kho.TenKho}' thành công!" : "Cập nhật kho thất bại!";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi cập nhật kho: {ex.Message}", "Lỗi", 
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
                    LoadDanhSachKho();
                    ClearForm();
                    _khoHienTai = null;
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
                MessageBox.Show($"Lỗi lưu kho: {ex.Message}", "Lỗi", 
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
                    _khoHienTai = null;
                    SetCheDo("XEM");
                }
                else if (_cheDoHienTai == "SUA")
                {
                    // Nếu đang ở chế độ sửa, load lại dữ liệu kho hiện tại
                    if (_khoHienTai != null)
                    {
                        LoadKhoToForm(_khoHienTai);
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
                LoadDanhSachKho();
                ClearForm();
                UpdateTongSo();
                SetCheDo("XEM");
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
                    LoadDanhSachKho();
                }
                else
                {
                    _danhSachKho = _khoBLL.TimKiemKho(keyword);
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

        private void dgvKho_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvKho.SelectedRows.Count > 0)
                {
                    var selectedKho = (KhoDTO)dgvKho.SelectedRows[0].DataBoundItem;
                    LoadKhoToForm(selectedKho);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chọn kho: {ex.Message}", "Lỗi", 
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

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using helloworld.DTOs;
using helloworld.BLL;

namespace helloworld.Presentation
{
    /// <summary>
    /// Form quản lý nhà cung cấp
    /// Tầng Presentation - chỉ xử lý giao diện và gọi BLL
    /// </summary>
    public partial class frmNhaCungCap : Form
    {
        #region Fields
        private NhaCungCapBLL _nhaCungCapBLL;
        private List<NhaCungCapDTO> _danhSachNhaCungCap;
        private NhaCungCapDTO _nhaCungCapDangChon;
        private string _cheDoHienTai = "XEM"; // XEM, THEM, SUA
        private bool _dangThemMoi = false;
        #endregion

        #region Constructor
        public frmNhaCungCap()
        {
            InitializeComponent();
            _nhaCungCapBLL = new NhaCungCapBLL();
            _danhSachNhaCungCap = new List<NhaCungCapDTO>();
        }
        #endregion

        #region Form Events
        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            KhoiTaoForm();
            TaiDuLieu();
            SetCheDo("XEM");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SetCheDo("THEM");
            ClearForm();
            txtMaNcc.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhaCungCap.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedNcc = (NhaCungCapDTO)dgvNhaCungCap.SelectedRows[0].DataBoundItem;
                if (selectedNcc == null)
                {
                    MessageBox.Show("Không thể lấy thông tin nhà cung cấp", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetCheDo("SUA");
                LoadNhaCungCapToForm(selectedNcc);
                txtMaNcc.Focus();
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
                if (dgvNhaCungCap.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var selectedNcc = (NhaCungCapDTO)dgvNhaCungCap.SelectedRows[0].DataBoundItem;
                if (selectedNcc == null)
                {
                    MessageBox.Show("Không thể lấy thông tin nhà cung cấp", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhà cung cấp '{selectedNcc.TenNcc}'?", 
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int result = _nhaCungCapBLL.XoaNhaCungCap(selectedNcc.Id);
                    if (result > 0)
                    {
                        MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TaiDuLieu();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Xóa nhà cung cấp thất bại!", "Lỗi", 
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
                if (string.IsNullOrWhiteSpace(txtMaNcc.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã nhà cung cấp", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNcc.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenNcc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên nhà cung cấp", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenNcc.Focus();
                    return;
                }

                // Tạo đối tượng nhà cung cấp
                var ncc = new NhaCungCapDTO
                {
                    MaNcc = txtMaNcc.Text.Trim(),
                    TenNcc = txtTenNcc.Text.Trim(),
                    DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim(),
                    SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? null : txtSoDienThoai.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    TrangThai = chkTrangThai.Checked
                };

                int result = 0;
                string message = "";

                if (_cheDoHienTai == "THEM")
                {
                    result = _nhaCungCapBLL.ThemNhaCungCap(ncc);
                    message = result > 0 ? "Thêm nhà cung cấp thành công!" : "Thêm nhà cung cấp thất bại!";
                }
                else if (_cheDoHienTai == "SUA")
                {
                    ncc.Id = _nhaCungCapDangChon.Id;
                    result = _nhaCungCapBLL.CapNhatNhaCungCap(ncc);
                    message = result > 0 ? "Cập nhật nhà cung cấp thành công!" : "Cập nhật nhà cung cấp thất bại!";
                }

                if (result > 0)
                {
                    MessageBox.Show(message, "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDuLieu();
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

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemNhaCungCap();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void dgvNhaCungCap_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhaCungCap.SelectedRows.Count > 0)
                {
                    var selectedNcc = (NhaCungCapDTO)dgvNhaCungCap.SelectedRows[0].DataBoundItem;
                    LoadNhaCungCapToForm(selectedNcc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chọn nhà cung cấp: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                TimKiemNhaCungCap();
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
            txtMaNcc.Enabled = isEditMode;
            txtTenNcc.Enabled = isEditMode;
            txtDiaChi.Enabled = isEditMode;
            txtSoDienThoai.Enabled = isEditMode;
            txtEmail.Enabled = isEditMode;
            chkTrangThai.Enabled = isEditMode;
            
            // Update button states
            btnThem.Enabled = (cheDo == "XEM");
            btnSua.Enabled = (cheDo == "XEM" && dgvNhaCungCap.SelectedRows.Count > 0);
            btnXoa.Enabled = (cheDo == "XEM" && dgvNhaCungCap.SelectedRows.Count > 0);
            btnLuu.Enabled = isEditMode;
            btnHuy.Enabled = isEditMode;
            
            // Update button text and colors
            switch (cheDo)
            {
                case "XEM":
                    btnLuu.Text = "Lưu";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý nhà cung cấp - Chế độ: Xem";
                    break;
                case "THEM":
                    btnLuu.Text = "Lưu (Thêm mới)";
                    btnLuu.BackColor = Color.LightGreen;
                    this.Text = "Quản lý nhà cung cấp - Chế độ: Thêm mới";
                    break;
                case "SUA":
                    btnLuu.Text = "Lưu (Cập nhật)";
                    btnLuu.BackColor = Color.LightBlue;
                    this.Text = "Quản lý nhà cung cấp - Chế độ: Cập nhật";
                    break;
            }
        }

        /// <summary>
        /// Clear form
        /// </summary>
        private void ClearForm()
        {
            txtMaNcc.Clear();
            txtTenNcc.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            chkTrangThai.Checked = true;
            _nhaCungCapDangChon = null;
        }

        /// <summary>
        /// Load dữ liệu nhà cung cấp vào form
        /// </summary>
        /// <param name="ncc">Nhà cung cấp</param>
        private void LoadNhaCungCapToForm(NhaCungCapDTO ncc)
        {
            if (ncc == null) return;

            txtMaNcc.Text = ncc.MaNcc;
            txtTenNcc.Text = ncc.TenNcc;
            txtDiaChi.Text = ncc.DiaChi ?? "";
            txtSoDienThoai.Text = ncc.SoDienThoai ?? "";
            txtEmail.Text = ncc.Email ?? "";
            chkTrangThai.Checked = ncc.TrangThai;
            _nhaCungCapDangChon = ncc;
            
            // Cập nhật trạng thái nút khi có nhà cung cấp được chọn
            if (_cheDoHienTai == "XEM")
            {
                SetCheDo("XEM");
            }
        }

        /// <summary>
        /// Khởi tạo form
        /// </summary>
        private void KhoiTaoForm()
        {
            // Thiết lập DataGridView
            dgvNhaCungCap.AutoGenerateColumns = false;
            dgvNhaCungCap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaCungCap.MultiSelect = false;
            dgvNhaCungCap.ReadOnly = true;

            // Thiết lập các cột
            dgvNhaCungCap.Columns.Clear();
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Visible = false
            });
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaNcc",
                HeaderText = "Mã NCC",
                DataPropertyName = "MaNcc",
                Width = 100
            });
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenNcc",
                HeaderText = "Tên nhà cung cấp",
                DataPropertyName = "TenNcc",
                Width = 200
            });
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DiaChi",
                HeaderText = "Địa chỉ",
                DataPropertyName = "DiaChi",
                Width = 150
            });
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoDienThoai",
                HeaderText = "Số điện thoại",
                DataPropertyName = "SoDienThoai",
                Width = 120
            });
            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Email",
                HeaderText = "Email",
                DataPropertyName = "Email",
                Width = 150
            });
            dgvNhaCungCap.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "TrangThai",
                HeaderText = "Hoạt động",
                DataPropertyName = "TrangThai",
                Width = 80
            });

            // Thiết lập trạng thái ban đầu
            ThietLapTrangThaiForm(false);
        }

        /// <summary>
        /// Tải dữ liệu từ database
        /// </summary>
        private void TaiDuLieu()
        {
            try
            {
                _danhSachNhaCungCap = _nhaCungCapBLL.LayDanhSachNhaCungCap();
                dgvNhaCungCap.DataSource = _danhSachNhaCungCap;
                lblTongSo.Text = $"Tổng số: {_danhSachNhaCungCap.Count} nhà cung cấp";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Bắt đầu thêm mới
        /// </summary>
        private void BatDauThemMoi()
        {
            _dangThemMoi = true;
            _nhaCungCapDangChon = new NhaCungCapDTO();
            HienThiThongTinNhaCungCap(_nhaCungCapDangChon);
            ThietLapTrangThaiForm(true);
            txtMaNcc.Focus();
        }

        /// <summary>
        /// Bắt đầu sửa
        /// </summary>
        private void BatDauSua()
        {
            if (_nhaCungCapDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dangThemMoi = false;
            ThietLapTrangThaiForm(true);
            txtMaNcc.Focus();
        }

        /// <summary>
        /// Xóa nhà cung cấp
        /// </summary>
        private void XoaNhaCungCap()
        {
            if (_nhaCungCapDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhà cung cấp '{_nhaCungCapDangChon.TenNcc}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _nhaCungCapBLL.XoaNhaCungCap(_nhaCungCapDangChon.Id);
                    MessageBox.Show("Xóa nhà cung cấp thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDuLieu();
                    XoaThongTin();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xóa nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Lưu nhà cung cấp
        /// </summary>
        private void LuuNhaCungCap()
        {
            try
            {
                // Lấy thông tin từ form
                var nhaCungCap = LayThongTinTuForm();

                if (_dangThemMoi)
                {
                    _nhaCungCapBLL.ThemNhaCungCap(nhaCungCap);
                    MessageBox.Show("Thêm nhà cung cấp thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    nhaCungCap.Id = _nhaCungCapDangChon.Id;
                    _nhaCungCapBLL.CapNhatNhaCungCap(nhaCungCap);
                    MessageBox.Show("Cập nhật nhà cung cấp thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                TaiDuLieu();
                ThietLapTrangThaiForm(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu nhà cung cấp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hủy thao tác
        /// </summary>
        private void HuyThaoTac()
        {
            ThietLapTrangThaiForm(false);
            HienThiThongTinNhaCungCap(_nhaCungCapDangChon);
        }

        /// <summary>
        /// Tìm kiếm nhà cung cấp
        /// </summary>
        private void TimKiemNhaCungCap()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                var ketQua = _nhaCungCapBLL.TimKiemNhaCungCap(tuKhoa);
                dgvNhaCungCap.DataSource = ketQua;
                lblTongSo.Text = $"Tìm thấy: {ketQua.Count} nhà cung cấp";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hiển thị thông tin nhà cung cấp lên form
        /// </summary>
        /// <param name="nhaCungCap">Thông tin nhà cung cấp</param>
        private void HienThiThongTinNhaCungCap(NhaCungCapDTO nhaCungCap)
        {
            if (nhaCungCap == null)
            {
                XoaThongTin();
                return;
            }

            txtMaNcc.Text = nhaCungCap.MaNcc;
            txtTenNcc.Text = nhaCungCap.TenNcc;
            txtDiaChi.Text = nhaCungCap.DiaChi ?? "";
            txtSoDienThoai.Text = nhaCungCap.SoDienThoai ?? "";
            txtEmail.Text = nhaCungCap.Email ?? "";
            chkTrangThai.Checked = nhaCungCap.TrangThai;
        }

        /// <summary>
        /// Lấy thông tin từ form
        /// </summary>
        /// <returns>NhaCungCapDTO</returns>
        private NhaCungCapDTO LayThongTinTuForm()
        {
            return new NhaCungCapDTO
            {
                MaNcc = txtMaNcc.Text.Trim(),
                TenNcc = txtTenNcc.Text.Trim(),
                DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text) ? null : txtDiaChi.Text.Trim(),
                SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text) ? null : txtSoDienThoai.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                TrangThai = chkTrangThai.Checked
            };
        }

        /// <summary>
        /// Xóa thông tin trên form
        /// </summary>
        private void XoaThongTin()
        {
            txtMaNcc.Text = "";
            txtTenNcc.Text = "";
            txtDiaChi.Text = "";
            txtSoDienThoai.Text = "";
            txtEmail.Text = "";
            chkTrangThai.Checked = true;
        }

        /// <summary>
        /// Thiết lập trạng thái form
        /// </summary>
        /// <param name="dangChinhSua">True nếu đang chỉnh sửa</param>
        private void ThietLapTrangThaiForm(bool dangChinhSua)
        {
            // Enable/disable các control
            txtMaNcc.Enabled = dangChinhSua;
            txtTenNcc.Enabled = dangChinhSua;
            txtDiaChi.Enabled = dangChinhSua;
            txtSoDienThoai.Enabled = dangChinhSua;
            txtEmail.Enabled = dangChinhSua;
            chkTrangThai.Enabled = dangChinhSua;

            // Enable/disable các button
            btnThem.Enabled = !dangChinhSua;
            btnSua.Enabled = !dangChinhSua && _nhaCungCapDangChon != null;
            btnXoa.Enabled = !dangChinhSua && _nhaCungCapDangChon != null;
            btnLuu.Enabled = dangChinhSua;
            btnHuy.Enabled = dangChinhSua;
            btnTimKiem.Enabled = !dangChinhSua;
            btnLamMoi.Enabled = !dangChinhSua;

            // Enable/disable DataGridView
            dgvNhaCungCap.Enabled = !dangChinhSua;
        }
        #endregion

    }
}

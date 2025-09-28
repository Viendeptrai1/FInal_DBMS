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
    /// Form chọn sản phẩm nhanh
    /// </summary>
    public partial class frmChonSanPham : Form
    {
        private SanPhamBLL _sanPhamBLL;
        private List<SanPhamDTO> _danhSachSanPham;
        public SanPhamDTO SanPhamDuocChon { get; private set; }

        private readonly List<SanPhamDTO> _nguonSanPhamTuyChon;

        public frmChonSanPham()
        {
            InitializeComponent();
            _sanPhamBLL = new SanPhamBLL();
            _danhSachSanPham = new List<SanPhamDTO>();
            _nguonSanPhamTuyChon = null;
        }

        public frmChonSanPham(IEnumerable<SanPhamDTO> danhSachSanPham)
        {
            InitializeComponent();
            _sanPhamBLL = new SanPhamBLL();
            _danhSachSanPham = new List<SanPhamDTO>();
            _nguonSanPhamTuyChon = danhSachSanPham?.ToList() ?? new List<SanPhamDTO>();
        }

        private void frmChonSanPham_Load(object sender, EventArgs e)
        {
            LoadDanhSachSanPham();
        }

        private void LoadDanhSachSanPham()
        {
            try
            {
                if (_nguonSanPhamTuyChon != null)
                {
                    _danhSachSanPham = _nguonSanPhamTuyChon;
                }
                else
                {
                    _danhSachSanPham = _sanPhamBLL.LayTatCaSanPham();
                }
                dgvSanPham.DataSource = _danhSachSanPham;
                
                // Format columns
                if (dgvSanPham.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết
                    if (dgvSanPham.Columns.Contains("Id"))
                        dgvSanPham.Columns["Id"].Visible = false;
                    if (dgvSanPham.Columns.Contains("NhaCungCapId"))
                        dgvSanPham.Columns["NhaCungCapId"].Visible = false;
                    if (dgvSanPham.Columns.Contains("IsDeleted"))
                        dgvSanPham.Columns["IsDeleted"].Visible = false;
                    
                    // Đặt header text
                    if (dgvSanPham.Columns.Contains("MaSp"))
                        dgvSanPham.Columns["MaSp"].HeaderText = "Mã SP";
                    if (dgvSanPham.Columns.Contains("TenSp"))
                        dgvSanPham.Columns["TenSp"].HeaderText = "Tên Sản Phẩm";
                    if (dgvSanPham.Columns.Contains("DonViTinh"))
                        dgvSanPham.Columns["DonViTinh"].HeaderText = "Đơn Vị";
                    if (dgvSanPham.Columns.Contains("GiaNhap"))
                        dgvSanPham.Columns["GiaNhap"].HeaderText = "Đơn Giá";
                    if (dgvSanPham.Columns.Contains("NhomSp"))
                        dgvSanPham.Columns["NhomSp"].HeaderText = "Nhóm SP";
                    if (dgvSanPham.Columns.Contains("GhiChu"))
                        dgvSanPham.Columns["GhiChu"].HeaderText = "Ghi Chú";
                    
                    // Format dữ liệu
                    if (dgvSanPham.Columns.Contains("GiaNhap"))
                        dgvSanPham.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
                    
                    // Đặt width cho các cột
                    if (dgvSanPham.Columns.Contains("MaSp"))
                        dgvSanPham.Columns["MaSp"].Width = 80;
                    if (dgvSanPham.Columns.Contains("TenSp"))
                        dgvSanPham.Columns["TenSp"].Width = 200;
                    if (dgvSanPham.Columns.Contains("DonViTinh"))
                        dgvSanPham.Columns["DonViTinh"].Width = 80;
                    if (dgvSanPham.Columns.Contains("GiaNhap"))
                        dgvSanPham.Columns["GiaNhap"].Width = 100;
                    if (dgvSanPham.Columns.Contains("NhomSp"))
                        dgvSanPham.Columns["NhomSp"].Width = 100;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.SelectedRows.Count > 0)
            {
                SanPhamDuocChon = (SanPhamDTO)dgvSanPham.SelectedRows[0].DataBoundItem;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.ToLower();
                if (string.IsNullOrWhiteSpace(tuKhoa))
                {
                    dgvSanPham.DataSource = _danhSachSanPham;
                }
                else
                {
                    var ketQua = _danhSachSanPham.Where(sp => 
                        sp.TenSp.ToLower().Contains(tuKhoa) ||
                        sp.MaSp.ToLower().Contains(tuKhoa) ||
                        sp.NhomSp.ToLower().Contains(tuKhoa)
                    ).ToList();
                    dgvSanPham.DataSource = ketQua;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSanPham_DoubleClick(object sender, EventArgs e)
        {
            btnChon_Click(sender, e);
        }

        private void dgvSanPham_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnChon_Click(sender, e);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _sanPhamBLL?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

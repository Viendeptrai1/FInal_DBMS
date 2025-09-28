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
    /// Form báo cáo tồn kho chi tiết
    /// </summary>
    public partial class frmBaoCaoTonKho : Form
    {
        private BaoCaoBLL _baoCaoBLL;
        private KhoBLL _khoBLL;
        private List<BaoCaoTonKhoDTO> _danhSachTonKho;

        public frmBaoCaoTonKho()
        {
            InitializeComponent();
            _baoCaoBLL = new BaoCaoBLL();
            _khoBLL = new KhoBLL();
        }

        private void frmBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            LoadKho();
            LoadBaoCaoTonKho();
        }

        private void LoadKho()
        {
            try
            {
                var danhSachKho = _khoBLL.LayTatCaKho();
                
                // Thêm "Tất cả kho" vào đầu danh sách
                var danhSachHienThi = new List<object>
                {
                    new { Id = (int?)null, TenKho = "Tất cả kho" }
                };
                
                danhSachHienThi.AddRange(danhSachKho.Select(k => new { Id = (int?)k.Id, TenKho = k.TenKho }));
                
                cboKho.DataSource = danhSachHienThi;
                cboKho.DisplayMember = "TenKho";
                cboKho.ValueMember = "Id";
                cboKho.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBaoCaoTonKho()
        {
            try
            {
                int? khoId = null;
                if (cboKho.SelectedValue != null && cboKho.SelectedValue != DBNull.Value)
                {
                    khoId = (int?)cboKho.SelectedValue;
                }

                // Kiểm tra checkbox để quyết định dùng method nào
                if (chkChiCoHang.Checked)
                {
                    _danhSachTonKho = _baoCaoBLL.LayBaoCaoTonKhoCoHang(khoId);
                }
                else
                {
                    _danhSachTonKho = _baoCaoBLL.LayBaoCaoTonKho(khoId);
                }
                
                HienThiBaoCaoTonKho();
            }
            catch (Exception ex)
            {
                // Chỉ hiển thị lỗi nếu không có dữ liệu nào
                if (_danhSachTonKho == null || _danhSachTonKho.Count == 0)
                {
                    MessageBox.Show($"Lỗi tải báo cáo tồn kho: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Có một số dữ liệu, chỉ log lỗi và tiếp tục hiển thị
                    System.Diagnostics.Debug.WriteLine($"Lỗi một phần khi tải báo cáo tồn kho: {ex.Message}");
                    HienThiBaoCaoTonKho();
                }
            }
        }

        private void HienThiBaoCaoTonKho()
        {
            if (_danhSachTonKho == null) return;

            dgvTonKho.DataSource = _danhSachTonKho;
            FormatDataGridView();

            // Tính tổng
            decimal tongGiaTri = _danhSachTonKho.Sum(x => x.GiaTriTonKho);
            int tongSoLuong = _danhSachTonKho.Sum(x => x.SoLuongTon);
            int soSanPham = _danhSachTonKho.Count(x => x.SoLuongTon > 0);

            lblTongGiaTri.Text = $"Tổng giá trị: {tongGiaTri:N0} VNĐ";
            lblTongSoLuong.Text = $"Tổng số lượng: {tongSoLuong:N0}";
            lblSoSanPham.Text = $"Số sản phẩm: {soSanPham:N0}";
        }

        private void FormatDataGridView()
        {
            if (dgvTonKho.Columns.Count == 0) return;

            // Ẩn cột ID
            if (dgvTonKho.Columns.Contains("SanPhamId"))
                dgvTonKho.Columns["SanPhamId"].Visible = false;
            if (dgvTonKho.Columns.Contains("KhoId"))
                dgvTonKho.Columns["KhoId"].Visible = false;

            // Định dạng cột
            if (dgvTonKho.Columns.Contains("SoLuongTon"))
            {
                dgvTonKho.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvTonKho.Columns["SoLuongTon"].DefaultCellStyle.Format = "N0";
            }

            if (dgvTonKho.Columns.Contains("GiaNhap"))
            {
                dgvTonKho.Columns["GiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvTonKho.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
            }

            if (dgvTonKho.Columns.Contains("GiaTriTonKho"))
            {
                dgvTonKho.Columns["GiaTriTonKho"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvTonKho.Columns["GiaTriTonKho"].DefaultCellStyle.Format = "N0";
            }

            if (dgvTonKho.Columns.Contains("NgayCapNhat"))
            {
                dgvTonKho.Columns["NgayCapNhat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            // Đặt tên cột
            dgvTonKho.Columns["MaSp"].HeaderText = "Mã SP";
            dgvTonKho.Columns["TenSp"].HeaderText = "Tên sản phẩm";
            dgvTonKho.Columns["NhomSp"].HeaderText = "Nhóm SP";
            dgvTonKho.Columns["DonViTinh"].HeaderText = "Đơn vị";
            dgvTonKho.Columns["TenKho"].HeaderText = "Kho";
            dgvTonKho.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
            dgvTonKho.Columns["GiaNhap"].HeaderText = "Giá nhập";
            dgvTonKho.Columns["GiaTriTonKho"].HeaderText = "Giá trị tồn kho";
            dgvTonKho.Columns["NgayCapNhat"].HeaderText = "Ngày cập nhật";

            // Tự động điều chỉnh độ rộng cột
            dgvTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBaoCaoTonKho();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadBaoCaoTonKho();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng xuất Excel đang được phát triển...", "Thông báo", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng in báo cáo đang được phát triển...", "Thông báo", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSapHetHang_Click(object sender, EventArgs e)
        {
            try
            {
                int ngưỡng = 10;
                if (int.TryParse(txtNgưỡng.Text, out int ngưỡngInput))
                {
                    ngưỡng = ngưỡngInput;
                }

                var danhSachSapHetHang = _baoCaoBLL.LayBaoCaoTonKhoSapHetHang(ngưỡng);
                dgvTonKho.DataSource = danhSachSapHetHang;
                FormatDataGridView();

                MessageBox.Show($"Hiển thị {danhSachSapHetHang.Count} sản phẩm sắp hết hàng (dưới {ngưỡng} sản phẩm)", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lọc sản phẩm sắp hết hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHetHang_Click(object sender, EventArgs e)
        {
            try
            {
                var danhSachHetHang = _baoCaoBLL.LayBaoCaoTonKhoHetHang();
                dgvTonKho.DataSource = danhSachHetHang;
                FormatDataGridView();

                MessageBox.Show($"Hiển thị {danhSachHetHang.Count} sản phẩm hết hàng", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lọc sản phẩm hết hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            LoadBaoCaoTonKho();
        }

        private void chkChiCoHang_CheckedChanged(object sender, EventArgs e)
        {
            LoadBaoCaoTonKho();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _baoCaoBLL?.Dispose();
                _khoBLL?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

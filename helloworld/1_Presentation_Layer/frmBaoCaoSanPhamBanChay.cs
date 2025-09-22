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
    /// Form báo cáo sản phẩm bán chạy
    /// </summary>
    public partial class frmBaoCaoSanPhamBanChay : Form
    {
        private BaoCaoBLL _baoCaoBLL;
        private List<BaoCaoSanPhamBanChayDTO> _danhSachSanPhamBanChay;

        public frmBaoCaoSanPhamBanChay()
        {
            InitializeComponent();
            _baoCaoBLL = new BaoCaoBLL();
        }

        private void frmBaoCaoSanPhamBanChay_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            
            // Mặc định top 10
            txtTop.Text = "10";
            
            LoadBaoCaoSanPhamBanChay();
        }

        private void LoadBaoCaoSanPhamBanChay()
        {
            try
            {
                var tuNgay = dtpTuNgay.Value.Date;
                var denNgay = dtpDenNgay.Value.Date;
                int top = 10;
                
                if (int.TryParse(txtTop.Text, out int topInput) && topInput > 0)
                {
                    top = topInput;
                }

                _danhSachSanPhamBanChay = _baoCaoBLL.LayBaoCaoSanPhamBanChay(tuNgay, denNgay, top);
                HienThiBaoCaoSanPhamBanChay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải báo cáo sản phẩm bán chạy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiBaoCaoSanPhamBanChay()
        {
            if (_danhSachSanPhamBanChay == null) return;

            dgvSanPhamBanChay.DataSource = _danhSachSanPhamBanChay;
            FormatDataGridView();

            // Tính tổng
            decimal tongDoanhThu = _danhSachSanPhamBanChay.Sum(x => x.DoanhThu);
            int tongSoLuongBan = _danhSachSanPhamBanChay.Sum(x => x.SoLuongBan);
            int tongDonHang = _danhSachSanPhamBanChay.Sum(x => x.SoDonHang);

            lblTongDoanhThu.Text = $"Tổng doanh thu: {tongDoanhThu:N0} VNĐ";
            lblTongSoLuongBan.Text = $"Tổng số lượng bán: {tongSoLuongBan:N0}";
            lblTongDonHang.Text = $"Tổng đơn hàng: {tongDonHang:N0}";

            // Tính trung bình
            if (_danhSachSanPhamBanChay.Count > 0)
            {
                decimal trungBinhDonHang = tongDoanhThu / _danhSachSanPhamBanChay.Count;
                lblTrungBinhDonHang.Text = $"Trung bình/SP: {trungBinhDonHang:N0} VNĐ";
            }
        }

        private void FormatDataGridView()
        {
            if (dgvSanPhamBanChay.Columns.Count == 0) return;

            // Ẩn cột ID
            if (dgvSanPhamBanChay.Columns.Contains("SanPhamId"))
                dgvSanPhamBanChay.Columns["SanPhamId"].Visible = false;

            // Định dạng cột
            if (dgvSanPhamBanChay.Columns.Contains("SoLuongBan"))
            {
                dgvSanPhamBanChay.Columns["SoLuongBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSanPhamBanChay.Columns["SoLuongBan"].DefaultCellStyle.Format = "N0";
            }

            if (dgvSanPhamBanChay.Columns.Contains("DoanhThu"))
            {
                dgvSanPhamBanChay.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSanPhamBanChay.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            }

            if (dgvSanPhamBanChay.Columns.Contains("SoDonHang"))
            {
                dgvSanPhamBanChay.Columns["SoDonHang"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSanPhamBanChay.Columns["SoDonHang"].DefaultCellStyle.Format = "N0";
            }

            if (dgvSanPhamBanChay.Columns.Contains("TyLeBan"))
            {
                dgvSanPhamBanChay.Columns["TyLeBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSanPhamBanChay.Columns["TyLeBan"].DefaultCellStyle.Format = "N2";
            }

            // Đặt tên cột
            dgvSanPhamBanChay.Columns["MaSp"].HeaderText = "Mã SP";
            dgvSanPhamBanChay.Columns["TenSp"].HeaderText = "Tên sản phẩm";
            dgvSanPhamBanChay.Columns["NhomSp"].HeaderText = "Nhóm SP";
            dgvSanPhamBanChay.Columns["SoLuongBan"].HeaderText = "Số lượng bán";
            dgvSanPhamBanChay.Columns["DoanhThu"].HeaderText = "Doanh thu";
            dgvSanPhamBanChay.Columns["SoDonHang"].HeaderText = "Số đơn hàng";
            dgvSanPhamBanChay.Columns["TyLeBan"].HeaderText = "Tỷ lệ bán (%)";

            // Tự động điều chỉnh độ rộng cột
            dgvSanPhamBanChay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadBaoCaoSanPhamBanChay();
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

        private void btnThangNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnThangTruoc_Click(object sender, EventArgs e)
        {
            var thangTruoc = DateTime.Now.AddMonths(-1);
            dtpTuNgay.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, 1);
            dtpDenNgay.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, DateTime.DaysInMonth(thangTruoc.Year, thangTruoc.Month));
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnNamNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnNamTruoc_Click(object sender, EventArgs e)
        {
            var namTruoc = DateTime.Now.Year - 1;
            dtpTuNgay.Value = new DateTime(namTruoc, 1, 1);
            dtpDenNgay.Value = new DateTime(namTruoc, 12, 31);
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnTop5_Click(object sender, EventArgs e)
        {
            txtTop.Text = "5";
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnTop10_Click(object sender, EventArgs e)
        {
            txtTop.Text = "10";
            LoadBaoCaoSanPhamBanChay();
        }

        private void btnTop20_Click(object sender, EventArgs e)
        {
            txtTop.Text = "20";
            LoadBaoCaoSanPhamBanChay();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _baoCaoBLL?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

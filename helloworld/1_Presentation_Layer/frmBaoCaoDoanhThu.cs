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
    /// Form báo cáo doanh thu chi tiết
    /// </summary>
    public partial class frmBaoCaoDoanhThu : Form
    {
        private BaoCaoBLL _baoCaoBLL;
        private List<BaoCaoDoanhThuDTO> _danhSachDoanhThu;

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            _baoCaoBLL = new BaoCaoBLL();
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            
            LoadBaoCaoDoanhThu();
        }

        private void LoadBaoCaoDoanhThu()
        {
            try
            {
                var tuNgay = dtpTuNgay.Value.Date;
                var denNgay = dtpDenNgay.Value.Date;

                _danhSachDoanhThu = _baoCaoBLL.LayBaoCaoDoanhThu(tuNgay, denNgay);
                HienThiBaoCaoDoanhThu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải báo cáo doanh thu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiBaoCaoDoanhThu()
        {
            if (_danhSachDoanhThu == null) return;

            dgvDoanhThu.DataSource = _danhSachDoanhThu;
            FormatDataGridView();

            // Tính tổng
            decimal tongDoanhThu = _danhSachDoanhThu.Sum(x => x.DoanhThu);
            decimal tongGiaTri = _danhSachDoanhThu.Sum(x => x.TongGiaTri);
            int tongDonHang = _danhSachDoanhThu.Sum(x => x.SoDonHang);
            int tongSanPham = _danhSachDoanhThu.Sum(x => x.SoSanPham);

            lblTongDoanhThu.Text = $"Tổng doanh thu: {tongDoanhThu:N0} VNĐ";
            lblTongGiaTri.Text = $"Tổng giá trị: {tongGiaTri:N0} VNĐ";
            lblTongDonHang.Text = $"Tổng đơn hàng: {tongDonHang:N0}";
            lblTongSanPham.Text = $"Tổng sản phẩm: {tongSanPham:N0}";

            // Tính trung bình
            if (_danhSachDoanhThu.Count > 0)
            {
                decimal trungBinhDonHang = tongDoanhThu / _danhSachDoanhThu.Count;
                lblTrungBinhDonHang.Text = $"Trung bình/ngày: {trungBinhDonHang:N0} VNĐ";
            }
        }

        private void FormatDataGridView()
        {
            if (dgvDoanhThu.Columns.Count == 0) return;

            // Định dạng cột
            if (dgvDoanhThu.Columns.Contains("Ngay"))
            {
                dgvDoanhThu.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (dgvDoanhThu.Columns.Contains("SoDonHang"))
            {
                dgvDoanhThu.Columns["SoDonHang"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["SoDonHang"].DefaultCellStyle.Format = "N0";
            }

            if (dgvDoanhThu.Columns.Contains("TongGiaTri"))
            {
                dgvDoanhThu.Columns["TongGiaTri"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["TongGiaTri"].DefaultCellStyle.Format = "N0";
            }

            if (dgvDoanhThu.Columns.Contains("DoanhThu"))
            {
                dgvDoanhThu.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            }

            if (dgvDoanhThu.Columns.Contains("SoSanPham"))
            {
                dgvDoanhThu.Columns["SoSanPham"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDoanhThu.Columns["SoSanPham"].DefaultCellStyle.Format = "N0";
            }

            // Đặt tên cột
            dgvDoanhThu.Columns["Ngay"].HeaderText = "Ngày";
            dgvDoanhThu.Columns["SoDonHang"].HeaderText = "Số đơn hàng";
            dgvDoanhThu.Columns["TongGiaTri"].HeaderText = "Tổng giá trị";
            dgvDoanhThu.Columns["DoanhThu"].HeaderText = "Doanh thu";
            dgvDoanhThu.Columns["SoSanPham"].HeaderText = "Số sản phẩm";

            // Tự động điều chỉnh độ rộng cột
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadBaoCaoDoanhThu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadBaoCaoDoanhThu();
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
            LoadBaoCaoDoanhThu();
        }

        private void btnThangTruoc_Click(object sender, EventArgs e)
        {
            var thangTruoc = DateTime.Now.AddMonths(-1);
            dtpTuNgay.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, 1);
            dtpDenNgay.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, DateTime.DaysInMonth(thangTruoc.Year, thangTruoc.Month));
            LoadBaoCaoDoanhThu();
        }

        private void btnNamNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadBaoCaoDoanhThu();
        }

        private void btnNamTruoc_Click(object sender, EventArgs e)
        {
            var namTruoc = DateTime.Now.Year - 1;
            dtpTuNgay.Value = new DateTime(namTruoc, 1, 1);
            dtpDenNgay.Value = new DateTime(namTruoc, 12, 31);
            LoadBaoCaoDoanhThu();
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

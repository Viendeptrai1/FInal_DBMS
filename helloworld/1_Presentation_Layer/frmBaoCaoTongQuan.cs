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
    /// Form báo cáo tổng quan
    /// </summary>
    public partial class frmBaoCaoTongQuan : Form
    {
        private BaoCaoBLL _baoCaoBLL;
        private ThongKeTongQuanDTO _thongKeTongQuan;

        public frmBaoCaoTongQuan()
        {
            InitializeComponent();
            _baoCaoBLL = new BaoCaoBLL();
        }

        private void frmBaoCaoTongQuan_Load(object sender, EventArgs e)
        {
            LoadThongKeTongQuan();
        }

        private void LoadThongKeTongQuan()
        {
            try
            {
                _thongKeTongQuan = _baoCaoBLL.LayThongKeTongQuan();
                HienThiThongKeTongQuan();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải thống kê tổng quan: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiThongKeTongQuan()
        {
            if (_thongKeTongQuan == null) return;

            // Hiển thị thông tin tổng quan
            lblTongSoSanPham.Text = _thongKeTongQuan.TongSoSanPham.ToString("N0");
            lblTongSoKho.Text = _thongKeTongQuan.TongSoKho.ToString("N0");
            lblTongSoNhaCungCap.Text = _thongKeTongQuan.TongSoNhaCungCap.ToString("N0");
            lblTongSoDonHang.Text = _thongKeTongQuan.TongSoDonHang.ToString("N0");
            lblTongSoPhieuNhap.Text = _thongKeTongQuan.TongSoPhieuNhap.ToString("N0");
            lblTongGiaTriTonKho.Text = _thongKeTongQuan.TongGiaTriTonKho.ToString("N0") + " VNĐ";
            lblTongDoanhThu.Text = _thongKeTongQuan.TongDoanhThu.ToString("N0") + " VNĐ";

            // Hiển thị trạng thái đơn hàng
            lblSoDonHangChuaDuyet.Text = _thongKeTongQuan.SoDonHangChuaDuyet.ToString("N0");
            lblSoDonHangDaDuyet.Text = _thongKeTongQuan.SoDonHangDaDuyet.ToString("N0");
            lblSoDonHangHuy.Text = _thongKeTongQuan.SoDonHangHuy.ToString("N0");

            // Tính tỷ lệ
            int tongDonHang = _thongKeTongQuan.SoDonHangChuaDuyet + _thongKeTongQuan.SoDonHangDaDuyet + _thongKeTongQuan.SoDonHangHuy;
            if (tongDonHang > 0)
            {
                decimal tyLeChuaDuyet = (decimal)_thongKeTongQuan.SoDonHangChuaDuyet / tongDonHang * 100;
                decimal tyLeDaDuyet = (decimal)_thongKeTongQuan.SoDonHangDaDuyet / tongDonHang * 100;
                decimal tyLeHuy = (decimal)_thongKeTongQuan.SoDonHangHuy / tongDonHang * 100;

                lblTyLeChuaDuyet.Text = tyLeChuaDuyet.ToString("F1") + "%";
                lblTyLeDaDuyet.Text = tyLeDaDuyet.ToString("F1") + "%";
                lblTyLeHuy.Text = tyLeHuy.ToString("F1") + "%";
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadThongKeTongQuan();
        }

        private void btnBaoCaoTonKho_Click(object sender, EventArgs e)
        {
            var frm = new frmBaoCaoTonKho();
            frm.ShowDialog();
        }

        private void btnBaoCaoDoanhThu_Click(object sender, EventArgs e)
        {
            var frm = new frmBaoCaoDoanhThu();
            frm.ShowDialog();
        }

        private void btnBaoCaoSanPhamBanChay_Click(object sender, EventArgs e)
        {
            var frm = new frmBaoCaoSanPhamBanChay();
            frm.ShowDialog();
        }

        private void btnBaoCaoDonHang_Click(object sender, EventArgs e)
        {
            var frm = new frmBaoCaoDonHang();
            frm.ShowDialog();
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

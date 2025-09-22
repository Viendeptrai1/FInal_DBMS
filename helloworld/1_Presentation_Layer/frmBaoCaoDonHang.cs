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
    /// Form báo cáo đơn hàng chi tiết
    /// </summary>
    public partial class frmBaoCaoDonHang : Form
    {
        private BaoCaoBLL _baoCaoBLL;
        private List<BaoCaoDonHangDTO> _danhSachDonHang;

        public frmBaoCaoDonHang()
        {
            InitializeComponent();
            _baoCaoBLL = new BaoCaoBLL();
        }

        private void frmBaoCaoDonHang_Load(object sender, EventArgs e)
        {
            // Mặc định là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            
            LoadTrangThai();
            LoadBaoCaoDonHang();
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add("Chưa duyệt");
            cboTrangThai.Items.Add("Đã duyệt");
            cboTrangThai.Items.Add("Hủy");
            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadBaoCaoDonHang()
        {
            try
            {
                var tuNgay = dtpTuNgay.Value.Date;
                var denNgay = dtpDenNgay.Value.Date;
                string trangThai = null;

                if (cboTrangThai.SelectedIndex > 0)
                {
                    switch (cboTrangThai.SelectedIndex)
                    {
                        case 1: trangThai = "CHUA_DUYET"; break;
                        case 2: trangThai = "DA_DUYET"; break;
                        case 3: trangThai = "HUY"; break;
                    }
                }

                _danhSachDonHang = _baoCaoBLL.LayBaoCaoDonHang(tuNgay, denNgay, trangThai);
                HienThiBaoCaoDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải báo cáo đơn hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiBaoCaoDonHang()
        {
            if (_danhSachDonHang == null) return;

            dgvDonHang.DataSource = _danhSachDonHang;
            FormatDataGridView();

            // Tính tổng
            decimal tongTien = _danhSachDonHang.Sum(x => x.TongTien);
            int tongDonHang = _danhSachDonHang.Count;
            int tongSanPham = _danhSachDonHang.Sum(x => x.SoSanPham);

            // Thống kê theo trạng thái
            int soChuaDuyet = _danhSachDonHang.Count(x => x.TrangThai == "CHUA_DUYET");
            int soDaDuyet = _danhSachDonHang.Count(x => x.TrangThai == "DA_DUYET");
            int soHuy = _danhSachDonHang.Count(x => x.TrangThai == "HUY");

            lblTongTien.Text = $"Tổng tiền: {tongTien:N0} VNĐ";
            lblTongDonHang.Text = $"Tổng đơn hàng: {tongDonHang:N0}";
            lblTongSanPham.Text = $"Tổng sản phẩm: {tongSanPham:N0}";
            lblSoChuaDuyet.Text = $"Chưa duyệt: {soChuaDuyet:N0}";
            lblSoDaDuyet.Text = $"Đã duyệt: {soDaDuyet:N0}";
            lblSoHuy.Text = $"Hủy: {soHuy:N0}";

            // Tính trung bình
            if (tongDonHang > 0)
            {
                decimal trungBinhDonHang = tongTien / tongDonHang;
                lblTrungBinhDonHang.Text = $"Trung bình/đơn: {trungBinhDonHang:N0} VNĐ";
            }
        }

        private void FormatDataGridView()
        {
            if (dgvDonHang.Columns.Count == 0) return;

            // Ẩn cột ID
            if (dgvDonHang.Columns.Contains("DonHangId"))
                dgvDonHang.Columns["DonHangId"].Visible = false;

            // Định dạng cột
            if (dgvDonHang.Columns.Contains("NgayDat"))
            {
                dgvDonHang.Columns["NgayDat"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (dgvDonHang.Columns.Contains("TongTien"))
            {
                dgvDonHang.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDonHang.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }

            if (dgvDonHang.Columns.Contains("SoSanPham"))
            {
                dgvDonHang.Columns["SoSanPham"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDonHang.Columns["SoSanPham"].DefaultCellStyle.Format = "N0";
            }

            // Đặt tên cột
            dgvDonHang.Columns["MaDonHang"].HeaderText = "Mã đơn hàng";
            dgvDonHang.Columns["TenNhaCungCap"].HeaderText = "Nhà cung cấp";
            dgvDonHang.Columns["NgayDat"].HeaderText = "Ngày đặt";
            dgvDonHang.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvDonHang.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvDonHang.Columns["SoSanPham"].HeaderText = "Số sản phẩm";
            dgvDonHang.Columns["GhiChu"].HeaderText = "Ghi chú";

            // Tự động điều chỉnh độ rộng cột
            dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            LoadBaoCaoDonHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadBaoCaoDonHang();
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
            LoadBaoCaoDonHang();
        }

        private void btnThangTruoc_Click(object sender, EventArgs e)
        {
            var thangTruoc = DateTime.Now.AddMonths(-1);
            dtpTuNgay.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, 1);
            dtpDenNgay.Value = new DateTime(thangTruoc.Year, thangTruoc.Month, DateTime.DaysInMonth(thangTruoc.Year, thangTruoc.Month));
            LoadBaoCaoDonHang();
        }

        private void btnNamNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Now;
            LoadBaoCaoDonHang();
        }

        private void btnNamTruoc_Click(object sender, EventArgs e)
        {
            var namTruoc = DateTime.Now.Year - 1;
            dtpTuNgay.Value = new DateTime(namTruoc, 1, 1);
            dtpDenNgay.Value = new DateTime(namTruoc, 12, 31);
            LoadBaoCaoDonHang();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBaoCaoDonHang();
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

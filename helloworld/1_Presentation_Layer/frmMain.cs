using System;
using System.Drawing;
using System.Windows.Forms;
using helloworld.Presentation;

namespace helloworld.Presentation
{
    /// <summary>
    /// Form chính - Menu điều hướng hệ thống
    /// </summary>
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            try
            {
                var isQuanLy = AppSession.IsInRole("QUAN_LY");
                var isNhanVien = AppSession.IsInRole("NHAN_VIEN");

                // Mặc định: ẩn bớt các tính năng quản trị nếu không phải quản lý
                // Ví dụ: các nút duyệt/hủy đơn, quản lý danh mục
                if (!isQuanLy)
                {
                    // Tùy vào control thực tế, ví dụ:
                    if (btnNhaCungCap != null) btnNhaCungCap.Enabled = isQuanLy; // chỉ quản lý mới sửa danh mục
                    if (btnSanPham != null) btnSanPham.Enabled = isQuanLy;
                    // Nhân viên vẫn có thể tạo đơn đặt hàng, phiếu nhập, xem báo cáo cơ bản
                }
            }
            catch { }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Thiết lập form
            this.Text = "Hệ thống quản lý nhập hàng - Quản lý nhà cung cấp";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Hiển thị thông tin hệ thống
            lblWelcome.Text = "Chào mừng đến với hệ thống quản lý nhập hàng!";
            lblVersion.Text = "Phiên bản 1.0 - Phát triển bởi ADO.NET & WinForms";
        }

        #region Menu Click Events
        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            try
            {
                var frmNCC = new frmNhaCungCap();
                frmNCC.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form nhà cung cấp: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                var frmSP = new frmSanPham();
                frmSP.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form sản phẩm: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKho_Click(object sender, EventArgs e)
        {
            try
            {
                var frmKho = new frmKho();
                frmKho.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form kho: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDonDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                var frmDonDatHang = new frmDonDatHangSimple();
                frmDonDatHang.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form đơn đặt hàng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                var frmPN = new frmPhieuNhap();
                frmPN.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form phiếu nhập: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                var frmBaoCaoTongQuan = new frmBaoCaoTongQuan();
                frmBaoCaoTongQuan.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi mở form báo cáo: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát khỏi hệ thống?", "Xác nhận", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        #endregion

        #region Hover Effects
        private void btnNhaCungCap_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightBlue;
        }

        private void btnNhaCungCap_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }

        private void btnSanPham_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightGreen;
        }

        private void btnSanPham_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }

        private void btnKho_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightYellow;
        }

        private void btnKho_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }

        private void btnDonDatHang_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightPink;
        }

        private void btnDonDatHang_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }

        private void btnPhieuNhap_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightCoral;
        }

        private void btnPhieuNhap_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }

        private void btnBaoCao_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightGray;
        }

        private void btnBaoCao_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }

        private void btnThoat_MouseEnter(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.LightCoral;
        }

        private void btnThoat_MouseLeave(object sender, EventArgs e)
        {
            ((Button)sender).BackColor = Color.White;
        }
        #endregion
    }
}

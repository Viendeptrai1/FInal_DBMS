using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using helloworld.DAL;

namespace helloworld
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder();
                // Lấy base từ App.config
                using (var tmp = new DatabaseHelper())
                {
                    var baseConn = tmp.GetServerInfo();
                }
                // Dùng connection gốc để lấy Data Source và Database
                var baseCs = System.Configuration.ConfigurationManager.ConnectionStrings["helloworld.Properties.Settings.QuanLyNhapHangConnectionString"].ConnectionString;
                var baseBuilder = new SqlConnectionStringBuilder(baseCs);

                builder.DataSource = baseBuilder.DataSource;
                builder.InitialCatalog = baseBuilder.InitialCatalog;
                builder.UserID = txtUser.Text.Trim();
                builder.Password = txtPassword.Text;
                builder.Encrypt = true;
                builder.TrustServerCertificate = true;
                builder.PersistSecurityInfo = true;

                var testCs = builder.ConnectionString;

                // Test kết nối và lấy role từ DB (IS_MEMBER)
                using (var conn = new SqlConnection(testCs))
                {
                    conn.Open();
                    AppSession.Clear();
                    AppSession.ConnectionStringOverride = testCs;
                    AppSession.CurrentLogin = txtUser.Text.Trim();

                    using (var cmd = new SqlCommand("SELECT IS_MEMBER('QUAN_LY') AS IsQuanLy, IS_MEMBER('NHAN_VIEN') AS IsNhanVien", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader.GetInt32(0) == 1) AppSession.CurrentRoles.Add("QUAN_LY");
                            if (reader.GetInt32(1) == 1) AppSession.CurrentRoles.Add("NHAN_VIEN");
                        }
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đăng nhập thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}



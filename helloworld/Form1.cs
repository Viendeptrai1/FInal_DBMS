using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace helloworld
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Khởi tạo form
            txtServer.Text = "localhost";
            txtDatabase.Text = "QuanLyNhapHang";
            txtUsername.Text = "sa";
            txtPassword.Text = "1234";
            chkIntegratedSecurity.Checked = false;
            lblStatus.Text = "Sẵn sàng kết nối...";
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo connection string
                string connectionString = CreateConnectionString();
                
                // Test kết nối
                using (var dbManager = new DatabaseManager(connectionString))
                {
                    if (dbManager.TestConnection())
                    {
                        lblStatus.Text = "Kết nối thành công!";
                        lblStatus.ForeColor = Color.Green;
                        
                        // Hiển thị thông tin server
                        rtbResult.Text = $"Kết nối database thành công!\n\n";
                        rtbResult.Text += $"Server: {txtServer.Text}\n";
                        rtbResult.Text += $"Database: {txtDatabase.Text}\n";
                        rtbResult.Text += $"Username: {txtUsername.Text}\n";
                        rtbResult.Text += $"Integrated Security: {chkIntegratedSecurity.Checked}\n\n";
                        rtbResult.Text += $"Thời gian: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n";
                        
                        // Test một số thao tác cơ bản
                        TestBasicOperations(dbManager);
                    }
                    else
                    {
                        lblStatus.Text = "Kết nối thất bại!";
                        lblStatus.ForeColor = Color.Red;
                        rtbResult.Text = "Không thể kết nối đến database. Vui lòng kiểm tra:\n";
                        rtbResult.Text += "- Server có đang chạy không?\n";
                        rtbResult.Text += "- Thông tin đăng nhập có đúng không?\n";
                        rtbResult.Text += "- Database có tồn tại không?\n";
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi kết nối!";
                lblStatus.ForeColor = Color.Red;
                rtbResult.Text = $"Lỗi: {ex.Message}\n\n";
                rtbResult.Text += $"Chi tiết: {ex.ToString()}";
            }
        }

        private void chkIntegratedSecurity_CheckedChanged(object sender, EventArgs e)
        {
            // Bật/tắt các trường username và password
            txtUsername.Enabled = !chkIntegratedSecurity.Checked;
            txtPassword.Enabled = !chkIntegratedSecurity.Checked;
            
            if (chkIntegratedSecurity.Checked)
            {
                txtUsername.Text = "";
                txtPassword.Text = "";
            }
        }

        private string CreateConnectionString()
        {
            var builder = new System.Data.SqlClient.SqlConnectionStringBuilder();
            builder.DataSource = txtServer.Text;
            builder.InitialCatalog = txtDatabase.Text;
            
            if (chkIntegratedSecurity.Checked)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.UserID = txtUsername.Text;
                builder.Password = txtPassword.Text;
            }
            
            builder.Encrypt = true;
            builder.TrustServerCertificate = true;
            
            return builder.ConnectionString;
        }

        private void TestBasicOperations(DatabaseManager dbManager)
        {
            try
            {
                rtbResult.Text += "\n=== KIỂM TRA CÁC THAO TÁC CƠ BẢN ===\n\n";
                
                // 1. Kiểm tra số bảng trong database
                string sqlCountTables = @"
                    SELECT COUNT(*) 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_TYPE = 'BASE TABLE'";
                
                object tableCount = dbManager.ExecuteScalar(sqlCountTables);
                rtbResult.Text += $"Số bảng trong database: {tableCount}\n";
                
                // 2. Lấy danh sách các bảng
                string sqlListTables = @"
                    SELECT TABLE_NAME 
                    FROM INFORMATION_SCHEMA.TABLES 
                    WHERE TABLE_TYPE = 'BASE TABLE'
                    ORDER BY TABLE_NAME";
                
                DataTable tables = dbManager.ExecuteDataTable(sqlListTables);
                rtbResult.Text += "\nDanh sách các bảng:\n";
                foreach (DataRow row in tables.Rows)
                {
                    rtbResult.Text += $"- {row["TABLE_NAME"]}\n";
                }
                
                // 3. Kiểm tra số bản ghi trong một số bảng chính
                rtbResult.Text += "\nSố bản ghi trong các bảng chính:\n";
                string[] mainTables = { "nha_cung_cap", "san_pham", "kho", "don_dat_hang", "phieu_nhap" };
                
                foreach (string tableName in mainTables)
                {
                    try
                    {
                        string sqlCount = $"SELECT COUNT(*) FROM {tableName}";
                        object count = dbManager.ExecuteScalar(sqlCount);
                        rtbResult.Text += $"- {tableName}: {count} bản ghi\n";
                    }
                    catch
                    {
                        rtbResult.Text += $"- {tableName}: Bảng không tồn tại\n";
                    }
                }
                
                rtbResult.Text += "\n=== KẾT THÚC KIỂM TRA ===\n";
            }
            catch (Exception ex)
            {
                rtbResult.Text += $"\nLỗi khi kiểm tra thao tác cơ bản: {ex.Message}\n";
            }
        }
    }
}

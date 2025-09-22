using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using helloworld.Presentation;

namespace helloworld
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //// Mở form test kết nối trước
            //var frmTest = new Form1();
            //if (frmTest.ShowDialog() == DialogResult.OK)
            //{
            //    // Nếu kết nối thành công, mở menu chính
            //    Application.Run(new frmMain());
            //}
            // Đăng nhập trước khi vào Main
            using (var login = new frmDangNhap())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new frmMain());
                }
            }
        }
    }
}

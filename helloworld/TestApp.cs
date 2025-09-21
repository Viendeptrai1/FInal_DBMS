using System;
using System.Windows.Forms;
using helloworld.Presentation;

namespace helloworld
{
    /// <summary>
    /// Class test đơn giản để kiểm tra compile
    /// </summary>
    public class TestApp
    {
        public static void TestCompile()
        {
            try
            {
                // Test tạo các object
                var nccBLL = new BLL.NhaCungCapBLL();
                var nccDAL = new DAL.NhaCungCapDAL();
                var spDAL = new DAL.SanPhamDAL();
                
                // Test tạo form
                var form = new frmNhaCungCap();
                
                Console.WriteLine("✅ Tất cả class compile thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi compile: {ex.Message}");
            }
        }
    }
}

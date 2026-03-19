using QuanLyKhachSan;
using QuanLyKhachSan.Forms;
using System;
using System.Windows.Forms;

namespace QuanLyKhachSan.Forms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Hien thi form Splash đầu tiên
            Application.Run(new frmSplash());

            // Sau khi Splash dong, chay frmDangNhap
            Application.Run(new frmDangNhap());
        }
    }
}
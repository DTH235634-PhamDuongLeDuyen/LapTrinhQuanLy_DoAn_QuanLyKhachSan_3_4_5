using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }
        private bool KiemTraDangNhap(string user, string pass)
        {
            // Ví dụ: tài khoản mặc định
            if (user == "admin" && pass == "123")
                return true;

            return false;
        }
        private void frmDangNhap_Click(object sender, EventArgs e)
        {

        }
        //------------------- SỰ KIỆN CÁC NÚT BUTTON ------------------
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (KiemTraDangNhap(txtTenDangNhap.Text, txtMatKhau.Text))
            {
                // Hiện form loading
                using (frmLoading loading = new frmLoading())
                {
                    loading.ShowDialog();
                }

                // Mở form chính
                frmMain main = new frmMain();
                main.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
       "Bạn có muốn thoát không?",
       "Xác nhận",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                Application.Exit(); // thoát chương trình
            }
        }
    }

}

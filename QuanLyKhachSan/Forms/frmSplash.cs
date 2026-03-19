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
    public partial class frmSplash : Form
    {

        public frmSplash()
        {
            InitializeComponent();
        }

        private void labName_Click(object sender, EventArgs e)
        {

        }

        private async void frmSplash_Load(object sender, EventArgs e)
        {
            await Task.Delay(2000); // chờ 2 giây

            frmDangNhap f = new frmDangNhap();
            f.Show();

            this.Hide(); // ẩn splash
        }
       
    }
}

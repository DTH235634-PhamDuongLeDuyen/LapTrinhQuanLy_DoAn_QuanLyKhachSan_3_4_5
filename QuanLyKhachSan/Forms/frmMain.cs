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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void labName_Click(object sender, EventArgs e)
        {

        }
        //------------------- SỰ KIỆN CÁC NÚT MENU HỆ THỐNG ------------------
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có muốn thoát không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau();
            f.ShowDialog();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có muốn đăng xuất không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                frmDangNhap login = new frmDangNhap();
                login.Show();

                this.Close(); // đóng main
            }
        }
        //------------------- SỰ KIỆN CÁC NÚT MENU QUẢN LÝ ------------------

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.ShowDialog();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.ShowDialog();
        }

        private void mnuDichVu_Click(object sender, EventArgs e)
        {
            frmDichVu f = new frmDichVu();
            f.ShowDialog();
        }

        private void mnuPhong_Click(object sender, EventArgs e)
        {
            frmPhong f = new frmPhong();
            f.ShowDialog();
        }

        private void mnuDatDichVu_Click(object sender, EventArgs e)
        {
            frmDatDichVu f = new frmDatDichVu();
            f.ShowDialog();
        }

        private void mnuDatPhong_Click(object sender, EventArgs e)
        {
            frmDatPhong f = new frmDatPhong();
            f.ShowDialog();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            frmHoaDon f = new frmHoaDon();
            f.ShowDialog();
        }






        //------------------- SỰ KIỆN CÁC NÚT MENU THỐNG KÊ ------------------

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            frmBaoCaoDoanhThu f = new frmBaoCaoDoanhThu();
            f.ShowDialog();
        }

        //------------------- SỰ KIỆN CÁC NÚT MENU TRỢ GIÚP ------------------
        private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "HƯỚNG DẪN SỬ DỤNG\n\n" +
        "- Quản lý khách hàng, phòng, dịch vụ\n" +
        "- Đặt phòng và thanh toán\n" +
        "- Xem báo cáo doanh thu\n\n" +
        "PHÍM TẮT:\n" +
        "Ctrl + F1: Mở hướng dẫn",
        "Hướng dẫn",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    );
        }
        //------------------- PHÍM TẮT ------------------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F1))
            {
                mnuHuongDanSuDung_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void mnuThongTinPhanMem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "PHẦN MỀM QUẢN LÝ KHÁCH SẠN\n\n" +
        "Tên phần mềm: LOOFY HOTEL\n" +
        "Sinh viên: Phạm Dương Lệ Duyên\n" +
        "Năm: 2026\n\n" +
        "Chức năng:\n" +
        "- Quản lý khách hàng\n" +
        "- Quản lý nhân viên\n" +
        "- Quản lý phòng\n" +
        "- Quản lý dịch vụ\n" +
        "- Quản lý đặt phòng\n" +
        "- Quản lý đăt dịch vụ\n" +
        "- Thanh toán\n" +
        "- Báo cáo doanh thu",
        "Thông tin",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
    );
        }
    }
}

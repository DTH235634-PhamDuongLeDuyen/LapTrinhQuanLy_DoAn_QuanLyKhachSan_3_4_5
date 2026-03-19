using QuanLyKhachSan.Data;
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
    public partial class frmBaoCaoDoanhThu : Form
    {
        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            using (QLKSDbContext db = new QLKSDbContext())
            {
                var data = db.HoaDon
                    .Where(x => x.NgayThanhToan >= DateTimeBatDau.Value
                             && x.NgayThanhToan <= DateTimeKetThuc.Value)
                    .Select(x => new
                    {
                        x.ID,
                        x.NgayThanhToan,
                        x.TongTien
                    })
                    .ToList();

                dataGridView1.DataSource = data;
                //------------------- DATA GIRDVIEW  ------------------
                dgvBaoCao.Columns["ID"].HeaderText = "Mã hóa đơn";
                dgvBaoCao.Columns["NgayThanhToan"].HeaderText = "Ngày thanh toán";
                dgvBaoCao.Columns["TongTien"].HeaderText = "Tổng tiền";

                dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvBaoCao.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                decimal tong = data.Sum(x => x.TongTien);
                labTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";

                labTongTien.Text = "Số hóa đơn: " + data.Count;
            }
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            DateTimeBatDau.Value = DateTime.Now.AddDays(-7);
            DateTimeKetThuc.Value = DateTime.Now;

            // tự chạy luôn
            btnThongKe.PerformClick();
        }

       
    }
}

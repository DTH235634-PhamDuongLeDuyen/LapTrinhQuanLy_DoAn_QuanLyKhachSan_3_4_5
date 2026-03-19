using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyKhachSan.Data
{
    public class HoaDon
    {
        public int ID { get; set; }

        public int KhachHangID { get; set; }

        public int NhanVienID { get; set; }
        public DateTime NgayThanhToan { get; set; }
        public decimal TongTien { get; set; }
        public virtual KhachHang KhachHang { get; set; }

        public virtual NhanVien NhanVien { get; set; }

        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiet { get; } = new();
    }
}
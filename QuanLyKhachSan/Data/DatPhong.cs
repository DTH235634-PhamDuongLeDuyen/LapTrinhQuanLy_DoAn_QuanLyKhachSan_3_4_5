using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyKhachSan.Data
{
    public class DatPhong
    {
        public int ID { get; set; }

        public int KhachHangID { get; set; }

        public int PhongID { get; set; }

        public DateTime NgayNhanPhong { get; set; }

        public DateTime NgayTraPhong { get; set; }

        public virtual KhachHang KhachHang { get; set; }

        public virtual Phong Phong { get; set; }

        public virtual ObservableCollectionListSource<DatDichVu> DatDichVu { get; } = new();
    }
}
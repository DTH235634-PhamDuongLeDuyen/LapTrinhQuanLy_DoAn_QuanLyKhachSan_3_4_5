using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyKhachSan.Data
{
    public class Phong
    {
        public int ID { get; set; }

        public string TenPhong { get; set; }

        public string LoaiPhong { get; set; }

        public decimal GiaPhong { get; set; }

        public bool TrangThai { get; set; }

        public virtual ObservableCollectionListSource<DatPhong> DatPhong { get; } = new();
    }
}
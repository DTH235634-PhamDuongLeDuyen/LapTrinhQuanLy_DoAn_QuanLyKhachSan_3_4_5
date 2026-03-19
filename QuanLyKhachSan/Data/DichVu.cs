using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyKhachSan.Data
{
    public class DichVu
    {
        public int ID { get; set; }

        public string TenDichVu { get; set; }

        public decimal Gia { get; set; }

        public string? MoTa { get; set; }

        public virtual ObservableCollectionListSource<DatDichVu> DatDichVu { get; } = new();
    }
}
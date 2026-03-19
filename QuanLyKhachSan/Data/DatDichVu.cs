namespace QuanLyKhachSan.Data
{
    public class DatDichVu
    {
        public int ID { get; set; }

        public int DatPhongID { get; set; }

        public int DichVuID { get; set; }

        public int SoLuong { get; set; }

        public virtual DatPhong DatPhong { get; set; }

        public virtual DichVu DichVu { get; set; }
    }
}
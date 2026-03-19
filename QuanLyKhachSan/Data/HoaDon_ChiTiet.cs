namespace QuanLyKhachSan.Data
{
    public class HoaDon_ChiTiet
    {
        public int ID { get; set; }

        public int ThanhToanID { get; set; }

        public int DichVuID { get; set; }

        public decimal Gia { get; set; }

        public int SoLuong { get; set; }

        public virtual HoaDon HoaDon { get; set; }

        public virtual DichVu DichVu { get; set; }
    }
}
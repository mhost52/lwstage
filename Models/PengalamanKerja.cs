namespace MyFancyCV.Models
{
    public class PengalamanKerja
    {
        public int Id { get; set; }
        public string Posisi { get; set; }
        public string Perusahaan { get; set; }
        public DateTime TanggalMulai { get; set; }
        public DateTime? TanggalSelesai { get; set; }
        public string Deskripsi { get; set; }

        public int CVId { get; set; }
        public CV CV { get; set; }
    }
}

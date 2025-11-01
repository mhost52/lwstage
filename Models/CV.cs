namespace MyFancyCV.Models
{
    public class CV
    {
        public int Id { get; set; }
        public string NamaLengkap { get; set; }
        public string Email { get; set; }
        public string Ringkasan { get; set; }

        public ICollection<PengalamanKerja> PengalamanKerjaList { get; set; } = new List<PengalamanKerja>();
    }
}

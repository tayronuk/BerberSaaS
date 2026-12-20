#nullable enable
namespace BerberSaaS.Models
{
    public class Personel
    {
        public int Id { get; set; }

        public string AdSoyad { get; set; } = string.Empty;
        public string? Uzmanlik { get; set; }
        public string? FotografUrl { get; set; }

        public double Puan { get; set; } = 5.0;
        public int DegerlendirmeSayisi { get; set; } = 1;

        public int BerberId { get; set; }
        public Berber? Berber { get; set; }
    }
}
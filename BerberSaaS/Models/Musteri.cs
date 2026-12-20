#nullable enable
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BerberSaaS.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefon { get; set; } = string.Empty;

        public string? Sifre { get; set; }

        public int ToplamPuan { get; set; } = 0;

        public string? Eposta { get; set; }

        public int BerberId { get; set; }
        public Berber? Berber { get; set; }

        public List<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}
#nullable enable
using System;
using System.ComponentModel.DataAnnotations;

namespace BerberSaaS.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        public int MusteriId { get; set; }
        public Musteri? Musteri { get; set; }

        public int PersonelId { get; set; }
        public Personel? Personel { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        public DateTime RandevuTarihi { get; set; }
        [MaxLength(5)]
        public string RandevuSaati { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Durum { get; set; } = "Beklemede";

        /// <summary>Müşterinin bu randevu için verdiği puan (1-5). Bir kez verilebilir.</summary>
        public int? VerilenPuan { get; set; }

        public int BerberId { get; set; }
    }
}
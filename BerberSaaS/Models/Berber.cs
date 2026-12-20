#nullable enable
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace BerberSaaS.Models
{
    public class Berber
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Dükkan adı zorunludur.")]
        [Display(Name = "Dükkan Adı (Marka)")]
        public string BerberAdi { get; set; } = "Berber";

        public string Adres { get; set; } = "";
        public string IletisimTelefon { get; set; } = "";
        public string IletisimEposta { get; set; } = "";
        public string? HaritaKodu { get; set; }
        public string ArkaplanGorselUrl { get; set; } = "";

        [NotMapped] public IFormFile? ArkaplanGorselDosyasi { get; set; }

        public string? WhatsappNumarasi { get; set; }
        public int BedavaKesimPuanBaraji { get; set; } = 10;
        public int PuanKazanimi { get; set; } = 1;

        public string AdminKullaniciAdi { get; set; } = "admin";
        public string AdminSifre { get; set; } = "";

        public string TemaRengi { get; set; } = "#d4af37";
        public string TemaFontu { get; set; } = "'Inter', sans-serif";

        public string AcilisSaati { get; set; } = "09:00";
        public string KapanisSaati { get; set; } = "20:00";
        public string KapaliGun { get; set; } = "Pazar";

        public string HomePageHeroTitle { get; set; } = "";
        public string HomePageHeroTitleHighlight { get; set; } = "";
        public string HomePageHeroDescription { get; set; } = "";
        public string HomePageAboutTitle { get; set; } = "";
        public string HomePageAboutText { get; set; } = "";

        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? YoutubeUrl { get; set; }

        public string? GaleriGorsel1Url { get; set; }
        public string? GaleriGorsel2Url { get; set; }
        public string? GaleriGorsel3Url { get; set; }
        public string? GaleriGorsel4Url { get; set; }
        public string? GaleriGorsel5Url { get; set; }
        public string? GaleriGorsel6Url { get; set; }

        [NotMapped] public IFormFile? GaleriDosya1 { get; set; }
        [NotMapped] public IFormFile? GaleriDosya2 { get; set; }
        [NotMapped] public IFormFile? GaleriDosya3 { get; set; }
        [NotMapped] public IFormFile? GaleriDosya4 { get; set; }
        [NotMapped] public IFormFile? GaleriDosya5 { get; set; }
        [NotMapped] public IFormFile? GaleriDosya6 { get; set; }

        public List<Personel> Personeller { get; set; } = new List<Personel>();
        public List<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
        public List<Randevu> Randevular { get; set; } = new List<Randevu>();
        public List<Musteri> Musteriler { get; set; } = new List<Musteri>();
    }
}
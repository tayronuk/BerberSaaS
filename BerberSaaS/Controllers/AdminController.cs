using BerberSaaS.Data;
using BerberSaaS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BerberSaaS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index() => View(_context.Randevular.Include(r => r.Hizmet).Include(r => r.Personel).Include(r => r.Musteri).OrderByDescending(r => r.Id).ToList());
        public IActionResult Personeller() => View(_context.Personeller.ToList());
        public IActionResult Musteriler()
        {
            ViewBag.Baraj = _context.Berberler.First(b => b.Id == 1).BedavaKesimPuanBaraji;
            return View(_context.Musteriler.Include(m => m.Randevular).ToList());
        }
        public IActionResult Istatistikler()
        {
            var baslangic = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var bitis = baslangic.AddMonths(1);

            var onayliRandevular = _context.Randevular
                .Include(r => r.Hizmet)
                .Include(r => r.Personel)
                .Where(r => r.Durum == "Tamamlandı" && r.RandevuTarihi >= baslangic && r.RandevuTarihi < bitis)
                .ToList();

            ViewBag.ToplamKazanc = onayliRandevular.Sum(r => r.Hizmet?.Fiyat ?? 0);
            ViewBag.OnayliRandevu = onayliRandevular.Count();

            ViewBag.AyinElemani = onayliRandevular
                .GroupBy(r => r.Personel)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            ViewBag.PersonelPerformans = onayliRandevular
                .GroupBy(r => r.Personel?.AdSoyad)
                .Select(g => new {
                    Personel = g.Key,
                    IslemSayisi = g.Count(),
                    Ciro = g.Sum(r => r.Hizmet?.Fiyat ?? 0)
                }).ToList();

            return View();
        }

        public IActionResult Bugun(DateTime? tarih)
        {
            var gun = (tarih ?? DateTime.Today).Date;
            ViewBag.SecilenTarih = gun;
            ViewBag.Saatler = RandevuServisi.Saatler(_context.Berberler.First(b => b.Id == 1));
            return View(_context.Randevular
                .Include(r => r.Hizmet).Include(r => r.Personel).Include(r => r.Musteri)
                .Where(r => r.RandevuTarihi == gun && r.Durum != "İptal Edildi")
                .ToList());
        }

        [HttpPost] public Task<IActionResult> RandevuOnayla(int id) => DurumDegistir(id, "Onaylandı", "Beklemede");
        [HttpPost] public Task<IActionResult> RandevuTamamla(int id) => DurumDegistir(id, "Tamamlandı", "Onaylandı");
        [HttpPost] public Task<IActionResult> RandevuIptal(int id) => DurumDegistir(id, "İptal Edildi", "Beklemede", "Onaylandı");

        private async Task<IActionResult> DurumDegistir(int id, string yeniDurum, params string[] izinliDurumlar)
        {
            var randevu = await _context.Randevular.Include(r => r.Musteri).FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null) return NotFound();

            if (izinliDurumlar.Contains(randevu.Durum))
            {
                randevu.Durum = yeniDurum;
                if (yeniDurum == "Tamamlandı")
                    randevu.Musteri.ToplamPuan += (await _context.Berberler.FirstAsync(b => b.Id == 1)).PuanKazanimi;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> RandevuEkle()
        {
            ViewBag.Hizmetler = new SelectList(await _context.Hizmetler.ToListAsync(), "Id", "HizmetAdi");
            ViewBag.Personeller = new SelectList(await _context.Personeller.ToListAsync(), "Id", "AdSoyad");
            ViewBag.Saatler = RandevuServisi.Saatler(await _context.Berberler.FirstAsync(b => b.Id == 1));
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RandevuEkle(string musteriAdSoyad, string musteriTelefon, int hizmetId, int personelId, DateTime randevuTarihi, string randevuSaati)
        {
            if (string.IsNullOrWhiteSpace(musteriAdSoyad) || string.IsNullOrWhiteSpace(musteriTelefon))
            {
                TempData["Error"] = "Müşteri adı ve telefonu zorunludur.";
                return RedirectToAction("RandevuEkle");
            }

            var telefon = musteriTelefon.Replace(" ", "");
            var musteri = await _context.Musteriler.FirstOrDefaultAsync(m => m.Telefon == telefon)
                ?? new Musteri { AdSoyad = musteriAdSoyad, Telefon = telefon, BerberId = 1 };

            var berber = await _context.Berberler.FirstAsync(b => b.Id == 1);
            var hata = await RandevuServisi.KaydetAsync(_context, berber, new Randevu
            {
                Musteri = musteri,
                HizmetId = hizmetId,
                PersonelId = personelId,
                RandevuTarihi = randevuTarihi,
                RandevuSaati = randevuSaati ?? "",
                Durum = "Onaylandı",
                BerberId = 1
            });

            if (hata != null)
            {
                TempData["Error"] = hata;
                return RedirectToAction("RandevuEkle");
            }
            return RedirectToAction("Bugun", new { tarih = randevuTarihi.ToString("yyyy-MM-dd") });
        }

        [HttpPost]
        public async Task<IActionResult> PuanKullan(int id)
        {
            var musteri = await _context.Musteriler.FindAsync(id);
            if (musteri == null) return NotFound();

            var baraj = (await _context.Berberler.FirstAsync(b => b.Id == 1)).BedavaKesimPuanBaraji;
            if (musteri.ToplamPuan >= baraj)
            {
                musteri.ToplamPuan -= baraj;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{musteri.AdSoyad} için {baraj} puan kullanıldı.";
            }
            return RedirectToAction("Musteriler");
        }

        [HttpPost]
        public async Task<IActionResult> MusteriSil(int id)
        {
            var musteri = await _context.Musteriler.Include(m => m.Randevular).FirstOrDefaultAsync(m => m.Id == id);
            if (musteri == null) return NotFound();

            _context.Randevular.RemoveRange(musteri.Randevular);
            _context.Musteriler.Remove(musteri);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Müşteri ve randevuları silindi.";
            return RedirectToAction("Musteriler");
        }

        public IActionResult Hizmetler() => View(_context.Hizmetler.ToList());

        [HttpGet] public async Task<IActionResult> Ayarlar() => View(await _context.Berberler.FirstOrDefaultAsync(b => b.Id == 1));

        [HttpPost]
        public async Task<IActionResult> Ayarlar(Berber model)
        {
            var berber = await _context.Berberler.FirstAsync(b => b.Id == 1);

            // Giriş bilgileri bu formda yok; eski değerleri koru.
            model.Id = berber.Id;
            model.AdminKullaniciAdi = berber.AdminKullaniciAdi;
            model.AdminSifre = berber.AdminSifre;

            model.ArkaplanGorselUrl = await Gorsel.KaydetAsync(_env, model.ArkaplanGorselDosyasi) ?? berber.ArkaplanGorselUrl;
            model.GaleriGorsel1Url = await Gorsel.KaydetAsync(_env, model.GaleriDosya1) ?? berber.GaleriGorsel1Url;
            model.GaleriGorsel2Url = await Gorsel.KaydetAsync(_env, model.GaleriDosya2) ?? berber.GaleriGorsel2Url;
            model.GaleriGorsel3Url = await Gorsel.KaydetAsync(_env, model.GaleriDosya3) ?? berber.GaleriGorsel3Url;
            model.GaleriGorsel4Url = await Gorsel.KaydetAsync(_env, model.GaleriDosya4) ?? berber.GaleriGorsel4Url;
            model.GaleriGorsel5Url = await Gorsel.KaydetAsync(_env, model.GaleriDosya5) ?? berber.GaleriGorsel5Url;
            model.GaleriGorsel6Url = await Gorsel.KaydetAsync(_env, model.GaleriDosya6) ?? berber.GaleriGorsel6Url;

            // Boş bırakılan metin alanları null gelir, sütunlar ise null kabul etmez.
            model.Adres ??= "";
            model.IletisimTelefon ??= "";
            model.IletisimEposta ??= "";
            model.HomePageHeroTitle ??= "";
            model.HomePageHeroTitleHighlight ??= "";
            model.HomePageHeroDescription ??= "";
            model.HomePageAboutTitle ??= "";
            model.HomePageAboutText ??= "";

            _context.Entry(berber).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ayarlar kaydedildi.";
            return RedirectToAction("Ayarlar");
        }

        [HttpGet] public IActionResult SifreDegistir() => View();

        [HttpPost]
        public async Task<IActionResult> SifreDegistir(string eskiSifre, string yeniSifre, string yeniSifreTekrar)
        {
            var berber = await _context.Berberler.FirstOrDefaultAsync(b => b.Id == 1);
            if (berber == null) return NotFound();
            if (!Sifreleme.Dogrula(berber.AdminSifre, eskiSifre)) { TempData["Error"] = "Mevcut şifreniz yanlış!"; return View(); }
            if (string.IsNullOrEmpty(yeniSifre) || yeniSifre != yeniSifreTekrar) { TempData["Error"] = "Yeni şifreler uyuşmuyor!"; return View(); }

            berber.AdminSifre = Sifreleme.Hashle(yeniSifre);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Şifreniz başarıyla güncellendi.";
            return View();
        }
    }
}
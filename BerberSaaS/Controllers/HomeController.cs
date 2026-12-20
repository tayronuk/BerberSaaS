using System.Diagnostics;
using System.Security.Claims;
using BerberSaaS.Data;
using BerberSaaS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BerberSaaS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) { _context = context; }

        private Task<Berber> GetBerberAsync() => _context.Berberler.FirstAsync(b => b.Id == 1);

        public async Task<IActionResult> Index() { ViewBag.Berber = await GetBerberAsync(); return View(); }
        public async Task<IActionResult> Hizmetler() { ViewBag.Berber = await GetBerberAsync(); return View(await _context.Hizmetler.ToListAsync()); }
        public async Task<IActionResult> Kadromuz() { ViewBag.Berber = await GetBerberAsync(); return View(await _context.Personeller.ToListAsync()); }
        public async Task<IActionResult> Iletisim() { ViewBag.Berber = await GetBerberAsync(); return View(); }
        public async Task<IActionResult> Hakkimizda() { var b = await GetBerberAsync(); ViewBag.Berber = b; return View(b); }

        [HttpGet]
        public async Task<IActionResult> Randevu()
        {
            if (!User.IsInRole("Musteri"))
            {
                TempData["Error"] = "Randevu almak için giriş yapın veya kayıt olun.";
                return RedirectToAction("Auth", "Musteri");
            }

            var berber = await GetBerberAsync();
            ViewBag.Berber = berber;
            ViewBag.Hizmetler = await _context.Hizmetler.ToListAsync();
            ViewBag.Personeller = await _context.Personeller.ToListAsync();
            ViewBag.Saatler = RandevuServisi.Saatler(berber);
            return View();
        }

        /// <summary>Seçilen personelin o gün dolu olan saatleri (randevu formu çağırır).</summary>
        [HttpGet]
        public async Task<IActionResult> DoluSaatler(int personelId, DateTime tarih) =>
            Json(await _context.Randevular
                .Where(r => r.PersonelId == personelId && r.RandevuTarihi == tarih.Date && r.Durum != "İptal Edildi")
                .Select(r => r.RandevuSaati).ToListAsync());

        [HttpPost]
        [Authorize(Roles = "Musteri")]
        public async Task<IActionResult> RandevuOlustur(int service, int staff, DateTime selectedDate, string selectedTime)
        {
            var hata = await RandevuServisi.KaydetAsync(_context, await GetBerberAsync(), new Randevu
            {
                MusteriId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)),
                HizmetId = service,
                PersonelId = staff,
                RandevuTarihi = selectedDate,
                RandevuSaati = selectedTime ?? "",
                BerberId = 1
            });

            if (hata != null)
            {
                TempData["Error"] = hata;
                return RedirectToAction("Randevu");
            }
            TempData["Success"] = "Randevunuz alındı. Durumunu bu sayfadan takip edebilirsiniz.";
            return RedirectToAction("Hesabim", "Musteri");
        }

        [HttpPost]
        [Authorize(Roles = "Musteri")]
        public async Task<IActionResult> PersonelPuanla(int randevuId, int puan)
        {
            var musteriId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var randevu = await _context.Randevular.Include(r => r.Personel).FirstOrDefaultAsync(r =>
                r.Id == randevuId && r.MusteriId == musteriId && r.Durum == "Tamamlandı" && r.VerilenPuan == null);

            if (randevu == null || puan < 1 || puan > 5) return BadRequest();

            var p = randevu.Personel;
            p.Puan = (p.Puan * p.DegerlendirmeSayisi + puan) / (p.DegerlendirmeSayisi + 1);
            p.DegerlendirmeSayisi++;
            randevu.VerilenPuan = puan;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Değerlendirmeniz için teşekkürler.";
            return RedirectToAction("Hesabim", "Musteri");
        }

        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

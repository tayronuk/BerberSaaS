using BerberSaaS.Data;
using BerberSaaS.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Linq;

namespace BerberSaaS.Controllers
{
    public class MusteriController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MusteriController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Auth()
        {
            var berber = _context.Berberler.FirstOrDefault(b => b.Id == 1);
            ViewBag.BerberAdi = berber?.BerberAdi ?? "MÜŞTERİ PANELİ";
            ViewBag.TemaRengi = berber?.TemaRengi ?? "#d4af37";

            if (User.Identity.IsAuthenticated && User.IsInRole("Musteri"))
                return RedirectToAction("Hesabim");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string adSoyad, string telefon, string eposta, string sifre)
        {
            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(telefon) || string.IsNullOrEmpty(sifre))
            {
                TempData["Error"] = "Ad, telefon ve şifre zorunludur.";
                return RedirectToAction("Auth");
            }

            var existingUser = await _context.Musteriler.FirstOrDefaultAsync(m => m.Telefon == telefon);

            if (existingUser != null && !string.IsNullOrEmpty(existingUser.Sifre))
            {
                TempData["Error"] = "Bu telefon numarası zaten şifreli bir hesaba bağlı! Lütfen giriş yapın.";
                return RedirectToAction("Auth");
            }

            if (existingUser != null && string.IsNullOrEmpty(existingUser.Sifre))
            {
                existingUser.AdSoyad = adSoyad;
                existingUser.Eposta = eposta;
                existingUser.Sifre = Sifreleme.Hashle(sifre);
                _context.Update(existingUser);
            }
            else
            {
                var newMusteri = new Musteri { AdSoyad = adSoyad, Telefon = telefon, Eposta = eposta, Sifre = Sifreleme.Hashle(sifre), BerberId = 1 };
                _context.Musteriler.Add(newMusteri);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Hesabınız başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Auth");
        }

        [HttpPost]
        public async Task<IActionResult> Login(string telefon, string sifre)
        {
            var musteri = await _context.Musteriler.FirstOrDefaultAsync(m => m.Telefon == telefon);
            if (musteri == null || !Sifreleme.Dogrula(musteri.Sifre, sifre))
            {
                TempData["Error"] = "Telefon numarası veya şifre hatalı!";
                return RedirectToAction("Auth");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, musteri.Id.ToString()),
                new Claim(ClaimTypes.Name, musteri.AdSoyad),
                new Claim(ClaimTypes.MobilePhone, musteri.Telefon),
                new Claim(ClaimTypes.Role, "Musteri")
            };

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CookieAuth", principal);

            return RedirectToAction("Hesabim");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "Musteri")]
        public async Task<IActionResult> Hesabim()
        {
            var musteriId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var musteri = await _context.Musteriler
                .Include(m => m.Berber)
                .Include(m => m.Randevular)
                    .ThenInclude(r => r.Hizmet)
                .Include(m => m.Randevular)
                    .ThenInclude(r => r.Personel)
                .FirstOrDefaultAsync(m => m.Id == musteriId);

            if (musteri != null && musteri.Randevular != null)
            {
                musteri.Randevular = musteri.Randevular.OrderByDescending(r => r.RandevuTarihi).ToList();
            }

            return View(musteri);
        }
    }
}
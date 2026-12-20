using System.Security.Claims;
using BerberSaaS.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BerberSaaS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context) { _context = context; }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var berber = await _context.Berberler.FirstOrDefaultAsync(b => b.Id == 1);

            if (berber != null && username == berber.AdminKullaniciAdi && Sifreleme.Dogrula(berber.AdminSifre, password))
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, "Admin") };
                var identity = new ClaimsIdentity(claims, "CookieAuth");
                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "Admin");
            }
            ViewBag.Error = "Giriş bilgileri hatalı!";
            return View();
        }

        public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync("CookieAuth"); return RedirectToAction("Login"); }
    }
}

namespace BerberSaaS.Data
{
    public static class Gorsel
    {
        private static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".webp" };

        /// <summary>Görseli wwwroot/uploads altına kaydeder. Dosya yoksa veya türü uygun değilse null döner.</summary>
        public static async Task<string> KaydetAsync(IWebHostEnvironment env, IFormFile dosya)
        {
            if (dosya == null || dosya.Length == 0) return null;

            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!Uzantilar.Contains(uzanti)) return null;

            var klasor = Path.Combine(env.WebRootPath, "uploads");
            Directory.CreateDirectory(klasor);

            var ad = Guid.NewGuid() + uzanti;
            using var stream = new FileStream(Path.Combine(klasor, ad), FileMode.Create);
            await dosya.CopyToAsync(stream);
            return "/uploads/" + ad;
        }
    }
}

using System.Globalization;
using BerberSaaS.Models;
using Microsoft.EntityFrameworkCore;

namespace BerberSaaS.Data
{
    public static class RandevuServisi
    {
        /// <summary>Açılıştan kapanışa kadar birer saatlik randevu saatleri.</summary>
        public static List<string> Saatler(Berber berber)
        {
            if (!TimeSpan.TryParse(berber?.AcilisSaati, out var acilis)) acilis = TimeSpan.FromHours(9);
            if (!TimeSpan.TryParse(berber?.KapanisSaati, out var kapanis)) kapanis = TimeSpan.FromHours(20);

            var saatler = new List<string>();
            for (var s = acilis; s < kapanis; s = s.Add(TimeSpan.FromHours(1)))
                saatler.Add(s.ToString(@"hh\:mm"));
            return saatler;
        }

        /// <summary>Randevuyu kontrol edip kaydeder. Sorun varsa hata mesajı, yoksa null döner.</summary>
        public static async Task<string> KaydetAsync(ApplicationDbContext db, Berber berber, Randevu randevu)
        {
            randevu.RandevuTarihi = randevu.RandevuTarihi.Date;

            if (!Saatler(berber).Contains(randevu.RandevuSaati))
                return "Geçersiz saat seçimi.";
            if (randevu.RandevuTarihi + TimeSpan.Parse(randevu.RandevuSaati) < DateTime.Now)
                return "Geçmiş bir tarihe randevu alınamaz.";

            var gun = randevu.RandevuTarihi.ToString("dddd", new CultureInfo("tr-TR"));
            if (string.Equals(gun, berber.KapaliGun, StringComparison.OrdinalIgnoreCase))
                return $"{berber.KapaliGun} günü kapalıyız.";

            if (!await db.Hizmetler.AnyAsync(h => h.Id == randevu.HizmetId) ||
                !await db.Personeller.AnyAsync(p => p.Id == randevu.PersonelId))
                return "Hizmet veya personel bulunamadı.";

            db.Randevular.Add(randevu);
            try
            {
                await db.SaveChangesAsync();
                return null;
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 })
            {
                // Aynı personel + tarih + saat için benzersiz index var.
                return "Bu saat dolu, lütfen başka bir saat seçin.";
            }
        }
    }
}

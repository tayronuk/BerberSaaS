using BerberSaaS.Models;

namespace BerberSaaS.Data
{
    /// <summary>Boş veritabanına ilk açılışta kurgusal bir dükkan ekler.</summary>
    public static class DemoVeri
    {
        public static void Ekle(ApplicationDbContext db)
        {
            if (db.Berberler.Any()) return;

            var berber = new Berber
            {
                BerberAdi = "Demo Berber",
                Adres = "Örnek Mahallesi, Örnek Sokak No: 1",
                HomePageHeroTitle = "DEMO",
                HomePageHeroTitleHighlight = "BERBER",
                HomePageHeroDescription = "Hizmetini ve berberini seç, boş saatlerden birine randevunu al.",
                AdminSifre = Sifreleme.Hashle("demo1234")
            };
            berber.Hizmetler.AddRange(new[]
            {
                new Hizmet { HizmetAdi = "Saç Kesimi", Fiyat = 400 },
                new Hizmet { HizmetAdi = "Sakal Tıraşı", Fiyat = 250 },
                new Hizmet { HizmetAdi = "Saç + Sakal", Fiyat = 600 }
            });
            berber.Personeller.AddRange(new[]
            {
                new Personel { AdSoyad = "Deniz Usta", Uzmanlik = "Klasik Kesim" },
                new Personel { AdSoyad = "Ege Usta", Uzmanlik = "Fade / Modern" }
            });
            db.Berberler.Add(berber);
            db.SaveChanges();
        }
    }
}

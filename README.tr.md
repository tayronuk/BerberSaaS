# Berber Randevu Sistemi (BerberSaaS)

[English](README.md)

Berber dükkânı için randevu sitesi ve yönetim paneli. C# ve ASP.NET Core MVC ile yazıldı. Müşteri hizmeti, berberi ve boş saati seçer. Dükkân randevuyu onaylar, iş bitince sadakat puanı verir.

![Randevu sayfası](docs/booking.png)

![Yönetim panelindeki günlük takvim](docs/calendar.png)

## Neler yapıyor

- Müşteriler telefon numarasıyla kayıt olur, saat ayırtır ve geçmiş randevularını görür.
- Dolu saatler gri görünür. Veritabanında da benzersiz indeks vardır, iki kişi aynı berberi aynı saate alamaz.
- Yönetim panelinde randevu listesi, günlük takvim, müşteriler, personel, fiyatlar ve aylık rakamlar bulunur.
- Biten her randevu puan kazandırır. Yeterli puan bir ücretsiz tıraş eder.
- Müşteri, biten her randevu için berbere bir kez puan verebilir.
- Dükkân adı, renkler, çalışma saatleri ve fotoğraflar ayarlar sayfasından değişir.

## Çalıştırma

Windows, .NET 8 SDK (ya da üstü) ve Visual Studio ile gelen SQL Server LocalDB gerekir.

```bash
git clone https://github.com/tayronuk/barbershop-booking-system.git
cd barbershop-booking-system/BerberSaaS
dotnet run --launch-profile http
```

http://localhost:5080 adresini aç. İlk açılışta içinde örnek bir dükkân olan `BerberSaaSDemo` veritabanı oluşur.

Yönetim paneli `/Admin` adresindedir. Giriş: `admin` / `demo1234`. Gerçek bir iş için kullanacaksan "Şifre Değiştir" bölümünden değiştir.

Başka bir SQL Server kullanmak için `appsettings.json` içindeki bağlantı cümlesini değiştir.

## Sınırlar

- Adına rağmen bir kurulum tek dükkân çalıştırır.
- Her randevu bir saattir.
- SMS ya da e-posta göndermez. Takvimde hatırlatma için yalnızca WhatsApp bağlantısı vardır.

using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Utils
{
    /// <summary>Demo için kurmaca araç, müşteri, satış ve servis kayıtları.</summary>
    public static class SampleData
    {
        public static async Task AddAsync(IServiceProvider services)
        {
            var araclar = services.GetRequiredService<ICarService>();
            if ((await araclar.GetAllAsync()).Count > 0)
            {
                return;
            }

            var markalar = services.GetRequiredService<IService<Marka>>();
            var musteriler = services.GetRequiredService<IService<Musteri>>();
            var satislar = services.GetRequiredService<IService<Satis>>();
            var servisler = services.GetRequiredService<IService<Servis>>();
            var sliderlar = services.GetRequiredService<IService<Slider>>();

            foreach (var ad in new[] { "Renault", "Volkswagen", "Toyota", "Honda", "Dacia", "Hyundai", "Fiat", "Ford", "Peugeot" })
            {
                if (await markalar.GetAsync(m => m.Adi == ad) is null)
                {
                    await markalar.AddAsync(new Marka { Adi = ad });
                }
            }
            await markalar.SaveAsync();
            var markaIdleri = (await markalar.GetAllAsync()).GroupBy(m => m.Adi).ToDictionary(g => g.Key, g => g.First().Id);

            Arac Yeni(string marka, string model, string kasa, string renk, int yil, decimal fiyat, bool satista, bool anasayfa, string resim) => new()
            {
                MarkaId = markaIdleri[marka], Modeli = model, KasaTipi = kasa, Renk = renk, ModelYili = yil, Fiyati = fiyat,
                SatistaMi = satista, Anasayfa = anasayfa, Resim1 = resim, Notlar = "Örnek kayıt. Bakımları yapılmış, ekspertiz raporu hazır."
            };
            var liste = new List<Arac>
            {
                Yeni("Renault", "Clio", "Hatchback", "Kırmızı", 2021, 785000m, true, true, "ornek-01.svg"),
                Yeni("Volkswagen", "Golf", "Hatchback", "Mavi", 2020, 1120000m, true, true, "ornek-02.svg"),
                Yeni("Toyota", "Corolla", "Sedan", "Beyaz", 2022, 1290000m, true, true, "ornek-03.svg"),
                Yeni("Honda", "Civic", "Sedan", "Gri", 2021, 1345000m, true, true, "ornek-04.svg"),
                Yeni("Dacia", "Duster", "SUV", "Yeşil", 2022, 1180000m, true, true, "ornek-05.svg"),
                Yeni("Hyundai", "Tucson", "SUV", "Siyah", 2023, 1890000m, true, true, "ornek-06.svg"),
                Yeni("Fiat", "Egea", "Sedan", "Lacivert", 2019, 690000m, true, false, "ornek-07.svg"),
                Yeni("Ford", "Focus", "Hatchback", "Turuncu", 2018, 735000m, true, false, "ornek-08.svg"),
                Yeni("Peugeot", "3008", "SUV", "Beyaz", 2020, 1460000m, false, false, "ornek-09.svg"),
                Yeni("Renault", "Megane", "Sedan", "Gri", 2019, 865000m, false, false, "ornek-10.svg")
            };
            foreach (var arac in liste)
            {
                await araclar.AddAsync(arac);
            }
            await araclar.SaveAsync();

            Arac Bul(string model) => liste.First(a => a.Modeli == model);
            Musteri Kisi(string ad, string soyad, string email, string model) => new()
            {
                Adi = ad, Soyadi = soyad, Email = email, TcNo = "00000000000", Telefon = "0000 000 00 00", AracId = Bul(model).Id, Notlar = "Örnek kayıt"
            };
            var kisiler = new List<Musteri>
            {
                Kisi("Deniz", "Örnek", "deniz@example.com", "3008"),
                Kisi("Umut", "Deneme", "umut@example.com", "Megane"),
                Kisi("Ada", "Örnek", "ada@example.com", "Golf"),
                Kisi("Ekin", "Deneme", "ekin@example.com", "Civic")
            };
            foreach (var kisi in kisiler)
            {
                await musteriler.AddAsync(kisi);
            }
            await musteriler.SaveAsync();

            var talepler = services.GetRequiredService<IService<Talep>>();
            await talepler.AddAsync(new Talep { Tur = TalepTuru.SatinAlma, AracId = Bul("Golf").Id, MusteriId = kisiler[2].Id, Telefon = "0000 000 00 00", Mesaj = "Hafta sonu gelip görebilir miyim?" });
            await talepler.AddAsync(new Talep { Tur = TalepTuru.Bilgi, AracId = Bul("Civic").Id, MusteriId = kisiler[3].Id, Telefon = "0000 000 00 00", Mesaj = "Bakım geçmişi var mı?" });
            await talepler.SaveAsync();

            var bugun = DateTime.Today;
            await satislar.AddAsync(new Satis { AracId = Bul("3008").Id, MusteriId = kisiler[0].Id, SatisFiyati = 1430000m, SatisTarihi = bugun });
            await satislar.AddAsync(new Satis { AracId = Bul("Megane").Id, MusteriId = kisiler[1].Id, SatisFiyati = 850000m, SatisTarihi = bugun.AddDays(-35) });

            Servis Is(string plaka, string marka, string model, string sorun, string? yapilan, decimal ucret, int gelis, int cikis) => new()
            {
                AracPlaka = plaka, Marka = marka, Model = model, AracSorunu = sorun, YapilanIslemler = yapilan, ServisUcreti = ucret,
                ServiseGelisTarihi = bugun.AddDays(gelis), ServistenCikisTarihi = bugun.AddDays(cikis), Notlar = "Örnek kayıt"
            };
            await servisler.AddAsync(Is("00 ORN 01", "Volkswagen", "Golf", "Frenlerden ses geliyor", null, 6500m, -1, 2));
            await servisler.AddAsync(Is("00 ORN 02", "Honda", "Civic", "Periyodik bakım", null, 8200m, 0, 1));
            await servisler.AddAsync(Is("00 ORN 03", "Fiat", "Egea", "Klima soğutmuyor", "Klima gazı dolduruldu, filtre değişti", 3400m, -9, -8));
            await servisler.AddAsync(Is("00 ORN 04", "Renault", "Clio", "Akü zayıf", "Akü değiştirildi", 4900m, -20, -20));

            await sliderlar.AddAsync(new Slider { Baslik = "Hayalindeki araç burada", Aciklama = "Bakımlı ikinci el araçlar ve güvenilir servis", Resim = "ornek-slider.svg" });

            await satislar.SaveAsync();
        }
    }
}

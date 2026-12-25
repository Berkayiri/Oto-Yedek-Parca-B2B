# Proje rehberi

Kod bilmeyen birinin projeyi tanıyıp anlatabilmesi için yazıldı.

## Bir dakikada proje

Bir yedek parça toptancısı düşünün. Müşterileri, parçayı alıp kendi dükkânında satan **bayilerdir**. Toptancı bu programla bayilerini, ürünlerini, stokunu, siparişlerini ve alacaklarını takip eder.

Program üç katmandan oluşur:

1. **Ekran**: kullanıcının gördüğü yer. `Ekranlar` ve `Formlar` klasörleri.
2. **Servis**: kuralların bulunduğu yer. Örneğin "stok yetmiyorsa siparişi kaydetme". `Servisler` klasörü.
3. **Veritabanı**: bilgilerin saklandığı yer. Tabloların C# karşılıkları `Modeller` klasöründedir.

Ekran servise sorar, servis kuralı uygular ve veritabanına yazar. Kuralı değiştirmek için ekrana değil servise bakılır.

Dosya adları da bunu anlatır: `Uc` ile başlayanlar menüden açılan sayfa (UserControl), `Frm` ile başlayanlar ayrı pencere (Form), sonu `Servisi` olanlar kural dosyasıdır.

## Hangi menü hangi dosyada?

| Menü | Sayfanın dosyası | Kuralların dosyası |
| --- | --- | --- |
| Sol menünün kendisi | `Formlar/FrmAna.cs` | `Servisler/Oturum.cs` (kim neyi görür) |
| Ana Sayfa | `Ekranlar/UcAnaSayfa.cs` | grafik çizimi `Ortak/GrafikPaneli.cs` |
| Siparişler | `Ekranlar/UcSiparisler.cs` | `Servisler/SiparisServisi.cs` |
| Yeni sipariş penceresi | `Formlar/FrmYeniSiparis.cs` | `SiparisServisi.cs`, `RiskServisi.cs`, `FiyatHesaplamaServisi.cs` |
| Sipariş detayı, iade | `Formlar/FrmSiparisDetay.cs`, `Formlar/FrmIade.cs` | `Servisler/SiparisServisi.cs` |
| Bayiler | `Ekranlar/UcBayiler.cs`, `Formlar/FrmBayiDetay.cs` | `Servisler/BayiServisi.cs` |
| Cari Hesap | `Ekranlar/UcCariHesap.cs` | `Servisler/CariServisi.cs` |
| İskonto Grupları | `Ekranlar/UcIskontoGruplari.cs` | `Servisler/IskontoGrubuServisi.cs` |
| Kampanyalar | `Ekranlar/UcKampanyalar.cs` | `Servisler/KampanyaServisi.cs` |
| Ürünler | `Ekranlar/UcUrunler.cs`, `Formlar/FrmUrunDetay.cs` | `Servisler/UrunServisi.cs` |
| Araca Göre Arama | `Ekranlar/UcGelismisArama.cs` | `Servisler/UrunServisi.cs` |
| Stok Hareketleri | `Ekranlar/UcStok.cs` | `Servisler/StokServisi.cs` |
| Raporlar | `Ekranlar/UcRaporlar.cs` | `Servisler/RaporServisi.cs` |
| Kullanıcılar | `Ekranlar/UcKullanicilar.cs` | `Servisler/KullaniciServisi.cs` |
| İşlem Geçmişi | `Ekranlar/UcIslemGecmisi.cs` | `Servisler/IslemGecmisi.cs` |
| Ayarlar | `Ekranlar/UcAyarlar.cs` | `Servisler/FirmaServisi.cs`, `Servisler/YedekServisi.cs` |
| Giriş ekranı | `Formlar/FrmGiris.cs` | `Servisler/KullaniciServisi.cs`, `Servisler/SifreServisi.cs` |

Diğer yerler:

| Aranan şey | Dosya |
| --- | --- |
| Program nereden başlıyor? | `Program.cs` |
| Veritabanı adresi | `appsettings.json` |
| Tabloların listesi ve bağlantıları | `Veri/AppDbContext.cs` |
| Renkler ve yazı tipleri | `Ortak/Tema.cs` |
| Düğme, tablo ve sayfa görünümü | `Ortak/Arayuz.cs`, `Ortak/Bilesenler.cs` |
| Yazdırılan fiş ve ekstre | `Ortak/Belge.cs`, `Ortak/BelgeHazirlayici.cs` |
| Excel işlemleri | `Ortak/ExcelServisi.cs` |
| Örnek veriler | `Veri/Seeder.cs`, `Veri/ornek-katalog.json` |

Visual Studio'da dosya aramak için **Ctrl+T** tuşlarına basıp dosya adını yazın.

## "Siparişi kaydet" düğmesine basınca ne olur?

1. `FrmYeniSiparis` penceresi seçilen bayiyi ve sepeti `SiparisServisi` içindeki `Kaydet` metoduna gönderir.
2. Servis stokun yettiğini kontrol eder.
3. Fiyatı hesaplar: önce bayinin iskontosu, kalan tutara varsa kampanya indirimi, en son KDV.
4. `RiskServisi` risk limitine bakar. Limit aşılıyorsa sipariş kaydedilmez.
5. Sipariş kaydedilir, stok düşer ve bayinin hesabına borç yazılır.

Beşinci adımdaki kayıtların ya hepsi yapılır ya hiçbiri yapılmaz. Buna **transaction** denir. Elektrik kesilse bile stok düşüp sipariş kaybolmaz.

## Risk limiti

Kural: **güncel borç + yeni sipariş, risk limitini aşamaz.**

Örnek: limiti 40.000 ₺, borcu 35.000 ₺ olan bayi en fazla 5.000 ₺'lik sipariş verebilir. Bayi ödeme yapınca borcu azalır ve yeri kendiliğinden açılır. Kimsenin onayı beklenmez.

Yeni sipariş penceresinde limit aşılınca kaydet düğmesi kapanır. Aynı kontrol serviste bir kez daha yapılır, çünkü pencere açıkken bayinin borcu değişmiş olabilir.

## Fiyat hesabı

Liste fiyatı 1.000 ₺, bayi iskontosu %20, kampanya %10, KDV %20 olsun:

- 1.000 ₺'den %20 düşülür: 800 ₺
- 800 ₺'den %10 düşülür: 720 ₺
- %20 KDV eklenir: 864 ₺

İndirimler toplanıp %30 yapılmaz, sırayla uygulanır.

## Roller

| Rol | Ne yapabilir? |
| --- | --- |
| Yönetici | Her şeyi |
| Satış | Sipariş girer, bayi ve ürünleri görür. Risk limitini ve iskontoyu değiştiremez |
| Depo | Ürün, stok ve sipariş durumuyla ilgilenir |
| Muhasebe | Tahsilat girer, risk limitini değiştirir, raporları görür |

Kural `Servisler/Oturum.cs` dosyasındaki `Yetkiler` listesindedir.

## Tablolar

| Tablo | Ne tutar? |
| --- | --- |
| `Urunler`, `Markalar`, `Kategoriler` | Parçalar |
| `AracMarkalari`, `AracModelleri`, `UrunAraclar` | Hangi parça hangi araca uyar |
| `Bayiler`, `IskontoGruplari` | Müşteriler ve indirimleri |
| `Kampanyalar`, `KampanyaUrunler` | Tarihli indirimler |
| `Siparisler`, `SiparisKalemleri` | Siparişin başlığı ve içindeki ürünler |
| `StokHareketleri` | Her stok girişi ve çıkışı |
| `CariHareketler` | Bayinin borçları ve ödemeleri |
| `Kullanicilar`, `IslemKayitlari`, `FirmaAyarlari` | Giriş hesapları, kim ne yaptı, firma bilgileri |

Bir siparişin birden çok kalemi olabilir. Buna **bire çok ilişki** denir. Bir parça birçok araca, bir araç da birçok parçaya uyar. Buna **çoka çok ilişki** denir ve `UrunAraclar` tablosu ikisini bağlar.

## Olası sorular

**Neden C# ve WinForms?** Toptancılar Windows bilgisayar kullanır. WinForms hızlı açılan masaüstü programı yapmaya uygundur ve Visual Studio ile gelir.

**Entity Framework nedir?** SQL yazmadan C# koduyla veritabanına kayıt ekleyip okumayı sağlayan kütüphane.

**Migration nedir?** Veritabanı tablolarındaki değişikliklerin sırayla tutulan kaydı. Program açılırken eksik olanları kendisi uygular.

**Şifreler nasıl saklanıyor?** Şifrenin kendisi saklanmaz. Geri çevrilemeyen bir özeti (hash) saklanır. Kod `SifreServisi.cs` dosyasındadır. Beş yanlış denemede hesap beş dakika kilitlenir.

**Stok neden hem üründe hem hareketlerde var?** Üründeki sayı o anki stoku hızlı göstermek içindir. Hareketler ise stokun neden değiştiğini anlatır.

**İptal ile iade farkı ne?** İptal, teslim edilmemiş siparişin tamamını geri alır. İade, teslim edilmiş siparişten istenen adedi geri alır.

**Bir düğmenin kodunu nasıl bulurum?** Sayfanın dosyasını açın, düğmenin yazısını Ctrl+F ile arayın. Yanında çalışacak metodun adı yazar. Örneğin `Arayuz.Dugme("Yeni bayi", () => DetayAc(null))` satırı, düğmenin `DetayAc` metodunu çalıştırdığını gösterir.

**Kendin mi yazdın?** Dürüst cevap verin. Yapay zekâ desteğiyle geliştirildiğini, sizin neye karar verdiğinizi (risk limitinin otomatik olması, masaüstü olması, hangi bölümlerin bulunacağı) ve kodun nasıl çalıştığını anlatın.

## Küçük değişiklik denemeleri

Projeyi tanımanın en kolay yolu küçük bir şeyi değiştirip sonucu görmektir:

1. `Ortak/Tema.cs` içinde `Vurgu` rengini değiştirin. Bütün turuncu düğmeler değişir.
2. `Formlar/FrmAna.cs` içinde `"Bayiler"` yazan menü satırındaki yazıyı değiştirin.
3. `Servisler/KullaniciServisi.cs` içinde kaç yanlış denemede kilitlendiğini bulun.

## Sunum sırası (yaklaşık 5 dakika)

1. Giriş yapın ve ana sayfadaki sayıları anlatın.
2. **Araca Göre Arama**: bir araç seçin, parçaları ve muadillerini gösterin.
3. **Siparişler > Yeni sipariş**: bayi seçin, sepete ürün ekleyin, siparişi kaydedin.
4. Aynı pencerede adedi yükseltip risk uyarısını gösterin.
5. **Cari Hesap**: borcun yazıldığını gösterin, tahsilat girin, ekstreyi açın.
6. **Raporlar** ve **İşlem Geçmişi** ile bitirin.

# OtoParcaB2B sunum notları

## Eklenen modüller

| Modül | Ne yapar? | Dosyalar ve sınıflar | Tablolar |
| --- | --- | --- | --- |
| Bayi Yönetimi | Kod, unvan, yetkili veya şehre göre arar. Bayi ekler, düzenler ve pasife alır. Düzenleme ekranından bayi yeniden etkinleştirilebilir. | `UcBayiler.cs`, `FrmBayiDetay.cs`, `BayiServisi.cs`, `Bayi.cs` | `Bayiler` |
| Sipariş Yönetimi | Aktif bayi seçer, ürün arar ve adetlerle sepet oluşturur. Siparişleri durumlarına göre filtreler, detaylarını açar ve durumlarını değiştirir. | `UcSiparisler.cs`, `FrmYeniSiparis.cs`, `FrmSiparisDetay.cs`, `SiparisServisi.cs`, `Siparis.cs`, `SiparisKalemi.cs` | `Siparisler`, `SiparisKalemleri` |
| Stok Hareketleri | Mal kabulü kaydeder ve ürün bazında hareket geçmişini gösterir. Sipariş çıkışı, iptal iadesi ve katalogdan yapılan stok düzeltmeleri geçmişe yazılır. | `UcStok.cs`, `StokServisi.cs`, `StokHareketi.cs`, `FrmUrunDetay.cs` | `StokHareketleri`, `Urunler` |
| Cari Hesap | Bayi bazında borçları, alacakları ve bakiyeyi gösterir. Nakit, havale, kredi kartı veya çek ile alınan ödemeyi alacak olarak kaydeder. | `UcCariHesap.cs`, `CariServisi.cs`, `CariHareket.cs` | `CariHareketler` |
| Ana Sayfa | Ürün ve kritik stok sayılarını, günün sipariş adedi ve tutarını, alındı durumundaki siparişleri ve pozitif bakiyesi en yüksek beş bayiyi gösterir. Günlük sipariş göstergeleri iptal edilenleri hariç tutar. | `UcAnaSayfa.cs` | `Urunler`, `Siparisler`, `Bayiler`, `CariHareketler` |

`FrmAna.cs` sol menüyü ve modüllerin yüklendiği içerik alanını yönetir. `Arayuz.cs` ortak WinForms stillerini ve Türkçe işlem mesajlarını sağlar. Mevcut katalog `FrmUrunler.cs` ve `FrmUrunler.Designer.cs` ile ana pencereye bir `UserControl` olarak taşındı. Ürün araması, marka filtresi, düzenleme, silme ve 10 adedin altındaki stokların kırmızımsı vurgusu kullanılabilir.

## Migration'lar

| Migration | Değişiklik |
| --- | --- |
| `20261126060957_BayiAlanlariEklendi` | `FirmaAdi` sütununu `Unvan` olarak yeniden adlandırır. Mevcut bayileri aktif bırakır, kimliklerinden `BAY-` önekli kod üretir ve koda benzersiz indeks ekler. Yetkili, e-posta ve iskonto alanlarını ekler. |
| `20261126061231_SiparisTablolari` | Sipariş ve sipariş kalemi tablolarını, bayi ve ürün ilişkilerini, benzersiz sipariş numarasını ve sipariş başına ürün tekilliğini ekler. |
| `20261126061341_StokHareketleriEklendi` | Ürüne ve varsa siparişe bağlı stok hareketleri tablosunu ve ürün-tarih indeksini ekler. |
| `20261126061455_CariHareketlerEklendi` | Bayiye ve varsa siparişe bağlı cari hareketler tablosunu, bayi-tarih indeksini ve sipariş başına aynı türde ikinci cari kaydı engelleyen filtreli benzersiz indeksi ekler. |

Dört migration `dotnet ef` ile oluşturuldu ve localhost üzerindeki `OtoParcaB2B` veritabanına uygulandı. Önceden oluşturulmuş üç migration'ın dosyaları Git yedeğiyle aynı. Model snapshot dosyası yeni şemayı yansıtıyor. Ana Sayfa mevcut tablolardan okuduğu için şema değişikliği gerektirmiyor.

## Sipariş formundan veritabanına

1. `FrmYeniSiparis` aktif bayileri ve aranabilen ürünleri listeler. Sepet, ürün kimliğine göre adet tutar. Form, bayi iskontosu ile tahmini satır tutarlarını ve toplamı gösterir.
2. Form, bayi kimliğini ve ürün-adet çiftlerini `SiparisServisi.Kaydet` metoduna verir. Servis veritabanından güncel bayiyi ve ürünleri okur, bütün kalemlerin stok ve adet kontrolünü yapar.
3. Servis, liste fiyatını ve iskonto oranını kaleme kopyalar. Birim fiyat, adet ve iskonto ile hesaplanan satır tutarını iki ondalığa yuvarlar. Sipariş toplamı bu satır tutarlarının toplamıdır.
4. Servis siparişi ve kalemleri izlemeye alır. `StokServisi` stok miktarlarını düşürür ve çıkış hareketleri ekler. `CariServisi` bayi için sipariş toplamı kadar borç kaydı ekler.
5. `SiparisServisi` bir kez `SaveChanges` çağırır. Başarıdan sonra form, sipariş numarasını ve kaydedilen toplamı gösterir.
6. İptalde aynı kalemlerin adetleri stoka iade edilir, giriş hareketleri ve karşılık gelen cari alacak eklenir. Durum değişikliği ve iadeler yine tek `SaveChanges` ile yazılır. Aynı iptal durumu tekrar kaydedilirse yeni bir iade oluşmaz.

## Transaction ve eşzamanlılık

EF Core, SQL Server üzerinde aynı `SaveChanges` çağrısındaki sipariş, stok ve cari yazmalarını bir transaction içinde tamamlar. Örneğin cari satırı eklenemezse sipariş ve stok değişiklikleri de geri alınır. Yardımcı servisler siparişe ilişkin hareketleri aynı `AppDbContext` üzerinde hazırlar.

Ürünün stok miktarı ve sipariş durumu eşzamanlılık alanlarıdır. Başka bir işlem okunan değerleri değiştirdiyse EF Core güncellemeyi reddeder ve arayüz Türkçe bir uyarı gösterir. Örnek veri yükleyicisi ise tutarlı bir başlangıç kümesi oluşturmak için açık bir transaction kullanır.

## Doğrulamalar

- Bayi formu kod, unvan, e-posta biçimi, alan uzunlukları ve %0–50 iskonto aralığını kontrol eder. `BayiServisi` kodu kırpar ve büyük harfe çevirir. Düzenlenen bayiyi hariç tutan benzersizlik sorgusunu SQL Server'daki benzersiz indeks destekler.
- Sipariş formu bayi, ürün ve adet seçimini kontrol eder. `SiparisServisi` boş sepeti, sıfır veya negatif adedi, pasif bayiyi, eksik ürünü, yetersiz stoku ve parasal sınırı aşan toplamı reddeder.
- `StokServisi` mal kabulünde pozitif miktar, açıklama ve üst stok sınırı arar. Katalogda elle değiştirilen stok, form açıkken başka bir işlemde güncellendiyse kullanıcıdan güncel değeri kontrol etmesi istenir.
- `CariServisi` ödeme için geçerli bayi, ödeme türü, pozitif tutar, en fazla iki ondalık basamak ve açıklama arar. Bakiye, borçların toplamından alacakların toplamı çıkarılarak hesaplanır.
- Mevcut ürün formundaki `AlanlariKontrolEt` ürün kodunu, adı, fiyatı, stoku ve marka seçimini doğrular. Sipariş veya stok geçmişi olan ürünleri dış anahtarlar korur.

## Örnek veriler

`Seeder.cs` sekiz örnek bayi, üç örnek sipariş, mal kabulü ve havale kaydı ekler. Sipariş örnekleri aynı servislerden geçerek stok çıkışı, iptal iadesi, borç ve alacak hareketlerini üretir. Örnekler sabit bayi kodu, sipariş numarası ve hareket açıklamalarıyla tanınır. Var olan veritabanındaki iki bayiyle birlikte doğrulama sırasında 10 bayi, 3 sipariş, 5 stok hareketi ve 5 cari hareket görüldü.

## Derleme kontrolü

`dotnet build` başarılı. Sonuç 0 uyarı ve 0 hata.

## xUnit testleri

`dotnet test` başarılı. EF Core InMemory ile 10 test geçti. Testler iskonto ve yuvarlamayı, stok düşüşü ve yetersiz stoku, fiyat ve iskonto anlık değerlerini, iptalde stok ve cari iadesini, bakiye hesabını, benzersiz bayi kodunu, pasif bayiyi, mal kabulünü ve seeder'ın tekrar çalıştırılmasını kapsıyor.

## SQL Server kontrolü

`dotnet ef database update` tüm migration'ların uygulanmış olduğunu doğruladı. `dotnet ef migrations has-pending-model-changes` bekleyen model değişikliği bulmadı.

Ek kontrolde geçici bir SQL kısıtı cari borç eklemesini kasıtlı olarak reddetti. Sipariş, sipariş kalemi, stok miktarı, stok hareketi ve cari kaydın önceki durumunda kaldığı görüldü. Başarılı kayıt ve iptalde stok ile bakiyenin beklenen değerlere döndüğü de doğrulandı. Kontrol sonunda test işlemleri geri alındı.

## Windows arayüzü kontrolü

Uygulama derlenen çalıştırılabilir dosyadan başlatıldı. Ana Sayfa, Ürünler, Bayiler, Siparişler, Stok, Cari Hesap ve Yeni Sipariş formu açıldı.

## Bilinen sınırlar

- Stok geçmişi modül devreye alındıktan sonra yazılan hareketleri kapsar. Önceki stok bakiyelerinin miktarı katalogda korunur.
- Windows uygulaması çalıştırılarak kontrol edildi. Formlar Visual Studio Designer içinde ayrıca açılarak doğrulanmadı. Yeni ekranların düzeni standart WinForms kontrolleriyle C# kodunda tanımlıdır.

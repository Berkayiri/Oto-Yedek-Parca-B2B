# ParçaHattı B2B

Oto yedek parça toptancılarının bayilerine (perakendecilere) yaptığı satışı yöneten Windows masaüstü programı.

![Ana sayfa](docs/ekranlar/ana-sayfa.png)

## Neler yapar?

| Bölüm | Özellikler |
| --- | --- |
| Siparişler | Sepetle sipariş girişi, durum takibi, kargo bilgisi, iptal, kısmi iade, yazdırılabilir sipariş fişi |
| Risk limiti | Her bayinin borç limiti vardır. Borç ve yeni sipariş limiti aşarsa program siparişi kendisi reddeder |
| Fiyatlandırma | Bayi iskonto grupları, tarihli kampanyalar, KDV hesabı |
| Ürünler | OEM ve muadil numaralar, araç uyumluluğu, raf, kritik stok, görsel, Excel'den toplu yükleme |
| Araca göre arama | Araç markası, modeli ve yılına göre uyumlu parçalar ve muadilleri |
| Stok | Mal kabulü ve her ürünün giriş çıkış geçmişi |
| Cari hesap | Borç, tahsilat, dönemlik ekstre, yazdırma ve PDF |
| Raporlar | Yedi hazır rapor, Excel'e aktarma ve yazdırma |
| Yönetim | Kullanıcı rolleri, işlem geçmişi, firma bilgileri, veritabanı yedeği |

| Yeni sipariş | Araca göre arama |
| --- | --- |
| ![Yeni sipariş](docs/ekranlar/yeni-siparis.png) | ![Araca göre arama](docs/ekranlar/araca-gore-arama.png) |

## Kurulum

Gerekenler: Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download) ve yerel bir SQL Server (Express veya Developer).

1. Projeyi indirin ve `OtoParcaB2B.slnx` dosyasını Visual Studio ile açın.
2. SQL Server'ınızın adı `localhost` değilse `appsettings.json` içindeki `Server=` değerini değiştirin. Express için genellikle `localhost\\SQLEXPRESS` olur.
3. F5 ile çalıştırın. Veritabanı ilk açılışta kendiliğinden oluşur.
4. İlk kurulum penceresinde firma adını ve yönetici hesabını girin. Denemek için örnek verileri de yükleyebilirsiniz.

Hazır bir kullanıcı adı veya şifre yoktur. Yönetici hesabını ilk kurulumda siz oluşturursunuz.

## Örnek veriler

120 parçanın kodları, OEM numaraları ve araç uyumlulukları internetteki satış sayfalarından derlendi. Kaynak bağlantıları [ornek-katalog.json](Veri/ornek-katalog.json) dosyasındadır. Fiyatlar derlendiği günün fiyatlarıdır, güncel olmayabilir. Dört akünün fiyatı kaynakta bulunmadığı için örnek değerdir ve dosyada `fiyatNotu` ile işaretlidir. Gerçek satıştan önce parçanın araca uyumu üretici kataloğundan doğrulanmalıdır. Bayiler, stoklar ve siparişler uydurmadır.

## Teknolojiler

C#, .NET 10, Windows Forms, Entity Framework Core, SQL Server, ClosedXML (Excel), xUnit (test)

Testleri çalıştırmak için:

```powershell
dotnet test OtoParcaB2B.Tests
```

## Kod düzeni

| Klasör | İçinde ne var? |
| --- | --- |
| `Ekranlar` | Sol menüden açılan sayfalar |
| `Formlar` | Ayrı pencere olarak açılan formlar |
| `Servisler` | İş kuralları (sipariş, stok, risk, fiyat, rapor) |
| `Modeller` | Veritabanı tablolarının C# karşılıkları |
| `Veri` | Veritabanı bağlantısı ve örnek veriler |
| `Ortak` | Renkler, düğmeler, yazdırma ve Excel gibi ortak parçalar |
| `Migrations` | Veritabanı şemasının sürümleri |
| `OtoParcaB2B.Tests` | Otomatik testler |

Ayrıntılı ve sade anlatım: [Proje rehberi](docs/PROJE-REHBERI.md)

## Sınırlar

E-fatura bağlantısı, kredi kartıyla ödeme alma, bayilerin kendi girişini yapacağı web veya mobil sürüm bu sürümde yoktur. Sipariş fişi fatura yerine geçmez.

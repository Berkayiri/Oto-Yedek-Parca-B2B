# Geliştirme notları

Bu dosya projeye devam edecek geliştirici veya kodlama aracı içindir.

## Kurallar

- Dil Türkçe: sınıf, metot ve arayüz adları Türkçe, yorumlar kısa ve sade. Projeyi yeni öğrenen biri okuyabilmeli.
- İş kuralı `Servisler` klasörüne yazılır, ekrana yazılmaz. Kullanıcıya gösterilecek uyarı `IslemUyarisi` ile fırlatılır.
- Ekranlar servisi `Arayuz.Calistir(...)` içinde çağırır. Hata mesajını o metot gösterir.
- Ekranlar tasarımcı dosyası kullanmaz. Düzen `Arayuz.Sayfa`, `Arayuz.FormDuzeni` ve `Arayuz.Tablo` ile kurulur.
- Fiyatlar KDV hariçtir. Satır tutarı yalnızca `SiparisServisi.SatirTutari` ile hesaplanır.
- Stok ve bakiye doğrudan değiştirilmez, `StokServisi` ve `CariServisi` hareket kaydıyla değiştirir.
- Risk limiti kontrolü otomatiktir, onay kuyruğu eklenmez.
- Şifre, anahtar veya gerçek müşteri bilgisi depoya eklenmez.

## Komutlar

```powershell
dotnet build
dotnet test OtoParcaB2B.Tests
dotnet ef migrations add DegisiklikAdi
```

`OTOPARCA_BAGLANTI` ortam değişkeni bağlantı metnini değiştirir. Denemeleri ayrı bir veritabanında yapmak için kullanın.

## Durum

Masaüstü sürüm çalışır durumda. Sırada olabilecek işler: bayilerin kendi girişini yapacağı web sürümü (ASP.NET Core, aynı servislerle), e-fatura bağlantısı, kurulum paketi.

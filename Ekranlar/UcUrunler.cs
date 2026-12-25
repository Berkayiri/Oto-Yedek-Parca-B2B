using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Ürün kataloğu: arama, filtreleme, ekleme, düzenleme, silme ve Excel ile toplu yükleme.</summary>
public class UcUrunler : UserControl
{
    private bool yukleniyor = true;
    private readonly TextBox ara = new() { PlaceholderText = "Parça kodu, OEM no, ad veya marka", Width = 250 };
    private readonly ComboBox marka = Arayuz.Secim(160);
    private readonly ComboBox kategori = Arayuz.Secim(170);
    private readonly CheckBox sadeceKritik = new() { Text = "Kritik stok", AutoSize = true, Margin = new Padding(6, 10, 8, 0) };
    private readonly Label sayi = Arayuz.Etiket("");
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("UrunKodu", "Parça kodu", 95), Arayuz.Kolon("Ad", "Ürün adı", 175), Arayuz.Kolon("Marka", "Marka", 85),
        Arayuz.Kolon("Kategori", "Kategori", 100), Arayuz.Kolon("OemNo", "OEM no", 100), Arayuz.Kolon("RafNo", "Raf", 55),
        Arayuz.Kolon("Fiyat", "Liste fiyatı", 90, Arayuz.Para), Arayuz.Kolon("Stok", "Stok", 85));

    public UcUrunler()
    {
        var araclar = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = Padding.Empty };
        araclar.Controls.Add(Arayuz.AracCubugu(ara, marka, kategori, sadeceKritik,
            Arayuz.Dugme("Ara", Listele, simge: Simge.Ara), Arayuz.Dugme("Temizle", Temizle, ikincil: true)));
        var dugmeler = new List<Control>();
        if (Oturum.UrunDuzenleyebilir)
            dugmeler.AddRange([
                Arayuz.Dugme("Yeni ürün", () => DetayAc(null), simge: Simge.Ekle),
                Arayuz.Dugme("Düzenle", Duzenle, ikincil: true, Simge.Duzenle),
                Arayuz.Dugme("Sil", Sil, ikincil: true, Simge.Sil),
                Arayuz.Dugme("Excel'den yükle", ExceldenYukle, ikincil: true, Simge.IceAl),
                Arayuz.Dugme("Şablon indir", SablonIndir, ikincil: true)]);
        dugmeler.AddRange([Arayuz.ExcelDugmesi(tablo, "Urunler"), sayi]);
        araclar.Controls.Add(Arayuz.AracCubugu([.. dugmeler]));
        Arayuz.Sayfa(this, "Ürünler", araclar, tablo);

        ara.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Listele(); } };
        marka.SelectedIndexChanged += (_, _) => Listele();
        kategori.SelectedIndexChanged += (_, _) => Listele();
        sadeceKritik.CheckedChanged += (_, _) => Listele();
        tablo.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && Oturum.UrunDuzenleyebilir) Duzenle(); };
        // Stok rozeti: kırmızı tükendi, turuncu kritik, yeşil yeterli
        Arayuz.RozetSutunu(tablo, "Stok", d => d is StokBilgisi s ? UrunGorunumu.StokRozeti(s.Stok, s.KritikStok) : null);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SecenekleriYukle();
        Listele();
    }

    private void SecenekleriYukle()
    {
        yukleniyor = true;
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            marka.DisplayMember = kategori.DisplayMember = nameof(Secenek.Ad);
            marka.DataSource = db.Markalar.OrderBy(m => m.Ad).Select(m => new Secenek(m.Id, m.Ad)).ToList()
                .Prepend(new Secenek(0, "Tüm markalar")).ToList();
            kategori.DataSource = db.Kategoriler.OrderBy(k => k.Ad).Select(k => new Secenek(k.Id, k.Ad)).ToList()
                .Prepend(new Secenek(0, "Tüm kategoriler")).ToList();
        }, "Marka ve kategoriler yüklenemedi.");
        yukleniyor = false;
    }

    private void Listele()
    {
        if (yukleniyor)
            return;
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var sorgu = UrunServisi.Ara(db.Urunler.AsNoTracking(), ara.Text);
            int markaId = (marka.SelectedItem as Secenek)?.Id ?? 0;
            int kategoriId = (kategori.SelectedItem as Secenek)?.Id ?? 0;
            if (markaId > 0) sorgu = sorgu.Where(u => u.MarkaId == markaId);
            if (kategoriId > 0) sorgu = sorgu.Where(u => u.KategoriId == kategoriId);
            if (sadeceKritik.Checked) sorgu = sorgu.Where(u => u.Stok < u.KritikStok);

            var liste = sorgu.OrderBy(u => u.UrunKodu).Select(u => new Satir(u.Id, u.UrunKodu, u.Ad,
                u.Marka == null ? "" : u.Marka.Ad, u.Kategori == null ? "" : u.Kategori.Ad, u.OemNo, u.RafNo, u.Fiyat,
                new StokBilgisi(u.Stok, u.KritikStok))).ToList();
            tablo.DataSource = liste;
            sayi.Text = $"{liste.Count:N0} ürün";
        }, "Ürünler listelenemedi. Veritabanı bağlantısını kontrol edin.");
    }

    private void Temizle()
    {
        yukleniyor = true;
        ara.Clear();
        if (marka.Items.Count > 0) marka.SelectedIndex = 0;
        if (kategori.Items.Count > 0) kategori.SelectedIndex = 0;
        sadeceKritik.Checked = false;
        yukleniyor = false;
        Listele();
    }

    private Satir? Secili()
    {
        if (tablo.CurrentRow?.DataBoundItem is Satir satir)
            return satir;
        Arayuz.Uyari(this, "Önce listeden bir ürün seçin.");
        return null;
    }

    private void Duzenle() { if (Secili() is { } satir) DetayAc(satir.Id); }

    private void DetayAc(int? urunId)
    {
        using var form = new FrmUrunDetay(urunId);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        SecenekleriYukle();
        Listele();
        Arayuz.Basari(this, "Ürün kaydedildi.");
    }

    private void Sil()
    {
        if (Secili() is not { } satir || !Arayuz.Onay(this, $"{satir.UrunKodu} kodlu ürün silinsin mi?"))
            return;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new UrunServisi(db).Sil(satir.Id);
        }, "Ürün silinemedi."))
        {
            Listele();
            Arayuz.Basari(this, $"{satir.UrunKodu} silindi.");
        }
    }

    private void ExceldenYukle()
    {
        using var pencere = new OpenFileDialog { Filter = "Excel dosyası (*.xlsx)|*.xlsx" };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;
        List<UrunSatiri> satirlar = [];
        if (!Arayuz.Calistir(this, () => satirlar = ExcelServisi.UrunleriOku(pencere.FileName),
                "Excel dosyası okunamadı. Dosya Excel'de açıksa kapatıp tekrar deneyin."))
            return;
        if (!Arayuz.Onay(this, $"{satirlar.Count} ürün okundu. Aynı parça koduna sahip ürünler güncellenecek. Devam edilsin mi?"))
            return;
        (int Eklenen, int Guncellenen) sonuc = default;
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            sonuc = new UrunServisi(db).TopluKaydet(satirlar);
        }, "Ürünler yüklenemedi."))
        {
            SecenekleriYukle();
            Listele();
            Arayuz.Basari(this, $"{sonuc.Eklenen} ürün eklendi, {sonuc.Guncellenen} ürün güncellendi.");
        }
    }

    private void SablonIndir()
    {
        using var pencere = new SaveFileDialog { Filter = "Excel dosyası (*.xlsx)|*.xlsx", FileName = "UrunSablonu.xlsx" };
        if (pencere.ShowDialog(this) == DialogResult.OK &&
            Arayuz.Calistir(this, () => ExcelServisi.UrunSablonuYaz(pencere.FileName), "Şablon kaydedilemedi."))
            Arayuz.Basari(this, "Şablon kaydedildi.");
    }

    private sealed record Secenek(int Id, string Ad);
    private sealed record Satir(int Id, string UrunKodu, string Ad, string Marka, string Kategori, string OemNo, string RafNo,
        decimal Fiyat, StokBilgisi Stok);

    private sealed record StokBilgisi(int Stok, int KritikStok)
    {
        public override string ToString() => Stok.ToString(); // Excel'e yalnızca adet yazılsın
    }
}

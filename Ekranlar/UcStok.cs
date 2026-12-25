using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Mal kabulü (stok girişi) ve ürünün stok hareketleri.</summary>
public class UcStok : UserControl
{
    private readonly ComboBox urunler = Arayuz.Secim(420);
    private readonly NumericUpDown miktar = Arayuz.Sayi(1, 1_000_000);
    private readonly TextBox aciklama = new() { Width = 205, MaxLength = 200, PlaceholderText = "Mal kabul açıklaması" };
    private readonly Label eldekiStok = Arayuz.Etiket("", kalin: true);
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Tarih", "Tarih", 85, "dd.MM.yyyy HH:mm"), Arayuz.Kolon("Tip", "Hareket", 70),
        Arayuz.Kolon("Miktar", "Miktar", 70, "N0"), Arayuz.Kolon("Aciklama", "Açıklama", 180),
        Arayuz.Kolon("SiparisNo", "Sipariş no", 140));

    public UcStok()
    {
        var araclar = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Ürün"), urunler, eldekiStok), 0, 0);
        araclar.Controls.Add(Arayuz.AracCubugu(Arayuz.Etiket("Giriş miktarı"), miktar, aciklama,
            Arayuz.Dugme("Mal kabulü kaydet", MalKabul, simge: Simge.Kaydet), Arayuz.ExcelDugmesi(tablo, "StokHareketleri")), 0, 1);
        Arayuz.Sayfa(this, "Stok Hareketleri", araclar, tablo);
        Arayuz.RozetSutunu(tablo, "Tip", t => (string?)t == "Giriş"
            ? ("Giriş", Tema.BasariAcik, Tema.Basari) : ("Çıkış", Tema.HataAcik, Tema.Hata));
        // Kutuya yazmaya başlayınca ürünü bulur
        urunler.DropDownStyle = ComboBoxStyle.DropDown;
        urunler.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        urunler.AutoCompleteSource = AutoCompleteSource.ListItems;
        urunler.SelectedIndexChanged += (_, _) => { if (!DesignMode) Listele(); };
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            Arayuz.Calistir(this, () =>
            {
                using var db = new AppDbContext();
                urunler.DisplayMember = nameof(UrunSecenegi.Ad);
                urunler.DataSource = db.Urunler.AsNoTracking().OrderBy(u => u.UrunKodu)
                    .Select(u => new UrunSecenegi(u.Id, u.UrunKodu + " · " + u.Ad)).ToList();
            }, "Ürünler yüklenemedi.");
    }

    private void Listele()
    {
        if (urunler.SelectedItem is not UrunSecenegi urun)
            return;
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var secim = db.Urunler.AsNoTracking().SingleOrDefault(u => u.Id == urun.Id)
                ?? throw new IslemUyarisi("Ürün bulunamadı.");
            eldekiStok.Text = $"Mevcut stok {secim.Stok:N0} adet";
            eldekiStok.ForeColor = secim.Stok < secim.KritikStok ? Tema.Hata : Tema.Basari;
            tablo.DataSource = db.StokHareketleri.AsNoTracking().Where(h => h.UrunId == urun.Id)
                .OrderByDescending(h => h.Tarih).ThenByDescending(h => h.Id)
                .Select(h => new
                {
                    h.Tarih, Tip = h.HareketTipi == StokHareketTipi.Giris ? "Giriş" : "Çıkış",
                    h.Miktar, h.Aciklama, SiparisNo = h.Siparis == null ? "" : h.Siparis.SiparisNo
                }).ToList();
        }, "Stok hareketleri yüklenemedi.");
    }

    private void MalKabul()
    {
        if (urunler.SelectedItem is not UrunSecenegi urun)
        {
            Arayuz.Uyari(this, "Mal kabulü için bir ürün seçin.");
            return;
        }
        if (string.IsNullOrWhiteSpace(miktar.Text))
        {
            Arayuz.Uyari(this, "Giriş miktarını girin.");
            miktar.Focus();
            return;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new StokServisi(db).MalKabul(urun.Id, (int)miktar.Value, aciklama.Text);
        }, "Stok girişi kaydedilemedi."))
        {
            miktar.Value = 1;
            aciklama.Clear();
            Listele();
            Arayuz.Basari(this, "Stok girişi kaydedildi.");
        }
    }

    private sealed record UrunSecenegi(int Id, string Ad);
}

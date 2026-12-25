using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Parça adı / kodu / OEM no ve zincirleme Araç Marka -> Model -> Yıl filtreleriyle
/// arama yapan, sonuçları ürün görselli kartlar halinde gösteren ve seçili ürünün
/// muadillerini yan panelde listeleyen Gelişmiş Arama ekranı.
/// </summary>
public class UcGelismisArama : UserControl
{
    private const int SolPanelMinGenislik = 360;
    private const int SagPanelMinGenislik = 260;

    private bool filtrelerYukleniyor;
    private bool bolucuAyarlandi;
    private int? seciliUrunId;
    private Panel? seciliKart;
    private List<Kampanya> aktifKampanyalar = [];

    private readonly SplitContainer bolucu = new()
    {
        Dock = DockStyle.Fill,
        Orientation = Orientation.Vertical,
        SplitterWidth = 8,
        BackColor = Tema.Zemin
    };

    private readonly TextBox txtAra = new() { PlaceholderText = "Ürün adı, parça kodu veya OEM no...", Width = 225, Font = Tema.FontNormal };
    private readonly ComboBox cmbBayi = Arayuz.Secim(225);
    private readonly ComboBox cmbAracMarka = Arayuz.Secim(155);
    private readonly ComboBox cmbAracModel = Arayuz.Secim(155);
    private readonly ComboBox cmbYil = Arayuz.Secim(105);

    private readonly Label lblSonucSayisi = new()
    {
        Text = "0 parça bulundu",
        Font = Tema.FontAltBaslik,
        ForeColor = Tema.AnaRenk,
        AutoSize = true,
        Margin = new Padding(4, 6, 4, 4)
    };

    private readonly FlowLayoutPanel flpSonuclar = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        BackColor = Tema.Zemin,
        Padding = new Padding(0, 4, 8, 8)
    };

    private readonly Label lblSeciliBaslik = new()
    {
        Text = "Muadilleri görmek için bir parça seçin",
        Font = Tema.FontKalin,
        ForeColor = Tema.AnaRenk,
        AutoSize = true,
        Margin = new Padding(4, 6, 4, 4)
    };

    private readonly DataGridView dgvMuadiller = Arayuz.Tablo(
        Arayuz.Kolon("UrunKodu", "Parça kodu", 85),
        Arayuz.Kolon("Ad", "Ürün adı", 130),
        Arayuz.Kolon("MarkaAdi", "Marka", 75),
        Arayuz.Kolon("NetFiyat", "Net fiyat", 80, Arayuz.Para),
        Arayuz.Kolon("StokDurumu", "Stok", 75));

    private readonly DataGridView dgvUyumluAraclar = Arayuz.Tablo(
        Arayuz.Kolon("Marka", "Marka", 85),
        Arayuz.Kolon("Model", "Model", 85),
        Arayuz.Kolon("Yillar", "Yıl aralığı", 75),
        Arayuz.Kolon("Motor", "Motor", 95));

    public UcGelismisArama()
    {
        // Filtre çubukları (2 satır)
        var filtreSatir1 = Arayuz.AracCubugu(
            Arayuz.Etiket("Arama:", kalin: true), txtAra,
            Arayuz.Etiket("Bayi fiyatı:"), cmbBayi,
            Arayuz.Dugme("Ara", Ara),
            Arayuz.Dugme("Temizle", Temizle, ikincil: true));

        var filtreSatir2 = Arayuz.AracCubugu(
            Arayuz.Etiket("Araç Marka:"), cmbAracMarka,
            Arayuz.Etiket("Model:"), cmbAracModel,
            Arayuz.Etiket("Yıl:"), cmbYil,
            lblSonucSayisi);

        var ustPanel = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 1, RowCount = 2 };
        ustPanel.Controls.Add(filtreSatir1, 0, 0);
        ustPanel.Controls.Add(filtreSatir2, 0, 1);

        // Sol: Ürün görselli kart listesi | Sağ: Muadiller + Uyumlu Araçlar
        bolucu.Panel1.Controls.Add(flpSonuclar);

        var sagDuzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Tema.Zemin };
        sagDuzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sagDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        sagDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        sagDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        sagDuzen.Controls.Add(lblSeciliBaslik, 0, 0);
        sagDuzen.Controls.Add(dgvMuadiller, 0, 1);
        sagDuzen.Controls.Add(Arayuz.Etiket("Uyumlu Araçlar", kalin: true), 0, 2);
        sagDuzen.Controls.Add(dgvUyumluAraclar, 0, 3);
        bolucu.Panel2.Controls.Add(sagDuzen);

        Arayuz.Sayfa(this, "Gelişmiş Parça ve Araç Arama", ustPanel, bolucu);

        // Kontrol boyutlandıktan sonra min genişlikleri ve orantılı bölmeyi güvenle ayarla
        bolucu.SizeChanged += (_, _) => BolucuAyarla();

        // Kart genişliklerini panel boyutuna uydur
        flpSonuclar.SizeChanged += (_, _) => KartGenislikleriniGuncelle();

        // Olay bağlantıları
        txtAra.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Ara();
            }
        };
        cmbBayi.SelectedIndexChanged += (_, _) => { if (!filtrelerYukleniyor) Ara(); };
        cmbAracMarka.SelectedIndexChanged += (_, _) =>
        {
            if (filtrelerYukleniyor) return;
            ModelleriYukle();
            Ara();
        };
        cmbAracModel.SelectedIndexChanged += (_, _) =>
        {
            if (filtrelerYukleniyor) return;
            YillariYukle();
            Ara();
        };
        cmbYil.SelectedIndexChanged += (_, _) => { if (!filtrelerYukleniyor) Ara(); };

        dgvMuadiller.CellFormatting += DgvMuadiller_CellFormatting;
    }

    private void DgvMuadiller_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null)
            return;
        if (dgvMuadiller.Rows[e.RowIndex].DataBoundItem is not MuadilSatiri satir)
            return;

        string kolon = dgvMuadiller.Columns[e.ColumnIndex].Name;
        if (kolon == "NetFiyat")
        {
            e.CellStyle.ForeColor = Tema.Basari;
            e.CellStyle.Font = Tema.FontKalin;
        }
        else if (kolon == "StokDurumu")
        {
            e.CellStyle.Font = Tema.FontRozet;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            (e.CellStyle.BackColor, e.CellStyle.ForeColor) = StokRozetRenkleri(satir.Stok);
        }
    }

    private void BolucuAyarla()
    {
        int minToplam = SolPanelMinGenislik + SagPanelMinGenislik + bolucu.SplitterWidth;
        if (bolucu.Width < minToplam)
            return;

        int maxMesafe = bolucu.Width - SagPanelMinGenislik - bolucu.SplitterWidth;
        int hedefMesafe = Math.Clamp((int)(bolucu.Width * 0.62), SolPanelMinGenislik, maxMesafe);

        if (!bolucuAyarlandi)
        {
            bolucu.SplitterDistance = hedefMesafe;
            bolucu.Panel1MinSize = SolPanelMinGenislik;
            bolucu.Panel2MinSize = SagPanelMinGenislik;
            bolucuAyarlandi = true;
        }
        else if (bolucu.Width > 700)
        {
            bolucu.SplitterDistance = hedefMesafe;
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        BolucuAyarla();

        filtrelerYukleniyor = true;
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            aktifKampanyalar = new FiyatHesaplamaServisi(db).AktifKampanyalariGetir();

            // Bayileri yükle (bayi seçilirse net fiyat o bayiye göre hesaplanır)
            var bayiler = db.Bayiler.AsNoTracking()
                .Include(b => b.IskontoGrubu)
                .Where(b => b.Aktif)
                .OrderBy(b => b.Unvan)
                .ToList();
            var bayiListe = new List<BayiSecimi> { new(null, "Bayi seçilmedi (Liste fiyatı)") };
            bayiListe.AddRange(bayiler.Select(b => new BayiSecimi(b,
                b.IskontoGrubu != null ? $"{b.Unvan} ({b.IskontoGrubu.Ad} %{b.IskontoGrubu.IskontoOrani:0.##})" : b.Unvan)));
            cmbBayi.DisplayMember = nameof(BayiSecimi.Ad);
            cmbBayi.DataSource = bayiListe;

            // Araç markalarını yükle
            var markalar = db.AracMarkalari.AsNoTracking()
                .OrderBy(m => m.Ad)
                .Select(m => new IdAd(m.Id, m.Ad))
                .ToList();
            markalar.Insert(0, new IdAd(0, "Tüm markalar"));
            cmbAracMarka.DisplayMember = nameof(IdAd.Ad);
            cmbAracMarka.DataSource = markalar;
        }, "Arama filtreleri yüklenemedi.");

        ModelleriYukle();
        filtrelerYukleniyor = false;
        Ara();
    }

    /// <summary>
    /// Zincirleme filtre 1 -> 2: Seçilen araç markasına göre modelleri doldurur.
    /// </summary>
    private void ModelleriYukle()
    {
        bool oncekiDurum = filtrelerYukleniyor;
        filtrelerYukleniyor = true;
        try
        {
            int markaId = (cmbAracMarka.SelectedItem as IdAd)?.Id ?? 0;
            using var db = new AppDbContext();
            var modeller = new List<IdAd> { new(0, "Tüm modeller") };
            if (markaId > 0)
            {
                modeller.AddRange(db.AracModelleri.AsNoTracking()
                    .Where(m => m.AracMarkaId == markaId)
                    .OrderBy(m => m.Ad)
                    .Select(m => new IdAd(m.Id, m.Ad)));
            }
            cmbAracModel.DisplayMember = nameof(IdAd.Ad);
            cmbAracModel.DataSource = modeller;
            cmbAracModel.Enabled = markaId > 0;
        }
        finally
        {
            YillariYukle();
            filtrelerYukleniyor = oncekiDurum;
        }
    }

    /// <summary>
    /// Zincirleme filtre 2 -> 3: Seçilen modele uyumlu yıl aralığını combobox'a doldurur.
    /// </summary>
    private void YillariYukle()
    {
        int modelId = (cmbAracModel.SelectedItem as IdAd)?.Id ?? 0;
        var yillar = new List<IdAd> { new(0, "Tüm yıllar") };

        if (modelId > 0)
        {
            using var db = new AppDbContext();
            var araliklar = db.UrunAraclar.AsNoTracking()
                .Where(ua => ua.AracModelId == modelId)
                .Select(ua => new { ua.BaslangicYili, ua.BitisYili })
                .ToList();

            int minYil = araliklar.Count > 0 ? araliklar.Min(a => a.BaslangicYili) : 2005;
            int maxYil = araliklar.Count > 0 ? araliklar.Max(a => a.BitisYili) : DateTime.Today.Year;
            for (int y = maxYil; y >= minYil; y--)
                yillar.Add(new IdAd(y, y.ToString()));
        }
        else
        {
            for (int y = DateTime.Today.Year; y >= 2005; y--)
                yillar.Add(new IdAd(y, y.ToString()));
        }

        cmbYil.DisplayMember = nameof(IdAd.Ad);
        cmbYil.DataSource = yillar;
    }

    private void Temizle()
    {
        filtrelerYukleniyor = true;
        txtAra.Clear();
        if (cmbAracMarka.Items.Count > 0) cmbAracMarka.SelectedIndex = 0;
        ModelleriYukle();
        filtrelerYukleniyor = false;
        Ara();
    }

    /// <summary>
    /// EF Core LINQ ile metin (ürün adı, parça kodu, OEM no) ve araç uyumluluğu
    /// (marka, model, yıl) filtrelerini tek sorguda birleştirerek uyumlu parçaları getirir.
    /// </summary>
    private void Ara() => Arayuz.Calistir(this, () =>
    {
        using var db = new AppDbContext();
        aktifKampanyalar = new FiyatHesaplamaServisi(db).AktifKampanyalariGetir();

        string aranan = txtAra.Text.Trim();
        int markaId = (cmbAracMarka.SelectedItem as IdAd)?.Id ?? 0;
        int modelId = (cmbAracModel.SelectedItem as IdAd)?.Id ?? 0;
        int yil = (cmbYil.SelectedItem as IdAd)?.Id ?? 0;
        var seciliBayi = (cmbBayi.SelectedItem as BayiSecimi)?.Bayi;

        // 1. Temel ürün sorgusu: Marka ve araç uyumluluk kayıtlarını Include ile yüklüyoruz.
        IQueryable<Urun> sorgu = db.Urunler.AsNoTracking()
            .Include(u => u.Marka)
            .Include(u => u.UrunAraclar)
                .ThenInclude(ua => ua.AracModel)
                    .ThenInclude(m => m.AracMarka);

        // 2. Metin filtresi: Ürün adı, parça kodu veya OEM numarası içinde arar.
        if (aranan.Length > 0)
        {
            sorgu = sorgu.Where(u =>
                u.Ad.Contains(aranan) ||
                u.UrunKodu.Contains(aranan) ||
                u.OemNo.Contains(aranan));
        }

        // 3. Zincirleme araç uyumluluğu filtresi (Any ile çoktan-çoğa UrunArac ara tablosu sorgulanır):
        //    - Yalnızca Marka seçiliyse: o markanın herhangi bir modeline uyan parçalar
        //    - Marka + Model seçiliyse: o modele uyan parçalar
        //    - Yıl da seçiliyse: seçilen yılın [BaslangicYili, BitisYili] aralığında kaldığı kayıtlar
        if (markaId > 0 || modelId > 0 || yil > 0)
        {
            sorgu = sorgu.Where(u => u.UrunAraclar.Any(ua =>
                (markaId == 0 || ua.AracModel.AracMarkaId == markaId) &&
                (modelId == 0 || ua.AracModelId == modelId) &&
                (yil == 0 || (ua.BaslangicYili <= yil && ua.BitisYili >= yil))));
        }

        var sonuclar = sorgu.OrderBy(u => u.Ad).ThenBy(u => u.UrunKodu).ToList();

        lblSonucSayisi.Text = $"{sonuclar.Count} parça bulundu";
        lblSonucSayisi.ForeColor = sonuclar.Count > 0 ? Tema.Vurgu : Tema.Hata;

        KartlariCiz(sonuclar, seciliBayi);

        // Sonuç varsa ilk parçanın muadillerini otomatik göster, yoksa sağ listeleri temizle.
        if (sonuclar.Count > 0)
        {
            var ilk = sonuclar.FirstOrDefault(u => u.Id == seciliUrunId) ?? sonuclar[0];
            UrunSec(ilk, seciliBayi);
        }
        else
        {
            seciliUrunId = null;
            lblSeciliBaslik.Text = "Sonuç bulunamadı";
            dgvMuadiller.DataSource = new List<MuadilSatiri>();
            dgvUyumluAraclar.DataSource = new List<UyumluAracSatiri>();
        }
    }, "Parça araması yapılamadı.");

    private void KartlariCiz(List<Urun> urunler, Bayi? bayi)
    {
        flpSonuclar.SuspendLayout();
        foreach (Control c in flpSonuclar.Controls)
            c.Dispose();
        flpSonuclar.Controls.Clear();
        seciliKart = null;

        if (urunler.Count == 0)
        {
            flpSonuclar.Controls.Add(new Label
            {
                Text = "Henüz kayıt yok veya arama kriterlerine uygun parça bulunamadı.",
                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                ForeColor = Tema.SolukMetin,
                AutoSize = true,
                Padding = new Padding(12, 24, 12, 12)
            });
            flpSonuclar.ResumeLayout();
            return;
        }

        int kartGenislik = Math.Max(340, flpSonuclar.ClientSize.Width - 28);
        foreach (var urun in urunler)
        {
            var fiyat = FiyatHesaplamaServisi.Hesapla(bayi, urun, aktifKampanyalar);
            var kart = UrunKartiOlustur(urun, fiyat, bayi, kartGenislik);
            flpSonuclar.Controls.Add(kart);
        }

        flpSonuclar.ResumeLayout();
    }

    private Panel UrunKartiOlustur(Urun urun, FiyatSonucu fiyat, Bayi? bayi, int genislik)
    {
        var kart = new Panel
        {
            Width = genislik,
            Height = 98,
            BackColor = Tema.KartZemini,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(10, 8, 10, 8),
            Cursor = Cursors.Hand,
            Tag = urun.Id
        };

        // Sol turuncu vurgu çubuğu (sadece seçili kartta görünür)
        var secimCubugu = new Panel
        {
            Name = "__SecimCubugu",
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = urun.Id == seciliUrunId ? Tema.Vurgu : Color.Transparent
        };
        kart.Controls.Add(secimCubugu);

        // Sol küçük ürün görseli
        var pic = new PictureBox
        {
            Image = GorselYardimcisi.UrunGorseliYukle(urun.GorselYolu, 96, 72),
            Size = new Size(96, 72),
            Location = new Point(14, 12),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Tema.Zemin
        };
        kart.Controls.Add(pic);

        // Orta bilgi bloğu
        var lblAd = new Label
        {
            Text = $"{urun.Ad}  ({urun.UrunKodu})",
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.AnaRenk,
            Location = new Point(122, 8),
            AutoSize = true
        };
        kart.Controls.Add(lblAd);

        string markaMetni = urun.Marka?.Ad ?? "—";
        string oemMetni = string.IsNullOrWhiteSpace(urun.OemNo) ? "OEM: —" : $"OEM: {urun.OemNo}";
        string aracOzeti = urun.UrunAraclar.Count > 0
            ? string.Join(", ", urun.UrunAraclar.Take(2).Select(ua => $"{ua.AracModel.AracMarka.Ad} {ua.AracModel.Ad}")) +
              (urun.UrunAraclar.Count > 2 ? $" +{urun.UrunAraclar.Count - 2}" : "")
            : "Genel uyumlu";

        var lblDetay = new Label
        {
            Text = $"{markaMetni}  ·  {oemMetni}  ·  {aracOzeti}",
            Font = Tema.FontKucuk,
            ForeColor = Tema.SolukMetin,
            Location = new Point(122, 32),
            AutoSize = true
        };
        kart.Controls.Add(lblDetay);

        // Fiyat şeridi (üstü çizili liste + kalın yeşil net + indirim rozeti + KAMPANYA etiketi)
        var fiyatSeridi = Arayuz.FiyatSeridiOlustur(
            fiyat.ListeFiyati, fiyat.NetFiyat, fiyat.ToplamIndirimOrani, fiyat.KampanyaVar, fiyat.KampanyaAdi);
        fiyatSeridi.Location = new Point(122, 58);
        kart.Controls.Add(fiyatSeridi);

        // Sağ üst: Stok durumu renkli rozeti
        var (stokArka, stokYazi) = StokRozetRenkleri(urun.Stok);
        var stokRozet = Arayuz.Rozet(StokDurumuMetni(urun.Stok), stokArka, stokYazi);
        stokRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        kart.Controls.Add(stokRozet);
        stokRozet.Location = new Point(Math.Max(122, genislik - stokRozet.PreferredWidth - 14), 10);

        // Karta veya içindeki herhangi bir kontrole tıklanınca ürünü seç
        void Tikla(object? s, EventArgs e)
        {
            if (seciliKart != null && !seciliKart.IsDisposed)
            {
                seciliKart.BackColor = Tema.KartZemini;
                if (seciliKart.Controls["__SecimCubugu"] is Panel eskiCubuk)
                    eskiCubuk.BackColor = Color.Transparent;
            }
            seciliKart = kart;
            kart.BackColor = Tema.SeciliSatir;
            secimCubugu.BackColor = Tema.Vurgu;
            UrunSec(urun, bayi);
        }

        kart.Click += Tikla;
        foreach (Control alt in kart.Controls)
            alt.Click += Tikla;

        return kart;
    }

    private void KartGenislikleriniGuncelle()
    {
        int genislik = Math.Max(340, flpSonuclar.ClientSize.Width - 28);
        foreach (Control c in flpSonuclar.Controls)
        {
            if (c is Panel p)
                p.Width = genislik;
        }
    }

    /// <summary>
    /// Seçilen ürünün muadillerini (aynı OEM no veya aynı MuadilGrupKodu'na sahip diğer ürünler)
    /// ve uyumlu araç listesini EF Core LINQ ile yükler.
    /// </summary>
    private void UrunSec(Urun secili, Bayi? bayi)
    {
        seciliUrunId = secili.Id;
        lblSeciliBaslik.Text = $"Muadiller — {secili.UrunKodu} · {secili.Ad}";

        using var db = new AppDbContext();
        // Muadil kuralı: Kendisi hariç, aynı OEM numarasına VEYA aynı MuadilGrupKodu'na sahip ürünler muadildir.
        string oem = secili.OemNo.Trim();
        string? grup = string.IsNullOrWhiteSpace(secili.MuadilGrupKodu) ? null : secili.MuadilGrupKodu.Trim();

        List<Urun> muadilUrunler = [];
        if (oem.Length > 0 || grup != null)
        {
            muadilUrunler = db.Urunler.AsNoTracking()
                .Include(u => u.Marka)
                .Where(u => u.Id != secili.Id && (
                    (oem.Length > 0 && u.OemNo == oem) ||
                    (grup != null && u.MuadilGrupKodu == grup)))
                .OrderBy(u => u.Fiyat)
                .ToList();
        }

        dgvMuadiller.DataSource = muadilUrunler.Select(u =>
        {
            var f = FiyatHesaplamaServisi.Hesapla(bayi, u, aktifKampanyalar);
            return new MuadilSatiri(u.UrunKodu, u.Ad, u.Marka?.Ad ?? "", f.NetFiyat, StokDurumuMetni(u.Stok), u.Stok);
        }).ToList();

        dgvUyumluAraclar.DataSource = secili.UrunAraclar
            .OrderBy(ua => ua.AracModel.AracMarka.Ad)
            .ThenBy(ua => ua.AracModel.Ad)
            .Select(ua => new UyumluAracSatiri(
                ua.AracModel.AracMarka.Ad,
                ua.AracModel.Ad,
                $"{ua.BaslangicYili} - {ua.BitisYili}",
                ua.MotorBilgisi))
            .ToList();
    }

    private static string StokDurumuMetni(int stok) => stok switch
    {
        <= 0 => "Tükendi",
        < 10 => $"Kritik ({stok})",
        _ => $"Stokta ({stok})"
    };

    private static (Color Arka, Color Yazi) StokRozetRenkleri(int stok) => stok switch
    {
        <= 0 => (Tema.HataAcik, Tema.Hata),       // Tükendi -> kırmızı
        < 10 => (Tema.UyariAcik, Tema.Uyari),    // Kritik (<10) -> turuncu
        _ => (Tema.BasariAcik, Tema.Basari)      // Stokta -> yeşil
    };

    private sealed record IdAd(int Id, string Ad);
    private sealed record BayiSecimi(Bayi? Bayi, string Ad);
    private sealed record MuadilSatiri(string UrunKodu, string Ad, string MarkaAdi, decimal NetFiyat, string StokDurumu, int Stok);
    private sealed record UyumluAracSatiri(string Marka, string Model, string Yillar, string Motor);
}

using System.Diagnostics;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

public enum BildirimTuru { Basari, Uyari, Hata, Bilgi }

internal static class Arayuz
{
    // Mevcut formlarla geriye dönük uyumluluk için Tema renklerini yönlendiriyoruz.
    internal static Color MenuRengi => Tema.AnaRenk;
    internal static Color Vurgu => Tema.Vurgu;
    internal static Color Zemin => Tema.Zemin;
    internal static Color Metin => Tema.Metin;
    internal const string Para = "#,##0.00 '₺'";
    internal const string Tarih = "dd.MM.yyyy";
    internal const decimal EnYuksekTutar = 9999999999999999.99m;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    internal static string ParaYaz(decimal tutar) => tutar.ToString(Para, Turkce);

    /// <summary>Tıklanınca verilen işi yapan düğme oluşturur.</summary>
    internal static Button Dugme(string metin, Action tikla, bool ikincil = false, string? simge = null)
    {
        var dugme = new TemaDugmesi(metin, ikincil, simge);
        dugme.Click += (_, _) => tikla();
        return dugme;
    }

    /// <summary>Tabloyu Excel dosyası olarak kaydeden hazır düğme.</summary>
    internal static Button ExcelDugmesi(DataGridView tablo, string dosyaAdi) =>
        Dugme("Excel", () => ExcelServisi.TabloyuKaydet(tablo, dosyaAdi), ikincil: true, Simge.Excel);

    internal static Label Etiket(string metin, bool kalin = false) => new()
    {
        Text = metin,
        AutoSize = true,
        Font = kalin ? Tema.FontKalin : Tema.FontNormal,
        ForeColor = Tema.Metin,
        Margin = new Padding(4, 9, 4, 0)
    };

    internal static FlowLayoutPanel AracCubugu(params Control[] kontroller)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Padding = new Padding(0, 4, 0, 6),
            BackColor = Tema.Zemin
        };
        foreach (var kontrol in kontroller)
        {
            // Kutular düğmelerle aynı hizada dursun
            if (kontrol is TextBox or ComboBox or NumericUpDown or DateTimePicker)
                kontrol.Margin = new Padding(3, 7, 6, 3);
            if (kontrol is TextBox or NumericUpDown or DateTimePicker)
                kontrol.Font = Tema.FontNormal;
        }
        panel.Controls.AddRange(kontroller);
        return panel;
    }

    /// <summary>Bütün ekranların ortak düzeni: üstte başlık, altında araç çubuğu, en altta kart içinde içerik.</summary>
    internal static TableLayoutPanel Sayfa(Control konum, string baslik, Control araclar, Control icerik, string? altBaslik = null)
    {
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Zemin,
            Padding = new Padding(24, 16, 24, 16),
            ColumnCount = 1,
            RowCount = 3
        };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var baslikPaneli = new FlowLayoutPanel
        {
            AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new Padding(0, 0, 0, 4)
        };
        baslikPaneli.Controls.Add(new Label
        {
            Text = baslik, Font = Tema.FontBaslik, ForeColor = Tema.AnaRenk, AutoSize = true, Margin = Padding.Empty
        });
        if (altBaslik != null)
            baslikPaneli.Controls.Add(new Label
            {
                Text = altBaslik, Font = Tema.FontNormal, ForeColor = Tema.SolukMetin, AutoSize = true, Margin = new Padding(2, 0, 0, 2)
            });
        duzen.Controls.Add(baslikPaneli, 0, 0);
        duzen.Controls.Add(araclar, 0, 1);
        duzen.Controls.Add(icerik is DataGridView ? Kart(icerik) : icerik, 0, 2);
        konum.Controls.Add(duzen);
        return duzen;
    }

    /// <summary>Verilen kontrolü beyaz, yuvarlak köşeli bir kartın içine koyar.</summary>
    internal static KartPaneli Kart(Control icerik, string? baslik = null)
    {
        var kart = new KartPaneli { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4), Padding = new Padding(8) };
        icerik.Dock = DockStyle.Fill;
        kart.Controls.Add(icerik);
        if (baslik != null)
            kart.Controls.Add(new Label
            {
                Text = baslik, Font = Tema.FontAltBaslik, ForeColor = Tema.AnaRenk, Dock = DockStyle.Top,
                Height = 34, Padding = new Padding(5, 4, 0, 0)
            });
        return kart;
    }

    /// <summary>
    /// Kayıt pencereleri için iki sütunlu düzen: solda alan adı, sağda kutu. En altta düğmeler bulunur.
    /// </summary>
    internal static TableLayoutPanel FormDuzeni(Form form, int etiketGenisligi, (string Baslik, Control Alan)[] alanlar, params Button[] dugmeler)
    {
        form.Font = Tema.FontNormal;
        form.BackColor = Color.White;
        form.StartPosition = FormStartPosition.CenterParent;
        form.MinimizeBox = form.MaximizeBox = false;
        form.ShowInTaskbar = false;
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(22, 16, 22, 12), AutoScroll = true, BackColor = Color.White
        };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, etiketGenisligi));
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var (baslik, alan) in alanlar)
        {
            int satir = duzen.RowCount++;
            bool cokSatirli = alan is TextBox { Multiline: true };
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, cokSatirli ? alan.Height + 10 : 38));
            alan.Font = Tema.FontNormal;
            alan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            duzen.Controls.Add(Etiket(baslik), 0, satir);
            duzen.Controls.Add(alan, 1, satir);
        }
        var altCubuk = AracCubugu(dugmeler);
        altCubuk.BackColor = Color.White;
        int altSatir = duzen.RowCount++;
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.Controls.Add(altCubuk, 1, altSatir);
        form.Controls.Add(duzen);
        if (dugmeler.Length > 0)
            form.AcceptButton = dugmeler[0];
        return duzen;
    }

    internal static DataGridView Tablo(params DataGridViewColumn[] kolonlar)
    {
        var tablo = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
        TabloStili(tablo);
        tablo.Columns.AddRange(kolonlar);
        return tablo;
    }

    internal static void TabloStili(DataGridView tablo)
    {
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.AllowUserToResizeRows = false;
        tablo.RowHeadersVisible = false;
        tablo.MultiSelect = false;
        tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.BackgroundColor = Tema.KartZemini;
        tablo.BorderStyle = BorderStyle.None;
        tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tablo.GridColor = Tema.Kenarlik;
        tablo.EnableHeadersVisualStyles = false;
        tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tablo.ColumnHeadersDefaultCellStyle.BackColor = Tema.ZebraSatir;
        tablo.ColumnHeadersDefaultCellStyle.ForeColor = Tema.IkincilButon;
        tablo.ColumnHeadersDefaultCellStyle.Font = Tema.FontKalin;
        tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.ZebraSatir;
        tablo.ColumnHeadersDefaultCellStyle.SelectionForeColor = Tema.IkincilButon;
        tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        tablo.ColumnHeadersHeight = 38;
        tablo.RowTemplate.Height = 36;
        tablo.DefaultCellStyle.Font = Tema.FontNormal;
        tablo.DefaultCellStyle.ForeColor = Tema.Metin;
        tablo.DefaultCellStyle.BackColor = Tema.KartZemini;
        tablo.DefaultCellStyle.SelectionBackColor = Tema.SeciliSatir;
        tablo.DefaultCellStyle.SelectionForeColor = Tema.AnaRenk;
        tablo.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        // Kaydırırken titremeyi önler (DoubleBuffered özelliği dışarıdan görünmediği için bu yolla açılır)
        typeof(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.SetValue(tablo, true);

        BosListeMesajiBagla(tablo);
    }

    /// <summary>
    /// Tabloda hiç satır olmadığında ortada "Henüz kayıt yok" mesajı gösterir.
    /// </summary>
    private static void BosListeMesajiBagla(DataGridView tablo)
    {
        var bosEtiket = new Label
        {
            Text = "Henüz kayıt yok",
            Font = new Font("Segoe UI", 11, FontStyle.Italic),
            ForeColor = Tema.SolukMetin,
            BackColor = Tema.KartZemini,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false,
            Visible = false
        };
        tablo.Controls.Add(bosEtiket);

        void KonumlaVeGuncelle()
        {
            if (tablo.IsDisposed)
                return;
            int baslikYukseklik = tablo.ColumnHeadersVisible ? tablo.ColumnHeadersHeight : 0;
            bosEtiket.Bounds = new Rectangle(0, baslikYukseklik, tablo.ClientSize.Width,
                Math.Max(0, tablo.ClientSize.Height - baslikYukseklik));
            bosEtiket.Visible = tablo.Rows.Count == 0;
            if (bosEtiket.Visible)
                bosEtiket.BringToFront();
        }

        tablo.DataBindingComplete += (_, _) => KonumlaVeGuncelle();
        tablo.RowsAdded += (_, _) => KonumlaVeGuncelle();
        tablo.RowsRemoved += (_, _) => KonumlaVeGuncelle();
        tablo.SizeChanged += (_, _) => KonumlaVeGuncelle();
        tablo.HandleCreated += (_, _) => KonumlaVeGuncelle();
    }

    internal static DataGridViewTextBoxColumn Kolon(string alan, string baslik, float genislik = 100, string? format = null) => new()
    {
        Name = alan,
        DataPropertyName = alan,
        HeaderText = baslik,
        FillWeight = genislik,
        DefaultCellStyle = new DataGridViewCellStyle
        {
            Format = format ?? "",
            FormatProvider = Turkce,
            // Para ve sayı sütunları sağa yaslanır
            Alignment = format is Para or "N2" or "N0"
                ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft
        },
        HeaderCell = { Style = { Alignment = format is Para or "N2" or "N0"
            ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft } }
    };

    /// <summary>
    /// Bir sütundaki değerleri renkli rozet olarak çizer. Rozetin yazısını ve renklerini verilen metot belirler.
    /// </summary>
    internal static void RozetSutunu(DataGridView tablo, string sutun, Func<object?, (string Metin, Color Zemin, Color Yazi)?> rozet)
    {
        tablo.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || tablo.Columns[e.ColumnIndex].Name != sutun || e.Graphics == null)
                return;
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);
            e.Handled = true;
            if (rozet(e.Value) is not { } r || r.Metin.Length == 0)
                return;
            int genislik = Math.Min(e.CellBounds.Width - 10, TextRenderer.MeasureText(r.Metin, Tema.FontRozet).Width + 14);
            var kutu = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + (e.CellBounds.Height - 23) / 2, genislik, 22);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var yol = Cizim.Yuvarlak(kutu, 11);
            using var firca = new SolidBrush(r.Zemin);
            e.Graphics.FillPath(firca, yol);
            TextRenderer.DrawText(e.Graphics, r.Metin, Tema.FontRozet, kutu, r.Yazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
    }

    internal static ComboBox Secim(int genislik = 215) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = genislik,
        Font = Tema.FontNormal
    };

    internal static NumericUpDown Sayi(decimal enAz, decimal enCok, int basamak = 0) => new()
    {
        Minimum = enAz,
        Maximum = enCok,
        DecimalPlaces = basamak,
        ThousandsSeparator = true,
        Width = 125,
        Font = Tema.FontNormal
    };

    /// <summary>
    /// Ekranda sağ alt köşede kısa süre görünüp otomatik kaybolan bildirim şeridi (toast).
    /// MessageBox yerine kullanıcıyı kesmeden bilgi, başarı, uyarı veya hata gösterir.
    /// </summary>
    internal static void Bildirim(Control sahip, string mesaj, BildirimTuru tur = BildirimTuru.Basari)
    {
        var form = sahip.FindForm();
        if (form == null || form.IsDisposed)
            return;

        // Varsa önceki bildirim şeridini temizle
        foreach (var eski in form.Controls.OfType<Panel>().Where(p => p.Name == "__BildirimSeridi").ToList())
        {
            form.Controls.Remove(eski);
            eski.Dispose();
        }

        var (arkaPlan, simge) = tur switch
        {
            BildirimTuru.Basari => (Tema.Basari, "✓"),
            BildirimTuru.Uyari => (Tema.Uyari, "!"),
            BildirimTuru.Hata => (Tema.Hata, "✕"),
            _ => (Tema.Bilgi, "i")
        };

        var serit = new Panel
        {
            Name = "__BildirimSeridi",
            BackColor = arkaPlan,
            Padding = new Padding(14, 10, 14, 10),
            MaximumSize = new Size(Math.Min(480, Math.Max(260, form.ClientSize.Width - 40)), 120),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right
        };

        var yazi = new Label
        {
            Text = $"{simge}  {mesaj}",
            ForeColor = Color.White,
            Font = Tema.FontKalin,
            AutoSize = true,
            MaximumSize = new Size(Math.Min(440, Math.Max(220, form.ClientSize.Width - 80)), 0)
        };
        serit.Controls.Add(yazi);
        form.Controls.Add(serit);
        serit.PerformLayout();
        serit.Location = new Point(
            Math.Max(12, form.ClientSize.Width - serit.Width - 22),
            Math.Max(12, form.ClientSize.Height - serit.Height - 22));
        serit.BringToFront();

        // Kullanıcı tıklarsa hemen kapansın
        void Kapat()
        {
            if (serit.IsDisposed)
                return;
            form.Controls.Remove(serit);
            serit.Dispose();
        }

        var zamanlayici = new System.Windows.Forms.Timer { Interval = tur == BildirimTuru.Hata ? 4500 : 3200 };
        zamanlayici.Tick += (_, _) =>
        {
            zamanlayici.Stop();
            zamanlayici.Dispose();
            Kapat();
        };
        serit.Click += (_, _) => { zamanlayici.Stop(); zamanlayici.Dispose(); Kapat(); };
        yazi.Click += (_, _) => { zamanlayici.Stop(); zamanlayici.Dispose(); Kapat(); };
        zamanlayici.Start();
    }

    internal static void Basari(Control sahip, string mesaj) => Bildirim(sahip, mesaj, BildirimTuru.Basari);

    internal static void Uyari(Control sahip, string mesaj) => Bildirim(sahip, mesaj, BildirimTuru.Uyari);

    internal static void Hata(Control sahip, string mesaj) => Bildirim(sahip, mesaj, BildirimTuru.Hata);

    internal static bool Onay(Control sahip, string mesaj) =>
        MessageBox.Show(sahip, mesaj, "İşlem onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    internal static bool Calistir(Control sahip, Action islem, string hata)
    {
        try
        {
            islem();
            return true;
        }
        catch (IslemUyarisi ex)
        {
            Uyari(sahip, ex.Message);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Debug.WriteLine(ex);
            Uyari(sahip, "Kayıt başka bir işlemde değişti. Listeyi yenileyip tekrar deneyin.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            Hata(sahip, hata);
        }
        return false;
    }

    /// <summary>
    /// Liste fiyatı (üstü çizili gri), Net fiyat (kalın yeşil), indirim rozeti ("%18 indirim")
    /// ve kampanya varsa turuncu "KAMPANYA" etiketi gösteren şerit oluşturur.
    /// </summary>
    internal static FlowLayoutPanel FiyatSeridiOlustur(decimal listeFiyati, decimal netFiyat,
        decimal toplamIndirimOrani, bool kampanyaVar, string? kampanyaAdi = null)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.Transparent
        };

        if (toplamIndirimOrani > 0)
        {
            panel.Controls.Add(new Label
            {
                Text = ParaYaz(listeFiyati),
                Font = Tema.FontUstuCizili,
                ForeColor = Tema.SolukMetin,
                AutoSize = true,
                Margin = new Padding(0, 3, 6, 0)
            });
        }

        panel.Controls.Add(new Label
        {
            Text = ParaYaz(netFiyat),
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Tema.Basari,
            AutoSize = true,
            Margin = new Padding(0, 1, 8, 0)
        });

        if (toplamIndirimOrani > 0)
        {
            panel.Controls.Add(Rozet($"%{toplamIndirimOrani:0.##} indirim", Tema.BasariAcik, Tema.Basari));
        }

        if (kampanyaVar)
        {
            var rozet = Rozet("KAMPANYA", Tema.Vurgu, Color.White);
            if (!string.IsNullOrWhiteSpace(kampanyaAdi))
            {
                var ipucu = new ToolTip();
                ipucu.SetToolTip(rozet, kampanyaAdi);
            }
            panel.Controls.Add(rozet);
        }

        return panel;
    }

    /// <summary>
    /// Renkli küçük bilgi/durum rozeti (etiket) oluşturur.
    /// </summary>
    internal static Label Rozet(string metin, Color arkaPlan, Color yaziRengi) => new()
    {
        Text = metin,
        Font = Tema.FontRozet,
        BackColor = arkaPlan,
        ForeColor = yaziRengi,
        AutoSize = true,
        Padding = new Padding(6, 2, 6, 2),
        Margin = new Padding(0, 2, 6, 0)
    };
}

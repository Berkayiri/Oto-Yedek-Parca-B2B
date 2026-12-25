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
    internal const string Para = "'₺' #,##0.00";
    internal const string Tarih = "dd.MM.yyyy";
    internal const decimal EnYuksekTutar = 9999999999999999.99m;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    internal static string ParaYaz(decimal tutar) => tutar.ToString(Para, Turkce);

    internal static Button Dugme(string metin, Action tikla, bool ikincil = false)
    {
        var dugme = new Button { Text = metin, AutoSize = true };
        DugmeStili(dugme, ikincil);
        dugme.Click += (_, _) => tikla();
        return dugme;
    }

    internal static void DugmeStili(Button dugme, bool ikincil = false)
    {
        dugme.FlatStyle = FlatStyle.Flat;
        dugme.FlatAppearance.BorderSize = 0;
        dugme.BackColor = ikincil ? Tema.IkincilButon : Tema.Vurgu;
        dugme.FlatAppearance.MouseOverBackColor = ikincil ? Tema.IkincilButonHover : Tema.VurguKoyu;
        dugme.FlatAppearance.MouseDownBackColor = Tema.AnaRenk;
        dugme.ForeColor = Color.White;
        dugme.Font = Tema.FontKalin;
        dugme.Cursor = Cursors.Hand;
        dugme.Padding = new Padding(12, 0, 12, 0);
        dugme.MinimumSize = new Size(0, 34);
    }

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
            BackColor = Color.Transparent
        };
        panel.Controls.AddRange(kontroller);
        return panel;
    }

    internal static TableLayoutPanel Sayfa(Control konum, string baslik, Control araclar, Control icerik)
    {
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.Zemin,
            Padding = new Padding(22, 18, 22, 18),
            ColumnCount = 1,
            RowCount = 3
        };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(new Label
        {
            Text = baslik,
            Font = Tema.FontBaslik,
            ForeColor = Tema.AnaRenk,
            AutoSize = true
        }, 0, 0);
        duzen.Controls.Add(araclar, 0, 1);
        duzen.Controls.Add(icerik, 0, 2);
        konum.Controls.Add(duzen);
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
        tablo.ColumnHeadersDefaultCellStyle.BackColor = Tema.AnaRenk;
        tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tablo.ColumnHeadersDefaultCellStyle.Font = Tema.FontKalin;
        tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.AnaRenk;
        tablo.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        tablo.ColumnHeadersHeight = 38;
        tablo.RowTemplate.Height = 34;
        tablo.DefaultCellStyle.Font = Tema.FontNormal;
        tablo.DefaultCellStyle.ForeColor = Tema.Metin;
        tablo.DefaultCellStyle.BackColor = Tema.KartZemini;
        tablo.DefaultCellStyle.SelectionBackColor = Tema.SeciliSatir;
        tablo.DefaultCellStyle.SelectionForeColor = Tema.AnaRenk;
        tablo.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        tablo.AlternatingRowsDefaultCellStyle.BackColor = Tema.ZebraSatir;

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
            FormatProvider = Turkce
        }
    };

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

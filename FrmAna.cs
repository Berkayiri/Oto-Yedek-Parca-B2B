namespace OtoParcaB2B;

public class FrmAna : Form
{
    private readonly Panel icerik = new() { Dock = DockStyle.Fill, BackColor = Tema.Zemin };
    private readonly FlowLayoutPanel menu = new()
    {
        Dock = DockStyle.Left,
        Width = 205,
        BackColor = Tema.AnaRenk,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        Padding = new Padding(10, 12, 10, 12)
    };
    private Button? seciliDugme;

    public FrmAna()
    {
        Text = "ParçaHattı B2B — Oto Yedek Parça Yönetim Sistemi";
        Font = Tema.FontNormal;
        ForeColor = Tema.Metin;
        BackColor = Tema.Zemin;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 760);
        MinimumSize = new Size(1080, 640);
        Controls.Add(icerik);
        Controls.Add(menu);

        // Sol üst logo / başlık
        var logoPanel = new Panel { Size = new Size(185, 68), BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, 8) };
        logoPanel.Controls.Add(new Label
        {
            Text = "ParçaHattı B2B",
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(4, 10),
            AutoSize = true
        });
        logoPanel.Controls.Add(new Label
        {
            Text = "Oto Yedek Parça Sistemi",
            Font = Tema.FontKucuk,
            ForeColor = Tema.Vurgu,
            Location = new Point(6, 38),
            AutoSize = true
        });
        menu.Controls.Add(logoPanel);

        // İstenen sıra ve isimlerle sabit sol menü
        MenuEkle("🏠  Ana Sayfa", () => new UcAnaSayfa());
        MenuEkle("📦  Ürünler", () => new FrmUrunler());
        MenuEkle("🔍  Gelişmiş Arama", () => new UcGelismisArama());
        MenuEkle("🏢  Bayiler", () => new UcBayiler());
        MenuEkle("🏷️  İskonto Grupları", () => new UcIskontoGruplari());
        MenuEkle("🔥  Kampanyalar", () => new UcKampanyalar());
        MenuEkle("🧾  Siparişler", () => new UcSiparisler());
        MenuEkle("📊  Stok", () => new UcStok());
        MenuEkle("💳  Cari Hesap", () => new UcCariHesap());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && menu.Controls.Count > 1 && menu.Controls[1] is Button ilkDugme)
            ilkDugme.PerformClick();
    }

    private void MenuEkle(string ad, Func<UserControl> olustur)
    {
        var dugme = new Button
        {
            Text = ad,
            Width = 183,
            Height = 42,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(1, 3, 1, 3),
            Padding = new Padding(12, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Tema.AnaRenk,
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = Tema.FontKalin,
            Cursor = Cursors.Hand
        };
        dugme.FlatAppearance.BorderSize = 0;
        dugme.FlatAppearance.MouseOverBackColor = Tema.AnaRenkAcik;
        dugme.FlatAppearance.MouseDownBackColor = Tema.VurguKoyu;

        dugme.Click += (_, _) =>
        {
            if (seciliDugme == dugme)
                return;

            if (icerik.Controls.Count > 0)
                icerik.Controls[0].Dispose();

            if (seciliDugme != null)
            {
                seciliDugme.BackColor = Tema.AnaRenk;
                seciliDugme.ForeColor = Color.FromArgb(226, 232, 240);
                seciliDugme.FlatAppearance.MouseOverBackColor = Tema.AnaRenkAcik;
            }

            seciliDugme = dugme;
            dugme.BackColor = Tema.Vurgu;
            dugme.ForeColor = Color.White;
            dugme.FlatAppearance.MouseOverBackColor = Tema.Vurgu;

            var sayfa = olustur();
            sayfa.Dock = DockStyle.Fill;
            icerik.Controls.Add(sayfa);
        };
        menu.Controls.Add(dugme);
    }
}

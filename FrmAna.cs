namespace OtoParcaB2B;

public class FrmAna : Form
{
    private readonly Panel icerik = new() { Dock = DockStyle.Fill };
    private readonly FlowLayoutPanel menu = new()
    {
        Dock = DockStyle.Left, Width = 185, BackColor = Arayuz.MenuRengi,
        FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(10)
    };
    private Button? seciliDugme;

    public FrmAna()
    {
        Text = "ParçaHattı B2B";
        Font = new Font("Segoe UI", 10);
        ForeColor = Arayuz.Metin;
        BackColor = Arayuz.Zemin;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1200, 710);
        MinimumSize = new Size(1060, 600);
        Controls.Add(icerik);
        Controls.Add(menu);

        menu.Controls.Add(new Label
        {
            Text = "ParçaHattı B2B", Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.White, Size = new Size(165, 65), TextAlign = ContentAlignment.MiddleCenter
        });
        MenuEkle("Ana Sayfa", () => new UcAnaSayfa());
        MenuEkle("Ürünler", () => new FrmUrunler());
        MenuEkle("Bayiler", () => new UcBayiler());
        MenuEkle("Siparişler", () => new UcSiparisler());
        MenuEkle("Stok", () => new UcStok());
        MenuEkle("Cari Hesap", () => new UcCariHesap());
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
            ((Button)menu.Controls[1]).PerformClick();
    }

    private void MenuEkle(string ad, Func<UserControl> olustur)
    {
        var dugme = new Button
        {
            Text = ad, Width = 159, Height = 42, TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(3, 2, 3, 2)
        };
        Arayuz.DugmeStili(dugme);
        dugme.BackColor = Arayuz.MenuRengi;
        dugme.Click += (_, _) =>
        {
            if (seciliDugme == dugme)
                return;

            if (icerik.Controls.Count > 0)
                icerik.Controls[0].Dispose();

            if (seciliDugme != null)
                seciliDugme.BackColor = Arayuz.MenuRengi;
            seciliDugme = dugme;
            dugme.BackColor = Arayuz.Vurgu;

            var sayfa = olustur();
            sayfa.Dock = DockStyle.Fill;
            icerik.Controls.Add(sayfa);
        };
        menu.Controls.Add(dugme);
    }
}

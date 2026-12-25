namespace OtoParcaB2B;

/// <summary>Sipariş fişi, cari ekstre ve raporların önizleme penceresi.</summary>
public class FrmBelgeOnizleme : Form
{
    private readonly Belge belge;

    public FrmBelgeOnizleme(Belge belge)
    {
        this.belge = belge;
        Text = belge.Baslik;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(860, 760);
        ShowInTaskbar = false;

        var onizleme = new PrintPreviewControl
        {
            Dock = DockStyle.Fill, Document = belge.Olustur(), Zoom = 0.95, UseAntiAlias = true, BackColor = Tema.GriAcik
        };
        var sayfa = Arayuz.Sayi(1, 999);
        sayfa.Width = 60;
        sayfa.ValueChanged += (_, _) => onizleme.StartPage = (int)sayfa.Value - 1;
        var ust = Arayuz.AracCubugu(
            Arayuz.Dugme("Yazdır", Yazdir, simge: Simge.Yazdir),
            Arayuz.Dugme("PDF kaydet", PdfKaydet, ikincil: true, Simge.Kaydet),
            Arayuz.Etiket("Sayfa"), sayfa);
        ust.Dock = DockStyle.Top;
        ust.Padding = new Padding(14, 8, 14, 8);
        Controls.Add(onizleme);
        Controls.Add(ust);
    }

    private void Yazdir() => Arayuz.Calistir(this, () =>
    {
        using var cikti = belge.Olustur();
        using var pencere = new PrintDialog { Document = cikti, UseEXDialog = true };
        if (pencere.ShowDialog(this) == DialogResult.OK)
            cikti.Print();
    }, "Belge yazdırılamadı. Yazıcı bağlantısını kontrol edin.");

    private void PdfKaydet()
    {
        using var pencere = new SaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = string.Concat(belge.Baslik.Split(Path.GetInvalidFileNameChars())) + ".pdf"
        };
        if (pencere.ShowDialog(this) == DialogResult.OK &&
            Arayuz.Calistir(this, () => belge.PdfKaydet(pencere.FileName), "PDF kaydedilemedi."))
            Arayuz.Basari(this, "PDF kaydedildi.");
    }
}

namespace OtoParcaB2B;

/// <summary>
/// İskonto grubu ekleme ve düzenleme penceresi.
/// </summary>
public class FrmIskontoGrubuDetay : Form
{
    private readonly int? grupId;
    private readonly TextBox txtAd = new() { MaxLength = 50, Font = Tema.FontNormal };
    private readonly NumericUpDown nudOran = Arayuz.Sayi(0, 50, 2);
    private readonly TextBox txtAciklama = new() { MaxLength = 200, Multiline = true, Height = 72, Font = Tema.FontNormal };

    public FrmIskontoGrubuDetay(int? grupId = null)
    {
        this.grupId = grupId;
        Text = grupId.HasValue ? "İskonto Grubu Düzenle" : "Yeni İskonto Grubu";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        ClientSize = new Size(440, 270);
        MinimumSize = new Size(420, 270);

        var alanlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(18) };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        SatirEkle("Grup adı", txtAd, 40);
        SatirEkle("İskonto oranı (%)", nudOran, 40);
        SatirEkle("Açıklama", txtAciklama, 86);

        var kaydet = Arayuz.Dugme("Kaydet", Kaydet);
        alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        alanlar.Controls.Add(kaydet, 1, alanlar.RowCount - 1);

        Controls.Add(alanlar);
        AcceptButton = kaydet;

        void SatirEkle(string baslik, Control kontrol, int yukseklik)
        {
            int satir = alanlar.RowCount++;
            alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
            kontrol.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            alanlar.Controls.Add(Arayuz.Etiket(baslik), 0, satir);
            alanlar.Controls.Add(kontrol, 1, satir);
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode && grupId.HasValue)
        {
            Arayuz.Calistir(this, () =>
            {
                using var db = new AppDbContext();
                var grup = db.IskontoGruplari.Find(grupId.Value)
                    ?? throw new IslemUyarisi("İskonto grubu bulunamadı.");
                txtAd.Text = grup.Ad;
                nudOran.Value = grup.IskontoOrani;
                txtAciklama.Text = grup.Aciklama;
            }, "İskonto grubu yüklenemedi.");
        }
    }

    private bool AlanlariKontrolEt()
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text))
        {
            Arayuz.Uyari(this, "Grup adını girin.");
            txtAd.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(nudOran.Text) || nudOran.Value is < 0 or > 50)
        {
            Arayuz.Uyari(this, "İskonto oranı %0 ile %50 arasında olmalıdır.");
            nudOran.Focus();
            return false;
        }
        return true;
    }

    private void Kaydet()
    {
        if (!AlanlariKontrolEt())
            return;

        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new IskontoGrubuServisi(db).Kaydet(new IskontoGrubu
            {
                Id = grupId ?? 0,
                Ad = txtAd.Text,
                IskontoOrani = nudOran.Value,
                Aciklama = txtAciklama.Text
            });
        }, "İskonto grubu kaydedilemedi."))
        {
            DialogResult = DialogResult.OK;
        }
    }
}

using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>
/// Kampanya ekleme/düzenleme ve kampanyaya dahil ürünlerin seçildiği pencere.
/// </summary>
public class FrmKampanyaDetay : Form
{
    private readonly int? kampanyaId;
    private readonly TextBox txtAd = new() { MaxLength = 100, Font = Tema.FontNormal };
    private readonly DateTimePicker dtpBaslangic = new() { Format = DateTimePickerFormat.Short, Font = Tema.FontNormal };
    private readonly DateTimePicker dtpBitis = new() { Format = DateTimePickerFormat.Short, Font = Tema.FontNormal };
    private readonly NumericUpDown nudOran = Arayuz.Sayi(1, 90, 2);
    private readonly CheckBox chkAktif = new() { Text = "Kampanya aktif", Checked = true, AutoSize = true, Font = Tema.FontNormal };
    private readonly CheckedListBox clbUrunler = new() { CheckOnClick = true, Font = Tema.FontNormal, BorderStyle = BorderStyle.FixedSingle };

    public FrmKampanyaDetay(int? kampanyaId = null)
    {
        this.kampanyaId = kampanyaId;
        Text = kampanyaId.HasValue ? "Kampanya Düzenle" : "Yeni Kampanya";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        BackColor = Tema.Zemin;
        MinimizeBox = MaximizeBox = false;
        ClientSize = new Size(560, 570);
        MinimumSize = new Size(540, 540);

        dtpBaslangic.Value = DateTime.Today;
        dtpBitis.Value = DateTime.Today.AddDays(14);
        nudOran.Value = 10;

        var alanlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(18) };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        SatirEkle("Kampanya adı", txtAd, 38);
        SatirEkle("Başlangıç tarihi", dtpBaslangic, 38);
        SatirEkle("Bitiş tarihi", dtpBitis, 38);
        SatirEkle("İndirim oranı (%)", nudOran, 38);
        SatirEkle("Durum", chkAktif, 34);

        // Ürün seçimi satırı (kalan tüm dikey alanı kaplar)
        int urunSatir = alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        clbUrunler.Dock = DockStyle.Fill;
        alanlar.Controls.Add(Arayuz.Etiket("Kampanya ürünleri"), 0, urunSatir);
        alanlar.Controls.Add(clbUrunler, 1, urunSatir);

        // Alt butonlar
        var altSatir = alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        var kaydet = Arayuz.Dugme("Kaydet", Kaydet);
        var tumunuSec = Arayuz.Dugme("Tümünü seç", () => TumunuIsaretle(true), ikincil: true);
        var temizle = Arayuz.Dugme("Seçimi temizle", () => TumunuIsaretle(false), ikincil: true);
        alanlar.Controls.Add(Arayuz.AracCubugu(kaydet, tumunuSec, temizle), 1, altSatir);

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
        if (DesignMode)
            return;

        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var urunler = db.Urunler.AsNoTracking()
                .OrderBy(u => u.UrunKodu)
                .Select(u => new UrunSecimi(u.Id, $"{u.UrunKodu} · {u.Ad} ({Arayuz.ParaYaz(u.Fiyat)})"))
                .ToList();

            HashSet<int> seciliUrunler = [];
            if (kampanyaId.HasValue)
            {
                var kampanya = db.Kampanyalar.AsNoTracking()
                    .Include(k => k.KampanyaUrunler)
                    .SingleOrDefault(k => k.Id == kampanyaId.Value)
                    ?? throw new IslemUyarisi("Kampanya bulunamadı.");

                txtAd.Text = kampanya.Ad;
                dtpBaslangic.Value = kampanya.BaslangicTarihi;
                dtpBitis.Value = kampanya.BitisTarihi;
                nudOran.Value = Math.Clamp(kampanya.IndirimOrani, nudOran.Minimum, nudOran.Maximum);
                chkAktif.Checked = kampanya.Aktif;
                seciliUrunler = kampanya.KampanyaUrunler.Select(ku => ku.UrunId).ToHashSet();
            }

            clbUrunler.Items.Clear();
            foreach (var u in urunler)
            {
                int index = clbUrunler.Items.Add(u);
                if (seciliUrunler.Contains(u.Id))
                    clbUrunler.SetItemChecked(index, true);
            }
        }, "Kampanya bilgileri yüklenemedi.");
    }

    private void TumunuIsaretle(bool sec)
    {
        for (int i = 0; i < clbUrunler.Items.Count; i++)
            clbUrunler.SetItemChecked(i, sec);
    }

    private bool AlanlariKontrolEt()
    {
        if (string.IsNullOrWhiteSpace(txtAd.Text))
        {
            Arayuz.Uyari(this, "Kampanya adını girin.");
            txtAd.Focus();
            return false;
        }
        if (dtpBitis.Value.Date < dtpBaslangic.Value.Date)
        {
            Arayuz.Uyari(this, "Bitiş tarihi başlangıç tarihinden önce olamaz.");
            dtpBitis.Focus();
            return false;
        }
        if (nudOran.Value is <= 0 or > 90)
        {
            Arayuz.Uyari(this, "İndirim oranı %0'dan büyük ve en fazla %90 olmalıdır.");
            nudOran.Focus();
            return false;
        }
        if (clbUrunler.CheckedItems.Count == 0)
        {
            Arayuz.Uyari(this, "Kampanya için en az bir ürün seçin.");
            clbUrunler.Focus();
            return false;
        }
        return true;
    }

    private void Kaydet()
    {
        if (!AlanlariKontrolEt())
            return;

        var seciliIdler = clbUrunler.CheckedItems.OfType<UrunSecimi>().Select(u => u.Id).ToList();
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new KampanyaServisi(db).Kaydet(new Kampanya
            {
                Id = kampanyaId ?? 0,
                Ad = txtAd.Text,
                BaslangicTarihi = dtpBaslangic.Value.Date,
                BitisTarihi = dtpBitis.Value.Date,
                IndirimOrani = nudOran.Value,
                Aktif = chkAktif.Checked
            }, seciliIdler);
        }, "Kampanya kaydedilemedi."))
        {
            DialogResult = DialogResult.OK;
        }
    }

    private sealed record UrunSecimi(int Id, string Ad)
    {
        public override string ToString() => Ad;
    }
}

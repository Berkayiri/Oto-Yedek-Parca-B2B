using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Ürün ekleme ve düzenleme penceresi. Uyumlu araçlar da buradan yönetilir.</summary>
public class FrmUrunDetay : Form
{
    private readonly int? urunId;
    private int ilkStok;
    private string? gorselYolu;
    private readonly List<AracSatiri> araclar = [];

    private readonly TextBox kod = new() { MaxLength = 30 };
    private readonly TextBox ad = new() { MaxLength = 150 };
    private readonly ComboBox marka = new() { MaxLength = 50, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
    private readonly ComboBox kategori = new() { MaxLength = 80, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
    private readonly TextBox oem = new() { MaxLength = 40 };
    private readonly TextBox digerOem = new() { MaxLength = 500, PlaceholderText = "Virgülle ayırın" };
    private readonly TextBox muadil = new() { MaxLength = 40, PlaceholderText = "Aynı kodu taşıyan ürünler muadildir" };
    private readonly NumericUpDown fiyat = Arayuz.Sayi(0, 999_999_999, 2);
    private readonly NumericUpDown kdv = Arayuz.Sayi(0, 100, 2);
    private readonly NumericUpDown stok = Arayuz.Sayi(0, 10_000_000);
    private readonly NumericUpDown kritikStok = Arayuz.Sayi(0, 10_000_000);
    private readonly TextBox raf = new() { MaxLength = 20, PlaceholderText = "Örnek: A-03-12" };
    private readonly PictureBox resim = new() { Size = new Size(200, 145), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Tema.Zemin };
    private readonly ComboBox aracModel = Arayuz.Secim(230);
    private readonly NumericUpDown basYil = Arayuz.Sayi(1950, 2100);
    private readonly NumericUpDown bitYil = Arayuz.Sayi(1950, 2100);
    private readonly TextBox motor = new() { MaxLength = 50, PlaceholderText = "Motor" };
    private readonly DataGridView aracTablo = Arayuz.Tablo(
        Arayuz.Kolon("Arac", "Araç", 130), Arayuz.Kolon("Yillar", "Yıllar", 75), Arayuz.Kolon("Motor", "Motor"));

    public FrmUrunDetay(int? urunId = null)
    {
        this.urunId = urunId;
        Text = urunId.HasValue ? "Ürün düzenle" : "Yeni ürün";
        ClientSize = new Size(980, 610);
        kdv.Value = 20;
        kritikStok.Value = 10;
        basYil.Value = 2015;
        bitYil.Value = DateTime.Today.Year;
        basYil.ThousandsSeparator = bitYil.ThousandsSeparator = false;
        basYil.Width = bitYil.Width = 68;
        motor.Width = 120;

        Arayuz.FormDuzeni(this, 125,
        [
            ("Parça kodu", kod), ("Ürün adı", ad), ("Marka", marka), ("Kategori", kategori), ("OEM no", oem),
            ("Diğer OEM nolar", digerOem), ("Muadil grubu", muadil), ("Fiyat (KDV hariç)", fiyat), ("KDV (%)", kdv),
            ("Stok", stok), ("Kritik stok", kritikStok), ("Raf no", raf)
        ], Arayuz.Dugme("Kaydet", Kaydet, simge: Simge.Kaydet));

        // Sağ taraf: ürün görseli ve uyumlu araçlar
        var sag = new TableLayoutPanel { Dock = DockStyle.Right, Width = 520, ColumnCount = 1, RowCount = 4, Padding = new Padding(6, 16, 20, 12), BackColor = Color.White };
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var resimSatiri = Arayuz.AracCubugu(resim, Arayuz.Dugme("Görsel seç", GorselSec, ikincil: true, Simge.Resim));
        var aracEkle = Arayuz.AracCubugu(aracModel, basYil, bitYil, motor, Arayuz.Dugme("Araç ekle", AracEkle, ikincil: true, Simge.Ekle));
        var aracSil = Arayuz.AracCubugu(Arayuz.Dugme("Seçili aracı çıkar", AracCikar, ikincil: true, Simge.Sil));
        resimSatiri.BackColor = aracEkle.BackColor = aracSil.BackColor = Color.White;
        sag.Controls.Add(resimSatiri, 0, 0);
        sag.Controls.Add(aracEkle, 0, 1);
        sag.Controls.Add(Arayuz.Kart(aracTablo, "Uyumlu araçlar"), 0, 2);
        sag.Controls.Add(aracSil, 0, 3);
        Controls.Add(sag);
        sag.SendToBack();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            marka.Items.AddRange([.. db.Markalar.OrderBy(m => m.Ad).Select(m => m.Ad)]);
            kategori.Items.AddRange([.. db.Kategoriler.OrderBy(k => k.Ad).Select(k => k.Ad)]);
            aracModel.DisplayMember = nameof(ModelSecenegi.Ad);
            aracModel.DataSource = db.AracModelleri.OrderBy(m => m.AracMarka.Ad).ThenBy(m => m.Ad)
                .Select(m => new ModelSecenegi(m.Id, m.AracMarka.Ad + " " + m.Ad)).ToList();
            if (urunId == null)
            {
                kdv.Value = new FirmaServisi(db).Getir().VarsayilanKdvOrani;
                return;
            }

            var u = db.Urunler.AsNoTracking().Include(x => x.Marka).Include(x => x.Kategori)
                .Include(x => x.UrunAraclar).ThenInclude(a => a.AracModel).ThenInclude(m => m.AracMarka)
                .SingleOrDefault(x => x.Id == urunId) ?? throw new IslemUyarisi("Ürün bulunamadı.");
            kod.Text = u.UrunKodu;
            ad.Text = u.Ad;
            marka.Text = u.Marka?.Ad;
            kategori.Text = u.Kategori?.Ad;
            oem.Text = u.OemNo;
            digerOem.Text = u.DigerOemNolar;
            muadil.Text = u.MuadilGrupKodu;
            fiyat.Value = u.Fiyat;
            kdv.Value = u.KdvOrani;
            stok.Value = ilkStok = u.Stok;
            kritikStok.Value = u.KritikStok;
            raf.Text = u.RafNo;
            gorselYolu = u.GorselYolu;
            araclar.AddRange(u.UrunAraclar.Select(a => new AracSatiri(a.AracModelId,
                $"{a.AracModel.AracMarka.Ad} {a.AracModel.Ad}", a.BaslangicYili, a.BitisYili, a.MotorBilgisi)));
        }, "Ürün bilgileri yüklenemedi.");
        AraclariGoster();
        resim.Image = GorselYardimcisi.UrunGorseliYukle(gorselYolu, 200, 145);
    }

    private void AraclariGoster() => aracTablo.DataSource = araclar.OrderBy(a => a.Arac).ToList();

    private void AracEkle()
    {
        if (aracModel.SelectedItem is not ModelSecenegi model)
            return;
        if (bitYil.Value < basYil.Value)
        {
            Arayuz.Uyari(this, "Bitiş yılı başlangıçtan önce olamaz.");
            return;
        }
        var yeni = new AracSatiri(model.Id, model.Ad, (int)basYil.Value, (int)bitYil.Value, motor.Text.Trim());
        if (araclar.Contains(yeni))
        {
            Arayuz.Uyari(this, "Bu araç zaten ekli.");
            return;
        }
        araclar.Add(yeni);
        motor.Clear();
        AraclariGoster();
    }

    private void AracCikar()
    {
        if (aracTablo.CurrentRow?.DataBoundItem is AracSatiri satir)
            araclar.Remove(satir);
        AraclariGoster();
    }

    private void GorselSec()
    {
        using var pencere = new OpenFileDialog { Filter = "Görsel (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;
        Arayuz.Calistir(this, () =>
        {
            gorselYolu = GorselYardimcisi.GorselKopyala(pencere.FileName);
            resim.Image?.Dispose();
            resim.Image = GorselYardimcisi.UrunGorseliYukle(gorselYolu, 200, 145);
        }, "Görsel yüklenemedi.");
    }

    private void Kaydet()
    {
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            new UrunServisi(db).Kaydet(new Urun
            {
                Id = urunId ?? 0, UrunKodu = kod.Text, Ad = ad.Text, OemNo = oem.Text, DigerOemNolar = digerOem.Text,
                MuadilGrupKodu = muadil.Text, GorselYolu = gorselYolu, Fiyat = fiyat.Value, KdvOrani = kdv.Value,
                Stok = (int)stok.Value, KritikStok = (int)kritikStok.Value, RafNo = raf.Text,
                UrunAraclar = araclar.Select(a => new UrunArac
                    { AracModelId = a.ModelId, BaslangicYili = a.BasYil, BitisYili = a.BitYil, MotorBilgisi = a.Motor }).ToList()
            }, ilkStok, marka.Text, kategori.Text);
        }, "Ürün kaydedilemedi."))
            DialogResult = DialogResult.OK;
    }

    private sealed record ModelSecenegi(int Id, string Ad);
    private sealed record AracSatiri(int ModelId, string Arac, int BasYil, int BitYil, string Motor)
    {
        public string Yillar => $"{BasYil} - {BitYil}";
    }
}

using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace OtoParcaB2B;

public partial class FrmUrunDetay : Form
{
    private readonly int? urunId;
    private int ilkStok;

   
    public FrmUrunDetay() : this(null)
    {
    }

    public FrmUrunDetay(int? urunId)
    {
        this.urunId = urunId;
        InitializeComponent();
        
        nudFiyat.Maximum = 9999999999999999.99m;
        nudFiyat.Minimum = -9999999999999999.99m;
        nudStok.Maximum = int.MaxValue;
        nudStok.Minimum = int.MinValue;
        BackColor = Arayuz.Zemin;
        Arayuz.DugmeStili(btnKaydet);
        Text = urunId.HasValue ? "Ürün Düzenle" : "Ürün Ekle";
    }

    private void FrmUrunDetay_Load(object? sender, EventArgs e)
    {
        try
        {
            
            using var db = new AppDbContext();
            var markalar = db.Markalar.AsNoTracking().OrderBy(m => m.Ad).ToList();
            cmbMarka.DisplayMember = nameof(Marka.Ad);
            cmbMarka.ValueMember = nameof(Marka.Id);
            cmbMarka.DataSource = markalar;
            cmbMarka.SelectedIndex = -1;

            if (markalar.Count == 0)
            {
                btnKaydet.Enabled = false;
                MessageBox.Show(this, "Kayıtlı marka bulunamadı. Ürün eklemek için önce marka bulunmalıdır.",
                    "Marka bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (urunId.HasValue)
            {
                var urun = db.Urunler.AsNoTracking().FirstOrDefault(u => u.Id == urunId.Value);
                if (urun == null)
                {
                    btnKaydet.Enabled = false;
                    MessageBox.Show(this, "Ürün bulunamadı. Daha önce silinmiş olabilir.", "Ürün bulunamadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtId.Text = urun.Id.ToString();
                txtUrunKodu.Text = urun.UrunKodu;
                txtAd.Text = urun.Ad;
                nudFiyat.Value = urun.Fiyat;
                ilkStok = urun.Stok;
                nudStok.Value = ilkStok;
                cmbMarka.SelectedValue = urun.MarkaId;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            btnKaydet.Enabled = false;
            MessageBox.Show(this,
                "Ürün bilgileri veya markalar yüklenemedi. Veritabanı bağlantısını kontrol edip formu yeniden açın.",
                "Veritabanı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool AlanlariKontrolEt()
    {
        string hata;
        Control hataliKontrol;
        if (string.IsNullOrWhiteSpace(txtUrunKodu.Text))
        {
            hata = "Parça kodu boş bırakılamaz.";
            hataliKontrol = txtUrunKodu;
        }
        else if (string.IsNullOrWhiteSpace(txtAd.Text))
        {
            hata = "Ürün adı boş bırakılamaz.";
            hataliKontrol = txtAd;
        }
        else if (txtUrunKodu.Text.Trim().Length > 30 || txtAd.Text.Trim().Length > 150)
        {
            hata = "Parça kodu en fazla 30, ürün adı en fazla 150 karakter olabilir.";
            hataliKontrol = txtUrunKodu;
        }
        else if (string.IsNullOrWhiteSpace(nudFiyat.Text))
        {
            hata = "Fiyat boş bırakılamaz.";
            hataliKontrol = nudFiyat;
        }
        else if (nudFiyat.Value < 0)
        {
            hata = "Fiyat negatif olamaz.";
            hataliKontrol = nudFiyat;
        }
        else if (string.IsNullOrWhiteSpace(nudStok.Text))
        {
            hata = "Stok boş bırakılamaz.";
            hataliKontrol = nudStok;
        }
        else if (nudStok.Value < 0)
        {
            hata = "Stok negatif olamaz.";
            hataliKontrol = nudStok;
        }
        else if (cmbMarka.SelectedValue is not int)
        {
            hata = "Lütfen bir marka seçin.";
            hataliKontrol = cmbMarka;
        }
        else
        {
            return true;
        }

        MessageBox.Show(this, hata, "Bilgi kontrolü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        hataliKontrol.Focus();
        return false;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!AlanlariKontrolEt())
            return;

        try
        {
            using var db = new AppDbContext();
            string urunKodu = txtUrunKodu.Text.Trim();
            int mevcutId = urunId ?? 0;

            // Düzenlenen ürünün kendisini hariç tutarak tekrar eden kodu kontrol ederiz.
            if (db.Urunler.Any(u => u.UrunKodu == urunKodu && u.Id != mevcutId))
            {
                MessageBox.Show(this, "Bu parça kodu zaten kullanılıyor. Lütfen farklı bir parça kodu girin.",
                    "Tekrarlanan parça kodu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrunKodu.Focus();
                return;
            }

            int markaId = (int)cmbMarka.SelectedValue!;
            if (!db.Markalar.Any(m => m.Id == markaId))
            {
                MessageBox.Show(this, "Seçilen marka artık bulunamıyor. Formu yeniden açıp marka seçin.",
                    "Marka bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Urun urun;
            if (urunId.HasValue)
            {
                var mevcutUrun = db.Urunler.Find(urunId.Value);
                if (mevcutUrun == null)
                {
                    MessageBox.Show(this, "Ürün bulunamadı. Daha önce silinmiş olabilir.", "Ürün bulunamadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                urun = mevcutUrun;
            }
            else
            {
                urun = new Urun();
                db.Urunler.Add(urun);
            }

            urun.UrunKodu = urunKodu;
            urun.Ad = txtAd.Text.Trim();
            urun.Fiyat = nudFiyat.Value;
            int istenenStok = (int)nudStok.Value;
            if (istenenStok != ilkStok)
            {
                if (urun.Stok != ilkStok)
                {
                    Arayuz.Uyari(this, "Stok başka bir işlemde değişti. Formu yeniden açıp güncel stoku kontrol edin.");
                    return;
                }
                new StokServisi(db).HareketEkle(urun, istenenStok - ilkStok,
                    urunId.HasValue ? "Katalog stok düzeltmesi" : "Ürün açılış stoku");
            }
            urun.MarkaId = markaId;
            db.SaveChanges(); // Ekleme veya değişiklikler tek seferde veritabanına yazılır.

            DialogResult = DialogResult.OK; // Ana forma listeyi yenilemesini bildirir.
            Close();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this, "Ürün başka bir işlemde değiştirilmiş veya silinmiş olabilir. Formu yeniden açın.",
                "Kayıt değişti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this,
                "Ürün kaydedilemedi. Veritabanı bağlantısını ve seçtiğiniz markayı kontrol edip tekrar deneyin.",
                "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

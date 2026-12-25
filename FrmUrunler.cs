using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace OtoParcaB2B;

public partial class FrmUrunler : UserControl
{
    private bool filtrelerYukleniyor;

    public FrmUrunler()
    {
        InitializeComponent();
        KatalogKolonlariniHazirla();
        BackColor = Arayuz.Zemin;
        Arayuz.TabloStili(dgvUrunler);
        foreach (var dugme in new[] { btnAra, btnTemizle, btnEkle, btnDuzenle, btnSil })
            Arayuz.DugmeStili(dugme);
    }

   
    private void KatalogKolonlariniHazirla()
    {
        dgvUrunler.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false },
            new DataGridViewTextBoxColumn { Name = "UrunKodu", DataPropertyName = "UrunKodu", HeaderText = "Parça kodu", FillWeight = 100 },
            new DataGridViewTextBoxColumn { Name = "Ad", DataPropertyName = "Ad", HeaderText = "Ürün adı", FillWeight = 175 },
            new DataGridViewTextBoxColumn { Name = "OemNo", DataPropertyName = "OemNo", HeaderText = "OEM No", FillWeight = 105 },
            new DataGridViewTextBoxColumn { Name = "MarkaAdi", DataPropertyName = "MarkaAdi", HeaderText = "Marka adı", FillWeight = 100 },
            new DataGridViewTextBoxColumn { Name = "Fiyat", DataPropertyName = "Fiyat", HeaderText = "Liste fiyatı", FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = Arayuz.Para, Alignment = DataGridViewContentAlignment.MiddleRight } },
            new DataGridViewTextBoxColumn { Name = "Stok", DataPropertyName = "Stok", HeaderText = "Stok", FillWeight = 60,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
    }

    private void FrmUrunler_Load(object? sender, EventArgs e)
    {
        if (DesignMode)
            return;
        MarkalariYukle();
        UrunleriListele();
    }

    private void MarkalariYukle()
    {
        filtrelerYukleniyor = true;
        try
        {
            using var db = new AppDbContext();
            var markalar = db.Markalar.AsNoTracking().OrderBy(m => m.Ad).ToList();
            markalar.Insert(0, new Marka { Id = 0, Ad = "Tümü" });
            cmbMarka.DisplayMember = nameof(Marka.Ad);
            cmbMarka.ValueMember = nameof(Marka.Id);
            cmbMarka.DataSource = markalar;
            cmbMarka.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this,
                "Markalar yüklenemedi. Veritabanı bağlantısını kontrol edip uygulamayı yeniden açın.",
                "Veritabanı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            filtrelerYukleniyor = false;
        }
    }

    private void UrunleriListele()
    {
        try
        {
          
            using var db = new AppDbContext();
            var sorgu = db.Urunler.AsNoTracking().AsQueryable();
            string aranan = txtAra.Text.Trim();
            if (aranan.Length > 0)
            {
                sorgu = sorgu.Where(u => u.UrunKodu.Contains(aranan) || u.Ad.Contains(aranan) || u.OemNo.Contains(aranan));
            }
            if (cmbMarka.SelectedValue is int markaId && markaId != 0)
                sorgu = sorgu.Where(u => u.MarkaId == markaId);

            var urunler = sorgu.OrderBy(u => u.UrunKodu)
                .Select(u => new
                {
                    u.Id, u.UrunKodu, u.Ad, u.OemNo,
                    MarkaAdi = u.Marka == null ? "" : u.Marka.Ad,
                    u.Fiyat, u.Stok
                }).ToList();
            dgvUrunler.DataSource = urunler;
            lblKayitSayisi.Text = $"{urunler.Count} ürün listelendi";
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            dgvUrunler.DataSource = null;
            lblKayitSayisi.Text = "Ürünler yüklenemedi";
            MessageBox.Show(this,
                "Ürünler listelenemedi. SQL Server hizmetini ve veritabanı bağlantısını kontrol edip tekrar arayın.",
                "Veritabanı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAra_Click(object? sender, EventArgs e) => UrunleriListele();

    private void txtAra_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; 
            UrunleriListele();
        }
    }

    private void cmbMarka_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!filtrelerYukleniyor)
            UrunleriListele();
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        filtrelerYukleniyor = true;
        txtAra.Clear();
        if (cmbMarka.Items.Count > 0)
            cmbMarka.SelectedIndex = 0;
        filtrelerYukleniyor = false;
        UrunleriListele();
        txtAra.Focus();
    }

    private int? SeciliUrunId() => dgvUrunler.CurrentRow?.Cells["Id"].Value as int?;

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        using var form = new FrmUrunDetay();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            UrunleriListele();
            Arayuz.Basari(this, "Yeni ürün eklendi.");
        }
    }

    private void btnDuzenle_Click(object? sender, EventArgs e)
    {
        int? urunId = SeciliUrunId();
        if (!urunId.HasValue)
        {
            Arayuz.Uyari(this, "Lütfen düzenlenecek ürünü seçin.");
            return;
        }
        
        using var form = new FrmUrunDetay(urunId.Value);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            UrunleriListele();
            Arayuz.Basari(this, "Ürün bilgileri güncellendi.");
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        int? urunId = SeciliUrunId();
        if (!urunId.HasValue)
        {
            Arayuz.Uyari(this, "Lütfen silinecek ürünü seçin.");
            return;
        }
        string? urunKodu = dgvUrunler.CurrentRow?.Cells["UrunKodu"].Value?.ToString();
        if (!Arayuz.Onay(this, $"{urunKodu} kodlu ürün silinecek. Emin misiniz?"))
            return;

        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            var urun = db.Urunler.Find(urunId.Value)
                ?? throw new IslemUyarisi("Ürün bulunamadı. Daha önce silinmiş olabilir.");
            db.Urunler.Remove(urun);
            db.SaveChanges();
        }, "Ürün silinemedi. Ürün başka bir kayıtta kullanılıyor olabilir."))
        {
            UrunleriListele();
            Arayuz.Basari(this, $"{urunKodu} silindi.");
        }
    }

    private void dgvUrunler_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (DataGridViewRow satir in dgvUrunler.Rows)
        {
            bool kritikStok = satir.Cells["Stok"].Value is int stok && stok < 10;
            satir.DefaultCellStyle.BackColor = kritikStok ? Color.MistyRose : Color.Empty;
            satir.DefaultCellStyle.SelectionBackColor = kritikStok ? Color.LightCoral : Color.Empty;
            satir.DefaultCellStyle.SelectionForeColor = kritikStok ? Color.Black : Color.Empty;
        }
    }
}

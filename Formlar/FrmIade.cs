using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

/// <summary>Teslim edilmiş siparişten hangi üründen kaç adet iade alındığının girildiği pencere.</summary>
public class FrmIade : Form
{
    private readonly int siparisId;
    private readonly DataGridView tablo = Arayuz.Tablo(
        Arayuz.Kolon("Urun", "Ürün", 220), Arayuz.Kolon("Kalan", "İade edilebilir", 90), Arayuz.Kolon("Iade", "İade adedi", 90));

    public decimal IadeTutari { get; private set; }

    public FrmIade(int siparisId)
    {
        this.siparisId = siparisId;
        Text = "İade al";
        StartPosition = FormStartPosition.CenterParent;
        Font = Tema.FontNormal;
        ShowInTaskbar = false;
        ClientSize = new Size(680, 420);
        tablo.ReadOnly = false;
        tablo.Columns["Urun"]!.ReadOnly = tablo.Columns["Kalan"]!.ReadOnly = true;
        tablo.Columns["Iade"]!.DefaultCellStyle.BackColor = Tema.UyariAcik;
        tablo.SelectionMode = DataGridViewSelectionMode.CellSelect;
        tablo.EditMode = DataGridViewEditMode.EditOnEnter;
        Arayuz.Sayfa(this, "İade Al", Arayuz.AracCubugu(Arayuz.Dugme("İadeyi kaydet", Kaydet, simge: Simge.Iade)), tablo,
            "Turuncu sütuna geri gelen adedi yazın. Ürünler stoğa eklenir, tutar bayinin borcundan düşer.");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            foreach (var k in db.SiparisKalemleri.AsNoTracking().Include(k => k.Urun).Where(k => k.SiparisId == siparisId).ToList())
            {
                int satir = tablo.Rows.Add($"{k.Urun.UrunKodu} · {k.Urun.Ad}", k.Adet - k.IadeAdedi, "0");
                tablo.Rows[satir].Tag = k.Id;
            }
        }, "Sipariş kalemleri yüklenemedi.");
    }

    private void Kaydet()
    {
        tablo.EndEdit();
        var adetler = new Dictionary<int, int>();
        foreach (DataGridViewRow satir in tablo.Rows)
        {
            string metin = satir.Cells["Iade"].Value?.ToString()?.Trim() ?? "";
            if (metin.Length == 0)
                continue;
            if (!int.TryParse(metin, out int adet) || adet < 0)
            {
                Arayuz.Uyari(this, "İade adedini tam sayı olarak girin.");
                return;
            }
            adetler[(int)satir.Tag!] = adet;
        }
        if (Arayuz.Calistir(this, () =>
        {
            using var db = new AppDbContext();
            IadeTutari = new SiparisServisi(db).IadeAl(siparisId, adetler);
        }, "İade kaydedilemedi."))
            DialogResult = DialogResult.OK;
    }
}

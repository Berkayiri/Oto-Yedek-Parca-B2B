namespace OtoParcaB2B;

internal static class SiparisGorunumu
{
    internal static string DurumAdi(SiparisDurumu durum) => SiparisServisi.DurumAdi(durum);

    // Durum kolonu arka plan renkleri: Alındı mavi, Hazırlanıyor sarı, Kargoda mor, Teslim Edildi yeşil, İptal kırmızımsı
    internal static Color DurumRengi(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => Tema.BilgiAcik,
        SiparisDurumu.Hazirlaniyor => Color.FromArgb(255, 243, 205),
        SiparisDurumu.Kargoda => Tema.MorAcik,
        SiparisDurumu.TeslimEdildi => Tema.BasariAcik,
        SiparisDurumu.Iptal => Tema.HataAcik,
        _ => Color.White
    };

    internal static Color DurumYaziRengi(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => Tema.Bilgi,
        SiparisDurumu.Hazirlaniyor => Color.FromArgb(166, 108, 0),
        SiparisDurumu.Kargoda => Tema.Mor,
        SiparisDurumu.TeslimEdildi => Tema.Basari,
        SiparisDurumu.Iptal => Tema.Hata,
        _ => Tema.Metin
    };

    /// <summary>Tablodaki Durum sütununu renkli rozet olarak gösterir.</summary>
    internal static void DurumSutunu(DataGridView tablo)
    {
        Arayuz.RozetSutunu(tablo, "Durum", d => d is SiparisDurumu durum
            ? (DurumAdi(durum), DurumRengi(durum), DurumYaziRengi(durum)) : null);
        // Excel'e aktarırken de Türkçe durum adı yazılsın
        tablo.CellFormatting += (_, e) =>
        {
            if (e.Value is SiparisDurumu durum)
            {
                e.Value = DurumAdi(durum);
                e.FormattingApplied = true;
            }
        };
    }

    internal static void DurumSecenekleri(ComboBox secim, bool tumu = false) =>
        DurumSecenekleri(secim, Enum.GetValues<SiparisDurumu>(), tumu);

    internal static void DurumSecenekleri(ComboBox secim, SiparisDurumu[] durumlar, bool tumu = false)
    {
        var secenekler = durumlar
            .Select(d => new DurumSecenegi(d, DurumAdi(d))).ToList();
        if (tumu)
            secenekler.Insert(0, new DurumSecenegi(null, "Tüm durumlar"));
        secim.DisplayMember = nameof(DurumSecenegi.Ad);
        secim.DataSource = secenekler;
    }

    internal static SiparisDurumu? SecilenDurum(ComboBox secim) =>
        (secim.SelectedItem as DurumSecenegi)?.Durum;

    private sealed record DurumSecenegi(SiparisDurumu? Durum, string Ad);
}

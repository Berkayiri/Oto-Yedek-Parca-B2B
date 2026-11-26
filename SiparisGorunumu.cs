namespace OtoParcaB2B;

internal static class SiparisGorunumu
{
    internal static string DurumAdi(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => "Alındı",
        SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
        SiparisDurumu.Kargoda => "Kargoda",
        SiparisDurumu.TeslimEdildi => "Teslim edildi",
        SiparisDurumu.Iptal => "İptal",
        _ => durum.ToString()
    };

    internal static Color DurumRengi(SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Alindi => Color.FromArgb(219, 238, 255),
        SiparisDurumu.Hazirlaniyor => Color.FromArgb(255, 239, 193),
        SiparisDurumu.Kargoda => Color.FromArgb(237, 231, 255),
        SiparisDurumu.TeslimEdildi => Color.FromArgb(215, 245, 234),
        SiparisDurumu.Iptal => Color.MistyRose,
        _ => Color.White
    };

    internal static void DurumSecenekleri(ComboBox secim, bool tumu = false)
    {
        var secenekler = Enum.GetValues<SiparisDurumu>()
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

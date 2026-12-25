namespace OtoParcaB2B;

/// <summary>Stok durumunun ekrandaki yazısı ve rengi. Bütün ekranlar aynı kuralı kullanır.</summary>
internal static class UrunGorunumu
{
    internal static (string Metin, Color Zemin, Color Yazi) StokRozeti(int stok, int kritikStok) =>
        stok <= 0 ? ("Tükendi", Tema.HataAcik, Tema.Hata)
        : stok < kritikStok ? ($"Kritik: {stok:N0}", Tema.UyariAcik, Tema.VurguKoyu)
        : ($"{stok:N0} adet", Tema.BasariAcik, Tema.Basari);
}

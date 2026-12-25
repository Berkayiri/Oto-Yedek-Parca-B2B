namespace OtoParcaB2B;

/// <summary>
/// Uygulamanın tüm formlarında ortak kullanılan renk paleti ve yazı tipi tanımları.
/// </summary>
public static class Tema
{
    // Ana tema renkleri: koyu lacivert + turuncu vurgu + açık gri zemin
    public static readonly Color AnaRenk = Color.FromArgb(20, 32, 52);
    public static readonly Color AnaRenkAcik = Color.FromArgb(34, 52, 82);
    public static readonly Color Vurgu = Color.FromArgb(230, 126, 34);
    public static readonly Color VurguKoyu = Color.FromArgb(204, 102, 18);
    public static readonly Color IkincilButon = Color.FromArgb(52, 73, 94);
    public static readonly Color IkincilButonHover = Color.FromArgb(70, 96, 122);

    // Arka plan ve metin renkleri
    public static readonly Color Zemin = Color.FromArgb(242, 244, 248);
    public static readonly Color KartZemini = Color.White;
    public static readonly Color ZebraSatir = Color.FromArgb(247, 249, 252);
    public static readonly Color SeciliSatir = Color.FromArgb(255, 236, 217);
    public static readonly Color Kenarlik = Color.FromArgb(222, 228, 236);
    public static readonly Color Metin = Color.FromArgb(28, 42, 59);
    public static readonly Color SolukMetin = Color.FromArgb(115, 128, 145);

    // Durum ve rozet renkleri
    public static readonly Color Basari = Color.FromArgb(34, 153, 84);
    public static readonly Color BasariAcik = Color.FromArgb(218, 245, 228);
    public static readonly Color Uyari = Color.FromArgb(230, 126, 34);
    public static readonly Color UyariAcik = Color.FromArgb(255, 239, 214);
    public static readonly Color Hata = Color.FromArgb(192, 57, 43);
    public static readonly Color HataAcik = Color.FromArgb(253, 226, 224);
    public static readonly Color Bilgi = Color.FromArgb(41, 128, 185);
    public static readonly Color BilgiAcik = Color.FromArgb(219, 238, 255);
    public static readonly Color Mor = Color.FromArgb(142, 68, 173);
    public static readonly Color MorAcik = Color.FromArgb(238, 226, 248);
    public static readonly Color Gri = Color.FromArgb(117, 130, 143);
    public static readonly Color GriAcik = Color.FromArgb(232, 236, 239);

    // Ortak yazı tipleri
    public static readonly Font FontNormal = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FontKalin = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FontBaslik = new("Segoe UI", 18f, FontStyle.Bold);
    public static readonly Font FontAltBaslik = new("Segoe UI", 11.5f, FontStyle.Bold);
    public static readonly Font FontKucuk = new("Segoe UI", 8.5f, FontStyle.Regular);
    public static readonly Font FontRozet = new("Segoe UI", 8.5f, FontStyle.Bold);
    public static readonly Font FontUstuCizili = new("Segoe UI", 9.5f, FontStyle.Strikeout);
}

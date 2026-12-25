namespace OtoParcaB2B;

/// <summary>Bir bayinin risk durumu: limiti, borcu ve daha ne kadar alışveriş yapabileceği.</summary>
public sealed record RiskDurumu(decimal Limit, decimal Bakiye)
{
    public decimal KullanilabilirTutar => Limit - Bakiye;

    // Limitin yüzde kaçı dolu? (0-100 arası gösterilir)
    public int DolulukYuzdesi => Limit <= 0
        ? (Bakiye > 0 ? 100 : 0)
        : (int)Math.Clamp(Math.Round(Bakiye / Limit * 100m), 0m, 100m);
}

/// <summary>
/// Risk limiti kontrolü. Kural: güncel borç + yeni sipariş, bayinin risk limitini aşamaz.
/// Kimsenin onayı beklenmez, program kendisi karar verir.
/// </summary>
public class RiskServisi(AppDbContext db)
{
    public RiskDurumu DurumGetir(Bayi bayi) => new(bayi.RiskLimiti, new CariServisi(db).BakiyeHesapla(bayi.Id));

    public void SiparisiKontrolEt(Bayi bayi, decimal siparisToplami)
    {
        var durum = DurumGetir(bayi);
        if (siparisToplami <= durum.KullanilabilirTutar)
            return;

        throw new IslemUyarisi(
            $"Risk limiti aşılıyor. Limit {Para(durum.Limit)}, güncel borç {Para(durum.Bakiye)}, " +
            $"kullanılabilir {Para(Math.Max(0, durum.KullanilabilirTutar))}, bu sipariş {Para(siparisToplami)}.");
    }

    private static string Para(decimal tutar) => tutar.ToString("N2") + " ₺";
}

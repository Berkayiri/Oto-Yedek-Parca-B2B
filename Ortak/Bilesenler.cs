using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace OtoParcaB2B;

/// <summary>Köşeleri yuvarlatılmış çizim yolu üretir. Kart, düğme ve rozetler bunu kullanır.</summary>
internal static class Cizim
{
    internal static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
    {
        float cap = Math.Max(1f, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}

/// <summary>Beyaz zeminli, ince kenarlıklı, yuvarlak köşeli kutu.</summary>
public class KartPaneli : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color SeritRengi { get; set; } = Color.Empty;

    public KartPaneli()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Tema.KartZemini;
        Padding = new Padding(12);
        Margin = new Padding(4);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor is { A: 255 } ustRenk ? ustRenk : Tema.Zemin);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var yol = Cizim.Yuvarlak(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 9);
        using var zemin = new SolidBrush(BackColor);
        e.Graphics.FillPath(zemin, yol);
        if (!SeritRengi.IsEmpty)
        {
            var eski = e.Graphics.Clip;
            e.Graphics.SetClip(yol, CombineMode.Intersect);
            using var serit = new SolidBrush(SeritRengi);
            e.Graphics.FillRectangle(serit, 0, 0, 5, Height);
            e.Graphics.Clip = eski;
        }
        using var kalem = new Pen(Tema.Kenarlik);
        e.Graphics.DrawPath(kalem, yol);
    }
}

/// <summary>Uygulamadaki bütün düğmelerin görünümü. Birincil düğme turuncu, ikincil düğme beyazdır.</summary>
public class TemaDugmesi : Button
{
    private readonly string? simge;
    private readonly bool ikincil;
    private bool uzerinde, basili;

    public TemaDugmesi(string metin, bool ikincil = false, string? simge = null)
    {
        this.simge = simge;
        this.ikincil = ikincil;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Text = metin;
        Font = Tema.FontKalin;
        Cursor = Cursors.Hand;
        Margin = new Padding(3, 3, 5, 3);
        int metinGenislik = TextRenderer.MeasureText(metin, Font).Width;
        Size = new Size(metinGenislik + (simge == null ? 28 : 50), 36);
    }

    protected override void OnMouseEnter(EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { uzerinde = basili = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { basili = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { basili = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor is { A: 255 } ustRenk ? ustRenk : Tema.Zemin);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color zemin = ikincil
            ? (basili ? Tema.Kenarlik : uzerinde ? Tema.Zemin : Color.White)
            : (basili ? Tema.VurguKoyu : uzerinde ? Tema.VurguKoyu : Tema.Vurgu);
        Color yazi = ikincil ? Tema.AnaRenkAcik : Color.White;
        if (!Enabled)
            (zemin, yazi) = (Tema.GriAcik, Tema.Gri);

        using (var yol = Cizim.Yuvarlak(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 6))
        {
            using var firca = new SolidBrush(zemin);
            g.FillPath(firca, yol);
            using var kenar = new Pen(Focused && Enabled ? Tema.AnaRenkAcik : ikincil ? Tema.Kenarlik : zemin);
            g.DrawPath(kenar, yol);
        }

        const TextFormatFlags bicim = TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;
        if (simge == null)
        {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, yazi, bicim);
            return;
        }
        int metinGenislik = TextRenderer.MeasureText(g, Text, Font, Size, TextFormatFlags.NoPadding).Width;
        int sol = (Width - metinGenislik - 23) / 2;
        TextRenderer.DrawText(g, simge, Simge.Font, new Rectangle(sol, 1, 18, Height), yazi, bicim);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(sol + 23, 0, metinGenislik + 2, Height), yazi, bicim);
    }
}

/// <summary>Sol menüdeki tek bir satır.</summary>
public class MenuDugmesi : Button
{
    private readonly string simge;
    private bool uzerinde, secili;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Secili { get => secili; set { secili = value; Invalidate(); } }

    public MenuDugmesi(string metin, string simge)
    {
        this.simge = simge;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Text = metin;
        Size = new Size(204, 33);
        Margin = new Padding(0, 1, 0, 1);
        Font = Tema.FontNormal;
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Tema.AnaRenk);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (secili || uzerinde)
        {
            using var yol = Cizim.Yuvarlak(new RectangleF(0, 0, Width - 1, Height - 1), 7);
            using var firca = new SolidBrush(secili ? Tema.Vurgu : Tema.AnaRenkAcik);
            g.FillPath(firca, yol);
        }
        Color yazi = secili ? Color.White : Color.FromArgb(203, 213, 225);
        const TextFormatFlags bicim = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, simge, Simge.Font, new Rectangle(13, 1, 22, Height), yazi, bicim);
        TextRenderer.DrawText(g, Text, secili ? Tema.FontKalin : Font, new Rectangle(43, 0, Width - 46, Height), yazi, bicim);
    }
}

/// <summary>
/// Titremeden kayan tablo. Windows ekran büyütmesinde (%125 gibi) hücreler arasında koyu çizgi kalmaması için
/// önce zemini boyar, sonra hücreleri çizer.
/// </summary>
public class TemaTablosu : DataGridView
{
    public TemaTablosu() => DoubleBuffered = true;

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackgroundColor);
        base.OnPaint(e);
    }
}

/// <summary>Bayinin risk limitinin ne kadarının dolduğunu gösteren renkli çubuk.</summary>
public class RiskCubugu : Control
{
    private RiskDurumu? durum;

    public RiskCubugu()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(330, 40);
    }

    public void Goster(RiskDurumu? yeniDurum) { durum = yeniDurum; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor is { A: 255 } ustRenk ? ustRenk : Tema.Zemin);
        if (durum == null)
            return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int yuzde = durum.DolulukYuzdesi;
        Color renk = yuzde >= 90 ? Tema.Hata : yuzde >= 70 ? Tema.Uyari : Tema.Basari;
        string metin = $"Risk %{yuzde}   ·   Kullanılabilir {Arayuz.ParaYaz(Math.Max(0, durum.KullanilabilirTutar))}";
        TextRenderer.DrawText(g, metin, Tema.FontRozet, new Point(0, 2), renk, TextFormatFlags.NoPadding);

        using var arka = Cizim.Yuvarlak(new RectangleF(0, 24, Width - 1, 9), 4.5f);
        using var arkaFirca = new SolidBrush(Tema.Kenarlik);
        g.FillPath(arkaFirca, arka);
        if (yuzde > 0)
        {
            using var on = Cizim.Yuvarlak(new RectangleF(0, 24, Math.Max(9, (Width - 1) * yuzde / 100f), 9), 4.5f);
            using var onFirca = new SolidBrush(renk);
            g.FillPath(onFirca, on);
        }
    }
}

namespace OtoParcaB2B.Tests;

public class EkranTestleri
{
    [Fact]
    public void GelismisAramaSplitContainerBoyutlandirmadaHataVermez()
    {
        Exception? hata = null;
        int panel1Min = 0;
        int panel2Min = 0;
        int splitterDistance = 0;

        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ClientSize = new Size(1075, 760) };
                using var uc = new UcGelismisArama { Dock = DockStyle.Fill };
                form.Controls.Add(uc);
                form.PerformLayout();

                var bolucu = Assert.IsType<SplitContainer>(
                    typeof(UcGelismisArama)
                        .GetField("bolucu", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                        .GetValue(uc));

                panel1Min = bolucu.Panel1MinSize;
                panel2Min = bolucu.Panel2MinSize;
                splitterDistance = bolucu.SplitterDistance;

                // Sınır genişliğe yakın küçültmede de hata vermemeli
                form.ClientSize = new Size(750, 600);
                form.PerformLayout();
                Assert.InRange(bolucu.SplitterDistance, bolucu.Panel1MinSize, bolucu.Width - bolucu.Panel2MinSize - bolucu.SplitterWidth);
            }
            catch (Exception ex)
            {
                hata = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        Assert.Null(hata);
        Assert.Equal(360, panel1Min);
        Assert.Equal(300, panel2Min);
        Assert.True(splitterDistance >= 360);
    }
}

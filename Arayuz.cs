using System.Diagnostics;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace OtoParcaB2B;

internal static class Arayuz
{
    internal static readonly Color MenuRengi = Color.FromArgb(20, 32, 52);
    internal static readonly Color Vurgu = Color.FromArgb(24, 103, 105);
    internal static readonly Color Zemin = Color.FromArgb(242, 246, 249);
    internal static readonly Color Metin = Color.FromArgb(28, 42, 59);
    internal const string Para = "'₺' #,##0.00";
    internal const string Tarih = "dd.MM.yyyy";
    internal const decimal EnYuksekTutar = 9999999999999999.99m;

    internal static string ParaYaz(decimal tutar) => tutar.ToString(Para, CultureInfo.GetCultureInfo("tr-TR"));

    internal static Button Dugme(string metin, Action tikla)
    {
        var dugme = new Button { Text = metin, AutoSize = true };
        DugmeStili(dugme);
        dugme.Click += (_, _) => tikla();
        return dugme;
    }

    internal static void DugmeStili(Button dugme)
    {
        dugme.FlatStyle = FlatStyle.Flat;
        dugme.FlatAppearance.BorderSize = 0;
        dugme.BackColor = Vurgu;
        dugme.ForeColor = Color.White;
        dugme.Padding = new Padding(10, 0, 10, 0);
        dugme.MinimumSize = new Size(0, 34);
    }

    internal static Label Etiket(string metin) => new()
    {
        Text = metin, AutoSize = true, Margin = new Padding(4, 10, 4, 0)
    };

    internal static FlowLayoutPanel AracCubugu(params Control[] kontroller)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 4, 0, 4) };
        panel.Controls.AddRange(kontroller);
        return panel;
    }

    internal static TableLayoutPanel Sayfa(Control konum, string baslik, Control araclar, Control icerik)
    {
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, BackColor = Zemin, Padding = new Padding(22),
            ColumnCount = 1, RowCount = 3
        };
        duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(new Label { Text = baslik, Font = new Font("Segoe UI", 19, FontStyle.Bold), AutoSize = true }, 0, 0);
        duzen.Controls.Add(araclar, 0, 1);
        duzen.Controls.Add(icerik, 0, 2);
        konum.Controls.Add(duzen);
        return duzen;
    }

    internal static DataGridView Tablo(params DataGridViewColumn[] kolonlar)
    {
        var tablo = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false };
        TabloStili(tablo);
        tablo.Columns.AddRange(kolonlar);
        return tablo;
    }

    internal static void TabloStili(DataGridView tablo)
    {
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.AllowUserToResizeRows = false;
        tablo.RowHeadersVisible = false;
        tablo.MultiSelect = false;
        tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.BackgroundColor = Color.White;
        tablo.BorderStyle = BorderStyle.None;
        tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tablo.GridColor = Color.FromArgb(223, 231, 238);
        tablo.EnableHeadersVisualStyles = false;
        tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        tablo.ColumnHeadersDefaultCellStyle.BackColor = MenuRengi;
        tablo.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = MenuRengi;
        tablo.ColumnHeadersHeight = 36;
        tablo.RowTemplate.Height = 32;
        tablo.DefaultCellStyle.ForeColor = Metin;
        tablo.DefaultCellStyle.SelectionBackColor = Vurgu;
        tablo.DefaultCellStyle.SelectionForeColor = Color.White;
        tablo.AlternatingRowsDefaultCellStyle.BackColor = Zemin;
    }

    internal static DataGridViewTextBoxColumn Kolon(string alan, string baslik, float genislik = 100, string? format = null) => new()
    {
        Name = alan, DataPropertyName = alan, HeaderText = baslik, FillWeight = genislik,
        DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? "" }
    };

    internal static ComboBox Secim(int genislik = 215) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = genislik
    };

    internal static NumericUpDown Sayi(decimal enAz, decimal enCok, int basamak = 0) => new()
    {
        Minimum = enAz, Maximum = enCok, DecimalPlaces = basamak, ThousandsSeparator = true, Width = 125
    };

    internal static void Uyari(Control sahip, string mesaj) =>
        MessageBox.Show(sahip, mesaj, "Bilgi kontrolü", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    internal static bool Onay(Control sahip, string mesaj) =>
        MessageBox.Show(sahip, mesaj, "İşlem onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    internal static bool Calistir(Control sahip, Action islem, string hata)
    {
        try
        {
            islem();
            return true;
        }
        catch (IslemUyarisi ex)
        {
            Uyari(sahip, ex.Message);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Debug.WriteLine(ex);
            Uyari(sahip, "Kayıt başka bir işlemde değişti. Listeyi yenileyip tekrar deneyin.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(sahip, hata, "İşlem hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }
}

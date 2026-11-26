#nullable disable

namespace OtoParcaB2B;

partial class FrmUrunDetay
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblId = new Label();
        txtId = new TextBox();
        lblUrunKodu = new Label();
        txtUrunKodu = new TextBox();
        lblAd = new Label();
        txtAd = new TextBox();
        lblMarka = new Label();
        cmbMarka = new ComboBox();
        lblFiyat = new Label();
        nudFiyat = new NumericUpDown();
        lblStok = new Label();
        nudStok = new NumericUpDown();
        btnKaydet = new Button();
        btnIptal = new Button();
        ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudStok).BeginInit();
        SuspendLayout();

        lblId.AutoSize = true;
        lblId.Location = new Point(25, 29);
        lblId.Name = "lblId";
        lblId.Text = "Id";
        txtId.Location = new Point(150, 25);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(300, 27);
        txtId.TabStop = false;
        txtId.Text = "Otomatik";
        lblUrunKodu.AutoSize = true;
        lblUrunKodu.Location = new Point(25, 74);
        lblUrunKodu.Name = "lblUrunKodu";
        lblUrunKodu.Text = "Parça kodu";
        txtUrunKodu.Location = new Point(150, 70);
        txtUrunKodu.MaxLength = 30;
        txtUrunKodu.Name = "txtUrunKodu";
        txtUrunKodu.Size = new Size(300, 27);
        txtUrunKodu.TabIndex = 0;
        lblAd.AutoSize = true;
        lblAd.Location = new Point(25, 119);
        lblAd.Name = "lblAd";
        lblAd.Text = "Ürün adı";
        txtAd.Location = new Point(150, 115);
        txtAd.MaxLength = 150;
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(300, 27);
        txtAd.TabIndex = 1;
        lblMarka.AutoSize = true;
        lblMarka.Location = new Point(25, 164);
        lblMarka.Name = "lblMarka";
        lblMarka.Text = "Marka";
        cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMarka.Location = new Point(150, 160);
        cmbMarka.Name = "cmbMarka";
        cmbMarka.Size = new Size(300, 28);
        cmbMarka.TabIndex = 2;
        lblFiyat.AutoSize = true;
        lblFiyat.Location = new Point(25, 209);
        lblFiyat.Name = "lblFiyat";
        lblFiyat.Text = "Fiyat (TL)";
        nudFiyat.DecimalPlaces = 2;
        nudFiyat.Location = new Point(150, 205);
        nudFiyat.Name = "nudFiyat";
        nudFiyat.Size = new Size(300, 27);
        nudFiyat.TabIndex = 3;
        nudFiyat.TextAlign = HorizontalAlignment.Right;
        nudFiyat.ThousandsSeparator = true;
        lblStok.AutoSize = true;
        lblStok.Location = new Point(25, 254);
        lblStok.Name = "lblStok";
        lblStok.Text = "Stok";
        nudStok.Location = new Point(150, 250);
        nudStok.Name = "nudStok";
        nudStok.Size = new Size(300, 27);
        nudStok.TabIndex = 4;
        nudStok.TextAlign = HorizontalAlignment.Right;
        btnKaydet.Location = new Point(220, 310);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(110, 35);
        btnKaydet.TabIndex = 5;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += new EventHandler(btnKaydet_Click);
        btnIptal.CausesValidation = false;
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(340, 310);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(110, 35);
        btnIptal.TabIndex = 6;
        btnIptal.Text = "İptal";

        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnIptal;
        ClientSize = new Size(480, 370);
        Controls.Add(lblId);
        Controls.Add(txtId);
        Controls.Add(lblUrunKodu);
        Controls.Add(txtUrunKodu);
        Controls.Add(lblAd);
        Controls.Add(txtAd);
        Controls.Add(lblMarka);
        Controls.Add(cmbMarka);
        Controls.Add(lblFiyat);
        Controls.Add(nudFiyat);
        Controls.Add(lblStok);
        Controls.Add(nudStok);
        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmUrunDetay";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ürün Ekle";
        Load += new EventHandler(FrmUrunDetay_Load);
        ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudStok).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblId;
    private TextBox txtId;
    private Label lblUrunKodu;
    private TextBox txtUrunKodu;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblMarka;
    private ComboBox cmbMarka;
    private Label lblFiyat;
    private NumericUpDown nudFiyat;
    private Label lblStok;
    private NumericUpDown nudStok;
    private Button btnKaydet;
    private Button btnIptal;
}

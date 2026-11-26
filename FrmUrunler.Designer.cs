#nullable disable

namespace OtoParcaB2B;

partial class FrmUrunler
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
        lblBaslik = new Label();
        lblAra = new Label();
        txtAra = new TextBox();
        btnAra = new Button();
        lblMarka = new Label();
        cmbMarka = new ComboBox();
        btnTemizle = new Button();
        dgvUrunler = new DataGridView();
        btnEkle = new Button();
        btnDuzenle = new Button();
        btnSil = new Button();
        lblKritikStok = new Label();
        lblKayitSayisi = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBaslik.Location = new Point(20, 14);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(223, 41);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Ürün Kataloğu";
        // 
        // lblAra
        // 
        lblAra.AutoSize = true;
        lblAra.Location = new Point(20, 61);
        lblAra.Name = "lblAra";
        lblAra.Size = new Size(173, 20);
        lblAra.TabIndex = 1;
        lblAra.Text = "Parça kodu veya ürün adı";
        // 
        // txtAra
        // 
        txtAra.Location = new Point(20, 83);
        txtAra.Name = "txtAra";
        txtAra.Size = new Size(300, 27);
        txtAra.TabIndex = 0;
        txtAra.KeyDown += txtAra_KeyDown;
        // 
        // btnAra
        // 
        btnAra.Location = new Point(330, 81);
        btnAra.Name = "btnAra";
        btnAra.Size = new Size(85, 31);
        btnAra.TabIndex = 1;
        btnAra.Text = "Ara";
        btnAra.Click += btnAra_Click;
        // 
        // lblMarka
        // 
        lblMarka.AutoSize = true;
        lblMarka.Location = new Point(435, 61);
        lblMarka.Name = "lblMarka";
        lblMarka.Size = new Size(50, 20);
        lblMarka.TabIndex = 2;
        lblMarka.Text = "Marka";
        // 
        // cmbMarka
        // 
        cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMarka.Location = new Point(435, 83);
        cmbMarka.Name = "cmbMarka";
        cmbMarka.Size = new Size(230, 28);
        cmbMarka.TabIndex = 2;
        cmbMarka.SelectedIndexChanged += cmbMarka_SelectedIndexChanged;
        // 
        // btnTemizle
        // 
        btnTemizle.Location = new Point(680, 81);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(110, 31);
        btnTemizle.TabIndex = 3;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        // 
        // dgvUrunler
        // 
        dgvUrunler.AllowUserToAddRows = false;
        dgvUrunler.AllowUserToDeleteRows = false;
        dgvUrunler.AllowUserToResizeRows = false;
        dgvUrunler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUrunler.BackgroundColor = Color.White;
        dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUrunler.Location = new Point(20, 130);
        dgvUrunler.MultiSelect = false;
        dgvUrunler.Name = "dgvUrunler";
        dgvUrunler.ReadOnly = true;
        dgvUrunler.RowHeadersVisible = false;
        dgvUrunler.RowHeadersWidth = 51;
        dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUrunler.Size = new Size(960, 410);
        dgvUrunler.TabIndex = 4;
        dgvUrunler.DataBindingComplete += dgvUrunler_DataBindingComplete;
        // 
        // btnEkle
        // 
        btnEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEkle.Location = new Point(20, 555);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(100, 34);
        btnEkle.TabIndex = 5;
        btnEkle.Text = "Ekle";
        btnEkle.Click += btnEkle_Click;
        // 
        // btnDuzenle
        // 
        btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDuzenle.Location = new Point(130, 555);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(100, 34);
        btnDuzenle.TabIndex = 6;
        btnDuzenle.Text = "Düzenle";
        btnDuzenle.Click += btnDuzenle_Click;
        // 
        // btnSil
        // 
        btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSil.Location = new Point(240, 555);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(100, 34);
        btnSil.TabIndex = 7;
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;
        // 
        // lblKritikStok
        // 
        lblKritikStok.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lblKritikStok.BackColor = Color.MistyRose;
        lblKritikStok.Location = new Point(715, 558);
        lblKritikStok.Name = "lblKritikStok";
        lblKritikStok.Size = new Size(265, 28);
        lblKritikStok.TabIndex = 8;
        lblKritikStok.Text = "Kritik stok: 10 adetten az";
        lblKritikStok.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblKayitSayisi
        // 
        lblKayitSayisi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblKayitSayisi.AutoSize = true;
        lblKayitSayisi.Location = new Point(20, 601);
        lblKayitSayisi.Name = "lblKayitSayisi";
        lblKayitSayisi.Size = new Size(114, 20);
        lblKayitSayisi.TabIndex = 9;
        lblKayitSayisi.Text = "0 ürün listelendi";
        // 
        // FrmUrunler
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 635);
        Controls.Add(lblBaslik);
        Controls.Add(lblAra);
        Controls.Add(txtAra);
        Controls.Add(btnAra);
        Controls.Add(lblMarka);
        Controls.Add(cmbMarka);
        Controls.Add(btnTemizle);
        Controls.Add(dgvUrunler);
        Controls.Add(btnEkle);
        Controls.Add(btnDuzenle);
        Controls.Add(btnSil);
        Controls.Add(lblKritikStok);
        Controls.Add(lblKayitSayisi);
        MinimumSize = new Size(850, 480);
        Name = "FrmUrunler";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ParçaHattı B2B - Ürün Kataloğu";
        Load += FrmUrunler_Load;
        ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblBaslik;
    private Label lblAra;
    private TextBox txtAra;
    private Button btnAra;
    private Label lblMarka;
    private ComboBox cmbMarka;
    private Button btnTemizle;
    private DataGridView dgvUrunler;
    private Button btnEkle;
    private Button btnDuzenle;
    private Button btnSil;
    private Label lblKritikStok;
    private Label lblKayitSayisi;
}

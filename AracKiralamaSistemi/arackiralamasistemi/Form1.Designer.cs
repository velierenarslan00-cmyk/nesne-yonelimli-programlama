using System;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaSistemi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpAracEkle;
        private TextBox txtMarka;
        private TextBox txtModel;
        private TextBox txtRenk;
        private NumericUpDown nudUretimYili;
        private NumericUpDown nudGunlukUcret;
        private NumericUpDown nudKapiSayisi;
        private ComboBox cmbYakitTuru;
        private ComboBox cmbVitesTuru;
        private Button btnAracEkle;

        private GroupBox grpKiralama;
        private TextBox txtSecilenAracId;
        private Label lblSecilenAracDetay;
        private TextBox txtMusteri;
        private TextBox txtTelefon;
        private DateTimePicker dtpBaslangic;
        private NumericUpDown nudGunSayisi;
        private Label lblToplamUcret;
        private Button btnHesapla;
        private Button btnKirala;
        private Button btnTeslimAl;
        private Button btnAracSil;

        private GroupBox grpAracListe;
        private TextBox txtArama;
        private Button btnAra;
        private CheckBox chkSadeceMusait;
        private Label lblGunlukGelir;
        private DataGridView dgvAraclar;

        private GroupBox grpKiralamaGecmisi;
        private DataGridView dgvKiralamalar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Araç Kiralama Yönetim Sistemi";
            this.Size = new Size(1280, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += new EventHandler(this.Form1_Load);

            // --- ARAÇ EKLEME ---
            this.grpAracEkle = new GroupBox { Text = "Araç Bilgileri (Ekle)", Location = new Point(15, 12), Size = new Size(360, 355) };

            this.grpAracEkle.Controls.Add(new Label { Text = "Marka:", Location = new Point(15, 28), AutoSize = true });
            this.txtMarka = new TextBox { Location = new Point(125, 25), Size = new Size(210, 23) };

            this.grpAracEkle.Controls.Add(new Label { Text = "Model:", Location = new Point(15, 62), AutoSize = true });
            this.txtModel = new TextBox { Location = new Point(125, 59), Size = new Size(210, 23) };

            this.grpAracEkle.Controls.Add(new Label { Text = "Renk:", Location = new Point(15, 96), AutoSize = true });
            this.txtRenk = new TextBox { Location = new Point(125, 93), Size = new Size(210, 23) };

            this.grpAracEkle.Controls.Add(new Label { Text = "Üretim Yılı:", Location = new Point(15, 130), AutoSize = true });
            this.nudUretimYili = new NumericUpDown { Location = new Point(125, 127), Size = new Size(210, 23), Minimum = 1950, Maximum = 2030, Value = 2024 };

            this.grpAracEkle.Controls.Add(new Label { Text = "Günlük Ücret:", Location = new Point(15, 164), AutoSize = true });
            this.nudGunlukUcret = new NumericUpDown { Location = new Point(125, 161), Size = new Size(210, 23), Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Value = 1250 };

            this.grpAracEkle.Controls.Add(new Label { Text = "Kapı Sayısı:", Location = new Point(15, 198), AutoSize = true });
            this.nudKapiSayisi = new NumericUpDown { Location = new Point(125, 195), Size = new Size(210, 23), Minimum = 2, Maximum = 6, Value = 4 };

            this.grpAracEkle.Controls.Add(new Label { Text = "Yakıt Türü:", Location = new Point(15, 232), AutoSize = true });
            this.cmbYakitTuru = new ComboBox { Location = new Point(125, 229), Size = new Size(210, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            this.grpAracEkle.Controls.Add(new Label { Text = "Vites Türü:", Location = new Point(15, 266), AutoSize = true });
            this.cmbVitesTuru = new ComboBox { Location = new Point(125, 263), Size = new Size(210, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            this.btnAracEkle = new Button { Text = "ARAÇ EKLE", Location = new Point(125, 302), Size = new Size(210, 34) };
            this.btnAracEkle.Click += new EventHandler(this.btnAracEkle_Click);

            this.grpAracEkle.Controls.AddRange(new Control[] {
                txtMarka, txtModel, txtRenk, nudUretimYili, nudGunlukUcret, nudKapiSayisi, cmbYakitTuru, cmbVitesTuru, btnAracEkle
            });

            // --- KİRALAMA ---
            this.grpKiralama = new GroupBox { Text = "Kiralama İşlemleri", Location = new Point(15, 378), Size = new Size(360, 345) };

            this.grpKiralama.Controls.Add(new Label { Text = "Seçilen Araç ID:", Location = new Point(15, 28), AutoSize = true });
            this.txtSecilenAracId = new TextBox { Location = new Point(125, 25), Size = new Size(80, 23), ReadOnly = true };
            this.lblSecilenAracDetay = new Label { Text = "Araç seçilmedi", Location = new Point(15, 54), Size = new Size(325, 20), ForeColor = Color.DimGray };

            this.grpKiralama.Controls.Add(new Label { Text = "Müşteri Ad Soyad:", Location = new Point(15, 82), AutoSize = true });
            this.txtMusteri = new TextBox { Location = new Point(125, 79), Size = new Size(210, 23) };

            this.grpKiralama.Controls.Add(new Label { Text = "Telefon:", Location = new Point(15, 116), AutoSize = true });
            this.txtTelefon = new TextBox { Location = new Point(125, 113), Size = new Size(210, 23) };

            this.grpKiralama.Controls.Add(new Label { Text = "Başlangıç Tarihi:", Location = new Point(15, 150), AutoSize = true });
            this.dtpBaslangic = new DateTimePicker { Location = new Point(125, 147), Size = new Size(210, 23), Format = DateTimePickerFormat.Short };

            this.grpKiralama.Controls.Add(new Label { Text = "Gün Sayısı:", Location = new Point(15, 184), AutoSize = true });
            this.nudGunSayisi = new NumericUpDown { Location = new Point(125, 181), Size = new Size(210, 23), Minimum = 0, Maximum = 365, Value = 3 };

            this.lblToplamUcret = new Label { Text = "Toplam: 0,00 TL", Location = new Point(15, 216), Size = new Size(320, 24), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            this.btnHesapla = new Button { Text = "Hesapla", Location = new Point(15, 248), Size = new Size(100, 32) };
            this.btnHesapla.Click += new EventHandler(this.btnHesapla_Click);

            this.btnKirala = new Button { Text = "Kirala", Location = new Point(125, 248), Size = new Size(100, 32) };
            this.btnKirala.Click += new EventHandler(this.btnKirala_Click);

            this.btnTeslimAl = new Button { Text = "Teslim Al", Location = new Point(235, 248), Size = new Size(100, 32) };
            this.btnTeslimAl.Click += new EventHandler(this.btnTeslimAl_Click);

            this.btnAracSil = new Button { Text = "Seçili Aracı Sil", Location = new Point(15, 290), Size = new Size(320, 32) };
            this.btnAracSil.Click += new EventHandler(this.btnAracSil_Click);

            this.grpKiralama.Controls.AddRange(new Control[] {
                txtSecilenAracId, lblSecilenAracDetay, txtMusteri, txtTelefon, dtpBaslangic,
                nudGunSayisi, lblToplamUcret, btnHesapla, btnKirala, btnTeslimAl, btnAracSil
            });

            // --- ARAÇ LİSTESİ ---
            this.grpAracListe = new GroupBox { Text = "Araç Listesi", Location = new Point(390, 12), Size = new Size(865, 355) };

            this.txtArama = new TextBox { Location = new Point(15, 26), Size = new Size(200, 23), PlaceholderText = "Marka veya model ara..." };
            this.btnAra = new Button { Text = "Ara", Location = new Point(222, 25), Size = new Size(70, 25) };
            this.btnAra.Click += new EventHandler(this.btnAra_Click);

            this.chkSadeceMusait = new CheckBox { Text = "Sadece Müsait Araçlar", Location = new Point(305, 27), AutoSize = true };
            this.chkSadeceMusait.CheckedChanged += new EventHandler(this.chkSadeceMusait_CheckedChanged);

            this.lblGunlukGelir = new Label { Text = "Günlük Toplam Gelir: 0,00 TL", Location = new Point(580, 29), Size = new Size(270, 20), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            this.dgvAraclar = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(835, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.dgvAraclar.CellClick += new DataGridViewCellEventHandler(this.dgvAraclar_CellClick);

            this.grpAracListe.Controls.AddRange(new Control[] { txtArama, btnAra, chkSadeceMusait, lblGunlukGelir, dgvAraclar });

            // --- KİRALAMA GEÇMİŞİ ---
            this.grpKiralamaGecmisi = new GroupBox { Text = "Kiralama Geçmişi", Location = new Point(390, 378), Size = new Size(865, 345) };

            this.dgvKiralamalar = new DataGridView
            {
                Location = new Point(15, 28),
                Size = new Size(835, 302),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.grpKiralamaGecmisi.Controls.Add(dgvKiralamalar);

            this.Controls.AddRange(new Control[] { grpAracEkle, grpKiralama, grpAracListe, grpKiralamaGecmisi });
        }
    }
}

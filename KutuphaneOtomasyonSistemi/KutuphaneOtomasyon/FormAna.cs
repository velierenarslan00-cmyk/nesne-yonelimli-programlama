using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // 1. FORM: Ana form
    class FormAna : Form
    {
        Label lblOzet;

        public FormAna()
        {
            Text = "Kütüphane Otomasyonu";
            Width = 420;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label baslik = new Label();
            baslik.Text = "KÜTÜPHANE OTOMASYONU";
            baslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            baslik.AutoSize = true;
            baslik.Left = 50;
            baslik.Top = 20;
            Controls.Add(baslik);

            Arac.Dugme(this, "Kitap İşlemleri", 100, 80, 200, KitapAc).Height = 40;
            Arac.Dugme(this, "Üye İşlemleri", 100, 130, 200, UyeAc).Height = 40;
            Arac.Dugme(this, "Ödünç İşlemleri", 100, 180, 200, OduncAc).Height = 40;
            Arac.Dugme(this, "Raporlar", 100, 230, 200, RaporAc).Height = 40;

            lblOzet = new Label();
            lblOzet.AutoSize = true;
            lblOzet.Left = 20;
            lblOzet.Top = 295;
            Controls.Add(lblOzet);

            OzetYenile();
        }

        void OzetYenile()
        {
            string kitap = Veritabani.Deger("SELECT COUNT(*) FROM Kitaplar", new string[0], new object[0]).ToString();
            string uye = Veritabani.Deger("SELECT COUNT(*) FROM Uyeler", new string[0], new object[0]).ToString();
            string aktif = Veritabani.Deger("SELECT COUNT(*) FROM Oduncler WHERE IadeTarihi IS NULL", new string[0], new object[0]).ToString();
            lblOzet.Text = "Kitap: " + kitap + "   Üye: " + uye + "   Ödünçte olan: " + aktif;
        }

        void KitapAc(object sender, EventArgs e) { new FormKitap().ShowDialog(); OzetYenile(); }
        void UyeAc(object sender, EventArgs e) { new FormUye().ShowDialog(); OzetYenile(); }
        void OduncAc(object sender, EventArgs e) { new FormOdunc().ShowDialog(); OzetYenile(); }
        void RaporAc(object sender, EventArgs e) { new FormRapor().ShowDialog(); }
    }
}

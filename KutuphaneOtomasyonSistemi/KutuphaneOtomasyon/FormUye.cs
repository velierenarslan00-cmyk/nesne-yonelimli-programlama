using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // 3. FORM: Uye islemleri (kayit, sil, guncelle, ara)
    class FormUye : Form
    {
        TextBox txtAd, txtTel, txtMail, txtAra;
        DataGridView grid;
        int seciliId = 0;

        public FormUye()
        {
            Text = "Üye İşlemleri";
            Width = 800;
            Height = 560;
            StartPosition = FormStartPosition.CenterParent;

            Arac.Etiket(this, "Ad Soyad:", 20, 20);
            txtAd = Arac.Kutu(this, 100, 20, 200);
            Arac.Etiket(this, "Telefon:", 20, 55);
            txtTel = Arac.Kutu(this, 100, 55, 200);
            Arac.Etiket(this, "E-posta:", 330, 20);
            txtMail = Arac.Kutu(this, 400, 20, 160);

            Arac.Dugme(this, "Kaydet", 590, 18, 80, Ekle);
            Arac.Dugme(this, "Güncelle", 680, 18, 80, Guncelle);
            Arac.Dugme(this, "Sil", 590, 52, 80, Sil);
            Arac.Dugme(this, "Temizle", 680, 52, 80, Temizle);

            Arac.Etiket(this, "Ara:", 20, 100);
            txtAra = Arac.Kutu(this, 100, 100, 200);
            Arac.Dugme(this, "Ara", 310, 98, 70, Ara);
            Arac.Dugme(this, "Tümü", 390, 98, 70, Tumu);

            grid = Arac.Tablo(this, 20, 140, 740, 360);
            grid.CellClick += GridTikla;

            Listele();
        }

        void Listele()
        {
            grid.DataSource = Uye.Listele();
        }

        void Temizle(object sender, EventArgs e)
        {
            seciliId = 0;
            txtAd.Text = "";
            txtTel.Text = "";
            txtMail.Text = "";
        }

        void Ekle(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "")
            {
                Arac.Hata("Ad Soyad boş olamaz.");
                return;
            }
            Uye u = new Uye(0, txtAd.Text.Trim(), txtTel.Text.Trim(), txtMail.Text.Trim());
            u.Ekle();
            Temizle(null, null);
            Listele();
        }

        void Guncelle(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                Arac.Hata("Önce tablodan bir üye seç.");
                return;
            }
            if (txtAd.Text.Trim() == "")
            {
                Arac.Hata("Ad Soyad boş olamaz.");
                return;
            }
            Uye u = new Uye(seciliId, txtAd.Text.Trim(), txtTel.Text.Trim(), txtMail.Text.Trim());
            u.Guncelle();
            Temizle(null, null);
            Listele();
        }

        void Sil(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                Arac.Hata("Önce tablodan bir üye seç.");
                return;
            }
            if (MessageBox.Show("Üye silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Uye u = new Uye(seciliId, "", "", "");
            if (!u.Sil())
            {
                Arac.Hata("Bu üyenin iade etmediği kitap var, silinemez.");
                return;
            }
            Temizle(null, null);
            Listele();
        }

        void Ara(object sender, EventArgs e)
        {
            grid.DataSource = Uye.Ara(txtAra.Text.Trim());
        }

        void Tumu(object sender, EventArgs e)
        {
            txtAra.Text = "";
            Listele();
        }

        void GridTikla(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = grid.Rows[e.RowIndex];
            seciliId = Convert.ToInt32(satir.Cells["Id"].Value);
            txtAd.Text = satir.Cells["AdSoyad"].Value.ToString();
            txtTel.Text = satir.Cells["Telefon"].Value.ToString();
            txtMail.Text = satir.Cells["Email"].Value.ToString();
        }
    }
}

using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // 2. FORM: Kitap islemleri (ekle, sil, guncelle, ara)
    class FormKitap : Form
    {
        TextBox txtAd, txtYazar, txtYil, txtStok, txtAra;
        DataGridView grid;
        int seciliId = 0;

        public FormKitap()
        {
            Text = "Kitap İşlemleri";
            Width = 800;
            Height = 560;
            StartPosition = FormStartPosition.CenterParent;

            Arac.Etiket(this, "Kitap Adı:", 20, 20);
            txtAd = Arac.Kutu(this, 100, 20, 200);
            Arac.Etiket(this, "Yazar:", 20, 55);
            txtYazar = Arac.Kutu(this, 100, 55, 200);
            Arac.Etiket(this, "Yıl:", 330, 20);
            txtYil = Arac.Kutu(this, 380, 20, 80);
            Arac.Etiket(this, "Stok:", 330, 55);
            txtStok = Arac.Kutu(this, 380, 55, 80);

            Arac.Dugme(this, "Ekle", 500, 18, 80, Ekle);
            Arac.Dugme(this, "Güncelle", 590, 18, 80, Guncelle);
            Arac.Dugme(this, "Sil", 680, 18, 80, Sil);
            Arac.Dugme(this, "Temizle", 500, 52, 80, Temizle);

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
            grid.DataSource = Kitap.Listele();
        }

        void Temizle(object sender, EventArgs e)
        {
            seciliId = 0;
            txtAd.Text = "";
            txtYazar.Text = "";
            txtYil.Text = "";
            txtStok.Text = "";
        }

        void Ekle(object sender, EventArgs e)
        {
            int yil, stok;
            if (txtAd.Text.Trim() == "" || !int.TryParse(txtYil.Text, out yil) || !int.TryParse(txtStok.Text, out stok))
            {
                Arac.Hata("Kitap adı boş olamaz, yıl ve stok sayı olmalı.");
                return;
            }
            Kitap k = new Kitap(0, txtAd.Text.Trim(), txtYazar.Text.Trim(), yil, stok);
            k.Ekle();
            Temizle(null, null);
            Listele();
        }

        void Guncelle(object sender, EventArgs e)
        {
            int yil, stok;
            if (seciliId == 0)
            {
                Arac.Hata("Önce tablodan bir kitap seç.");
                return;
            }
            if (txtAd.Text.Trim() == "" || !int.TryParse(txtYil.Text, out yil) || !int.TryParse(txtStok.Text, out stok))
            {
                Arac.Hata("Kitap adı boş olamaz, yıl ve stok sayı olmalı.");
                return;
            }
            Kitap k = new Kitap(seciliId, txtAd.Text.Trim(), txtYazar.Text.Trim(), yil, stok);
            k.Guncelle();
            Temizle(null, null);
            Listele();
        }

        void Sil(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                Arac.Hata("Önce tablodan bir kitap seç.");
                return;
            }
            if (MessageBox.Show("Kitap silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Kitap k = new Kitap(seciliId, "", "", 0, 0);
            if (!k.Sil())
            {
                Arac.Hata("Bu kitap şu an ödünçte, silinemez.");
                return;
            }
            Temizle(null, null);
            Listele();
        }

        void Ara(object sender, EventArgs e)
        {
            grid.DataSource = Kitap.Ara(txtAra.Text.Trim());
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
            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtYazar.Text = satir.Cells["Yazar"].Value.ToString();
            txtYil.Text = satir.Cells["Yil"].Value.ToString();
            txtStok.Text = satir.Cells["Stok"].Value.ToString();
        }
    }
}

using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // 4. FORM: Odunc alma / iade
    class FormOdunc : Form
    {
        ComboBox cmbKitap, cmbUye;
        DataGridView grid;

        public FormOdunc()
        {
            Text = "Ödünç İşlemleri";
            Width = 800;
            Height = 520;
            StartPosition = FormStartPosition.CenterParent;

            Arac.Etiket(this, "Kitap:", 20, 20);
            cmbKitap = new ComboBox();
            cmbKitap.Left = 80;
            cmbKitap.Top = 20;
            cmbKitap.Width = 250;
            cmbKitap.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbKitap);

            Arac.Etiket(this, "Üye:", 360, 20);
            cmbUye = new ComboBox();
            cmbUye.Left = 410;
            cmbUye.Top = 20;
            cmbUye.Width = 200;
            cmbUye.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbUye);

            Arac.Dugme(this, "Ödünç Ver", 640, 18, 110, OduncVer);

            Arac.Etiket(this, "Şu an ödünçte olan kitaplar (iade için satırı seç):", 20, 65);
            grid = Arac.Tablo(this, 20, 95, 740, 330);
            Arac.Dugme(this, "İade Al", 640, 435, 110, IadeAl);

            Yenile();
        }

        void Yenile()
        {
            cmbKitap.DisplayMember = "Ad";
            cmbKitap.ValueMember = "Id";
            cmbKitap.DataSource = Kitap.StoktaOlanlar();

            cmbUye.DisplayMember = "AdSoyad";
            cmbUye.ValueMember = "Id";
            cmbUye.DataSource = Uye.Listele();

            grid.DataSource = Odunc.AktifListele();
        }

        void OduncVer(object sender, EventArgs e)
        {
            if (cmbKitap.SelectedValue == null || cmbUye.SelectedValue == null)
            {
                Arac.Hata("Kitap ve üye seçmelisin (stokta kitap / kayıtlı üye olmalı).");
                return;
            }
            int kitapId = Convert.ToInt32(cmbKitap.SelectedValue);
            int uyeId = Convert.ToInt32(cmbUye.SelectedValue);

            Odunc o = new Odunc(0, kitapId, uyeId, DateTime.Now);
            if (!o.Ver())
            {
                Arac.Hata("Kitap stokta yok.");
                return;
            }
            Arac.Bilgi("Ödünç verildi.");
            Yenile();
        }

        void IadeAl(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                Arac.Hata("İade için tablodan bir satır seç.");
                return;
            }
            int oduncId = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
            if (Odunc.IadeAl(oduncId))
            {
                Arac.Bilgi("İade alındı.");
                Yenile();
            }
        }
    }
}

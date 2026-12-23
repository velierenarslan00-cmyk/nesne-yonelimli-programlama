using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // 5. FORM: Raporlar (filtreleme + en cok odunc alinan kitaplar)
    class FormRapor : Form
    {
        ComboBox cmbTur;
        DateTimePicker dtBas, dtBit;
        TextBox txtAra;
        DataGridView grid;
        Label lblSonuc;

        public FormRapor()
        {
            Text = "Raporlar";
            Width = 800;
            Height = 560;
            StartPosition = FormStartPosition.CenterParent;

            Arac.Etiket(this, "Rapor:", 20, 20);
            cmbTur = new ComboBox();
            cmbTur.Left = 80;
            cmbTur.Top = 20;
            cmbTur.Width = 260;
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Items.Add("Tüm ödünç hareketleri");
            cmbTur.Items.Add("İade edilmeyenler");
            cmbTur.Items.Add("Geciken kitaplar (14 günden fazla)");
            cmbTur.Items.Add("En çok ödünç alınan kitaplar");
            cmbTur.SelectedIndex = 0;
            Controls.Add(cmbTur);

            Arac.Etiket(this, "Başlangıç:", 20, 60);
            dtBas = new DateTimePicker();
            dtBas.Left = 90;
            dtBas.Top = 58;
            dtBas.Width = 120;
            dtBas.Format = DateTimePickerFormat.Short;
            dtBas.Value = DateTime.Now.AddMonths(-1);
            Controls.Add(dtBas);

            Arac.Etiket(this, "Bitiş:", 230, 60);
            dtBit = new DateTimePicker();
            dtBit.Left = 280;
            dtBit.Top = 58;
            dtBit.Width = 120;
            dtBit.Format = DateTimePickerFormat.Short;
            Controls.Add(dtBit);

            Arac.Etiket(this, "Kitap/Üye ara:", 430, 60);
            txtAra = Arac.Kutu(this, 520, 58, 140);

            Arac.Dugme(this, "Listele", 680, 56, 80, Listele);

            lblSonuc = new Label();
            lblSonuc.AutoSize = true;
            lblSonuc.Left = 20;
            lblSonuc.Top = 100;
            Controls.Add(lblSonuc);

            grid = Arac.Tablo(this, 20, 125, 740, 380);

            Listele(null, null);
        }

        void Listele(object sender, EventArgs e)
        {
            grid.DataSource = Odunc.Rapor(cmbTur.SelectedIndex, dtBas.Value, dtBit.Value, txtAra.Text.Trim());
            lblSonuc.Text = "Kayıt sayısı: " + grid.Rows.Count;
        }
    }
}

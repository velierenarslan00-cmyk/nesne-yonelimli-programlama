using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    // Formlarda tekrar tekrar kullanilan kucuk yardimci metotlar
    static class Arac
    {
        public static Label Etiket(Control ust, string yazi, int x, int y)
        {
            Label l = new Label();
            l.Text = yazi;
            l.Left = x;
            l.Top = y + 3;
            l.AutoSize = true;
            ust.Controls.Add(l);
            return l;
        }

        public static TextBox Kutu(Control ust, int x, int y, int w)
        {
            TextBox t = new TextBox();
            t.Left = x;
            t.Top = y;
            t.Width = w;
            ust.Controls.Add(t);
            return t;
        }

        public static Button Dugme(Control ust, string yazi, int x, int y, int w, EventHandler olay)
        {
            Button b = new Button();
            b.Text = yazi;
            b.Left = x;
            b.Top = y;
            b.Width = w;
            b.Height = 28;
            b.Click += olay;
            ust.Controls.Add(b);
            return b;
        }

        public static DataGridView Tablo(Control ust, int x, int y, int w, int h)
        {
            DataGridView g = new DataGridView();
            g.Left = x;
            g.Top = y;
            g.Width = w;
            g.Height = h;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ust.Controls.Add(g);
            return g;
        }

        public static void Hata(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Bilgi(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

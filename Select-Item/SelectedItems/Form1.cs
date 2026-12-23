using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SelectedItems
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] siralama = new string[100];
        int sayac = 0;
        private void button1_Click(object sender, EventArgs e)
        {

            // Seçim sırasına göre listBox2'ye gönder
            for (int j = 0; j < sayac; j++)
            {
                listBox2.Items.Add(siralama[j]);
            }

            
        }
        


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1) Seçimi kaldırılanları diziden çıkar
            int i = 0;
            while (i < sayac)
            {
                bool hala = false;
                for (int k = 0; k < listBox1.SelectedItems.Count; k++)
                {
                    if (listBox1.SelectedItems[k].ToString() == siralama[i])
                    {
                        hala = true;
                    }
                }

                if (hala == false)
                {
                    for (int j = i; j < sayac - 1; j++)
                    {
                        siralama[j] = siralama[j + 1];
                    }
                    sayac--;
                }
                else
                {
                    i++;
                }
            }

            // 2) Yeni seçilenleri dizinin sonuna ekle
            for (int k = 0; k < listBox1.SelectedItems.Count; k++)
            {
                string secili = listBox1.SelectedItems[k].ToString();
                bool var = false;

                for (int j = 0; j < sayac; j++)
                {
                    if (siralama[j] == secili)
                    {
                        var = true;
                    }
                }

                if (var == false)
                {
                    siralama[sayac] = secili;
                    sayac++;
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
        }
    }
    
}

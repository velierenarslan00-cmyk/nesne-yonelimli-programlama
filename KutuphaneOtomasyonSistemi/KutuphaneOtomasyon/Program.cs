using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyon
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Veritabani.Baslat();          // tablolar yoksa olusturur
            Application.Run(new FormAna());
        }
    }
}

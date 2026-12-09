using System;

namespace AracKiralamaSistemi
{
    public class Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public string Renk { get; set; }
        public int UretimYili { get; set; }
        public decimal GunlukUcret { get; set; }

        public Arac()
        {
        }

        public Arac(string marka, string model, string renk, int uretimYili, decimal gunlukUcret)
        {
            Marka = marka;
            Model = model;
            Renk = renk;
            UretimYili = uretimYili;
            GunlukUcret = gunlukUcret;
        }

        public virtual string AracBilgiGetir()
        {
            return $"{UretimYili} {Marka} {Model} ({Renk}) - Günlük: {GunlukUcret:N2} TL";
        }
    }
}

using System;

namespace AracKiralamaSistemi
{
    public class Otomobil : Arac
    {
        public int KapiSayisi { get; set; }
        public string YakitTuru { get; set; }
        public string VitesTuru { get; set; }

        public Otomobil()
        {
        }

        public Otomobil(
            string marka,
            string model,
            string renk,
            int uretimYili,
            decimal gunlukUcret,
            int kapiSayisi,
            string yakitTuru,
            string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.KapiSayisi = kapiSayisi;
            this.YakitTuru = yakitTuru;
            this.VitesTuru = vitesTuru;
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} | {KapiSayisi} Kapı, {YakitTuru}, {VitesTuru}";
        }

        // Kiralama ücretini sınıf içinde hesaplar (Elektrik: %5 indirim, 7+ gün: %10 indirim)
        public decimal KiralamaUcretiHesapla(int gun)
        {
            if (gun <= 0)
                throw new ArgumentException("Gün sayısı 1 veya daha büyük olmalıdır.");

            decimal tutar = GunlukUcret * gun;

            if (string.Equals(YakitTuru, "Elektrik", StringComparison.OrdinalIgnoreCase))
            {
                tutar *= 0.95m;
            }

            if (gun >= 7)
            {
                tutar *= 0.90m;
            }

            return Math.Round(tutar, 2);
        }
    }
}

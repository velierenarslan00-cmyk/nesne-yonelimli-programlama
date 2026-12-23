using System;
using System.Data;

namespace KutuphaneOtomasyon
{
    class Kitap
    {
        public int Id;
        public string Ad;
        public string Yazar;
        public int Yil;
        public int Stok;

        // Constructor
        public Kitap(int id, string ad, string yazar, int yil, int stok)
        {
            Id = id;
            Ad = ad;
            Yazar = yazar;
            Yil = yil;
            Stok = stok;
        }

        public void Ekle()
        {
            Veritabani.Calistir("INSERT INTO Kitaplar (Ad, Yazar, Yil, Stok) VALUES (@ad, @yazar, @yil, @stok)",
                new string[] { "@ad", "@yazar", "@yil", "@stok" },
                new object[] { Ad, Yazar, Yil, Stok });
        }

        public void Guncelle()
        {
            Veritabani.Calistir("UPDATE Kitaplar SET Ad=@ad, Yazar=@yazar, Yil=@yil, Stok=@stok WHERE Id=@id",
                new string[] { "@ad", "@yazar", "@yil", "@stok", "@id" },
                new object[] { Ad, Yazar, Yil, Stok, Id });
        }

        // Kitap su an kimde ise silinemez
        public bool Sil()
        {
            object sayi = Veritabani.Deger("SELECT COUNT(*) FROM Oduncler WHERE KitapId=@id AND IadeTarihi IS NULL",
                new string[] { "@id" }, new object[] { Id });
            if (Convert.ToInt32(sayi) > 0) return false;
            Veritabani.Calistir("DELETE FROM Kitaplar WHERE Id=@id", new string[] { "@id" }, new object[] { Id });
            return true;
        }

        public static DataTable Listele()
        {
            return Veritabani.Tablo("SELECT * FROM Kitaplar ORDER BY Ad", new string[0], new object[0]);
        }

        public static DataTable Ara(string aranan)
        {
            return Veritabani.Tablo("SELECT * FROM Kitaplar WHERE Ad LIKE @a OR Yazar LIKE @a ORDER BY Ad",
                new string[] { "@a" }, new object[] { "%" + aranan + "%" });
        }

        public static DataTable StoktaOlanlar()
        {
            return Veritabani.Tablo("SELECT Id, Ad FROM Kitaplar WHERE Stok > 0 ORDER BY Ad", new string[0], new object[0]);
        }
    }
}

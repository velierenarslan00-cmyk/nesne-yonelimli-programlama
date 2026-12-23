using System;
using System.Data;

namespace KutuphaneOtomasyon
{
    class Odunc
    {
        public int Id;
        public int KitapId;
        public int UyeId;
        public DateTime AlisTarihi;

        // Constructor
        public Odunc(int id, int kitapId, int uyeId, DateTime alisTarihi)
        {
            Id = id;
            KitapId = kitapId;
            UyeId = uyeId;
            AlisTarihi = alisTarihi;
        }

        // Odunc ver: stok kontrolu + stok dusurme
        public bool Ver()
        {
            object stok = Veritabani.Deger("SELECT Stok FROM Kitaplar WHERE Id=@id",
                new string[] { "@id" }, new object[] { KitapId });
            if (stok == null || Convert.ToInt32(stok) <= 0) return false;

            Veritabani.Calistir("INSERT INTO Oduncler (KitapId, UyeId, AlisTarihi) VALUES (@k, @u, @t)",
                new string[] { "@k", "@u", "@t" },
                new object[] { KitapId, UyeId, AlisTarihi.Date });
            Veritabani.Calistir("UPDATE Kitaplar SET Stok = Stok - 1 WHERE Id=@id",
                new string[] { "@id" }, new object[] { KitapId });
            return true;
        }

        // Iade al: tarih yaz + stok artir
        public static bool IadeAl(int oduncId)
        {
            object kitapId = Veritabani.Deger("SELECT KitapId FROM Oduncler WHERE Id=@id AND IadeTarihi IS NULL",
                new string[] { "@id" }, new object[] { oduncId });
            if (kitapId == null) return false;

            Veritabani.Calistir("UPDATE Oduncler SET IadeTarihi=@t WHERE Id=@id",
                new string[] { "@t", "@id" },
                new object[] { DateTime.Now.Date, oduncId });
            Veritabani.Calistir("UPDATE Kitaplar SET Stok = Stok + 1 WHERE Id=@k",
                new string[] { "@k" }, new object[] { Convert.ToInt32(kitapId) });
            return true;
        }

        // Su an kullanicida olan kitaplar
        public static DataTable AktifListele()
        {
            return Veritabani.Tablo(
                "SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, CONVERT(varchar(10), o.AlisTarihi, 104) AS AlisTarihi " +
                "FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId JOIN Uyeler u ON u.Id=o.UyeId " +
                "WHERE o.IadeTarihi IS NULL ORDER BY o.AlisTarihi",
                new string[0], new object[0]);
        }

        // Raporlar: tur = 0 tum oduncler, 1 iade edilmeyenler, 2 geciken (14 gun), 3 en cok odunc alinan kitaplar
        public static DataTable Rapor(int tur, DateTime bas, DateTime bit, string ara)
        {
            string[] adlar = new string[] { "@bas", "@bit", "@ara" };
            object[] degerler = new object[] { bas.Date, bit.Date, "%" + ara + "%" };

            if (tur == 3)
            {
                return Veritabani.Tablo(
                    "SELECT TOP 10 k.Ad AS Kitap, k.Yazar, COUNT(o.Id) AS OduncSayisi " +
                    "FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId " +
                    "WHERE o.AlisTarihi BETWEEN @bas AND @bit AND (k.Ad LIKE @ara OR k.Yazar LIKE @ara) " +
                    "GROUP BY k.Id, k.Ad, k.Yazar ORDER BY OduncSayisi DESC",
                    adlar, degerler);
            }

            string sql =
                "SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye, " +
                "CONVERT(varchar(10), o.AlisTarihi, 104) AS AlisTarihi, CONVERT(varchar(10), o.IadeTarihi, 104) AS IadeTarihi " +
                "FROM Oduncler o JOIN Kitaplar k ON k.Id=o.KitapId JOIN Uyeler u ON u.Id=o.UyeId " +
                "WHERE o.AlisTarihi BETWEEN @bas AND @bit AND (k.Ad LIKE @ara OR u.AdSoyad LIKE @ara) ";
            if (tur == 1) sql += "AND o.IadeTarihi IS NULL ";
            if (tur == 2) sql += "AND o.IadeTarihi IS NULL AND DATEADD(day, 14, o.AlisTarihi) < GETDATE() ";
            sql += "ORDER BY o.AlisTarihi DESC";
            return Veritabani.Tablo(sql, adlar, degerler);
        }
    }
}

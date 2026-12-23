using System;
using System.Data;

namespace KutuphaneOtomasyon
{
    class Uye
    {
        public int Id;
        public string AdSoyad;
        public string Telefon;
        public string Email;

        // Constructor
        public Uye(int id, string adSoyad, string telefon, string email)
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
            Email = email;
        }

        public void Ekle()
        {
            Veritabani.Calistir("INSERT INTO Uyeler (AdSoyad, Telefon, Email) VALUES (@ad, @tel, @mail)",
                new string[] { "@ad", "@tel", "@mail" },
                new object[] { AdSoyad, Telefon, Email });
        }

        public void Guncelle()
        {
            Veritabani.Calistir("UPDATE Uyeler SET AdSoyad=@ad, Telefon=@tel, Email=@mail WHERE Id=@id",
                new string[] { "@ad", "@tel", "@mail", "@id" },
                new object[] { AdSoyad, Telefon, Email, Id });
        }

        // Uyenin iade etmedigi kitap varsa silinemez
        public bool Sil()
        {
            object sayi = Veritabani.Deger("SELECT COUNT(*) FROM Oduncler WHERE UyeId=@id AND IadeTarihi IS NULL",
                new string[] { "@id" }, new object[] { Id });
            if (Convert.ToInt32(sayi) > 0) return false;
            Veritabani.Calistir("DELETE FROM Uyeler WHERE Id=@id", new string[] { "@id" }, new object[] { Id });
            return true;
        }

        public static DataTable Listele()
        {
            return Veritabani.Tablo("SELECT * FROM Uyeler ORDER BY AdSoyad", new string[0], new object[0]);
        }

        public static DataTable Ara(string aranan)
        {
            return Veritabani.Tablo("SELECT * FROM Uyeler WHERE AdSoyad LIKE @a OR Telefon LIKE @a OR Email LIKE @a ORDER BY AdSoyad",
                new string[] { "@a" }, new object[] { "%" + aranan + "%" });
        }
    }
}

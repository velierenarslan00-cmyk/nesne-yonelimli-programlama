using System;
using System.Data;
using System.Data.SqlClient;

namespace KutuphaneOtomasyon
{
    // Veritabani islemleri (MS SQL Server)
    static class Veritabani
    {
        // Sunucu adini kendi bilgisayarina gore degistir:
        //   Visual Studio ile gelen LocalDB : (localdb)\MSSQLLocalDB
        //   SQL Server Express              : .\SQLEXPRESS
        //   Okul bilgisayari / tam surum    : . veya BILGISAYARADI
        static string sunucu = @"DESKTOP-5VIAPKU";
        static string dbAdi = "KutuphaneDB";

        static string baglantiMaster = "Server=" + sunucu + ";Database=master;Integrated Security=True;";
        static string baglanti = "Server=" + sunucu + ";Database=" + dbAdi + ";Integrated Security=True;";

        // Veritabani ve tablolar yoksa olusturur
        public static void Baslat()
        {
            using (SqlConnection con = new SqlConnection(baglantiMaster))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("IF DB_ID('" + dbAdi + "') IS NULL CREATE DATABASE " + dbAdi, con);
                cmd.ExecuteNonQuery();
            }

            string sql =
                "IF OBJECT_ID('Kitaplar','U') IS NULL CREATE TABLE Kitaplar (Id INT IDENTITY(1,1) PRIMARY KEY, Ad NVARCHAR(200), Yazar NVARCHAR(100), Yil INT, Stok INT);" +
                "IF OBJECT_ID('Uyeler','U') IS NULL CREATE TABLE Uyeler (Id INT IDENTITY(1,1) PRIMARY KEY, AdSoyad NVARCHAR(100), Telefon NVARCHAR(20), Email NVARCHAR(100));" +
                "IF OBJECT_ID('Oduncler','U') IS NULL CREATE TABLE Oduncler (Id INT IDENTITY(1,1) PRIMARY KEY, KitapId INT, UyeId INT, AlisTarihi DATE, IadeTarihi DATE NULL);";
            Calistir(sql, new string[0], new object[0]);
        }

        // INSERT / UPDATE / DELETE
        public static int Calistir(string sql, string[] adlar, object[] degerler)
        {
            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    for (int i = 0; i < adlar.Length; i++)
                        cmd.Parameters.AddWithValue(adlar[i], degerler[i]);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // SELECT -> DataTable
        public static DataTable Tablo(string sql, string[] adlar, object[] degerler)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    for (int i = 0; i < adlar.Length; i++)
                        cmd.Parameters.AddWithValue(adlar[i], degerler[i]);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Tek deger donduren sorgu (COUNT gibi)
        public static object Deger(string sql, string[] adlar, object[] degerler)
        {
            using (SqlConnection con = new SqlConnection(baglanti))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    for (int i = 0; i < adlar.Length; i++)
                        cmd.Parameters.AddWithValue(adlar[i], degerler[i]);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}

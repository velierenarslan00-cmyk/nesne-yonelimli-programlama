using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace AracKiralamaSistemi
{
    public partial class Form1 : Form
    {
        // Kendi SQL Server sunucu adını buraya yaz (örnek: Server=.; veya Server=.\SQLEXPRESS;)
        private readonly string baglantiCumlesi =
            @"Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";

        private int seciliAracId = 0;
        private string seciliAracDurum = string.Empty;
        private Otomobil seciliOtomobilNesnesi = null;
        private decimal hesaplananToplamUcret = 0m;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                ComboBoxlariDoldur();
                AraclariListele();
                KiralamalariListele();
                GunlukGeliriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Başlatma sırasında veritabanı hatası oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComboBoxlariDoldur()
        {
            cmbYakitTuru.Items.Clear();
            cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            cmbYakitTuru.SelectedIndex = 0;

            cmbVitesTuru.Items.Clear();
            cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });
            cmbVitesTuru.SelectedIndex = 0;
        }

        private void AraclariListele(string aramaMetni = "")
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum
                        FROM Araclar
                        WHERE 1 = 1";

                    if (chkSadeceMusait.Checked)
                    {
                        sql += " AND Durum = N'Müsait'";
                    }

                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        sql += " AND (Marka LIKE @Arama OR Model LIKE @Arama)";
                    }

                    sql += " ORDER BY AracId DESC";

                    using (SqlCommand komut = new SqlCommand(sql, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(aramaMetni))
                        {
                            komut.Parameters.AddWithValue("@Arama", "%" + aramaMetni.Trim() + "%");
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvAraclar.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç listesi yüklenirken hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT 
                            k.KiralamaId,
                            k.AracId,
                            (a.Marka + N' ' + a.Model) AS Arac,
                            k.MusteriAdSoyad,
                            k.Telefon,
                            k.BaslangicTarihi,
                            k.GunSayisi,
                            k.ToplamUcret,
                            k.TeslimDurumu
                        FROM Kiralamalar k
                        INNER JOIN Araclar a ON k.AracId = a.AracId
                        ORDER BY k.KiralamaId DESC";

                    using (SqlCommand komut = new SqlCommand(sql, baglanti))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(komut);
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvKiralamalar.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama geçmişi yüklenirken hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GunlukGeliriGuncelle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT ISNULL(SUM(ToplamUcret), 0)
                        FROM Kiralamalar
                        WHERE CAST(BaslangicTarihi AS DATE) = CAST(GETDATE() AS DATE)
                          AND TeslimDurumu <> N'İptal'";

                    using (SqlCommand komut = new SqlCommand(sql, baglanti))
                    {
                        baglanti.Open();
                        decimal gelir = Convert.ToDecimal(komut.ExecuteScalar());
                        lblGunlukGelir.Text = $"Günlük Toplam Gelir: {gelir:N2} TL";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük gelir hesaplanırken hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            string renk = txtRenk.Text.Trim();
            int yil = (int)nudUretimYili.Value;
            decimal gunlukUcret = nudGunlukUcret.Value;
            int kapiSayisi = (int)nudKapiSayisi.Value;
            string yakitTuru = cmbYakitTuru.SelectedItem?.ToString() ?? "Benzin";
            string vitesTuru = cmbVitesTuru.SelectedItem?.ToString() ?? "Manuel";

            if (string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
            {
                MessageBox.Show("Marka ve model alanları boş bırakılamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(renk))
            {
                renk = "Belirtilmedi";
            }

            int maxGecerliYil = DateTime.Now.Year + 1;
            if (yil < 1950 || yil > maxGecerliYil)
            {
                MessageBox.Show($"Üretim yılı 1950 ile {maxGecerliYil} arasında olmalıdır.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret 0 veya negatif olamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Otomobil yeniOtomobil = new Otomobil(
                    marka, model, renk, yil, gunlukUcret, kapiSayisi, yakitTuru, vitesTuru);

                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        INSERT INTO Araclar
                            (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
                        VALUES
                            (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru, N'Müsait')";

                    using (SqlCommand komut = new SqlCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@Marka", yeniOtomobil.Marka);
                        komut.Parameters.AddWithValue("@Model", yeniOtomobil.Model);
                        komut.Parameters.AddWithValue("@Renk", yeniOtomobil.Renk);
                        komut.Parameters.AddWithValue("@UretimYili", yeniOtomobil.UretimYili);
                        komut.Parameters.AddWithValue("@GunlukUcret", yeniOtomobil.GunlukUcret);
                        komut.Parameters.AddWithValue("@KapiSayisi", yeniOtomobil.KapiSayisi);
                        komut.Parameters.AddWithValue("@YakitTuru", yeniOtomobil.YakitTuru);
                        komut.Parameters.AddWithValue("@VitesTuru", yeniOtomobil.VitesTuru);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç başarıyla eklendi.\n" + yeniOtomobil.AracBilgiGetir(),
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AlanlariTemizle();
                AraclariListele(txtArama.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken veritabanı hatası oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvAraclar.Rows.Count == 0)
                return;

            DataGridViewRow satir = dgvAraclar.Rows[e.RowIndex];
            if (satir.Cells["AracId"].Value == null)
                return;

            seciliAracId = Convert.ToInt32(satir.Cells["AracId"].Value);
            SecilenAracBilgileriniGetir(seciliAracId);
        }

        private void SecilenAracBilgileriniGetir(int aracId)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sql = @"
                        SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum
                        FROM Araclar
                        WHERE AracId = @AracId";

                    using (SqlCommand komut = new SqlCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@AracId", aracId);
                        baglanti.Open();

                        using (SqlDataReader reader = komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string marka = reader["Marka"].ToString();
                                string model = reader["Model"].ToString();
                                string renk = reader["Renk"].ToString();
                                int yil = Convert.ToInt32(reader["UretimYili"]);
                                decimal gunlukUcret = Convert.ToDecimal(reader["GunlukUcret"]);
                                int kapiSayisi = Convert.ToInt32(reader["KapiSayisi"]);
                                string yakitTuru = reader["YakitTuru"].ToString();
                                string vitesTuru = reader["VitesTuru"].ToString();
                                seciliAracDurum = reader["Durum"].ToString();

                                seciliOtomobilNesnesi = new Otomobil(
                                    marka, model, renk, yil, gunlukUcret, kapiSayisi, yakitTuru, vitesTuru);

                                txtSecilenAracId.Text = aracId.ToString();
                                lblSecilenAracDetay.Text = $"{marka} {model} ({gunlukUcret:N2} TL/gün) - {seciliAracDurum}";
                                hesaplananToplamUcret = 0m;
                                lblToplamUcret.Text = "Toplam: 0,00 TL";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçilen araç bilgileri alınırken hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0 || seciliOtomobilNesnesi == null)
            {
                MessageBox.Show("Lütfen önce listeden bir araç seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gun = (int)nudGunSayisi.Value;
            if (gun <= 0)
            {
                MessageBox.Show("Gün sayısı 0 veya negatif olamaz. En az 1 gün giriniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                hesaplananToplamUcret = seciliOtomobilNesnesi.KiralamaUcretiHesapla(gun);
                lblToplamUcret.Text = $"Toplam: {hesaplananToplamUcret.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"))} TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ücret hesaplanırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0 || seciliOtomobilNesnesi == null)
            {
                MessageBox.Show("Lütfen kiralamak için bir araç seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SecilenAracBilgileriniGetir(seciliAracId);

            if (!string.Equals(seciliAracDurum, "Müsait", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bu araç şu anda 'Kirada' durumunda. Tekrar kiralanamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string musteri = txtMusteri.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            int gun = (int)nudGunSayisi.Value;

            if (string.IsNullOrWhiteSpace(musteri))
            {
                MessageBox.Show("Müşteri adı soyadı boş bırakılamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (gun <= 0)
            {
                MessageBox.Show("Gün sayısı 1 veya daha büyük olmalıdır.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal toplamUcret = seciliOtomobilNesnesi.KiralamaUcretiHesapla(gun);
                hesaplananToplamUcret = toplamUcret;
                lblToplamUcret.Text = $"Toplam: {toplamUcret.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"))} TL";

                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    SqlTransaction transaction = baglanti.BeginTransaction();

                    try
                    {
                        string insertSql = @"
                            INSERT INTO Kiralamalar
                                (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
                            VALUES
                                (@AracId, @MusteriAdSoyad, @Telefon, @BaslangicTarihi, @GunSayisi, @ToplamUcret, N'Kirada')";

                        using (SqlCommand insertKomut = new SqlCommand(insertSql, baglanti, transaction))
                        {
                            insertKomut.Parameters.AddWithValue("@AracId", seciliAracId);
                            insertKomut.Parameters.AddWithValue("@MusteriAdSoyad", musteri);
                            insertKomut.Parameters.AddWithValue("@Telefon", string.IsNullOrWhiteSpace(telefon) ? "-" : telefon);
                            insertKomut.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value.Date);
                            insertKomut.Parameters.AddWithValue("@GunSayisi", gun);
                            insertKomut.Parameters.AddWithValue("@ToplamUcret", toplamUcret);
                            insertKomut.ExecuteNonQuery();
                        }

                        AracDurumGuncelle(seciliAracId, "Kirada", baglanti, transaction);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                MessageBox.Show($"Kiralama işlemi tamamlandı.\nMüşteri: {musteri}\nToplam Ücret: {toplamUcret:N2} TL",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtArama.Text);
                KiralamalariListele();
                GunlukGeliriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama işlemi sırasında hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen teslim alınacak aracı seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    SqlTransaction transaction = baglanti.BeginTransaction();

                    try
                    {
                        string guncelleKiralamaSql = @"
                            UPDATE Kiralamalar
                            SET TeslimDurumu = N'Teslim Edildi'
                            WHERE AracId = @AracId AND TeslimDurumu = N'Kirada'";

                        int etkilenenSatir;
                        using (SqlCommand komut = new SqlCommand(guncelleKiralamaSql, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@AracId", seciliAracId);
                            etkilenenSatir = komut.ExecuteNonQuery();
                        }

                        if (etkilenenSatir == 0)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Bu araç için aktif ('Kirada') bir kiralama kaydı bulunamadı.",
                                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        AracDurumGuncelle(seciliAracId, "Müsait", baglanti, transaction);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("Araç teslim alındı ve durumu 'Müsait' olarak güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KiralamaAlanlariniTemizle();
                AraclariListele(txtArama.Text);
                KiralamalariListele();
                GunlukGeliriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma sırasında hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (seciliAracId <= 0)
            {
                MessageBox.Show("Lütfen silmek için bir araç seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    string kontrolSql = "SELECT COUNT(*) FROM Kiralamalar WHERE AracId = @AracId";
                    using (SqlCommand kontrolKomut = new SqlCommand(kontrolSql, baglanti))
                    {
                        kontrolKomut.Parameters.AddWithValue("@AracId", seciliAracId);
                        int kiralamaSayisi = Convert.ToInt32(kontrolKomut.ExecuteScalar());

                        if (kiralamaSayisi > 0)
                        {
                            MessageBox.Show("Bu aracın kiralama geçmişi bulunduğu için silinemez.",
                                "Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string silSql = "DELETE FROM Araclar WHERE AracId = @AracId";
                    using (SqlCommand silKomut = new SqlCommand(silSql, baglanti))
                    {
                        silKomut.Parameters.AddWithValue("@AracId", seciliAracId);
                        silKomut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Araç kaydı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiralamaAlanlariniTemizle();
                AraclariListele(txtArama.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç silinirken hata oluştu:\n" + ex.Message,
                    "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AracDurumGuncelle(int id, string durum, SqlConnection baglanti, SqlTransaction transaction = null)
        {
            string sql = "UPDATE Araclar SET Durum = @Durum WHERE AracId = @AracId";
            using (SqlCommand komut = transaction == null
                ? new SqlCommand(sql, baglanti)
                : new SqlCommand(sql, baglanti, transaction))
            {
                komut.Parameters.AddWithValue("@Durum", durum);
                komut.Parameters.AddWithValue("@AracId", id);
                komut.ExecuteNonQuery();
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            AraclariListele(txtArama.Text);
        }

        private void chkSadeceMusait_CheckedChanged(object sender, EventArgs e)
        {
            AraclariListele(txtArama.Text);
        }

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudUretimYili.Value = 2024;
            nudGunlukUcret.Value = 1250;
            nudKapiSayisi.Value = 4;
            if (cmbYakitTuru.Items.Count > 0) cmbYakitTuru.SelectedIndex = 0;
            if (cmbVitesTuru.Items.Count > 0) cmbVitesTuru.SelectedIndex = 0;
            txtMarka.Focus();
        }

        private void KiralamaAlanlariniTemizle()
        {
            seciliAracId = 0;
            seciliAracDurum = string.Empty;
            seciliOtomobilNesnesi = null;
            hesaplananToplamUcret = 0m;

            txtSecilenAracId.Clear();
            lblSecilenAracDetay.Text = "Araç seçilmedi";
            txtMusteri.Clear();
            txtTelefon.Clear();
            dtpBaslangic.Value = DateTime.Today;
            nudGunSayisi.Value = 3;
            lblToplamUcret.Text = "Toplam: 0,00 TL";
        }
    }
}

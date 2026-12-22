using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace PortakalNarHaliOtomasyonu.Data
{
    public static class Veritabani
    {
        private static string baglantiCumlesi =
            @"Server=.\SQLEXPRESS;Database=Hal_Otomasyonu;Integrated Security=True;TrustServerCertificate=True;";

        // Tablo döndüren stored procedure'leri çalıştırır.
        public static DataTable TabloGetir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand(prosedurAdi, baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    foreach (SqlParameter parametre in parametreler)
                    {
                        komut.Parameters.Add(parametre);
                    }

                    using (SqlDataAdapter adaptor = new SqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);
                        return tablo;
                    }
                }
            }
        }

        // Ekleme, güncelleme ve silme stored procedure'lerini çalıştırır.
        public static int KomutCalistir(string prosedurAdi, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand(prosedurAdi, baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    foreach (SqlParameter parametre in parametreler)
                    {
                        komut.Parameters.Add(parametre);
                    }

                    baglanti.Open();
                    return komut.ExecuteNonQuery();
                }
            }
        }

        // Bağlantının açılıp açılmadığını dener ve sonucu yazı olarak döndürür.
        public static string BaglantiTestEt()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    return "Veritabanı bağlantısı başarılı.";
                }
            }
            catch (Exception hata)
            {
                return "Bağlantı hatası: " + hata.Message;
            }
        }
    }
}

using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
            comboBox1.Items.Clear();
            comboBox1.Items.Add("1 - Kategori Stok Özeti");
            comboBox1.Items.Add("2 - Ürün Satışları");
            comboBox1.Items.Add("3 - Ödeme Durumu");
            comboBox1.Items.Add("4 - Kategori Satışları");
            comboBox1.Items.Add("5 - Bölge Girişleri");
            comboBox1.Items.Add("6 - Ürün Hareket Toplamları");
            comboBox1.Items.Add("7 - Müşteri Özeti");
            comboBox1.Items.Add("8 - Hiç Satılmayan Ürünler");
            comboBox1.Items.Add("9 - Son Alışveriş Tarihleri");
            comboBox1.Items.Add("10 - 1 Aralık 2026 Sonrası Satışlar");
            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void RaporuGetir()
        {
            if (comboBox1.SelectedIndex == -1)
            {
                return;
            }

            string prosedurAdi = "";
            string aciklama = "";

            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    prosedurAdi = "usp_Rapor_KategoriStok";
                    aciklama = "Kategorilere göre ürün sayısı, toplam stok kg ve stok değeri";
                    break;
                case 1:
                    prosedurAdi = "usp_Rapor_UrunSatis";
                    aciklama = "Her ürünün satış adedi, toplam kg ve toplam tutarı (İptal hariç)";
                    break;
                case 2:
                    prosedurAdi = "usp_Rapor_OdemeDurumu";
                    aciklama = "Ödeme durumuna göre fiş sayısı ve toplam tutar";
                    break;
                case 3:
                    prosedurAdi = "usp_Rapor_KategoriSatis";
                    aciklama = "Kategorilere göre toplam satılan kg ve tutar (İptal hariç)";
                    break;
                case 4:
                    prosedurAdi = "usp_Rapor_BolgeGiris";
                    aciklama = "Bölgelere göre toplam giriş kg ve kasa adedi";
                    break;
                case 5:
                    prosedurAdi = "usp_Rapor_UrunHareket";
                    aciklama = "Her ürünün hareket tipine göre toplam kg miktarı";
                    break;
                case 6:
                    prosedurAdi = "usp_Rapor_MusteriOzet";
                    aciklama = "Müşterilerin fiş sayısı ve toplam alışveriş tutarı (İptal hariç)";
                    break;
                case 7:
                    prosedurAdi = "usp_Rapor_SatilmayanUrunler";
                    aciklama = "Hiç satılmamış ürünler";
                    break;
                case 8:
                    prosedurAdi = "usp_Rapor_SonAlisveris";
                    aciklama = "Her müşterinin son alışveriş tarihi ve toplam tutarı (İptal hariç)";
                    break;
                case 9:
                    prosedurAdi = "usp_Rapor_AralikSatis";
                    aciklama = "1 Aralık 2026'dan itibaren satılan ürünlerin toplam kg ve tutarı (İptal hariç)";
                    break;
            }

            label2.Text = aciklama;

            try
            {
                dataGridView1.DataSource = Veritabani.TabloGetir(prosedurAdi);
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Rapor getirilemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

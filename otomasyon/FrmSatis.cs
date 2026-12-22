using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmSatis : Form
    {
        private int seciliSatisId = 0;
        private int seciliDetayId = 0;
        private bool detaySecilirken = false;

        public FrmSatis()
        {
            InitializeComponent();
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Beklemede");
            comboBox2.Items.Add("Kısmi Ödendi");
            comboBox2.Items.Add("Ödendi");
            comboBox2.Items.Add("İptal");
            MusterileriDoldur();
            UrunleriDoldur();
            SatisKutulariniTemizle();
            DetayKutulariniTemizle();
            SatislariGetir();
        }

        private void MusterileriDoldur()
        {
            DataTable tablo = Veritabani.TabloGetir("usp_MusteriListele");
            comboBox1.DisplayMember = "FirmaVeyaAd";
            comboBox1.ValueMember = "Musteri_id";
            comboBox1.DataSource = tablo;
        }

        private void UrunleriDoldur()
        {
            DataTable tablo = Veritabani.TabloGetir("usp_UrunListele");
            comboBox3.DisplayMember = "Urun_Adi";
            comboBox3.ValueMember = "Urun_id";
            comboBox3.DataSource = tablo;
        }

        private void SatislariGetir(int secilecekId = 0)
        {
            dataGridView1.DataSource = Veritabani.TabloGetir("usp_SatisListele");
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            if (secilecekId > 0)
            {
                SatirSec(secilecekId);
            }
        }

        private void SatirSec(int satisId)
        {
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Satis_id"].Value) == satisId)
                {
                    dataGridView1.CurrentCell = satir.Cells["Satis_id"];
                    satir.Selected = true;
                    SatiriSec(satir);
                    break;
                }
            }
        }

        private void SatiriSec(DataGridViewRow satir)
        {
            seciliSatisId = Convert.ToInt32(satir.Cells["Satis_id"].Value);
            label3.Text = "Seçili Satış: " + seciliSatisId;

            string musteri = satir.Cells["Musteri"].Value.ToString();
            int musteriIndex = comboBox1.FindStringExact(musteri);
            if (musteriIndex >= 0)
            {
                comboBox1.SelectedIndex = musteriIndex;
            }

            comboBox2.SelectedItem = satir.Cells["Odeme_Durumu"].Value.ToString();

            DetaylariGetir(seciliSatisId);
            DetayKutulariniTemizle();
        }

        private void DetaylariGetir(int satisId)
        {
            if (satisId <= 0)
            {
                dataGridView2.DataSource = null;
                return;
            }

            dataGridView2.DataSource = Veritabani.TabloGetir("usp_SatisDetayListele",
                new SqlParameter("@Satis_id", satisId));
            dataGridView2.ClearSelection();
            dataGridView2.CurrentCell = null;
        }

        private void DetaySatiriSec(int detayId)
        {
            foreach (DataGridViewRow satir in dataGridView2.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Detay_id"].Value) == detayId)
                {
                    dataGridView2.CurrentCell = satir.Cells["Detay_id"];
                    satir.Selected = true;
                    DetaySatiriniDoldur(satir);
                    break;
                }
            }
        }

        private void DetaySatiriniDoldur(DataGridViewRow satir)
        {
            seciliDetayId = Convert.ToInt32(satir.Cells["Detay_id"].Value);
            label8.Text = "Seçili Kalem: " + seciliDetayId;

            detaySecilirken = true;

            string urunAdi = satir.Cells["Urun_Adi"].Value.ToString();
            int urunIndex = comboBox3.FindStringExact(urunAdi);
            if (urunIndex >= 0)
            {
                comboBox3.SelectedIndex = urunIndex;
            }

            textBox1.Text = satir.Cells["MiktarKg"].Value.ToString();
            textBox2.Text = satir.Cells["Birim_Fiyat"].Value.ToString();

            detaySecilirken = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            SatiriSec(dataGridView1.Rows[e.RowIndex]);
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DetaySatiriniDoldur(dataGridView2.Rows[e.RowIndex]);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (detaySecilirken == true)
            {
                return;
            }

            if (comboBox3.SelectedItem != null)
            {
                DataRowView satir = (DataRowView)comboBox3.SelectedItem;
                textBox2.Text = satir["Birim_Fiyat"].ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Müşteri seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int musteriId = Convert.ToInt32(comboBox1.SelectedValue);
            string odeme = "Beklemede";
            if (comboBox2.SelectedItem != null)
            {
                odeme = comboBox2.SelectedItem.ToString();
            }

            try
            {
                SqlParameter yeniId = new SqlParameter("@YeniSatis_id", SqlDbType.Int);
                yeniId.Direction = ParameterDirection.Output;

                Veritabani.KomutCalistir("usp_SatisEkle",
                    new SqlParameter("@Musteri_id", musteriId),
                    new SqlParameter("@Odeme_Durumu", odeme),
                    yeniId);

                int yeniSatisId = Convert.ToInt32(yeniId.Value);
                MessageBox.Show("Satış fişi oluşturuldu. Şimdi alttaki alanlardan ürün kalemi ekleyebilirsin.\nFiş No: " + yeniSatisId,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SatislariGetir(yeniSatisId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Satış fişi oluşturulamadı.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0)
            {
                MessageBox.Show("Önce üstteki tablodan güncellenecek satış fişini seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Müşteri seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int musteriId = Convert.ToInt32(comboBox1.SelectedValue);
            string odeme = "Beklemede";
            if (comboBox2.SelectedItem != null)
            {
                odeme = comboBox2.SelectedItem.ToString();
            }

            try
            {
                Veritabani.KomutCalistir("usp_SatisGuncelle",
                    new SqlParameter("@Satis_id", seciliSatisId),
                    new SqlParameter("@Musteri_id", musteriId),
                    new SqlParameter("@Odeme_Durumu", odeme));

                MessageBox.Show("Satış fişi güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SatislariGetir(seciliSatisId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Satış fişi güncellenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0)
            {
                MessageBox.Show("Önce üstteki tablodan silinecek satış fişini seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu satış fişi ve içindeki tüm kalemler silinecek. Emin misin?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_SatisSil",
                    new SqlParameter("@Satis_id", seciliSatisId));

                MessageBox.Show("Satış fişi ve kalemleri silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                SatisKutulariniTemizle();
                DetayKutulariniTemizle();
                DetaylariGetir(0);
                SatislariGetir();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Satış fişi silinemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SatisKutulariniTemizle();
            DetayKutulariniTemizle();
            DetaylariGetir(0);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0)
            {
                MessageBox.Show("Önce üstteki tablodan bir satış fişi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Ürün seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunId = Convert.ToInt32(comboBox3.SelectedValue);

            decimal miktar;
            if (SayiOku(textBox1.Text, out miktar) == false || miktar <= 0)
            {
                MessageBox.Show("Miktar 0'dan büyük bir sayı olmalı. Örnek: 50 veya 12,50",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal fiyat;
            if (SayiOku(textBox2.Text, out fiyat) == false || fiyat < 0)
            {
                MessageBox.Show("Birim fiyat 0 veya daha büyük bir sayı olmalı. Örnek: 25,50",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlParameter yeniId = new SqlParameter("@YeniDetay_id", SqlDbType.Int);
                yeniId.Direction = ParameterDirection.Output;

                Veritabani.KomutCalistir("usp_SatisDetayEkle",
                    new SqlParameter("@Satis_id", seciliSatisId),
                    new SqlParameter("@Urun_id", urunId),
                    OndalikParametre("@MiktarKg", miktar, 12, 2),
                    OndalikParametre("@Birim_Fiyat", fiyat, 10, 2),
                    yeniId);

                int yeniDetayId = Convert.ToInt32(yeniId.Value);
                MessageBox.Show("Satış kalemi eklendi. Yeni kalem ID: " + yeniDetayId,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int satisId = seciliSatisId;
                SatislariGetir(satisId);
                DetaySatiriSec(yeniDetayId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Satış kalemi eklenemedi. Stok yetersiz olabilir.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0 || seciliDetayId == 0)
            {
                MessageBox.Show("Önce alttaki tablodan güncellenecek kalemi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal miktar;
            if (SayiOku(textBox1.Text, out miktar) == false || miktar <= 0)
            {
                MessageBox.Show("Miktar 0'dan büyük bir sayı olmalı. Örnek: 50 veya 12,50",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal fiyat;
            if (SayiOku(textBox2.Text, out fiyat) == false || fiyat < 0)
            {
                MessageBox.Show("Birim fiyat 0 veya daha büyük bir sayı olmalı. Örnek: 25,50",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_SatisDetayGuncelle",
                    new SqlParameter("@Detay_id", seciliDetayId),
                    OndalikParametre("@MiktarKg", miktar, 12, 2),
                    OndalikParametre("@Birim_Fiyat", fiyat, 10, 2));

                MessageBox.Show("Satış kalemi güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int satisId = seciliSatisId;
                int detayId = seciliDetayId;
                SatislariGetir(satisId);
                DetaySatiriSec(detayId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Satış kalemi güncellenemedi. Stok yetersiz olabilir.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (seciliDetayId == 0)
            {
                MessageBox.Show("Önce alttaki tablodan silinecek kalemi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu satış kalemini silmek istediğine emin misin?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_SatisDetaySil",
                    new SqlParameter("@Detay_id", seciliDetayId));

                MessageBox.Show("Satış kalemi silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int satisId = seciliSatisId;
                seciliDetayId = 0;
                SatislariGetir(satisId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Satış kalemi silinemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DetayKutulariniTemizle();
        }

        private bool SayiOku(string metin, out decimal deger)
        {
            metin = metin.Trim().Replace(",", ".");
            return decimal.TryParse(metin, NumberStyles.Any, CultureInfo.InvariantCulture, out deger);
        }

        private SqlParameter OndalikParametre(string ad, decimal deger, byte hassasiyet, byte ondalik)
        {
            SqlParameter parametre = new SqlParameter(ad, SqlDbType.Decimal);
            parametre.Precision = hassasiyet;
            parametre.Scale = ondalik;
            parametre.Value = deger;
            return parametre;
        }

        private void SatisKutulariniTemizle()
        {
            seciliSatisId = 0;
            label3.Text = "Seçili Satış: - (üstteki tablodan satır seç)";

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = -1;
            }

            comboBox2.SelectedItem = "Beklemede";

            if (dataGridView1.DataSource != null)
            {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
        }

        private void DetayKutulariniTemizle()
        {
            seciliDetayId = 0;
            label8.Text = "Seçili Kalem: - (alttaki tablodan satır seç)";

            detaySecilirken = true;
            if (comboBox3.Items.Count > 0)
            {
                comboBox3.SelectedIndex = -1;
            }
            detaySecilirken = false;

            textBox1.Clear();
            textBox2.Clear();

            if (dataGridView2.DataSource != null)
            {
                dataGridView2.ClearSelection();
                dataGridView2.CurrentCell = null;
            }
        }
    }
}

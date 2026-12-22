using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmStok : Form
    {
        private int seciliHareketId = 0;
        private bool seciliSatisaBagli = false;

        public FrmStok()
        {
            InitializeComponent();
            comboBox2.Items.Clear();
            comboBox2.Items.Add("GIRIS");
            comboBox2.Items.Add("CIKIS");
            comboBox2.Items.Add("FIRE");
            comboBox2.Items.Add("IADE");
            UrunleriDoldur();
            UreticileriDoldur();
            Temizle();
            HareketleriGetir();
        }

        private void UrunleriDoldur()
        {
            DataTable tablo = Veritabani.TabloGetir("usp_UrunListele");
            comboBox1.DisplayMember = "Urun_Adi";
            comboBox1.ValueMember = "Urun_id";
            comboBox1.DataSource = tablo;
        }

        private void UreticileriDoldur()
        {
            DataTable tablo = Veritabani.TabloGetir("usp_UreticiListele");
            tablo.Columns["Uretici_id"].AutoIncrement = false;

            DataRow bosSatir = tablo.NewRow();
            bosSatir["Uretici_id"] = 0;
            bosSatir["Ad_Soyad"] = "Seçilmedi";
            bosSatir["Telefon"] = "";
            bosSatir["Bolge"] = "";
            bosSatir["Tc_VergiNo"] = "";
            tablo.Rows.InsertAt(bosSatir, 0);

            comboBox3.DisplayMember = "Ad_Soyad";
            comboBox3.ValueMember = "Uretici_id";
            comboBox3.DataSource = tablo;
        }

        private void HareketleriGetir(int secilecekId = 0)
        {
            dataGridView1.DataSource = Veritabani.TabloGetir("usp_StokHareketListele");
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            if (secilecekId > 0)
            {
                SatirSec(secilecekId);
            }
        }

        private void SatirSec(int hareketId)
        {
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Hareket_id"].Value) == hareketId)
                {
                    dataGridView1.CurrentCell = satir.Cells["Hareket_id"];
                    satir.Selected = true;
                    SatiriDoldur(satir);
                    break;
                }
            }
        }

        private void SatiriDoldur(DataGridViewRow satir)
        {
            seciliHareketId = Convert.ToInt32(satir.Cells["Hareket_id"].Value);
            seciliSatisaBagli = satir.Cells["Satis_Detay_id"].Value != DBNull.Value;

            if (seciliSatisaBagli == true)
            {
                label7.Text = "Seçili ID: " + seciliHareketId + " (satışa bağlı)";
            }
            else
            {
                label7.Text = "Seçili ID: " + seciliHareketId;
            }

            string urunAdi = satir.Cells["Urun_Adi"].Value.ToString();
            int urunIndex = comboBox1.FindStringExact(urunAdi);
            if (urunIndex >= 0)
            {
                comboBox1.SelectedIndex = urunIndex;
            }

            comboBox2.SelectedItem = satir.Cells["Hareket_tipi"].Value.ToString();
            textBox1.Text = satir.Cells["Miktar_kg"].Value.ToString();

            string uretici = satir.Cells["Uretici"].Value.ToString();
            int ureticiIndex = 0;
            if (uretici != "")
            {
                int bulunanIndex = comboBox3.FindStringExact(uretici);
                if (bulunanIndex >= 0)
                {
                    ureticiIndex = bulunanIndex;
                }
            }
            comboBox3.SelectedIndex = ureticiIndex;

            textBox2.Text = satir.Cells["Kasa_Adedi"].Value.ToString();
            textBox3.Text = satir.Cells["Aciklama"].Value.ToString();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            SatiriDoldur(dataGridView1.Rows[e.RowIndex]);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Temizle();
            HareketleriGetir();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int urunId;
            string hareketTipi;
            decimal miktar;

            if (KutulariKontrolEt(out urunId, out hareketTipi, out miktar) == false)
            {
                return;
            }

            SqlParameter ureticiParam;
            SqlParameter kasaParam;
            SqlParameter aciklamaParam;

            if (EkParametreleriHazirla(hareketTipi,
                    out ureticiParam, out kasaParam, out aciklamaParam) == false)
            {
                return;
            }

            try
            {
                SqlParameter yeniId = new SqlParameter("@YeniHareket_id", SqlDbType.Int);
                yeniId.Direction = ParameterDirection.Output;

                Veritabani.KomutCalistir("usp_StokHareketEkle",
                    new SqlParameter("@Urun_id", urunId),
                    new SqlParameter("@Hareket_tipi", hareketTipi),
                    OndalikParametre("@Miktar_kg", miktar, 12, 2),
                    ureticiParam,
                    kasaParam,
                    aciklamaParam,
                    yeniId);

                int yeniHareketId = Convert.ToInt32(yeniId.Value);
                MessageBox.Show("Stok hareketi eklendi. Yeni hareket ID: " + yeniHareketId,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                HareketleriGetir(yeniHareketId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Stok hareketi eklenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (seciliHareketId == 0)
            {
                MessageBox.Show("Önce tablodan güncellenecek hareketi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliSatisaBagli == true)
            {
                MessageBox.Show("Satışa bağlı stok hareketi buradan güncellenemez. Satış İşlemleri ekranını kullan.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunId;
            string hareketTipi;
            decimal miktar;

            if (KutulariKontrolEt(out urunId, out hareketTipi, out miktar) == false)
            {
                return;
            }

            SqlParameter ureticiParam;
            SqlParameter kasaParam;
            SqlParameter aciklamaParam;

            if (EkParametreleriHazirla(hareketTipi,
                    out ureticiParam, out kasaParam, out aciklamaParam) == false)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_StokHareketGuncelle",
                    new SqlParameter("@Hareket_id", seciliHareketId),
                    new SqlParameter("@Urun_id", urunId),
                    new SqlParameter("@Hareket_tipi", hareketTipi),
                    OndalikParametre("@Miktar_kg", miktar, 12, 2),
                    ureticiParam,
                    kasaParam,
                    aciklamaParam);

                MessageBox.Show("Stok hareketi güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                HareketleriGetir(seciliHareketId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Stok hareketi güncellenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (seciliHareketId == 0)
            {
                MessageBox.Show("Önce tablodan silinecek hareketi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliSatisaBagli == true)
            {
                MessageBox.Show("Satışa bağlı stok hareketi buradan silinemez. Satış kalemini Satış İşlemleri ekranından sil.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu stok hareketini silmek istediğine emin misin?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_StokHareketSil",
                    new SqlParameter("@Hareket_id", seciliHareketId));

                MessageBox.Show("Stok hareketi silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                HareketleriGetir();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Stok hareketi silinemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KutulariKontrolEt(out int urunId, out string hareketTipi, out decimal miktar)
        {
            urunId = 0;
            hareketTipi = "";
            miktar = 0;

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Ürün seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            urunId = Convert.ToInt32(comboBox1.SelectedValue);

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Hareket tipi seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            hareketTipi = comboBox2.SelectedItem.ToString();

            if (SayiOku(textBox1.Text, out miktar) == false || miktar <= 0)
            {
                MessageBox.Show("Miktar 0'dan büyük bir sayı olmalı. Örnek: 50 veya 12,50",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool EkParametreleriHazirla(string hareketTipi,
            out SqlParameter ureticiParam, out SqlParameter kasaParam, out SqlParameter aciklamaParam)
        {
            ureticiParam = new SqlParameter("@Uretici_id", SqlDbType.Int);
            kasaParam = new SqlParameter("@Kasa_Adedi", SqlDbType.Int);
            aciklamaParam = new SqlParameter("@Aciklama", SqlDbType.NVarChar, 250);

            int ureticiId = 0;
            if (comboBox3.SelectedValue != null)
            {
                ureticiId = Convert.ToInt32(comboBox3.SelectedValue);
            }

            if (hareketTipi == "GIRIS" && ureticiId <= 0)
            {
                MessageBox.Show("Giriş hareketi için üretici seçmelisin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (ureticiId > 0)
            {
                ureticiParam.Value = ureticiId;
            }
            else
            {
                ureticiParam.Value = DBNull.Value;
            }

            string kasaMetni = textBox2.Text.Trim();
            if (kasaMetni == "")
            {
                kasaParam.Value = DBNull.Value;
            }
            else
            {
                int kasa;
                if (int.TryParse(kasaMetni, out kasa) == false || kasa < 0)
                {
                    MessageBox.Show("Kasa adedi boş veya 0'dan büyük bir tam sayı olmalı.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                kasaParam.Value = kasa;
            }

            string aciklama = textBox3.Text.Trim();
            if (aciklama == "")
            {
                aciklamaParam.Value = DBNull.Value;
            }
            else
            {
                aciklamaParam.Value = aciklama;
            }

            return true;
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

        private void Temizle()
        {
            seciliHareketId = 0;
            seciliSatisaBagli = false;
            label7.Text = "Seçili ID: - (satıra tıkla)";

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }

            comboBox2.SelectedItem = "GIRIS";

            if (comboBox3.Items.Count > 0)
            {
                comboBox3.SelectedIndex = 0;
            }

            if (dataGridView1.DataSource != null)
            {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
        }
    }
}

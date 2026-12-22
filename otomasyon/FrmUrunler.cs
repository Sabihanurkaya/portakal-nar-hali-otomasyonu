using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmUrunler : Form
    {
        private int seciliUrunId = 0;

        public FrmUrunler()
        {
            InitializeComponent();
            Temizle();
            UrunleriGetir();
        }

        private void UrunleriGetir(int secilecekId = 0)
        {
            dataGridView1.DataSource = Veritabani.TabloGetir("usp_UrunListele");
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            if (secilecekId > 0)
            {
                SatirSec(secilecekId);
            }
        }

        private void SatirSec(int urunId)
        {
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Urun_id"].Value) == urunId)
                {
                    dataGridView1.CurrentCell = satir.Cells["Urun_id"];
                    satir.Selected = true;
                    SatiriDoldur(satir);
                    break;
                }
            }
        }

        private void SatiriDoldur(DataGridViewRow satir)
        {
            seciliUrunId = Convert.ToInt32(satir.Cells["Urun_id"].Value);
            label6.Text = "Seçili ID: " + seciliUrunId;

            textBox1.Text = satir.Cells["Urun_Adi"].Value.ToString();
            textBox2.Text = satir.Cells["Kategori"].Value.ToString();
            textBox3.Text = satir.Cells["Kalite_Sinifi"].Value.ToString();
            textBox4.Text = satir.Cells["Birim_Fiyat"].Value.ToString();
            textBox5.Text = satir.Cells["Stok_kg"].Value.ToString();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            SatiriDoldur(dataGridView1.Rows[e.RowIndex]);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Temizle();
            UrunleriGetir();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox6.Text.Trim() == "")
            {
                UrunleriGetir();
                return;
            }

            dataGridView1.DataSource = Veritabani.TabloGetir("usp_UrunAra",
                new SqlParameter("@Arama", textBox6.Text.Trim()));
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            seciliUrunId = 0;
            label6.Text = "Seçili ID: - (satıra tıkla)";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal fiyat;
            decimal stok;

            if (KontrolEt(out fiyat, out stok) == false)
            {
                return;
            }

            try
            {
                SqlParameter yeniId = new SqlParameter("@YeniUrun_id", SqlDbType.Int);
                yeniId.Direction = ParameterDirection.Output;

                Veritabani.KomutCalistir("usp_UrunEkle",
                    new SqlParameter("@Urun_Adi", textBox1.Text.Trim()),
                    new SqlParameter("@Kategori", textBox2.Text.Trim()),
                    new SqlParameter("@Kalite_Sinifi", KaliteSinifi()),
                    OndalikParametre("@Birim_Fiyat", fiyat, 10, 2),
                    OndalikParametre("@Stok_kg", stok, 12, 2),
                    yeniId);

                int yeniUrunId = Convert.ToInt32(yeniId.Value);
                MessageBox.Show("Ürün eklendi. Yeni ürün ID: " + yeniUrunId,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UrunleriGetir(yeniUrunId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ürün eklenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (seciliUrunId == 0)
            {
                MessageBox.Show("Önce tablodan güncellenecek ürünü seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal fiyat;
            decimal stok;

            if (KontrolEt(out fiyat, out stok) == false)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_UrunGuncelle",
                    new SqlParameter("@Urun_id", seciliUrunId),
                    new SqlParameter("@Urun_Adi", textBox1.Text.Trim()),
                    new SqlParameter("@Kategori", textBox2.Text.Trim()),
                    new SqlParameter("@Kalite_Sinifi", KaliteSinifi()),
                    OndalikParametre("@Birim_Fiyat", fiyat, 10, 2),
                    OndalikParametre("@Stok_kg", stok, 12, 2));

                MessageBox.Show("Ürün güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UrunleriGetir(seciliUrunId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ürün güncellenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (seciliUrunId == 0)
            {
                MessageBox.Show("Önce tablodan silinecek ürünü seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu ürünü silmek istediğine emin misin?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_UrunSil",
                    new SqlParameter("@Urun_id", seciliUrunId));

                MessageBox.Show("Ürün silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                UrunleriGetir();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ürün silinemedi. Bu ürüne ait stok hareketi veya satış kalemi olabilir.\n\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KontrolEt(out decimal fiyat, out decimal stok)
        {
            fiyat = 0;
            stok = 0;

            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("Ürün adı ve kategori boş bırakılamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (SayiOku(textBox4.Text, out fiyat) == false ||
                SayiOku(textBox5.Text, out stok) == false)
            {
                MessageBox.Show("Fiyat ve stok alanlarına sayı yazmalısın. Örnek: 25,50",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (fiyat < 0 || stok < 0)
            {
                MessageBox.Show("Fiyat ve stok negatif olamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private string KaliteSinifi()
        {
            string kalite = textBox3.Text.Trim();

            if (kalite == "")
            {
                return "1.Kalite";
            }

            return kalite;
        }

        // "25,50" veya "25.50" gibi yazılan sayıyı ondalık sayıya çevirir.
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
            seciliUrunId = 0;
            label6.Text = "Seçili ID: - (satıra tıkla)";

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Text = "1.Kalite";
            textBox4.Clear();
            textBox5.Text = "0";
            textBox6.Clear();

            if (dataGridView1.DataSource != null)
            {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
        }
    }
}

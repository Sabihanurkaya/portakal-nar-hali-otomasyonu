using System.Data;
using Microsoft.Data.SqlClient;
using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmMusteriler : Form
    {
        private int seciliMusteriId = 0;

        public FrmMusteriler()
        {
            InitializeComponent();
            Temizle();
            MusterileriGetir();
        }

        private void MusterileriGetir(int secilecekId = 0)
        {
            dataGridView1.DataSource = Veritabani.TabloGetir("usp_MusteriListele");
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            if (secilecekId > 0)
            {
                SatirSec(secilecekId);
            }
        }

        private void SatirSec(int musteriId)
        {
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Musteri_id"].Value) == musteriId)
                {
                    dataGridView1.CurrentCell = satir.Cells["Musteri_id"];
                    satir.Selected = true;
                    SatiriDoldur(satir);
                    break;
                }
            }
        }

        private void SatiriDoldur(DataGridViewRow satir)
        {
            seciliMusteriId = Convert.ToInt32(satir.Cells["Musteri_id"].Value);
            label4.Text = "Seçili ID: " + seciliMusteriId;

            textBox1.Text = satir.Cells["FirmaVeyaAd"].Value.ToString();
            textBox2.Text = satir.Cells["Telefon"].Value.ToString();
            textBox3.Text = satir.Cells["Adres"].Value.ToString();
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
            MusterileriGetir();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox4.Text.Trim() == "")
            {
                MusterileriGetir();
                return;
            }

            dataGridView1.DataSource = Veritabani.TabloGetir("usp_MusteriAra",
                new SqlParameter("@Arama", textBox4.Text.Trim()));
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            seciliMusteriId = 0;
            label4.Text = "Seçili ID: - (satıra tıkla)";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (KontrolEt() == false)
            {
                return;
            }

            try
            {
                SqlParameter yeniId = new SqlParameter("@YeniMusteri_id", SqlDbType.Int);
                yeniId.Direction = ParameterDirection.Output;

                Veritabani.KomutCalistir("usp_MusteriEkle",
                    new SqlParameter("@FirmaVeyaAd", textBox1.Text.Trim()),
                    new SqlParameter("@Telefon", textBox2.Text.Trim()),
                    AdresParametresi(),
                    yeniId);

                int yeniMusteriId = Convert.ToInt32(yeniId.Value);
                MessageBox.Show("Müşteri eklendi. Yeni müşteri ID: " + yeniMusteriId,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusterileriGetir(yeniMusteriId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Müşteri eklenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Önce tablodan güncellenecek müşteriyi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KontrolEt() == false)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_MusteriGuncelle",
                    new SqlParameter("@Musteri_id", seciliMusteriId),
                    new SqlParameter("@FirmaVeyaAd", textBox1.Text.Trim()),
                    new SqlParameter("@Telefon", textBox2.Text.Trim()),
                    AdresParametresi());

                MessageBox.Show("Müşteri güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MusterileriGetir(seciliMusteriId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Müşteri güncellenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Önce tablodan silinecek müşteriyi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu müşteriyi silmek istediğine emin misin?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_MusteriSil",
                    new SqlParameter("@Musteri_id", seciliMusteriId));

                MessageBox.Show("Müşteri silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                MusterileriGetir();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Müşteri silinemedi. Bu müşteriye ait satış fişi olabilir.\n\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KontrolEt()
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "")
            {
                MessageBox.Show("Firma/ad ve telefon alanları boş bırakılamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private SqlParameter AdresParametresi()
        {
            SqlParameter parametre = new SqlParameter("@Adres", SqlDbType.NVarChar, 250);
            string adres = textBox3.Text.Trim();

            if (adres == "")
            {
                parametre.Value = DBNull.Value;
            }
            else
            {
                parametre.Value = adres;
            }

            return parametre;
        }

        private void Temizle()
        {
            seciliMusteriId = 0;
            label4.Text = "Seçili ID: - (satıra tıkla)";

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            if (dataGridView1.DataSource != null)
            {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
        }
    }
}

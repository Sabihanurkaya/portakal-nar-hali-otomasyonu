using System.Data;
using Microsoft.Data.SqlClient;
using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmUreticiler : Form
    {
        private int seciliUreticiId = 0;

        public FrmUreticiler()
        {
            InitializeComponent();
            Temizle();
            UreticileriGetir();
        }

        private void UreticileriGetir(int secilecekId = 0)
        {
            dataGridView1.DataSource = Veritabani.TabloGetir("usp_UreticiListele");
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            if (secilecekId > 0)
            {
                SatirSec(secilecekId);
            }
        }

        private void SatirSec(int ureticiId)
        {
            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Uretici_id"].Value) == ureticiId)
                {
                    dataGridView1.CurrentCell = satir.Cells["Uretici_id"];
                    satir.Selected = true;
                    SatiriDoldur(satir);
                    break;
                }
            }
        }

        private void SatiriDoldur(DataGridViewRow satir)
        {
            seciliUreticiId = Convert.ToInt32(satir.Cells["Uretici_id"].Value);
            label5.Text = "Seçili ID: " + seciliUreticiId;

            textBox1.Text = satir.Cells["Ad_Soyad"].Value.ToString();
            textBox2.Text = satir.Cells["Telefon"].Value.ToString();
            textBox3.Text = satir.Cells["Bolge"].Value.ToString();
            textBox4.Text = satir.Cells["Tc_VergiNo"].Value.ToString();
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
            UreticileriGetir();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox5.Text.Trim() == "")
            {
                UreticileriGetir();
                return;
            }

            dataGridView1.DataSource = Veritabani.TabloGetir("usp_UreticiAra",
                new SqlParameter("@Arama", textBox5.Text.Trim()));
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            seciliUreticiId = 0;
            label5.Text = "Seçili ID: - (satıra tıkla)";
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
                SqlParameter yeniId = new SqlParameter("@YeniUretici_id", SqlDbType.Int);
                yeniId.Direction = ParameterDirection.Output;

                Veritabani.KomutCalistir("usp_UreticiEkle",
                    new SqlParameter("@Ad_Soyad", textBox1.Text.Trim()),
                    new SqlParameter("@Telefon", textBox2.Text.Trim()),
                    new SqlParameter("@Bolge", textBox3.Text.Trim()),
                    new SqlParameter("@Tc_VergiNo", textBox4.Text.Trim()),
                    yeniId);

                int yeniUreticiId = Convert.ToInt32(yeniId.Value);
                MessageBox.Show("Üretici eklendi. Yeni üretici ID: " + yeniUreticiId,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UreticileriGetir(yeniUreticiId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Üretici eklenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (seciliUreticiId == 0)
            {
                MessageBox.Show("Önce tablodan güncellenecek üreticiyi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KontrolEt() == false)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_UreticiGuncelle",
                    new SqlParameter("@Uretici_id", seciliUreticiId),
                    new SqlParameter("@Ad_Soyad", textBox1.Text.Trim()),
                    new SqlParameter("@Telefon", textBox2.Text.Trim()),
                    new SqlParameter("@Bolge", textBox3.Text.Trim()),
                    new SqlParameter("@Tc_VergiNo", textBox4.Text.Trim()));

                MessageBox.Show("Üretici güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UreticileriGetir(seciliUreticiId);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Üretici güncellenemedi.\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (seciliUreticiId == 0)
            {
                MessageBox.Show("Önce tablodan silinecek üreticiyi seç.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Bu üreticiyi silmek istediğine emin misin?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("usp_UreticiSil",
                    new SqlParameter("@Uretici_id", seciliUreticiId));

                MessageBox.Show("Üretici silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Temizle();
                UreticileriGetir();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Üretici silinemedi. Bu üreticiye ait stok hareketi olabilir.\n\n" + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KontrolEt()
        {
            if (textBox1.Text.Trim() == "" || textBox2.Text.Trim() == "" ||
                textBox3.Text.Trim() == "" || textBox4.Text.Trim() == "")
            {
                MessageBox.Show("Ad soyad, telefon, bölge ve TC/vergi no alanları boş bırakılamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void Temizle()
        {
            seciliUreticiId = 0;
            label5.Text = "Seçili ID: - (satıra tıkla)";

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            if (dataGridView1.DataSource != null)
            {
                dataGridView1.ClearSelection();
                dataGridView1.CurrentCell = null;
            }
        }
    }
}

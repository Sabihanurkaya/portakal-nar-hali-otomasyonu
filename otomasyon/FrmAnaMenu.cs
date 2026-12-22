using PortakalNarHaliOtomasyonu.Data;

namespace PortakalNarHaliOtomasyonu
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
            DurumuGoster();
        }

        private void DurumuGoster()
        {
            string mesaj = Veritabani.BaglantiTestEt();
            label4.Text = "Durum: " + mesaj;

            if (mesaj.StartsWith("Bağlantı hatası"))
            {
                label4.ForeColor = Color.FromArgb(255, 120, 110);
            }
            else
            {
                label4.ForeColor = Color.FromArgb(149, 225, 127);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            DurumuGoster();
            MessageBox.Show(label4.Text, "Bağlantı Testi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new FrmUrunler().ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new FrmUreticiler().ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new FrmMusteriler().ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new FrmStok().ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            new FrmSatis().ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            new FrmRaporlar().ShowDialog();
        }
    }
}

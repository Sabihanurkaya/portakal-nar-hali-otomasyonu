namespace PortakalNarHaliOtomasyonu
{
    partial class FrmUrunler
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panel2 = new Panel();
            label8 = new Label();
            label7 = new Label();
            panel6 = new Panel();
            panel5 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label6 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            label10 = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox4 = new TextBox();
            label5 = new Label();
            textBox5 = new TextBox();
            label11 = new Label();
            textBox6 = new TextBox();
            button5 = new Button();
            button6 = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();

            // Sol işlem paneli
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.FromArgb(112, 28, 20);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 660);

            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.FromArgb(230, 126, 34);
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(200, 8);

            label7.AutoSize = false;
            label7.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(18, 26);
            label7.Name = "label7";
            label7.Size = new Size(164, 64);
            label7.Text = "ÜRÜN\r\nİŞLEMLERİ";

            panel6.BackColor = Color.FromArgb(101, 145, 68);
            panel6.Location = new Point(18, 98);
            panel6.Name = "panel6";
            panel6.Size = new Size(42, 4);

            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(244, 178, 128);
            label8.Location = new Point(18, 114);
            label8.Name = "label8";
            label8.Text = "KAYIT İŞLEMLERİ";

            button1.BackColor = Color.FromArgb(230, 126, 34);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 108, 25);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 145, 55);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(18, 150);
            button1.Name = "button1";
            button1.Size = new Size(164, 42);
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;

            button2.BackColor = Color.FromArgb(138, 38, 27);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(190, 92, 60);
            button2.FlatAppearance.BorderSize = 1;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 34);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button2.ForeColor = Color.FromArgb(255, 238, 222);
            button2.Location = new Point(18, 200);
            button2.Name = "button2";
            button2.Size = new Size(164, 42);
            button2.Text = "Güncelle";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;

            button3.BackColor = Color.FromArgb(138, 38, 27);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = Color.FromArgb(190, 92, 60);
            button3.FlatAppearance.BorderSize = 1;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 34);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button3.ForeColor = Color.FromArgb(255, 238, 222);
            button3.Location = new Point(18, 250);
            button3.Name = "button3";
            button3.Size = new Size(164, 42);
            button3.Text = "Sil";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;

            button4.BackColor = Color.FromArgb(138, 38, 27);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderColor = Color.FromArgb(190, 92, 60);
            button4.FlatAppearance.BorderSize = 1;
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 34);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button4.ForeColor = Color.FromArgb(255, 238, 222);
            button4.Location = new Point(18, 300);
            button4.Name = "button4";
            button4.Size = new Size(164, 42);
            button4.Text = "Temizle";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;

            label6.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = false;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(255, 218, 185);
            label6.Location = new Point(18, 572);
            label6.Name = "label6";
            label6.Size = new Size(164, 56);
            label6.Text = "Seçili ID: -";
            label6.TextAlign = ContentAlignment.MiddleLeft;

            // Sağ içerik alanı
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(251, 244, 234);
            panel3.Controls.Add(dataGridView1);
            panel3.Controls.Add(button6);
            panel3.Controls.Add(button5);
            panel3.Controls.Add(textBox6);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(200, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(920, 660);

            // Kayıt kartı
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.FromArgb(255, 252, 247);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(textBox1);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(textBox2);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(textBox3);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(textBox4);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(textBox5);
            panel4.Location = new Point(20, 20);
            panel4.Name = "panel4";
            panel4.Size = new Size(880, 185);

            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(150, 40, 27);
            label10.Location = new Point(24, 18);
            label10.Name = "label10";
            label10.Text = "ÜRÜN BİLGİLERİ";

            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(95, 65, 50);
            label1.Location = new Point(24, 58);
            label1.Name = "label1";
            label1.Text = "Ürün Adı";

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(24, 78);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Örn: Finike Portakalı";
            textBox1.Size = new Size(300, 27);
            textBox1.TabIndex = 1;

            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(95, 65, 50);
            label2.Location = new Point(340, 58);
            label2.Name = "label2";
            label2.Text = "Kategori";

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(340, 78);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Örn: Portakal";
            textBox2.Size = new Size(180, 27);
            textBox2.TabIndex = 3;

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(95, 65, 50);
            label3.Location = new Point(540, 58);
            label3.Name = "label3";
            label3.Text = "Kalite Sınıfı";

            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.Location = new Point(540, 78);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(140, 27);
            textBox3.TabIndex = 5;
            textBox3.Text = "1.Kalite";

            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(95, 65, 50);
            label4.Location = new Point(24, 120);
            label4.Name = "label4";
            label4.Text = "Birim Fiyat";

            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Font = new Font("Segoe UI", 10F);
            textBox4.Location = new Point(24, 140);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Örn: 25,50";
            textBox4.Size = new Size(160, 27);
            textBox4.TabIndex = 7;

            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(95, 65, 50);
            label5.Location = new Point(204, 120);
            label5.Name = "label5";
            label5.Text = "Stok (kg)";

            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Font = new Font("Segoe UI", 10F);
            textBox5.Location = new Point(204, 140);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(120, 27);
            textBox5.TabIndex = 9;
            textBox5.Text = "0";

            // Liste başlığı ve arama araç çubuğu
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(150, 40, 27);
            label11.Location = new Point(24, 222);
            label11.Name = "label11";
            label11.Text = "ÜRÜN LİSTESİ";

            textBox6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Font = new Font("Segoe UI", 9.5F);
            textBox6.Location = new Point(500, 217);
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Ürün adı veya kategori ara";
            textBox6.Size = new Size(210, 25);
            textBox6.TabIndex = 15;

            button5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button5.BackColor = Color.FromArgb(255, 250, 242);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderColor = Color.FromArgb(215, 180, 145);
            button5.FlatAppearance.BorderSize = 1;
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 238, 215);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.FromArgb(150, 40, 27);
            button5.Location = new Point(720, 216);
            button5.Name = "button5";
            button5.Size = new Size(70, 27);
            button5.Text = "Ara";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;

            button6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button6.BackColor = Color.FromArgb(150, 40, 27);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(110, 28, 20);
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 55, 38);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(800, 216);
            button6.Name = "button6";
            button6.Size = new Size(80, 27);
            button6.Text = "Listele";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;

            // Tablo
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(150, 40, 27);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 40, 27);
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 126, 34);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 247, 237);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(235, 205, 175);
            dataGridView1.Location = new Point(20, 258);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(880, 382);
            dataGridView1.TabIndex = 18;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // FrmUrunler
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 244, 234);
            ClientSize = new Size(1120, 660);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmUrunler";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ürün İşlemleri";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Label label7;
        private Label label8;
        private Label label10;
        private Label label11;
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private TextBox textBox4;
        private Label label5;
        private TextBox textBox5;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label6;
        private TextBox textBox6;
        private Button button5;
        private Button button6;
    }
}

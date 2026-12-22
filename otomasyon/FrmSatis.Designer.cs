namespace PortakalNarHaliOtomasyonu
{
    partial class FrmSatis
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
            label10 = new Label();
            label9 = new Label();
            panel7 = new Panel();
            panel6 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            label3 = new Label();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            label8 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            label11 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            comboBox2 = new ComboBox();
            label12 = new Label();
            dataGridView1 = new DataGridView();
            panel5 = new Panel();
            label4 = new Label();
            label5 = new Label();
            comboBox3 = new ComboBox();
            label6 = new Label();
            textBox1 = new TextBox();
            label7 = new Label();
            textBox2 = new TextBox();
            dataGridView2 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();

            // Sol işlem paneli
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.FromArgb(112, 28, 20);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(label8);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 760);

            panel6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel6.BackColor = Color.FromArgb(230, 126, 34);
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(200, 8);

            label9.AutoSize = false;
            label9.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label9.ForeColor = Color.White;
            label9.Location = new Point(18, 26);
            label9.Name = "label9";
            label9.Size = new Size(164, 64);
            label9.Text = "SATIŞ\r\nİŞLEMLERİ";

            panel7.BackColor = Color.FromArgb(101, 145, 68);
            panel7.Location = new Point(18, 98);
            panel7.Name = "panel7";
            panel7.Size = new Size(42, 4);

            label3.AutoSize = false;
            label3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(255, 218, 185);
            label3.Location = new Point(18, 112);
            label3.Name = "label3";
            label3.Size = new Size(164, 52);
            label3.Text = "Seçili Satış: -";
            label3.TextAlign = ContentAlignment.MiddleLeft;

            button1.BackColor = Color.FromArgb(230, 126, 34);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 108, 25);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 145, 55);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(18, 172);
            button1.Name = "button1";
            button1.Size = new Size(164, 38);
            button1.Text = "Fiş Ekle";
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
            button2.Location = new Point(18, 216);
            button2.Name = "button2";
            button2.Size = new Size(164, 38);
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
            button3.Location = new Point(18, 260);
            button3.Name = "button3";
            button3.Size = new Size(164, 38);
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
            button4.Location = new Point(18, 304);
            button4.Name = "button4";
            button4.Size = new Size(164, 38);
            button4.Text = "Temizle";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;

            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(244, 178, 128);
            label10.Location = new Point(18, 362);
            label10.Name = "label10";
            label10.Text = "KALEM İŞLEMLERİ";

            label8.AutoSize = false;
            label8.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(255, 218, 185);
            label8.Location = new Point(18, 386);
            label8.Name = "label8";
            label8.Size = new Size(164, 52);
            label8.Text = "Seçili Kalem: -";
            label8.TextAlign = ContentAlignment.MiddleLeft;

            button5.BackColor = Color.FromArgb(230, 126, 34);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 108, 25);
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 145, 55);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(18, 448);
            button5.Name = "button5";
            button5.Size = new Size(164, 38);
            button5.Text = "Kalem Ekle";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;

            button6.BackColor = Color.FromArgb(138, 38, 27);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderColor = Color.FromArgb(190, 92, 60);
            button6.FlatAppearance.BorderSize = 1;
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 34);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button6.ForeColor = Color.FromArgb(255, 238, 222);
            button6.Location = new Point(18, 492);
            button6.Name = "button6";
            button6.Size = new Size(164, 38);
            button6.Text = "Güncelle";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;

            button7.BackColor = Color.FromArgb(138, 38, 27);
            button7.Cursor = Cursors.Hand;
            button7.FlatAppearance.BorderColor = Color.FromArgb(190, 92, 60);
            button7.FlatAppearance.BorderSize = 1;
            button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button7.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 34);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button7.ForeColor = Color.FromArgb(255, 238, 222);
            button7.Location = new Point(18, 536);
            button7.Name = "button7";
            button7.Size = new Size(164, 38);
            button7.Text = "Sil";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;

            button8.BackColor = Color.FromArgb(138, 38, 27);
            button8.Cursor = Cursors.Hand;
            button8.FlatAppearance.BorderColor = Color.FromArgb(190, 92, 60);
            button8.FlatAppearance.BorderSize = 1;
            button8.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button8.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 48, 34);
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button8.ForeColor = Color.FromArgb(255, 238, 222);
            button8.Location = new Point(18, 580);
            button8.Name = "button8";
            button8.Size = new Size(164, 38);
            button8.Text = "Temizle";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;

            // Sağ içerik alanı
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(251, 244, 234);
            panel3.Controls.Add(dataGridView2);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(dataGridView1);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(200, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(960, 760);

            // Satış fişi kartı
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.FromArgb(255, 252, 247);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(comboBox1);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(comboBox2);
            panel4.Location = new Point(20, 20);
            panel4.Name = "panel4";
            panel4.Size = new Size(920, 110);

            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(150, 40, 27);
            label11.Location = new Point(24, 16);
            label11.Name = "label11";
            label11.Text = "SATIŞ FİŞİ BİLGİLERİ";

            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(95, 65, 50);
            label1.Location = new Point(24, 48);
            label1.Name = "label1";
            label1.Text = "Müşteri";

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 10F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(24, 68);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(280, 27);
            comboBox1.TabIndex = 1;

            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(95, 65, 50);
            label2.Location = new Point(324, 48);
            label2.Name = "label2";
            label2.Text = "Ödeme Durumu";

            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.Font = new Font("Segoe UI", 10F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(324, 68);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(180, 27);
            comboBox2.TabIndex = 3;

            // Satış fişleri listesi
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(150, 40, 27);
            label12.Location = new Point(24, 142);
            label12.Name = "label12";
            label12.Text = "SATIŞ FİŞLERİ";

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            dataGridView1.Location = new Point(20, 174);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(920, 200);
            dataGridView1.TabIndex = 9;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Satış kalemi kartı
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.FromArgb(255, 252, 247);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(label5);
            panel5.Controls.Add(comboBox3);
            panel5.Controls.Add(label6);
            panel5.Controls.Add(textBox1);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(textBox2);
            panel5.Location = new Point(20, 388);
            panel5.Name = "panel5";
            panel5.Size = new Size(920, 110);

            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(150, 40, 27);
            label4.Location = new Point(24, 16);
            label4.Name = "label4";
            label4.Text = "Seçili Satışın Kalemleri";

            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(95, 65, 50);
            label5.Location = new Point(24, 48);
            label5.Name = "label5";
            label5.Text = "Ürün";

            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Font = new Font("Segoe UI", 10F);
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(24, 68);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(260, 27);
            comboBox3.TabIndex = 12;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;

            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(95, 65, 50);
            label6.Location = new Point(304, 48);
            label6.Name = "label6";
            label6.Text = "Miktar (kg)";

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(304, 68);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Örn: 10";
            textBox1.Size = new Size(120, 27);
            textBox1.TabIndex = 14;

            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(95, 65, 50);
            label7.Location = new Point(444, 48);
            label7.Name = "label7";
            label7.Text = "Birim Fiyat";

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(444, 68);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Örn: 25,50";
            textBox2.Size = new Size(130, 27);
            textBox2.TabIndex = 16;

            // Satış kalemleri tablosu
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AllowUserToResizeRows = false;
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.BorderStyle = BorderStyle.FixedSingle;
            dataGridView2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(150, 40, 27);
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView2.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(150, 40, 27);
            dataGridView2.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView2.ColumnHeadersHeight = 38;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView2.DefaultCellStyle.BackColor = Color.White;
            dataGridView2.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridView2.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 126, 34);
            dataGridView2.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 247, 237);
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.GridColor = Color.FromArgb(235, 205, 175);
            dataGridView2.Location = new Point(20, 512);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.RowTemplate.Height = 30;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(920, 228);
            dataGridView2.TabIndex = 22;
            dataGridView2.CellClick += dataGridView2_CellClick;

            // FrmSatis
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 244, 234);
            ClientSize = new Size(1160, 760);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSatis";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Satış İşlemleri";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private DataGridView dataGridView1;
        private Label label1;
        private ComboBox comboBox1;
        private Label label2;
        private ComboBox comboBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox comboBox3;
        private Label label6;
        private TextBox textBox1;
        private Label label7;
        private TextBox textBox2;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Label label8;
        private DataGridView dataGridView2;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
    }
}

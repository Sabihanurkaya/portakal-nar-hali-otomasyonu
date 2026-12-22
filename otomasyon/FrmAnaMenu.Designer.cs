namespace PortakalNarHaliOtomasyonu
{
    partial class FrmAnaMenu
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
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            panel5 = new Panel();
            button7 = new Button();
            label4 = new Label();
            panel4 = new Panel();
            label3 = new Label();
            panel6 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();

            // Sol marka paneli
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.FromArgb(112, 28, 20);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(310, 580);

            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(230, 126, 34);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(310, 10);

            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(34, 64);
            label1.Name = "label1";
            label1.Size = new Size(242, 150);
            label1.Text = "Portakal - Nar Hali Otomasyonu";

            panel3.BackColor = Color.FromArgb(101, 145, 68);
            panel3.Location = new Point(34, 226);
            panel3.Name = "panel3";
            panel3.Size = new Size(60, 5);

            panel5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.FromArgb(170, 80, 55);
            panel5.Location = new Point(34, 404);
            panel5.Name = "panel5";
            panel5.Size = new Size(242, 1);

            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = false;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(255, 222, 190);
            label4.Location = new Point(34, 418);
            label4.Name = "label4";
            label4.Size = new Size(242, 60);
            label4.Text = "Durum: Kontrol ediliyor...";
            label4.TextAlign = ContentAlignment.MiddleLeft;

            button7.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button7.BackColor = Color.FromArgb(145, 42, 30);
            button7.Cursor = Cursors.Hand;
            button7.FlatAppearance.BorderColor = Color.FromArgb(215, 130, 90);
            button7.FlatAppearance.BorderSize = 1;
            button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(95, 22, 15);
            button7.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 55, 40);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(34, 496);
            button7.Name = "button7";
            button7.Size = new Size(242, 44);
            button7.Text = "Bağlantıyı Test Et";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;

            // Sağ menü alanı
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.FromArgb(251, 244, 234);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(button1);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(button3);
            panel4.Controls.Add(button4);
            panel4.Controls.Add(button5);
            panel4.Controls.Add(button6);
            panel4.Location = new Point(310, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(670, 580);

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(150, 40, 27);
            label3.Location = new Point(36, 30);
            label3.Name = "label3";
            label3.Text = "İşlem Menüsü";

            panel6.BackColor = Color.FromArgb(230, 126, 34);
            panel6.Location = new Point(36, 68);
            panel6.Name = "panel6";
            panel6.Size = new Size(56, 4);

            // Büyük portakal kartı
            button1.BackColor = Color.FromArgb(230, 126, 34);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(205, 108, 25);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 145, 55);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(36, 96);
            button1.Name = "button1";
            button1.Padding = new Padding(24, 0, 0, 0);
            button1.Size = new Size(360, 136);
            button1.Text = "Ürün İşlemleri  →";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;

            // Küçük açık kart
            button2.BackColor = Color.FromArgb(255, 252, 247);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(222, 190, 158);
            button2.FlatAppearance.BorderSize = 1;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 225, 200);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 222);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button2.ForeColor = Color.FromArgb(120, 40, 28);
            button2.Location = new Point(412, 96);
            button2.Name = "button2";
            button2.Padding = new Padding(22, 0, 0, 0);
            button2.Size = new Size(222, 136);
            button2.Text = "Üretici\r\nİşlemleri  →";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;

            button3.BackColor = Color.FromArgb(255, 252, 247);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = Color.FromArgb(222, 190, 158);
            button3.FlatAppearance.BorderSize = 1;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 225, 200);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 222);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button3.ForeColor = Color.FromArgb(120, 40, 28);
            button3.Location = new Point(36, 248);
            button3.Name = "button3";
            button3.Padding = new Padding(22, 0, 0, 0);
            button3.Size = new Size(222, 136);
            button3.Text = "Müşteri\r\nİşlemleri  →";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;

            // Büyük nar kartı
            button4.BackColor = Color.FromArgb(150, 40, 27);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(110, 28, 20);
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 55, 38);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(274, 248);
            button4.Name = "button4";
            button4.Padding = new Padding(24, 0, 0, 0);
            button4.Size = new Size(360, 136);
            button4.Text = "Stok Hareketleri  →";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;

            button5.BackColor = Color.FromArgb(150, 40, 27);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(110, 28, 20);
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 55, 38);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(36, 400);
            button5.Name = "button5";
            button5.Padding = new Padding(24, 0, 0, 0);
            button5.Size = new Size(360, 136);
            button5.Text = "Satış İşlemleri  →";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;

            button6.BackColor = Color.FromArgb(255, 252, 247);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderColor = Color.FromArgb(222, 190, 158);
            button6.FlatAppearance.BorderSize = 1;
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 225, 200);
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 240, 222);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button6.ForeColor = Color.FromArgb(120, 40, 28);
            button6.Location = new Point(412, 400);
            button6.Name = "button6";
            button6.Padding = new Padding(22, 0, 0, 0);
            button6.Size = new Size(222, 136);
            button6.Text = "Raporlar  →";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;

            // FrmAnaMenu
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(251, 244, 234);
            ClientSize = new Size(980, 580);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmAnaMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Portakal - Nar Hali Otomasyonu";
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Label label3;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Label label4;
    }
}

namespace YMH219_Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpAyarlar;
        private Label lblSaglayici;
        private ComboBox cmbSaglayici;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button btnGecmisKaydet;
        private Button btnGecmisYukle;
        private Button btnGecmisTemizle;
        private GroupBox grpSohbet;
        private RichTextBox rtbSohbetGecmisi;
        private Label lblMesaj;
        private TextBox txtMesaj;
        private Button btnGonder;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpAyarlar = new GroupBox();
            lblSaglayici = new Label();
            cmbSaglayici = new ComboBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            btnGecmisKaydet = new Button();
            btnGecmisYukle = new Button();
            btnGecmisTemizle = new Button();
            grpSohbet = new GroupBox();
            rtbSohbetGecmisi = new RichTextBox();
            lblMesaj = new Label();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();

            grpAyarlar.SuspendLayout();
            grpSohbet.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // grpAyarlar
            grpAyarlar.Controls.Add(lblSaglayici);
            grpAyarlar.Controls.Add(cmbSaglayici);
            grpAyarlar.Controls.Add(lblModel);
            grpAyarlar.Controls.Add(cmbModel);
            grpAyarlar.Controls.Add(lblRol);
            grpAyarlar.Controls.Add(cmbRol);
            grpAyarlar.Controls.Add(btnGecmisKaydet);
            grpAyarlar.Controls.Add(btnGecmisYukle);
            grpAyarlar.Controls.Add(btnGecmisTemizle);
            grpAyarlar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpAyarlar.Location = new Point(16, 12);
            grpAyarlar.Name = "grpAyarlar";
            grpAyarlar.Size = new Size(940, 125);
            grpAyarlar.TabIndex = 0;
            grpAyarlar.TabStop = false;
            grpAyarlar.Text = "LLM Sağlayıcı, Model ve Rol Ayarları";

            // lblSaglayici
            lblSaglayici.AutoSize = true;
            lblSaglayici.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblSaglayici.Location = new Point(16, 26);
            lblSaglayici.Name = "lblSaglayici";
            lblSaglayici.Size = new Size(96, 20);
            lblSaglayici.TabIndex = 0;
            lblSaglayici.Text = "LLM Sağlayıcı:";

            // cmbSaglayici
            cmbSaglayici.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaglayici.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbSaglayici.FormattingEnabled = true;
            cmbSaglayici.Location = new Point(16, 49);
            cmbSaglayici.Name = "cmbSaglayici";
            cmbSaglayici.Size = new Size(250, 29);
            cmbSaglayici.TabIndex = 1;
            cmbSaglayici.SelectedIndexChanged += cmbSaglayici_SelectedIndexChanged;

            // lblModel
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblModel.Location = new Point(286, 26);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(51, 20);
            lblModel.TabIndex = 2;
            lblModel.Text = "Model:";

            // cmbModel
            cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            cmbModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbModel.FormattingEnabled = true;
            cmbModel.Location = new Point(286, 49);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(260, 29);
            cmbModel.TabIndex = 3;

            // lblRol
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblRol.Location = new Point(566, 26);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(141, 20);
            lblRol.TabIndex = 4;
            lblRol.Text = "Bot Rolü / Talimatı:";

            // cmbRol
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(566, 49);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(356, 29);
            cmbRol.TabIndex = 5;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;

            // btnGecmisKaydet
            btnGecmisKaydet.BackColor = Color.FromArgb(46, 125, 50);
            btnGecmisKaydet.Cursor = Cursors.Hand;
            btnGecmisKaydet.FlatStyle = FlatStyle.Flat;
            btnGecmisKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGecmisKaydet.ForeColor = Color.White;
            btnGecmisKaydet.Location = new Point(16, 86);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(185, 30);
            btnGecmisKaydet.TabIndex = 6;
            btnGecmisKaydet.Text = "Geçmişi Kaydet (.json)";
            btnGecmisKaydet.UseVisualStyleBackColor = false;
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;

            // btnGecmisYukle
            btnGecmisYukle.BackColor = Color.FromArgb(2, 132, 199);
            btnGecmisYukle.Cursor = Cursors.Hand;
            btnGecmisYukle.FlatStyle = FlatStyle.Flat;
            btnGecmisYukle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGecmisYukle.ForeColor = Color.White;
            btnGecmisYukle.Location = new Point(211, 86);
            btnGecmisYukle.Name = "btnGecmisYukle";
            btnGecmisYukle.Size = new Size(185, 30);
            btnGecmisYukle.TabIndex = 7;
            btnGecmisYukle.Text = "Geçmişi Yükle (.json)";
            btnGecmisYukle.UseVisualStyleBackColor = false;
            btnGecmisYukle.Click += btnGecmisYukle_Click;

            // btnGecmisTemizle
            btnGecmisTemizle.BackColor = Color.FromArgb(185, 28, 28);
            btnGecmisTemizle.Cursor = Cursors.Hand;
            btnGecmisTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGecmisTemizle.ForeColor = Color.White;
            btnGecmisTemizle.Location = new Point(737, 86);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(185, 30);
            btnGecmisTemizle.TabIndex = 8;
            btnGecmisTemizle.Text = "Sohbeti Temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = false;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;

            // grpSohbet
            grpSohbet.Controls.Add(rtbSohbetGecmisi);
            grpSohbet.Controls.Add(lblMesaj);
            grpSohbet.Controls.Add(txtMesaj);
            grpSohbet.Controls.Add(btnGonder);
            grpSohbet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSohbet.Location = new Point(16, 146);
            grpSohbet.Name = "grpSohbet";
            grpSohbet.Size = new Size(940, 480);
            grpSohbet.TabIndex = 1;
            grpSohbet.TabStop = false;
            grpSohbet.Text = "Sohbet Akışı (Bağlam Korumalı)";

            // rtbSohbetGecmisi
            rtbSohbetGecmisi.BackColor = Color.White;
            rtbSohbetGecmisi.BorderStyle = BorderStyle.FixedSingle;
            rtbSohbetGecmisi.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbSohbetGecmisi.Location = new Point(16, 28);
            rtbSohbetGecmisi.Name = "rtbSohbetGecmisi";
            rtbSohbetGecmisi.ReadOnly = true;
            rtbSohbetGecmisi.Size = new Size(906, 350);
            rtbSohbetGecmisi.TabIndex = 0;
            rtbSohbetGecmisi.Text = "";

            // lblMesaj
            lblMesaj.AutoSize = true;
            lblMesaj.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblMesaj.Location = new Point(16, 386);
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(265, 20);
            lblMesaj.TabIndex = 1;
            lblMesaj.Text = "Mesajınız (Göndermek için Enter'a basın):";

            // txtMesaj
            txtMesaj.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            txtMesaj.Location = new Point(16, 410);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(740, 54);
            txtMesaj.TabIndex = 2;
            txtMesaj.KeyDown += txtMesaj_KeyDown;

            // btnGonder
            btnGonder.BackColor = Color.FromArgb(25, 118, 210);
            btnGonder.Cursor = Cursors.Hand;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(768, 410);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(154, 54);
            btnGonder.TabIndex = 3;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 637);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(972, 26);
            statusStrip1.TabIndex = 2;

            // lblDurum
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.Text = "Hazır.";

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(972, 663);
            Controls.Add(grpAyarlar);
            Controls.Add(grpSohbet);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - LLM ile Sohbet Botu (Chatbot)";
            FormClosed += Form1_FormClosed;
            grpAyarlar.ResumeLayout(false);
            grpAyarlar.PerformLayout();
            grpSohbet.ResumeLayout(false);
            grpSohbet.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
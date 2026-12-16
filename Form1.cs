namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;

        public Form1()
        {
            InitializeComponent();
            _chatServisi = new ChatServisi();

            SecenekleriYukle();
            HosGeldinMesajiYaz();
        }

        private void SecenekleriYukle()
        {
            cmbSaglayici.Items.Add("Ollama (Yerel - Ücretsiz)");
            cmbSaglayici.Items.Add("Gemini API (Bulut - GEMINI_API_KEY)");
            cmbSaglayici.SelectedIndex = 0;

            cmbRol.DataSource = BotRolu.VarsayilanRoller();
            cmbRol.SelectedIndex = 0;
        }

        private void cmbSaglayici_SelectedIndexChanged(object? sender, EventArgs e)
        {
            cmbModel.Items.Clear();

            if (cmbSaglayici.SelectedIndex == 0)
            {
                cmbModel.Items.AddRange(new object[] { "llama3.2", "llama3.1", "mistral", "gemma2", "qwen2.5" });
                cmbModel.SelectedIndex = 0;
                lblDurum.Text = "Sağlayıcı: Yerel Ollama (http://localhost:11434)";
            }
            else
            {
                cmbModel.Items.AddRange(new object[] { "gemini-2.5-flash", "gemini-2.0-flash", "gemini-1.5-pro" });
                cmbModel.SelectedIndex = 0;
                lblDurum.Text = "Sağlayıcı: Google Gemini API (GEMINI_API_KEY ortam değişkeni kullanılır)";
            }
        }

        private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbRol.SelectedItem is BotRolu seciliRol)
            {
                lblDurum.Text = $"Aktif Bot Rolü: {seciliRol.Ad}";
            }
        }

        private void HosGeldinMesajiYaz()
        {
            rtbSohbetGecmisi.Clear();
            MesajEkle("Sistem",
                "Merhaba! Ben YMH 219 Sohbet Botuyum. Konuşma boyunca önceki mesajlarınızı hatırlayarak bağlamı korurum. Sorunuzu aşağıya yazıp Gönder'e basabilirsiniz.",
                Color.FromArgb(71, 85, 105), DateTime.Now);
        }

        private void MesajEkle(string gonderici, string metin, Color baslikRengi, DateTime zaman)
        {
            rtbSohbetGecmisi.SelectionStart = rtbSohbetGecmisi.TextLength;
            rtbSohbetGecmisi.SelectionLength = 0;

            rtbSohbetGecmisi.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            rtbSohbetGecmisi.SelectionColor = baslikRengi;
            rtbSohbetGecmisi.AppendText($"[{zaman:HH:mm:ss}] {gonderici}:\n");

            rtbSohbetGecmisi.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbSohbetGecmisi.SelectionColor = Color.FromArgb(15, 23, 42);
            rtbSohbetGecmisi.AppendText($"{metin}\n\n");

            rtbSohbetGecmisi.ScrollToCaret();
        }

        private void GecmisiEkranaCiz()
        {
            rtbSohbetGecmisi.Clear();
            foreach (var msg in _chatServisi.Gecmis)
            {
                Color renk = msg.Rol == "user"
                    ? Color.FromArgb(29, 78, 216)
                    : Color.FromArgb(21, 128, 61);
                MesajEkle(msg.GorunenGonderici, msg.Icerik, renk, msg.Zaman);
            }
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            await MesajiGonderIslemiAsync();
        }

        private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajiGonderIslemiAsync();
            }
        }

        private async Task MesajiGonderIslemiAsync()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrWhiteSpace(mesaj))
            {
                MessageBox.Show("Lütfen göndermek için bir mesaj yazın.", "Boş Mesaj",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMesaj.Focus();
                return;
            }

            string saglayici = cmbSaglayici.SelectedItem?.ToString() ?? "Ollama";
            string modelAdi = cmbModel.Text.Trim();
            string sistemTalimati = (cmbRol.SelectedItem as BotRolu)?.SistemTalimati ?? string.Empty;

            if (string.IsNullOrWhiteSpace(modelAdi))
            {
                MessageBox.Show("Lütfen bir model adı seçin veya yazın.", "Eksik Model",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtMesaj.Clear();
            MesajEkle("Sen", mesaj, Color.FromArgb(29, 78, 216), DateTime.Now);

            btnGonder.Enabled = false;
            btnGonder.Text = "Yanıtlanıyor...";
            Cursor = Cursors.WaitCursor;
            lblDurum.Text = $"{modelAdi} modeli düşünüyor (Bağlam: {_chatServisi.Gecmis.Count + 1} mesaj)...";

            try
            {
                string yanit = await _chatServisi.MesajGonderAsync(mesaj, saglayici, modelAdi, sistemTalimati);
                MesajEkle("Asistan", yanit, Color.FromArgb(21, 128, 61), DateTime.Now);
                lblDurum.Text = $"Yanıt alındı. Toplam bağlam geçmişi: {_chatServisi.Gecmis.Count} mesaj.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata: LLM servisinden yanıt alınamadı.";
                MessageBox.Show(ex.Message, "LLM Servis / Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGonder.Enabled = true;
                btnGonder.Text = "Gönder";
                Cursor = Cursors.Default;
                txtMesaj.Focus();
            }
        }

        private void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            HosGeldinMesajiYaz();
            lblDurum.Text = "Sohbet geçmişi ve bağlam sıfırlandı.";
        }

        private void btnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_chatServisi.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek sohbet geçmişi bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new()
            {
                Title = "Sohbet Geçmişini Kaydet",
                Filter = "JSON Dosyası (*.json)|*.json",
                FileName = $"Sohbet_Gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _chatServisi.GecmisiKaydet(sfd.FileName);
                    lblDurum.Text = $"Sohbet geçmişi kaydedildi: {Path.GetFileName(sfd.FileName)}";
                    MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi.", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGecmisYukle_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new()
            {
                Title = "Sohbet Geçmişi Yükle",
                Filter = "JSON Dosyası (*.json)|*.json"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _chatServisi.GecmisiYukle(ofd.FileName);
                    GecmisiEkranaCiz();
                    lblDurum.Text = $"Geçmiş yüklendi ({_chatServisi.Gecmis.Count} mesaj bağlama eklendi).";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Yükleme hatası: {ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _chatServisi.Dispose();
        }
    }
}
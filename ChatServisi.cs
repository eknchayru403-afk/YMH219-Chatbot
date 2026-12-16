using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    public class ChatServisi : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly List<SohbetMesaji> _gecmis;

        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(60)
            };
            _gecmis = new List<SohbetMesaji>();
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public async Task<string> MesajGonderAsync(
            string kullaniciMesaji,
            string saglayici,
            string modelAdi,
            string sistemTalimati)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Lütfen göndermek için bir mesaj yazın.");

            var yeniKullaniciMesaji = new SohbetMesaji
            {
                Rol = "user",
                Icerik = kullaniciMesaji.Trim(),
                Zaman = DateTime.Now
            };
            _gecmis.Add(yeniKullaniciMesaji);

            try
            {
                string botYaniti = saglayici.StartsWith("Gemini", StringComparison.OrdinalIgnoreCase)
                    ? await GeminiIleSorAsync(modelAdi, sistemTalimati)
                    : await OllamaIleSorAsync(modelAdi, sistemTalimati);

                _gecmis.Add(new SohbetMesaji
                {
                    Rol = "assistant",
                    Icerik = botYaniti,
                    Zaman = DateTime.Now
                });

                return botYaniti;
            }
            catch
            {
                // İstek başarısız olursa son eklenen kullanıcı mesajını bağlamdan geri al
                _gecmis.Remove(yeniKullaniciMesaji);
                throw;
            }
        }

        private async Task<string> OllamaIleSorAsync(string modelAdi, string sistemTalimati)
        {
            var mesajListesi = new List<object>();

            if (!string.IsNullOrWhiteSpace(sistemTalimati))
            {
                mesajListesi.Add(new { role = "system", content = sistemTalimati });
            }

            foreach (var msg in _gecmis)
            {
                mesajListesi.Add(new { role = msg.Rol, content = msg.Icerik });
            }

            var istekGovdesi = new
            {
                model = modelAdi,
                messages = mesajListesi,
                stream = false
            };

            string jsonBody = JsonSerializer.Serialize(istekGovdesi);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsync("http://localhost:11434/api/chat", content);
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException(
                    "Yerel Ollama servisine (http://localhost:11434) bağlanılamadı.\n" +
                    "Lütfen Ollama uygulamasının çalıştığından emin olun veya bulut seçeneği (Gemini API) ile deneyin.");
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException("LLM servisi zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }

            string yanitJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Ollama API hatası (HTTP {(int)response.StatusCode}): {yanitJson}");
            }

            using JsonDocument doc = JsonDocument.Parse(yanitJson);
            if (doc.RootElement.TryGetProperty("message", out JsonElement msgProp) &&
                msgProp.TryGetProperty("content", out JsonElement contentProp))
            {
                string? metin = contentProp.GetString();
                if (!string.IsNullOrWhiteSpace(metin))
                    return metin.Trim();
            }

            throw new JsonException("Ollama API yanıtından bot mesajı çözümlenemedi.");
        }

        private async Task<string> GeminiIleSorAsync(string modelAdi, string sistemTalimati)
        {
            string? apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "GEMINI_API_KEY ortam değişkeni bulunamadı.\n" +
                    "Güvenlik gereği API anahtarı koda gömülmemiştir; lütfen sistem ortam değişkenine GEMINI_API_KEY ekleyin veya yerel Ollama kullanın.");
            }

            var contents = _gecmis.Select(m => new
            {
                role = m.Rol == "assistant" ? "model" : "user",
                parts = new[] { new { text = m.Icerik } }
            }).ToList();

            var payload = new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = sistemTalimati } }
                },
                contents
            };

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelAdi}:generateContent?key={apiKey}";
            string jsonBody = JsonSerializer.Serialize(payload);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.PostAsync(url, content);
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException(
                    "Gemini bulut servisine bağlanılamadı. Lütfen internet bağlantınızı kontrol edin.");
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException("Gemini API isteği zaman aşımına uğradı.");
            }

            string yanitJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Gemini API hatası (HTTP {(int)response.StatusCode}): {yanitJson}");
            }

            using JsonDocument doc = JsonDocument.Parse(yanitJson);
            if (doc.RootElement.TryGetProperty("candidates", out JsonElement candidates) &&
                candidates.GetArrayLength() > 0)
            {
                var textProp = candidates[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text");

                string? metin = textProp.GetString();
                if (!string.IsNullOrWhiteSpace(metin))
                    return metin.Trim();
            }

            throw new JsonException("Gemini API yanıtından bot mesajı çözümlenemedi.");
        }

        public void GecmisiKaydet(string dosyaYolu)
        {
            if (_gecmis.Count == 0)
                throw new InvalidOperationException("Kaydedilecek sohbet geçmişi bulunmuyor.");

            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_gecmis, secenekler);
            File.WriteAllText(dosyaYolu, json, Encoding.UTF8);
        }

        public void GecmisiYukle(string dosyaYolu)
        {
            string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
            var yuklenen = JsonSerializer.Deserialize<List<SohbetMesaji>>(json);

            if (yuklenen == null || yuklenen.Count == 0)
                throw new InvalidDataException("Seçilen dosyada geçerli sohbet geçmişi bulunamadı.");

            _gecmis.Clear();
            _gecmis.AddRange(yuklenen);
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}

# YMH 219 - LLM ile Sohbet Botu (Chatbot)

- **Öğrenci Adı Soyadı:** Hayrunnisa Ekinci
- **Öğrenci Numarası:** 240541043
- **Ders:** YMH 219 - Nesne Tabanlı Programlama

## Proje Hakkında

Bu proje, C# Windows Forms (.NET 10.0) kullanılarak geliştirilmiş; `HttpClient` ile büyük dil modellerine (LLM) asenkron (`async/await`) POST istekleri gönderen, JSON gövde hazırlayıp `System.Text.Json` ile yanıtları çözümleyen ve konuşma geçmişini bellekte tutarak çok turlu sohbetlerde bağlamı koruyan nesne yönelimli bir **Sohbet Botu (Chatbot)** uygulamasıdır.

## Kullanılan Teknoloji ve Kütüphaneler

- **Programlama Dili:** C#
- **Arayüz Çatısı:** Windows Forms (.NET 10.0)
- **Ağ İletişimi & JSON İşlemleri:** `System.Net.Http` (`HttpClient`), `System.Text.Json` (`JsonSerializer`, `JsonDocument`) — .NET 10.0 yerleşik kütüphaneleri kullanıldığından harici NuGet paketi gerektirmez.
- **LLM API Tercihi (Çift Sağlayıcı Desteği):**
  - **Bulut API (Varsayılan Test Ortamı):** **Google Gemini API** (`gemini-3.5-flash-lite`) — Güvenlik gereği API anahtarı kaynak koda gömülmemiş, işletim sistemindeki `GEMINI_API_KEY` ortam değişkeninden okunacak şekilde tasarlanmıştır.
  - **Yerel Model Seçeneği:** **Ollama REST API** (`http://localhost:11434/api/chat`) — Yerel bilgisayarda çalışan `llama3.2`, `mistral`, `gemma2` gibi ücretsiz modellerle anahtarsız çalışmayı destekler.

## Uygulamanın Temel Özellikleri

- **Bağlam Korumalı Sohbet Servisi (`ChatServisi` Sınıfı):** Sohbet mantığı, HTTP POST istekleri ve hata yönetimi arayüzden tamamen izole edilmiştir. Her yeni kullanıcı mesajı `List<SohbetMesaji>` koleksiyonuna eklenerek önceki mesajlarla birlikte modele gönderilir; böylece bot sohbet boyunca bağlamı korur.
- **Model ve Sistem Talimatı Sınıfları (`SohbetMesaji` & `BotRolu`):** Mesajlar rol (`system`, `user`, `assistant`), içerik ve zaman damgasıyla modellenmiştir. Kullanıcı hazır sistem talimatlarından (*YMH 219 Ders Asistanı*, *Genel Amaçlı Yardımcı*, *İngilizce Konuşma Pratiği*) seçim yapabilir.
- **Sohbet Geçmişini Kaydetme, Yükleme ve Sıfırlama:** Yapılan konuşmalar `.json` formatında diske kaydedilebilir, daha sonra tekrar yüklenerek kaldığı yerden devam ettirilebilir veya tek tuşla temizlenebilir.
- **Servis ve Bağlantı Hata Yönetimi:** Yerel Ollama servisi kapalı olduğunda, `GEMINI_API_KEY` ortam değişkeni tanımlı olmadığında veya sunucu/ağ hatası oluştuğunda uygulama çökmeden kullanıcıya anlaşılır hata mesajları sunar.

## Ekran Görüntüleri

### 1. YMH 219 Ders Asistanı Rolü ile Sohbet Görünümü
![YMH 219 Ders Asistanı](ekran1.png)

### 2. Genel Amaçlı Yardımcı Rolü ile Sohbet Görünümü
![Genel Amaçlı Yardımcı](ekran2.png)

### 3. İngilizce Konuşma Pratiği ve Bağlam Korumalı Çok Turlu Sohbet
![İngilizce Konuşma Pratiği](ekran3.png)

### 4. Servis / Bağlantı Hatası Yönetimi Görünümü
![Servis Bağlantı Hatası](ekran4.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Çok uzun sohbet oturumlarında tüm mesaj geçmişinin her istekte gönderilmesi token kullanımını ve yanıt süresini artırabilir; ilerleyen sürümlerde son $N$ mesajı tutan kayan pencere (sliding window) mekanizması eklenebilir.
- Bulut sağlayıcı için `GEMINI_API_KEY` ortam değişkeninin sistemde tanımlı olması gerekir; yerel kullanım için bilgisayarda Ollama servisinin aktif olması beklenir.

## Kurulum ve Çalıştırma Adımları

1. **Depoyu Bilgisayarınıza İndirin (Clone):**
   - Terminal veya PowerShell üzerinde `git clone https://github.com/eknchayru403-afk/YMH219-Chatbot.git` komutunu çalıştırın.
   - Alternatif olarak GitHub sayfasında **Code** -> **Download ZIP** seçeneğiyle projeyi indirip klasöre çıkartın.

2. **API Sağlayıcısını Hazırlayın:**
   - **Bulut (Gemini API) için:** Sistem ortam değişkenlerine `GEMINI_API_KEY` adıyla geçerli API anahtarınızı ekleyin (`setx GEMINI_API_KEY "ANAHTARINIZ"`).
   - **Yerel (Ollama) için:** Bilgisayarınızda Ollama servisini başlatın ve ilgili modeli (`ollama run llama3.2`) hazır bulundurun.

3. **Visual Studio ile Açın ve Çalıştırın:**
   - `YMH219-Chatbot` klasöründeki `.slnx` / `.csproj` dosyasına çift tıklayarak projeyi **Visual Studio 2026** (.NET 10.0) ile açın.
   - **F5** tuşuna basarak uygulamayı çalıştırın; sağlayıcı, model ve bot rolünü seçip mesajınızı gönderin.
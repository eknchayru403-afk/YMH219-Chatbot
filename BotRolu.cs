namespace YMH219_Chatbot
{
    public class BotRolu
    {
        public string Ad { get; set; } = string.Empty;
        public string SistemTalimati { get; set; } = string.Empty;

        public override string ToString() => Ad;

        public static List<BotRolu> VarsayilanRoller() => new()
        {
            new BotRolu
            {
                Ad = "YMH 219 Ders Asistanı",
                SistemTalimati = "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir öğretim asistanısın. C#, .NET, sınıf tasarımı, kapsülleme, kalıtım ve asenkron programlama sorularını açık, eğitici ve kısa örneklerle Türkçe yanıtla."
            },
            new BotRolu
            {
                Ad = "Genel Amaçlı Yardımcı",
                SistemTalimati = "Sen kullanıcıya günlük sorularında, özetleme ve fikir üretiminde yardımcı olan nazik, net ve Türkçe konuşan bir yapay zeka asistanısın."
            },
            new BotRolu
            {
                Ad = "İngilizce Konuşma Pratiği",
                SistemTalimati = "Sen bir İngilizce konuşma koçusun. Kullanıcıyla basit ve akıcı İngilizce sohbet et, yaptığı dil bilgisi hatalarını nazikçe düzelt ve kısa Türkçe ipucu ver."
            }
        };
    }
}
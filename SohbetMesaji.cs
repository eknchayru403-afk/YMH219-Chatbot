namespace YMH219_Chatbot
{
    public class SohbetMesaji
    {
        public string Rol { get; set; } = string.Empty; // "system", "user", "assistant"
        public string Icerik { get; set; } = string.Empty;
        public DateTime Zaman { get; set; } = DateTime.Now;

        public string GorunenGonderici => Rol switch
        {
            "user" => "Sen",
            "assistant" => "Asistan",
            _ => "Sistem"
        };

        public override string ToString() => $"[{Zaman:HH:mm:ss}] {GorunenGonderici}: {Icerik}";
    }
}
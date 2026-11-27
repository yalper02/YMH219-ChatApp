using System;

namespace YMH219_ChatApp
{
    public enum ChatMessageType
    {
        Join,
        Leave,
        Normal,
        System
    }

    public class ChatMessage
    {
        public string Sender { get; }
        public string Content { get; }
        public DateTime Timestamp { get; }
        public ChatMessageType MessageType { get; }

        public ChatMessage(string sender, string content, ChatMessageType messageType = ChatMessageType.Normal, DateTime? timestamp = null)
        {
            Sender = string.IsNullOrWhiteSpace(sender) ? "Misafir" : sender.Trim();
            Content = content ?? string.Empty;
            MessageType = messageType;
            Timestamp = timestamp ?? DateTime.Now;
        }

        // Satır bazlı basit protokol: TYPE|HH:mm:ss|SENDER|CONTENT
        public string ToWireFormat()
        {
            string safeContent = Content.Replace("\r", " ").Replace("\n", " ");
            string safeSender = Sender.Replace("|", "/");
            return $"{MessageType}|{Timestamp:HH:mm:ss}|{safeSender}|{safeContent}";
        }

        public static ChatMessage FromWireFormat(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return new ChatMessage("Sistem", "Boş paket alındı.", ChatMessageType.System);

            string[] parts = line.Split('|');
            if (parts.Length < 4)
                return new ChatMessage("Sunucu", line, ChatMessageType.Normal);

            Enum.TryParse(parts[0], out ChatMessageType type);
            string timeText = parts[1];
            string sender = parts[2];
            string content = string.Join("|", parts, 3, parts.Length - 3);

            return new ChatMessage(sender, content, type)
            {
                // Zaman metnini korumak için ToString'de kullanacağız
            };
        }

        public override string ToString()
        {
            string time = Timestamp.ToString("HH:mm:ss");
            return MessageType switch
            {
                ChatMessageType.System => $"[{time}] [Sistem] {Content}",
                ChatMessageType.Join => $"[{time}] --> {Sender} sohbete katıldı.",
                ChatMessageType.Leave => $"[{time}] <-- {Sender} ayrıldı.",
                _ => $"[{time}] {Sender}: {Content}"
            };
        }
    }
}
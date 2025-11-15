using System.Collections.Generic;

namespace BestTyping.Models.DTO
{
    public class Conversation
    {
        public List<History> ChatHistory { get; set; } = new List<History>();
        public string Question { get; set; } = string.Empty;
        public List<CharError> Chars { get; set; } = new List<CharError>();
        public List<TextError> Texts { get; set; } = new List<TextError>();
    }
    public class History
    {
        public bool FromUser { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class CharError
    {
        public string Char { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TextError
    {
        public string Text { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}

using System.ComponentModel;

namespace BestTyping.Models.DTO
{
    public enum GenerativeModel
    {
        [Description("gemini-2.5-pro")]
        Gemini_25_Pro = 1,

        [Description("gemini-2.5-flash")]
        Gemini_25_Flash = 2,

        [Description("gemini-2.5-flash-lite")]
        Gemini_25_Flash_Lite = 3
    }
}
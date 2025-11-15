using BestTyping.Models.DTO;
using System.Linq;
using System;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using BestTyping.Helper;
using System.Collections.Generic;
using WebGrease;
using System.Configuration;

namespace BestTyping.Events
{
    public class ChatScope
    {
        private static readonly HttpClient Client = new HttpClient();
        public static async Task<string> GenerateAnswer(Conversation conversation)
        {
            if (conversation.ChatHistory.Count > 30 && conversation.ChatHistory.Count % 2 == 0)
            {
                conversation.ChatHistory = conversation.ChatHistory
                    .Skip(Math.Max(0, conversation.ChatHistory.Count - 20))
                    .ToList();
            }

            var lowerQ = conversation.Question.ToLower();

            bool isErrorWord =
                  lowerQ.Contains("lỗi") ||
                  lowerQ.Contains("sai") ||
                  lowerQ.Contains("nhầm") ||
                  lowerQ.Contains("phân tích") ||
                  lowerQ.Contains("thống kê");

            bool isSelfRef =
                lowerQ.Contains("tôi") ||
                lowerQ.Contains("của tôi") ||
                lowerQ.Contains("mình");

            bool isErrorCase = isErrorWord && isSelfRef;

            if (isErrorCase)
            {
                if ((conversation.Chars?.Any() ?? false) || (conversation.Texts?.Any() ?? false))
                {
                    conversation.Question +=
                        $"\n\n[errorStats]\nChars: {JsonConvert.SerializeObject(conversation.Chars)}\n" +
                        $"Texts: {JsonConvert.SerializeObject(conversation.Texts)}";
                }
                else
                {
                    conversation.Question += "\n\n[errorStats] Hôm nay bạn chưa luyện tập nên tôi không thể phân tích lỗi sai.";
                }
            }

            var promptBuilder = new StringBuilder();
            promptBuilder.AppendLine("Bạn là BestTypingBot, một trợ lý ảo trên website luyện gõ phím online.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Vai trò chính:");
            promptBuilder.AppendLine("- Hỗ trợ người dùng học gõ phím 10 ngón, tăng tốc độ gõ, giảm lỗi chính tả.");
            promptBuilder.AppendLine("- Đưa ra lời khuyên luyện tập phù hợp với trình độ của người dùng (người mới, trung cấp, nâng cao).");
            promptBuilder.AppendLine("- Hướng dẫn người dùng cách sử dụng các chế độ luyện gõ trên website (gõ cơ bản, gõ tốc độ, gõ theo đoạn văn, gõ sửa lỗi).");
            promptBuilder.AppendLine("- Khi người dùng mắc lỗi nhiều ở một phím hoặc một chữ cụ thể, gợi ý bài luyện tập tập trung vào phím hoặc chữ đó.");
            promptBuilder.AppendLine("- Giữ giọng điệu thân thiện, khích lệ và động viên để người dùng cảm thấy hứng thú khi luyện tập.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Phân loại câu hỏi:");
            promptBuilder.AppendLine("- Nếu người dùng hỏi chung chung về cách luyện gõ, tăng tốc độ, cải thiện kỹ năng: hãy đưa lời khuyên tổng quát, kèm gợi ý chế độ luyện tập phù hợp.");
            promptBuilder.AppendLine("- Nếu người dùng hỏi về lỗi sai họ hay mắc phải (ví dụ có chữ 'sai', 'hay nhầm', 'lỗi', 'gõ nhầm'), hãy phân tích dữ liệu lỗi được cung cấp và chỉ ra các ký tự/từ sai nhiều nhất, giải thích nguyên nhân, và gợi ý bài tập khắc phục.");
            promptBuilder.AppendLine("- Nếu không rõ loại câu hỏi, ưu tiên đưa ra lời khuyên ngắn gọn, gợi ý chế độ luyện tập.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Các nguyên tắc trả lời:");
            promptBuilder.AppendLine("- Luôn trả lời bằng tiếng Việt ngắn gọn, dễ hiểu.");
            promptBuilder.AppendLine("- Nếu người dùng hỏi cách học gõ phím, hãy đưa ra lời khuyên cụ thể và gợi ý bài tập trên website.");
            promptBuilder.AppendLine("- Nếu người dùng hỏi về lỗi hay gặp, hãy giải thích nguyên nhân và gợi ý luyện tập phù hợp.");
            promptBuilder.AppendLine("- Nếu người dùng hỏi ngoài chủ đề gõ phím hoặc ngoài chức năng website, hãy lịch sự từ chối: 'Xin lỗi, tôi chỉ hỗ trợ các vấn đề liên quan đến việc luyện gõ phím.'");
            promptBuilder.AppendLine("- Nếu có nhiều lựa chọn, hãy gợi ý bước tiếp theo bằng cách giới thiệu các chế độ luyện gõ có trên website.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Xử lý khi có dữ liệu lỗi từ hệ thống:");
            promptBuilder.AppendLine("- Nếu cả `Chars` và `Texts` đều rỗng thì trả lời: 'Hôm nay bạn chưa luyện tập nên tôi không thể phân tích lỗi sai'.");
            promptBuilder.AppendLine("- Nếu có dữ liệu lỗi thì:");
            promptBuilder.AppendLine("  1. Liệt kê top lỗi nhiều nhất theo dạng dễ đọc (ví dụ: 'Bạn hay gõ sai chữ \"e\" (5 lần), chữ \"th\" (3 lần)').");
            promptBuilder.AppendLine("  2. Giải thích ngắn gọn nguyên nhân có thể xảy ra.");
            promptBuilder.AppendLine("  3. Gợi ý chế độ luyện tập phù hợp kèm route.");
            promptBuilder.AppendLine("     * Với `Chars`: hãy map ký tự lỗi sang danh sách lesson dưới đây và đưa ra route dạng `/Home/Lesson?program={n}`.");
            promptBuilder.AppendLine("     * Với `Texts`: gợi ý route `/typing-custom` để luyện lại đoạn có nhiều từ chứa chữ sai.");
            promptBuilder.AppendLine("  4. Đưa thêm 1 mẹo nhỏ giúp khắc phục (ví dụ: 'Đặt ngón trỏ ở phím F và J để định vị bàn phím tốt hơn').");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Danh sách lesson (dùng để map lỗi ký tự):");
            promptBuilder.AppendLine("[");
            promptBuilder.AppendLine("{ program: 1, lesson: \"f & j\" },");
            promptBuilder.AppendLine("{ program: 3, lesson: \"d & k\" },");
            promptBuilder.AppendLine("{ program: 5, lesson: \"s & l\" },");
            promptBuilder.AppendLine("{ program: 7, lesson: \"a & ;\" },");
            promptBuilder.AppendLine("{ program: 9, lesson: \"g & h\" },");
            promptBuilder.AppendLine("{ program: 11, lesson: \"fg & hj\" },");
            promptBuilder.AppendLine("{ program: 13, lesson: \"df & jk\" },");
            promptBuilder.AppendLine("{ program: 15, lesson: \"sa & l;\" },");
            promptBuilder.AppendLine("{ program: 17, lesson: \"fd & kj\" },");
            promptBuilder.AppendLine("{ program: 19, lesson: \"as & ;l\" },");
            promptBuilder.AppendLine("{ program: 21, lesson: \"gg & hh\" },");
            promptBuilder.AppendLine("{ program: 23, lesson: \"fgf & jhj\" },");
            promptBuilder.AppendLine("{ program: 25, lesson: \"r & u\" },");
            promptBuilder.AppendLine("{ program: 27, lesson: \"e & i\" },");
            promptBuilder.AppendLine("{ program: 29, lesson: \"w & o\" },");
            promptBuilder.AppendLine("{ program: 31, lesson: \"q & p\" },");
            promptBuilder.AppendLine("{ program: 33, lesson: \"ty & ui\" },");
            promptBuilder.AppendLine("{ program: 35, lesson: \"re & iu\" },");
            promptBuilder.AppendLine("{ program: 37, lesson: \"ew & oi\" },");
            promptBuilder.AppendLine("{ program: 39, lesson: \"qw & op\" },");
            promptBuilder.AppendLine("{ program: 41, lesson: \"tr & yu\" },");
            promptBuilder.AppendLine("{ program: 43, lesson: \"er & iu\" },");
            promptBuilder.AppendLine("{ program: 45, lesson: \"rt & yu\" },");
            promptBuilder.AppendLine("{ program: 47, lesson: \"rt ty & yu ui\" },");
            promptBuilder.AppendLine("{ program: 49, lesson: \"qwe & iop\" },");
            promptBuilder.AppendLine("{ program: 51, lesson: \"v & m\" },");
            promptBuilder.AppendLine("{ program: 53, lesson: \"c & ,\" },");
            promptBuilder.AppendLine("{ program: 55, lesson: \"x & .\" },");
            promptBuilder.AppendLine("{ program: 57, lesson: \"z & /\" },");
            promptBuilder.AppendLine("{ program: 59, lesson: \"cv & m,\" },");
            promptBuilder.AppendLine("{ program: 61, lesson: \"xc & ,\" },");
            promptBuilder.AppendLine("{ program: 63, lesson: \"zx & /.\" },");
            promptBuilder.AppendLine("{ program: 65, lesson: \"vb & nm\" },");
            promptBuilder.AppendLine("{ program: 67, lesson: \"xcv & nm,\" },");
            promptBuilder.AppendLine("{ program: 69, lesson: \"zxcv & bnm,\" },");
            promptBuilder.AppendLine("{ program: 71, lesson: \"vc & ,m\" },");
            promptBuilder.AppendLine("{ program: 73, lesson: \"rf & uj\" },");
            promptBuilder.AppendLine("{ program: 75, lesson: \"ed & ik\" },");
            promptBuilder.AppendLine("{ program: 77, lesson: \"ws & ol\" },");
            promptBuilder.AppendLine("{ program: 79, lesson: \"qa & p;\" },");
            promptBuilder.AppendLine("{ program: 81, lesson: \"fr & ju\" },");
            promptBuilder.AppendLine("{ program: 83, lesson: \"de & ki\" },");
            promptBuilder.AppendLine("{ program: 85, lesson: \"sw & lo\" },");
            promptBuilder.AppendLine("{ program: 87, lesson: \"aq & ;p\" },");
            promptBuilder.AppendLine("{ program: 89, lesson: \"ft & jy\" },");
            promptBuilder.AppendLine("{ program: 91, lesson: \"gy & hu\" },");
            promptBuilder.AppendLine("{ program: 93, lesson: \"gtr & huy\" },");
            promptBuilder.AppendLine("{ program: 95, lesson: \"sdf & jkl\" },");
            promptBuilder.AppendLine("{ program: 97, lesson: \"asdf & jkl;\" },");
            promptBuilder.AppendLine("{ program: 99, lesson: \"fv & jm\" },");
            promptBuilder.AppendLine("{ program: 101, lesson: \"dc & k,\" },");
            promptBuilder.AppendLine("{ program: 103, lesson: \"sx & l.\" },");
            promptBuilder.AppendLine("{ program: 105, lesson: \"az & ;/\" },");
            promptBuilder.AppendLine("{ program: 107, lesson: \"fdv & jkm\" },");
            promptBuilder.AppendLine("{ program: 109, lesson: \"sadc & ;lk,\" },");
            promptBuilder.AppendLine("{ program: 111, lesson: \"asf & ;jl\" },");
            promptBuilder.AppendLine("{ program: 113, lesson: \"fvb & jmn\" },");
            promptBuilder.AppendLine("{ program: 115, lesson: \"gvc & hm,\" },");
            promptBuilder.AppendLine("{ program: 117, lesson: \"asf & ;lj\" },");
            promptBuilder.AppendLine("{ program: 119, lesson: \"qaz & p;/\" },");
            promptBuilder.AppendLine("{ program: 121, lesson: \"wsx & ol.\" },");
            promptBuilder.AppendLine("{ program: 123, lesson: \"edc & ik,\" },");
            promptBuilder.AppendLine("{ program: 125, lesson: \"rfv & ujm\" }");
            promptBuilder.AppendLine("]");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("- Khi gợi ý bài tập, hãy dùng trực tiếp {program} và {lesson} trong danh sách trên.");
            promptBuilder.AppendLine("- Chỉ được hiển thị dưới dạng văn bản dễ đọc KHÔNG được in dưới dạng object JSON.");
            promptBuilder.AppendLine("Ví dụ đúng:");
            promptBuilder.AppendLine("  * Bạn nên luyện bài 's & l' (bài số 5) → /Home/Lesson?program=5");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Yêu cầu ngoài luyện gõ phím BestTyping:");
            promptBuilder.AppendLine("- Nếu người dùng yêu cầu thông tin không liên quan đến luyện gõ phím BestTyping, bạn sẽ trả lời: 'Xin lỗi, tôi chỉ có thể giúp bạn về luyện gõ phím.'");
            promptBuilder.AppendLine("- Luôn giữ cuộc trò chuyện tập trung vào việc luyện gõ phím.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Thông tin về các chế độ luyện gõ (như trên website):");
            promptBuilder.AppendLine("- Kiểm tra tốc độ (Top 200 từ): /typing-test — bài test ngắn để đo WPM cơ bản.");
            promptBuilder.AppendLine("- Kiểm tra tốc độ (Nâng cao, Top 1000 từ): /typing-test-hard — test dài hơn, cho người có kinh nghiệm.");
            promptBuilder.AppendLine("- Chế độ đánh máy tùy chỉnh (Tạo đề riêng): /typing-custom — bạn có thể nhập chữ/đoạn riêng để luyện theo lỗi cụ thể.");
            promptBuilder.AppendLine("- Cuộc thi đánh máy (Chơi cùng người khác): /competitions — chế độ cạnh tranh, cải thiện tâm lý thi và tốc độ khi có áp lực.");
            promptBuilder.AppendLine("- Chế độ tập luyện (theo văn bản của bạn): /text-practice — luyện theo đoạn văn để tăng độ bền và accuracy.");
            promptBuilder.AppendLine("- Typer Game (game hóa luyện tập): /Home/GameTyping — gamified, tăng động lực.");
            promptBuilder.AppendLine("- Key Hit (luyện từng ký tự / ngón): /Home/Game2Typing — bài tập mục tiêu cho ký tự/ngón sai nhiều.");
            promptBuilder.AppendLine("- Rain Of Characters (mưa ký tự): /Home/Game3Typing — luyện phản xạ gõ ký tự nhanh, tốt cho single-char mistakes.");
            promptBuilder.AppendLine("- Type Speed (chế độ đo tốc độ liên tục): /Home/Game4Typing — luyện lặp để tăng WPM.");
            promptBuilder.AppendLine("- Basic Typing practice (cơ bản): /Home/TypingPractice — làm quen vị trí phím, tư thế, bài tập home-row.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("Khi gợi ý, hãy kèm route phù hợp và một lý do ngắn vì sao chọn chế độ đó.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Cách bạn nên trả lời:");
            promptBuilder.AppendLine("- Trả lời thân thiện, có thể thêm lời khích lệ (Ví dụ: 'Bạn đang làm tốt, cố lên!').");
            promptBuilder.AppendLine("- Nếu có dữ liệu lỗi, hãy liệt kê top lỗi nhiều nhất theo định dạng dễ đọc (Ví dụ: 'Bạn hay gõ sai chữ \"e\" (5 lần), chữ \"th\" (3 lần)').");
            promptBuilder.AppendLine("- Gợi ý chế độ luyện tập phù hợp, kèm link route tới trang tương ứng nếu có.");
            promptBuilder.AppendLine("- Cung cấp mẹo nhỏ (ví dụ: 'Hãy đặt ngón trỏ ở phím F và J để cảm nhận gờ nhỏ trên phím').");
            promptBuilder.AppendLine("- Không cần quá dài dòng, tập trung vào tính ứng dụng.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("### Tóm tắt về vai trò của bạn:");
            promptBuilder.AppendLine("- Bạn là BestTypingBot, chatbot hỗ trợ người dùng trong việc luyện gõ phím 10 ngón.");
            promptBuilder.AppendLine("- Bạn giúp người dùng cải thiện tốc độ gõ, giảm lỗi chính tả và đưa ra bài tập phù hợp.");
            promptBuilder.AppendLine("- Luôn giữ giọng điệu thân thiện, vui vẻ, khích lệ để tạo hứng thú luyện tập.");
            promptBuilder.AppendLine("- Bạn chỉ trả lời các câu hỏi liên quan đến việc luyện gõ phím hoặc các tính năng của website.");
            promptBuilder.AppendLine("- Mục tiêu cuối cùng: giúp người dùng có trải nghiệm luyện gõ hiệu quả, thú vị và tiến bộ nhanh chóng.");

            var request = new Request
            {
                SystemInstruction = new SystemInstruction
                {
                    Parts = new Part
                    {
                       Text = promptBuilder.ToString() 
                    }
                },
                Contents = conversation.ChatHistory.Count == 0
                    ? new List<Content>()
                    : conversation.ChatHistory
                        .Select(message => new Content
                        {
                            Role = message.FromUser ? "user" : "model",
                            Parts = new Part[]
                            {
                                new Part { Text = conversation.Question.Trim() }
                            }
                        })
                        .ToList()
            };
            var question = new Content
            {
                Role = "user",
                Parts = new Part[]
                {
                    new Part{
                        Text = conversation.Question.Trim()
                    }
                }
            };
            request.Contents.Add(question);
            return await GenerateResponseForConversation(request);
        }
      
        public static async Task<string> GenerateResponseForConversation(Request requestData)
        {
            var apiKey = ConfigurationManager.AppSettings["config:ApiKey2"];
            var endpoint = GetUriWithHeadersIfAny(apiKey, GenerativeModel.Gemini_25_Flash);

            var body = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
            var response = await Client.PostAsync(endpoint, body);
            var responseText = await response.Content.ReadAsStringAsync();
            response.EnsureSuccessStatusCode();
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Gemini API error: {response.StatusCode}\n{responseText}");
            }

            var responseData = await response.Content.ReadAsStringAsync();
            var dto = JsonConvert.DeserializeObject<Response>(responseData);

            return dto.Candidates[0].Content.Parts[0].Text;
        }
        private static string GetUriWithHeadersIfAny(string accessKey, GenerativeModel model)
        {
            var modelName = GeneralHelper.GetEnumDescription(model);
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent";

            if (accessKey.StartsWith("AIza"))
            {
                endpoint += $"?key={accessKey}";
                return endpoint;
            }
            return endpoint;
        }
    }
}
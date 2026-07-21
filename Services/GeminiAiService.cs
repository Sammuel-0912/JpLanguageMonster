using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JpLanguageMonster.Services
{
  public class GeminiAiService : IAiAssistantService
  {
    private readonly HttpClient _httpClient;

    // 🔒 金鑰改由 .env 檔透過環境變數注入，不再寫死在原始碼中 (見 EnvLoader / App.OnStartup)
    private static readonly string ApiKey =
      Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;

    public GeminiAiService()
    {
      _httpClient = new HttpClient();
    }
    public async Task<string> ExplainGrammarAsync(string wrongSentence, string correctSentence, string userNote)
    {
      if(string.IsNullOrWhiteSpace(ApiKey) || ApiKey == "YOUR_GEMINI_API_KEY_HERE")
      {
        return "⚠️ 找不到 Gemini API Key！請在專案根目錄的 .env 檔中設定 GEMINI_API_KEY。";
      }

      // 🎯 AI Studio 的 Gemini API Key 一律是「AIza」開頭，若不是代表拿錯憑證了
      if(!ApiKey.StartsWith("AIza"))
      {
        return "⚠️ 目前的 API Key 格式不正確。\n請到 Google AI Studio (aistudio.google.com/app/apikey) 建立「AIza」開頭的 Gemini API Key，\n而不是使用 OAuth 權杖或其他雲端憑證。";
      }

      string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={ApiKey}";

      // 🎯 設計給日語助教的專屬 System Prompt（提示詞工程）
      string prompt = $@"
      你是一位親切且專業的日語教學專家（AI日語助教）。
請針對以下學習者的錯題進行簡短、精準的中文解析：

- 學習者原本寫的/不自然句子：{wrongSentence}
- 正確道地的日語：{correctSentence}
- 學習者原有的筆記：{userNote}

請用 150 字以內的繁體中文回答：
1. 為什麼原本的寫法不自然或有錯？（指出盲點，例如動詞變化、使役被動差異或職場禮貌度）
2. 提供一個日常對話中使用『{correctSentence}』的短例句。
答案請簡潔清晰，適合手機/桌面軟體閱讀。
";
      var requestBody = new 
      {
        contents = new[]
        {
          new
          {
            parts = new[]
            {
              new {text = prompt}
            }
          }
        }
      };
      string jsonJson = JsonSerializer.Serialize(requestBody);
      var content = new StringContent(jsonJson, Encoding.UTF8, "application/json");

      try
      {
        HttpResponseMessage response = await _httpClient.PostAsync(url, content);

        string responseJson = await response.Content.ReadAsStringAsync();

        // 🎯 若 HTTP 失敗，直接把 Google 回傳的錯誤內容秀出來 (含狀態碼與原因)
        if (!response.IsSuccessStatusCode)
        {
          return $"❌ API 連線失敗 (HTTP {(int)response.StatusCode} {response.StatusCode})：\n{responseJson}";
        }

        using var doc = JsonDocument.Parse(responseJson);
        string aiReply = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "無法取得 AI 解析內容。";
        
        return aiReply.Trim();
      }
      catch (Exception ex)
      {
        
        return $"❌ AI 助教連線失敗：{ex.Message}";
      }
    }
  }
}
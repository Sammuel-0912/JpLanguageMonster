using System.Threading.Tasks;

namespace JpLanguageMonster.Services
{
  public interface IAiAssistantService
  {
    // 傳入錯句與使用者答案，讓 AI 給予專業文法解析
    Task<string>ExplainGrammarAsync(string wrongSentence, string correctSentence, string userNote);
  }
}
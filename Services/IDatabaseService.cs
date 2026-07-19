using System.Collections.Generic;
using JpLanguageMonster.Models;

namespace JpLanguageMonster.Services
{
    public interface IDatabaseService
    {
        void InitializeDatabase();
        void SaveNote(JpNote note);
        List<JpNote> GetAllNotes();

        // 🎯 新增 Dashboard 相關介面
        void SaveChallengeLog(ChallengeLog log);
        List<MonsterColumnData> GetTopWrongNotes(int limit);
        Dictionary<string, double> GetLast7DaysAccuracy();

        // 🎯 【本次追加】常用單字與慣用語的資料庫操作
        void SaveWord(JpWord word); // 儲存單字
        List<JpWord> GetAllWords();  // 撈出所有單字
        List<JpWord> GetWordsByType(bool IsIdiom); // 分類撈取 (單字 vs 慣用語)
    }
}
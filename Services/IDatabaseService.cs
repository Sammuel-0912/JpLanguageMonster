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
    }
}
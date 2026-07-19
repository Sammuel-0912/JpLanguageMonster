using System;

namespace JpLanguageMonster.Models
{
    public class JpNote
    {
        public int Id {get; set;}
        public string WrongSentence {get; set;} = string.Empty; // 老師糾正前的錯誤句子
        public string CorrectSentence { get; set; } = string.Empty; // 修正後的正確日語
        public string NoteText { get; set; } = string.Empty;       // 語法說明的筆記內容
        public DateTime CreatedAt { get; set; } = DateTime.Now;     // 記錄時間
    }
}
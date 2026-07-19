using System;

namespace JpLanguageMonster.Models
{
  public class ChallengeLog
  {
    public int Id {get; set;}
    public int NoteId {get; set;} // 關聯到 JpNote 的 Id
    public bool IsCorrect {get; set;} // 答對或答錯
    public DateTime AnsweredAt {get; set; } = DateTime.Now;
  }
}
using System;

namespace JpLanguageMonster.Models
{
    public class JpWord
    {
      public int Id {get; set; }
      public string Word {get; set; } = string.Empty; // 漢字或慣用語 (如: 棚に上げる)
      public string Reading {get; set; } = string.Empty; // 假名讀音 (如: たなにあげる)
      public string Meaning {get; set; } = string.Empty; // 中文意思
      public bool IsIdiom {get; set; } // 是否為慣用語 (true = 慣用語, false = 一般常用單字)
      public DateTime CreatedAt {get; set; } = DateTime.Now; // 建立時間

      // 供 DataGrid 直接綁定顯示的類型文字 (避免在欄位上使用 Converter 造成資源查找失敗)
      public string TypeLabel => IsIdiom ? "🎴慣用語" : "📝單字";


    }
}
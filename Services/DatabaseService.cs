using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using JpLanguageMonster.Models;

namespace JpLanguageMonster.Services
{
    public class DatabaseService : IDatabaseService
    {
        // 定義 SQLite 連線字串，資料庫檔案會叫 jp_monster.db
        private const string ConnectionString = "Data Source=jp_monster.db";

        // 1. 在原本的 InitializeDatabase() 方法中，補上建立新資料表的 SQL
        public void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                // 如果資料表不存在，就自動建立它
                var createTableSql = @"
                    CREATE TABLE IF NOT EXISTS JpNotes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        WrongSentence TEXT NOT NULL,
                        CorrectSentence TEXT NOT NULL,
                        NoteText TEXT,
                        CreatedAt TEXT NOT NULL
                    );";
                
                // 🎯 新增的 ChallengeLogs 資料表
                var createLogsTable = @"
                    CREATE TABLE IF NOT EXISTS ChallengeLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        NoteId INTEGER NOT NULL,
                        IsCorrect INTEGER NOT NULL, -- SQLite 沒有布林值，0代表偽，1代表真
                        AnsweredAt TEXT NOT NULL
                    );";

                // 🎯 3. 【新加的】JpWords 單字與慣用語資料表
                var createWordsTable = @"
                    CREATE TABLE IF NOT EXISTS JpWords (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Word TEXT NOT NULL,
                        Reading TEXT NOT NULL,
                        Meaning TEXT NOT NULL,
                        IsIdiom INTEGER NOT NULL, -- 0 = 單字, 1 = 慣用語
                        CreatedAt TEXT NOT NULL
                    );";
                

                using (var command = new SqliteCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = new SqliteCommand(createLogsTable, connection))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = new SqliteCommand(createWordsTable, connection))
                {
                    command.ExecuteNonQuery();
                }
                
            }
        }

            // 2. 實作儲存答題歷史
            public void SaveChallengeLog(ChallengeLog log)
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var sql = "INSERT INTO ChallengeLogs (NoteId, IsCorrect, AnsweredAt) VALUES ($noteId, $isCorrect, $date);";
                    using (var command = new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("$noteId", log.NoteId);
                        command.Parameters.AddWithValue("$isCorrect", log.IsCorrect ? 1 : 0);
                        command.Parameters.AddWithValue("$date", log.AnsweredAt.ToString("yyyy-MM-dd HH:mm:ss"));
                        command.ExecuteNonQuery();
                    } 
                }
            }
            // 3. 🎯 複雜 SQL 練習 1：撈出答錯次數最高的前 3 名 (INNER JOIN + GROUP BY + ORDER BY)
            public List<MonsterColumnData> GetTopWrongNotes(int limit)
            {
                var list = new List<MonsterColumnData>();
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var sql = @"
                    SELECT n.WrongSentence, COUNT(l.Id) as ErrorCount
                    FROM ChallengeLogs l
                    INNER JOIN jpNotes n ON l.NoteId = n.Id
                    WHERE l.IsCorrect = 0
                    GROUP BY l.NoteId
                    ORDER BY ErrorCount DESC
                    LIMIT $limit;";

                    using (var command = new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("$limit",limit);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new MonsterColumnData
                                {
                                    WrongSentence = reader.GetString(0),
                                    ErrorCount = reader.GetInt32(1)
                                });
                            }
                        }
                    }            
                }
                return list;
            }  
        // 4. 🎯 複雜 SQL 練習 2：計算最近 7 天每天的答對率 (時間字串擷取 + 條件聚合)
        public Dictionary<string, double> GetLast7DaysAccuracy()
        {
            var result = new Dictionary<string, double>();
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                // 這裡利用 SQLite 的 date() 函數，將日期字串化，並統計每天 (答對數 / 總數) * 100
                var sql = @"
                    SELECT date(AnsweredAt) as ReplyDate,
                           SUM(CASE WHEN IsCorrect = 1 THEN 1.0 ELSE 0.0 END) / COUNT(Id) * 100 as Accuracy
                    FROM ChallengeLogs
                    WHERE AnsweredAt >= date('now', '-7 days')
                    GROUP BY ReplyDate
                    ORDER BY ReplyDate ASC;";
                using (var command = new SqliteCommand(sql,connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(reader.GetString(0), reader.GetDouble(1));
                    }
                }
            }
            return result;
        }

        // 儲存一筆筆記到資料庫
        public void SaveNote(JpNote note)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var insertSql = @"
                    INSERT INTO JpNotes (WrongSentence, CorrectSentence, NoteText, CreatedAt)
                    VALUES ($wrong, $correct, $note, $date);";
                
                using (var command = new SqliteCommand(insertSql, connection))
                {
                    command.Parameters.AddWithValue("$wrong", note.WrongSentence);
                    command.Parameters.AddWithValue("$correct", note.CorrectSentence);
                    command.Parameters.AddWithValue("$note", note.NoteText);
                    command.Parameters.AddWithValue("$date", note.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                    
                    command.ExecuteNonQuery();
                }
            }
        }
        // 從資料庫撈出所有的筆記
        public List<JpNote> GetAllNotes()
        {
            var notes = new List<JpNote>();

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var selectSql = "SELECT Id, WrongSentence, CorrectSentence, NoteText, CreatedAt FROM JpNotes ORDER BY Id DESC;";
                using (var command = new SqliteCommand(selectSql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        notes.Add(new JpNote
                        {
                            Id = reader.GetInt32(0),
                            WrongSentence = reader.GetString(1),
                            CorrectSentence = reader.GetString(2),
                            NoteText = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            CreatedAt = DateTime.Parse(reader.GetString(4))
                        });
                    }
                }
            }
            return notes;
        }
        public void SaveWord(JpWord word)
        {
          using (var connection = new SqliteConnection(ConnectionString))
          {
            connection.Open();
            var sql = @"
                    INSERT INTO JpWords (Word, Reading, Meaning, IsIdiom, CreatedAt)
                    VALUES ($word, $reading, $meaning, $isIdiom, $date);";
            
            using (var command = new SqliteCommand(sql, connection))
            {
              command.Parameters.AddWithValue("$word", word.Word);
              command.Parameters.AddWithValue("$reading", word.Reading);
              command.Parameters.AddWithValue("$meaning", word.Meaning);
              command.Parameters.AddWithValue("$isIdiom", word.IsIdiom ? 1 : 0 );
              command.Parameters.AddWithValue("$date", word.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));

              command.ExecuteNonQuery();
            }
          }
        }
        // 🎯 實作：撈出所有單字筆記 (由新到舊)
        public List<JpWord> GetAllWords()
        {
          var words = new List<JpWord>();
          using (var connection = new SqliteConnection(ConnectionString))
          {
            connection.Open();
            var sql = "SELECT Id, Word, Reading, Meaning, IsIdiom, CreatedAt FROM JpWords ORDER BY Id DESC;";

            using (var command = new SqliteCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
              while (reader.Read())
              {
                words.Add(new JpWord
                {
                  Id = reader.GetInt32(0),
                  Word = reader.GetString(1),
                  Reading = reader.GetString(2),
                  Meaning = reader.GetString(3),
                  IsIdiom = reader.GetInt32(4) == 1,
                  CreatedAt = DateTime.Parse(reader.GetString(5))
                });
              }
            }
          }
          return words;
        }
        // 🎯 實作：按類型分流撈取 (供未來篩選「只複習慣用語」或「只複習常用漢字」使用)
        public List<JpWord> GetWordsByType(bool isIdiom)
        {
          var words = new List<JpWord>();
          using (var connection = new SqliteConnection(ConnectionString))
          {
            connection.Open();
            var sql = "SELECT Id, Word, Reading, Meaning, IsIdiom, CreatedAt FROM JpWords WHERE IsIdiom = $isIdiom ORDER BY Id DESC;";

            using (var command = new SqliteCommand(sql, connection))
            {
              command.Parameters.AddWithValue("$isIdiom", isIdiom ? 1 : 0);
              using (var reader = command.ExecuteReader())
              {
                while (reader.Read())
                {
                  words.Add(new JpWord
                  {
                    Id = reader.GetInt32(0),
                    Word = reader.GetString(1),
                    Reading = reader.GetString(2),
                    Meaning = reader.GetString(3),
                    IsIdiom = reader.GetInt32(4) == 1,
                    CreatedAt = DateTime.Parse(reader.GetString(5))
                  });
                }
              }
            }
          }
          return words;
        }
    }
}
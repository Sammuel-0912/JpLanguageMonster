using System;
using System.IO;

namespace JpLanguageMonster.Services
{
  /// <summary>
  /// 極簡 .env 讀取器：從程式執行目錄往上層資料夾尋找 .env 檔，
  /// 逐行解析 KEY=VALUE 並灌進「處理程序層級」的環境變數，
  /// 之後即可用 Environment.GetEnvironmentVariable 取用，金鑰不再寫死在程式碼中。
  /// </summary>
  public static class EnvLoader
  {
    public static void Load(string fileName = ".env")
    {
      var filePath = FindEnvFile(fileName);
      if (filePath == null) return; // 找不到就安靜略過，交由呼叫端自行防呆

      foreach (var rawLine in File.ReadAllLines(filePath))
      {
        var line = rawLine.Trim();

        // 跳過空行與註解 (# 開頭)
        if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

        var separatorIndex = line.IndexOf('=');
        if (separatorIndex <= 0) continue;

        var key = line.Substring(0, separatorIndex).Trim();
        var value = line.Substring(separatorIndex + 1).Trim();

        // 去除數值前後可能包覆的引號
        if (value.Length >= 2 &&
            ((value.StartsWith("\"") && value.EndsWith("\"")) ||
             (value.StartsWith("'") && value.EndsWith("'"))))
        {
          value = value.Substring(1, value.Length - 2);
        }

        Environment.SetEnvironmentVariable(key, value);
      }
    }

    /// <summary>
    /// 從執行目錄 (bin/Debug/...) 往上層逐層尋找 .env，
    /// 這樣不論是直接執行 exe 或用 dotnet run 從專案根目錄啟動都能找到。
    /// </summary>
    private static string? FindEnvFile(string fileName)
    {
      var dir = new DirectoryInfo(AppContext.BaseDirectory);
      while (dir != null)
      {
        var candidate = Path.Combine(dir.FullName, fileName);
        if (File.Exists(candidate)) return candidate;
        dir = dir.Parent;
      }
      return null;
    }
  }
}

using System.IO; // 🎯 確保有引入檔案讀寫
using System.Text;
using Microsoft.Win32; // 🎯 確保有引入 Windows 檔案視窗
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JpLanguageMonster.Models;
using JpLanguageMonster.Services;

namespace JpLanguageMonster.ViewModels
{
  public partial class WordManagerViewModel : ObservableObject
  {
    private readonly IDatabaseService _databaseService;
    private readonly INavigationService _navigation;

    // 1. 表單輸入欄位
    [ObservableProperty]
    private string _wordText = string.Empty;

    [ObservableProperty]
    private string _readingText = string.Empty;

    [ObservableProperty]
    private string _meaningText = string.Empty;

    [ObservableProperty]
    private bool _isIdiom = false; // 預設為一般單字

    // 🎯 【全新實作】一鍵匯入 CSV 按鈕命令
    [RelayCommand]
    private void ImportFromCsv()
    {
      // 1. 初始化 Windows 原生選取檔案視窗
      var openFileDialog = new OpenFileDialog
      {
        Filter = "CSV 檔案 (*.csv)|*.csv|所有檔案 (*.*)|*.*",
        Title = "請選擇您的日文單字精華 CSV 檔案"
      };

      // 2. 當使用者選好檔案並按下「開啟」時
      if(openFileDialog.ShowDialog() == true)
      {
        try
        {
          string filePath = openFileDialog.FileName;
          int importCount = 0;

          // 3. 使用 StreamReader 讀取檔案 (指定 UTF-8 避免中日文亂碼)
          using(var reader = new StreamReader(filePath, Encoding.UTF8))
          {
            bool isHeader = true;

            while (!reader.EndOfStream)
            {
              var line = reader.ReadLine();
              if(string.IsNullOrWhiteSpace(line)) continue;

              // 4. 跳過第一行標題列 (日文,平假名,中文意思)
              if(isHeader)
              {
                isHeader = false;
                continue;
              }
              // 5. 依據逗號切割欄位
              var parts = line.Split(',');
              if(parts.Length >= 3)
              {
                string word = parts[0].Trim();
                string reading = parts[1].Trim();
                string meaning = parts[2].Trim();

                // 防禦：如果最核心的日文與中文是空的，就略過這行
                if (string.IsNullOrEmpty(word) || string.IsNullOrEmpty(meaning))
                  continue;
                
                // 6. 智能分類：如果中文包含「比喻」、「諺語」、「俗語」或字數大於5個字，自動判定為慣用語
                bool autoIsIdiom = word.Length >= 5 || meaning.Contains("比喻") || meaning.Contains("諺語");

                // 如果 CSV 裡面平假名漏填，防禦性地先用漢字頂替
                if(string.IsNullOrEmpty(reading)) reading = word;

                var newWord = new JpWord
                {
                  Word = word,
                  Reading = reading,
                  Meaning = meaning,
                  IsIdiom = autoIsIdiom
                };

                // 7. 塞進 SQLite 資料庫
                _databaseService.SaveWord(newWord);
                importCount++;

              }
            }
          }
          // 8. 匯入完成後，重載右側 DataGrid 報表，讓資料刷出來
          LoadWords();
          // 彈出成功品管報告提示
          System.Windows.MessageBox.Show($"🎉 職人匯入成功！\n共將 {importCount} 筆單字細節安全灌入資料庫。", "系統通知", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
          System.Windows.MessageBox.Show($"❌ 匯入失敗，檔案可能被 Excel 開啟中或編碼有誤：\n{ex.Message}", "錯誤報告", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
      }
    }

    // 2. UI DataGrid 綁定的動態集合
    public ObservableCollection<JpWord> Words { get; } = new();

    public WordManagerViewModel(IDatabaseService databaseService, INavigationService navigation)
    {
      _databaseService = databaseService;
      _navigation = navigation;

      LoadWords();
    }
    // 從 SQLite 撈出所有歷史單字
    private void LoadWords()
    {
      Words.Clear();
      var dbWords = _databaseService.GetAllWords();
      foreach (var w in dbWords)
      {
        Words.Add(w);
      }
    }
    // 儲存單字命令
    [RelayCommand]
    private void SaveWord()
    {
      if (string.IsNullOrWhiteSpace(WordText) || string.IsNullOrWhiteSpace(ReadingText) || string.IsNullOrWhiteSpace(MeaningText))
        return;
      
      var newWord = new JpWord
      {
        Word = WordText.Trim(),
        Reading = ReadingText.Trim(),
        Meaning = MeaningText.Trim(),
        IsIdiom = IsIdiom
      };
      _databaseService.SaveWord(newWord);
      LoadWords(); // 刷新列表

      // 清空輸入框
      WordText = string.Empty;
      ReadingText = string.Empty;
      MeaningText = string.Empty;
      IsIdiom = false;
    }

    [RelayCommand]
    private void GoToHome() => _navigation.NavigateTo<HomeViewModel>();
  }
}
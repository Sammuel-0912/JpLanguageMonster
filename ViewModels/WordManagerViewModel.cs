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
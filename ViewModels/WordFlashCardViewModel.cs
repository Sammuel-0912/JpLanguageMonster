using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JpLanguageMonster.Models;
using JpLanguageMonster.Services;

namespace JpLanguageMonster.ViewModels
{
    public partial class WordFlashCardViewModel : ObservableObject
    {
      private readonly IDatabaseService _databaseService;
      private readonly INavigationService _navigation;
      private readonly ITtsService _ttsService;

      private List<JpWord> _allWords = new();
      private int _currentIndex = 0;

      // 1. UI 顯示用的變數
      [ObservableProperty]
      private string _meaningHint = "目前沒有單字庫喔，請先去管理頁面新增或載入！";

      [ObservableProperty]
      private string _jpWordText = string.Empty;

      [ObservableProperty]
      private string _readingText = string.Empty;

      [ObservableProperty]
      private string _typeLabel = string.Empty;

      // 2. 控制遮蔽與翻牌的狀態
      [ObservableProperty]
      private bool _isFlipButtonVisible = true;

      [ObservableProperty]
      private bool _isAnswerVisible = false;

      public WordFlashCardViewModel(IDatabaseService databaseService, INavigationService navigation, ITtsService ttsService)
      {
        _databaseService = databaseService;
        _navigation = navigation;
        _ttsService = ttsService;

        LoadWordCards();
      }
      private void LoadWordCards()
      {
        _allWords = _databaseService.GetAllWords();
        if (_allWords.Count > 0)
        {
          _currentIndex = 0;
          DisplayCurrentCard();
        }
      }
      private void DisplayCurrentCard()
      {
        var card = _allWords[_currentIndex];
        MeaningHint = card.Meaning;
        JpWordText = card.Word;
        ReadingText = card.Reading;
        TypeLabel = card.TypeLabel; // 自動帶出 🎴 慣用句 或 📝 常用字

        // 重設翻牌狀態
        IsFlipButtonVisible = true;
        IsAnswerVisible = false;
      }

      // 🎯 翻牌命令：秀出日文，並自動播放日語標準語音
      [RelayCommand]
      private void FlipCard()
      {
        IsFlipButtonVisible = false;
        IsAnswerVisible = true;

        // 翻牌那一刻，聲音立刻放出來！
        if(!string.IsNullOrEmpty(JpWordText))
        {
          _ttsService.SpeakJapanese(JpWordText);
        }
      }
      // 下一張單字卡
      [RelayCommand]
      private void NextCard()
      {
        if (_allWords.Count == 0) return;
        _currentIndex = (_currentIndex + 1) % _allWords.Count;
        DisplayCurrentCard();
      }
      // 單獨播放聲音命令
      [RelayCommand]
      private void PlayAudio()
      {
        if (!string.IsNullOrEmpty(JpWordText))
        {
          _ttsService.SpeakJapanese(JpWordText);
        }
      }

      [RelayCommand]
      private void GoToHome() => _navigation.NavigateTo<HomeViewModel>();
    }
}
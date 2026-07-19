using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JpLanguageMonster.Models;
using JpLanguageMonster.Services;

namespace JpLanguageMonster.ViewModels
{
    public partial class FlashCardViewModel : ObservableObject
    {
        private readonly IDatabaseService _databaseService;
        private readonly INavigationService _navigation;
        private readonly ITtsService _ttsService;

        private List<JpNote> _allNotes = new();
        private int _currentIndex = 0;

        // 1. 畫面上顯示的欄位
        [ObservableProperty]
        private string _wrongSentence = "目前沒有筆記喔，請先去管理頁面新增！";

        [ObservableProperty]
        private string _correctSentence = string.Empty;

        [ObservableProperty]
        private string _noteText = string.Empty;

        // 2. 控制答案是否看得到的狀態
        [ObservableProperty]
        private bool _isAnswerVisible = false;

        // 1. 控制「點擊翻牌」按鈕是否看得到 (預設看不到答案 = 看得到翻牌按鈕)
        [ObservableProperty]
        private bool _isFlipButtonVisible = true;

        public FlashCardViewModel(IDatabaseService databaseService,INavigationService navigation, ITtsService ttsService)
        {
            _databaseService = databaseService;
            _navigation = navigation;
            _ttsService = ttsService;

            LoadFlashCards();
        }
        private void LoadFlashCards()
        {
            _allNotes = _databaseService.GetAllNotes();
            if (_allNotes.Count > 0)
            {
                _currentIndex = 0;
                DisplayCurrentCard();
            }
        }
        private void DisplayCurrentCard()
        {
            var card = _allNotes[_currentIndex];
            WrongSentence = card.WrongSentence;
            CorrectSentence = card.CorrectSentence;
            NoteText = card.NoteText;
            
            // 🎯 換卡片時，重設狀態：看得到翻牌鈕，看不到答案
            IsFlipButtonVisible = true;
            IsAnswerVisible = false;
        }
        
        // 命令：翻牌顯示答案
        [RelayCommand]
        private void FlipCard()
        {
            IsFlipButtonVisible = false; // 隱藏翻牌按鈕
            IsAnswerVisible = true;     // 顯示答案與發音鈕
        }

        // 命令：下一張卡片
        [RelayCommand]
        private void NextCard()
        {
            if (_allNotes.Count() == 0) return;
            _currentIndex = (_currentIndex + 1) % _allNotes.Count;
            DisplayCurrentCard();
        }
        // 命令：播放日語語音 (TTS)
        [RelayCommand]
        private void PlayAudio()
        {
            if(!string.IsNullOrEmpty(CorrectSentence))
            {
                _ttsService.SpeakJapanese(CorrectSentence);
            }
        }
        [RelayCommand]
        private void GoToHome() => _navigation.NavigateTo<HomeViewModel>();
    }
}

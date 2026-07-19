using System;
using System.Collections.Generic;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JpLanguageMonster.Models;
using JpLanguageMonster.Services;

namespace JpLanguageMonster.ViewModels
{
    public partial class SpeedChallengeViewModel : ObservableObject
    {
        private readonly IDatabaseService _databaseService;
        private readonly INavigationService _navigation;
        private readonly ITtsService _ttsService;

        private List<JpNote> _allNotes = new();
        private JpNote? _currentCard;
        private DispatcherTimer _timer;

        // 1. 畫面上顯示的變數
        [ObservableProperty]
        private string _wrongSentenceHint = "請去筆記頁面多加點筆記來挑戰喔！";
        
        [ObservableProperty]
        private string _userAnswer = string.Empty;

        [ObservableProperty]
        private int _secondsLeft = 10;

        [ObservableProperty]
        private string _resultMessage = "準備好了嗎？";

        [ObservableProperty]
        private bool _isGameActive = false; // 控制輸入框與按鈕是否可用

        public SpeedChallengeViewModel(IDatabaseService databaseService, INavigationService navigation, ITtsService ttsService)
        {
            _databaseService = databaseService;
            _navigation = navigation;
            _ttsService = ttsService;

            // 初始化每秒跳一次的計時器
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;

            LoadChallenge();
        }
        private void LoadChallenge()
        {
            _allNotes = _databaseService.GetAllNotes();
            StartNextQuestion();
        }
        private void StartNextQuestion()
        {
            if (_allNotes.Count == 0) return;

            // 隨機抽一題
            var random = new Random();
            _currentCard = _allNotes[random.Next(_allNotes.Count)];

            WrongSentenceHint = _currentCard.WrongSentence;
            UserAnswer = string.Empty;
            SecondsLeft = 10;
            ResultMessage = "思考中...請拼湊正確句子！";
            IsGameActive = true;

            // 啟動計時器
            _timer.Start();
        }
        // 計時器每秒鐘要做的事
        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (SecondsLeft > 1)
            {
                SecondsLeft--;
            }
            else 
            {
                SecondsLeft = 0;
                _timer.Stop();
                EndChallenge(isTimeout: true);
            }
        }
        // 送出答案命令
        [RelayCommand]
        private void SubmitAnswer()
        {
            if(!IsGameActive) return;
            _timer.Stop();
            EndChallenge(isTimeout: false);
        }
        // 結算這一題
        private void EndChallenge(bool isTimeout)
        {
            IsGameActive = false;
            if(_currentCard == null) return;

            // 自動語音朗讀正確答案 (極致加分！)
            _ttsService.SpeakJapanese(_currentCard.CorrectSentence);

            // 🎯 【新加的】建立歷史紀錄物件
            var log = new ChallengeLog
            {
                NoteId = _currentCard.Id,
                AnsweredAt = DateTime.Now
            };

            if(isTimeout)
            {
                ResultMessage = $"❌ 時間到！\n正確答案是：\n【{_currentCard.CorrectSentence}】";
                log.IsCorrect = false; // 逾時算錯
                _databaseService.SaveChallengeLog(log); // 寫入資料庫
                return;
            }

            // 比對答案 (去除前後空格)
            if (UserAnswer.Trim() == _currentCard.CorrectSentence.Trim())
            {
                ResultMessage = $"🎉 太神啦！完全正確！\n【{_currentCard.CorrectSentence}】";
                log.IsCorrect = true;
            }
            else
            {
                ResultMessage = $"😢 差了一點點！\n正確答案是：\n【{_currentCard.CorrectSentence}】";
                log.IsCorrect = false;
            }

            // 🎯 【新加的】將答題對錯儲存至 SQLite
            _databaseService.SaveChallengeLog(log);
        }
        // 下一題命令
        [RelayCommand]
        private void NextQuestion()
        {
            StartNextQuestion();
        }
        [RelayCommand]
        private void GoToHome()
        {
            _timer.Stop(); // 離開時記得把計時器關掉
            _navigation.NavigateTo<HomeViewModel>();
        }
    }
}
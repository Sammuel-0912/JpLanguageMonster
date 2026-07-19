using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JpLanguageMonster.Models;
using JpLanguageMonster.Services;

namespace JpLanguageMonster.ViewModels
{
    public partial class LessonManagerViewModel : ObservableObject
    {
        private readonly IDatabaseService _databaseService;
        private readonly INavigationService _navigation;

        // 1. 表單輸入欄位
        [ObservableProperty]
        private string _wrongSentence = string.Empty;

        [ObservableProperty]
        private string _correctSentence = string.Empty;

        [ObservableProperty]
        private string _noteText = string.Empty;

        // 2. 筆記清單集合 (當這個集合新增東西時，UI 的 DataGrid 會自動長出新的一列)
        public ObservableCollection<JpNote> Notes {get; } = new();

        // 透過 DI 注入資料庫服務與導航服務
        public LessonManagerViewModel(IDatabaseService databaseService, INavigationService navigation)
        {
            _databaseService = databaseService;
            _navigation = navigation;

            // 啟動時自動載入歷史筆記
            LoadNotes();
        }
        // 從資料庫撈資料並塞入集合
        private void LoadNotes()
        {
            Notes.Clear();
            var dbNotes = _databaseService.GetAllNotes();
            foreach (var note in dbNotes)
            {
                Notes.Add(note);
            }
        }
        // 儲存按鈕的命令
        [RelayCommand]
        private void SaveNote()
        {
            if(string.IsNullOrWhiteSpace(WrongSentence) || string.IsNullOrWhiteSpace(CorrectSentence))
            return;

            var newNote = new JpNote
            {
                WrongSentence = WrongSentence.Trim(),
                CorrectSentence = CorrectSentence.Trim(),
                NoteText = NoteText.Trim()
            };

            // 儲存到 SQLite
            _databaseService.SaveNote(newNote);

            // 重新載入列表以更新 UI
            LoadNotes();

            // 清空輸入欄位
            WrongSentence = string.Empty;
            CorrectSentence = string.Empty;
            NoteText = string.Empty;
        }
        // 返回首頁的命令
        [RelayCommand]
        private void GoToHome()
        {
            _navigation.NavigateTo<HomeViewModel>();
        }
    }
}
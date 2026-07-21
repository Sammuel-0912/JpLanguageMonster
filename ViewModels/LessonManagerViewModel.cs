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
        private readonly IAiAssistantService _aiService;

        // 1. 表單輸入欄位
        [ObservableProperty]
        private string _wrongSentence = string.Empty;

        [ObservableProperty]
        private string _correctSentence = string.Empty;

        [ObservableProperty]
        private string _noteText = string.Empty;

        // 2. 筆記清單集合 (當這個集合新增東西時，UI 的 DataGrid 會自動長出新的一列)
        public ObservableCollection<JpNote> Notes {get; } = new();

        // 目前在 DataGrid 選中的錯題 (供 AI 診斷使用)
        [ObservableProperty]
        private JpNote? _selectedNote;

        // 透過 DI 注入資料庫服務、導航服務與 AI 助教服務
        public LessonManagerViewModel(IDatabaseService databaseService, INavigationService navigation, IAiAssistantService aiService)
        {
            _databaseService = databaseService;
            _navigation = navigation;
            _aiService = aiService;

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

        [ObservableProperty]
        private string _aiExplanation = string.Empty;

        [ObservableProperty]
        private bool _isAiLoading = false;

        [RelayCommand]
        private async Task AskAiAssistant(JpNote note)
        {
            // 如果沒有選中任何筆記，或目前選中的筆記無效，就直接返回
            var targetNote = note;
            if (targetNote == null)
            {
                AiExplanation = "⚠️ 請先在右側表格中點選一筆要診斷的錯題！";
                return;
            }
            

            IsAiLoading = true;
            AiExplanation = "🤖 AI 助教正在思考並分析文法盲點中...";

            // 呼叫 Gemini API
            AiExplanation = await _aiService.ExplainGrammarAsync(
                targetNote.WrongSentence,
                targetNote.CorrectSentence,
                targetNote.NoteText
            );
            IsAiLoading = false;
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using JpLanguageMonster.Services;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Controls;

namespace JpLanguageMonster.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly INavigationService _navigation;
        
        // 🎯 這是建構子 (Constructor)，負責接收大總管傳進來的導航服務
        public HomeViewModel(INavigationService navigation)
        {
            _navigation = navigation;
        }

        // 🎯 補上跳轉命令
        [RelayCommand]
        private void GoToLessonManager()
        {
            _navigation.NavigateTo<LessonManagerViewModel>();
        }
         
        [RelayCommand]
        private void GoToFlashCard() => _navigation.NavigateTo<FlashCardViewModel>();
        // 這裡預留三個空命令，下一章節我們做分頁時再補上跳轉邏輯

        
        [RelayCommand]
        private void GoToSpeedChallenge() => _navigation.NavigateTo<SpeedChallengeViewModel>();
        
        //跳轉到儀表板頁面
        [RelayCommand]
        private void GoToDashboard() => _navigation.NavigateTo<DashboardViewModel>();

        [RelayCommand]
        private void GoToWordManager() => _navigation.NavigateTo<WordManagerViewModel>();

        [RelayCommand]
        private void GoToWordFlashCard() => _navigation.NavigateTo<WordFlashCardViewModel>();

    }
}
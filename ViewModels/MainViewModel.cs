using CommunityToolkit.Mvvm.ComponentModel;
using JpLanguageMonster.Services;

namespace JpLanguageMonster.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private INavigationService _navigation;

        public MainViewModel(INavigationService navigation)
        {
            Navigation = navigation;
            // 預設先進入首頁大腦 (等等我們會建立 HomeViewModel)
            Navigation.NavigateTo<HomeViewModel>();
        }
    }
}
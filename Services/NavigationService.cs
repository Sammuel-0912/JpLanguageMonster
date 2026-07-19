using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace JpLanguageMonster.Services
{
    public partial class NavigationService : ObservableObject, INavigationService
    {
        [ObservableProperty]
        private ObservableObject _currentView = null!;

        private readonly Func<Type, ObservableObject> _viewModelFactory;

        public NavigationService(Func<Type, ObservableObject> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }

        public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
        {
            CurrentView = _viewModelFactory(typeof(TViewModel));
        }
    }
}
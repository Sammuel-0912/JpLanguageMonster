using System.Configuration;
using System.Data;
using System.Windows;
using System;
using Microsoft.Extensions.DependencyInjection;
using JpLanguageMonster.Services;
using JpLanguageMonster.ViewModels;
using JpLanguageMonster.Views;

namespace JpLanguageMonster;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    public static IServiceProvider ServiceProvider { get; private set; } = null!;
    
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 🔒 開機第一步：載入 .env，把 GEMINI_API_KEY 等私密設定灌進環境變數
        EnvLoader.Load();

        var services = new ServiceCollection();

        // 🎯 【新加的】1. 註冊資料庫服務為 Singleton (全域單例)
        services.AddSingleton<IDatabaseService, DatabaseService>();
        services.AddSingleton<ITtsService, TtsService>(); // 🎯 註冊語音服務
        services.AddSingleton<IAudioService, AudioService>(); // 🎯 註冊音效服務！
        // 註冊導航核心
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<Func<Type, CommunityToolkit.Mvvm.ComponentModel.ObservableObject>>(
            provider => viewModelType => (CommunityToolkit.Mvvm.ComponentModel.ObservableObject)provider.GetRequiredService(viewModelType)
            );
        // 註冊大腦與視窗
        services.AddSingleton<MainViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<LessonManagerViewModel>(); // 🎯 補上這行，登記新分頁大腦
        services.AddTransient<FlashCardViewModel>(); // 🎯 註冊閃卡大腦
        services.AddTransient<SpeedChallengeViewModel>(); // 🎯 註冊挑戰大腦！
        services.AddTransient<DashboardViewModel>(); // 🎯 登記統計大腦
        services.AddTransient<WordManagerViewModel>(); // 🎯 登記單字管理大腦
        services.AddTransient<WordFlashCardViewModel>(); // 🎯 登記單字閃卡大腦
        // 🎯 註冊 AI 助教服務
        services.AddSingleton<IAiAssistantService, GeminiAiService>();
        services.AddSingleton<MainWindow>();

        ServiceProvider = services.BuildServiceProvider();

        // 🎯 【新加的】2. 從大總管撈出資料庫服務，並立刻初始化資料庫
        var dbService = ServiceProvider.GetRequiredService<IDatabaseService>();
        dbService.InitializeDatabase();        

        // 🎯 3. 從大總管撈出音效服務，一開機就熱血播放 BGM！
        var audioService = ServiceProvider.GetRequiredService<IAudioService>();
        audioService.PlayBgm();

        var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}


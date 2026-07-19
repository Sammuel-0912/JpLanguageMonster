using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JpLanguageMonster.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using SkiaSharp;
using LiveChartsCore.SkiaSharpView.Painting;

namespace JpLanguageMonster.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly IDatabaseService _databaseService;
        private readonly INavigationService _navigation;

        // 1. 折線圖數據：趨勢圖
        // 1. 折線圖數據：趨勢圖
        public ISeries[] LineSeries { get; set; } = [];
        public Axis[] XAxesLine { get; set; } = [];

        // 2. 長條圖數據：魔王排行榜
        public ISeries[] BarSeries { get; set; } = [];
        public Axis[] XAxesBar { get; set; } = [];

        public DashboardViewModel(IDatabaseService databaseService, INavigationService navigation)
        {
            _databaseService = databaseService;
            _navigation = navigation;

            CalculateDataboardData();
        }
        private void CalculateDataboardData()
        {
            // ---- 🎯 【新加的】定義支援日文與中文的 SkiaSharp 字型樣式 ----
            var cjkLabelPaint = new SolidColorPaint
            {
              Color = SKColors.DarkSlateGray, //文字顏色
              SKTypeface = SKTypeface.FromFamilyName("Microsoft JhengHei", SKFontStyle.Normal) // 設為微軟正黑體

            };

            // 🎯 【關鍵修正】額外定義一個給 Tooltip 提示框專用的白字字型（因為提示框背景是深色的）
            var cjkTooltipPaint = new SolidColorPaint
            {
              Color = SKColors.White, // 提示框內的文字顏色設為白色
              SKTypeface = SKTypeface.FromFamilyName("Microsoft JhengHei", SKFontStyle.Normal)
            };

            // ---- 📊 趨勢圖：近 7 天答對率 ----
            var accuracyData = _databaseService.GetLast7DaysAccuracy();

            // 如果沒數據，先給預設 Mock 數據避免圖表空白
            if (accuracyData.Count == 0)
            {
                accuracyData = new Dictionary<string, double> {{"無數據", 0}};

            }
            LineSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = accuracyData.Values.ToArray(),
                    Name = "答對率 (%)",
                    Fill = null
                }
            };

            XAxesLine = new Axis[]
            {
                new Axis {
                     Labels = accuracyData.Keys.ToArray(),
                    // 🎯 關鍵修正：套用字型樣式，這樣下方的日期或文字就不會變方塊
                    LabelsPaint = cjkLabelPaint
                }
            };

            // ---- 📊 長條圖：前 3 名魔王錯題排行榜 ----
            var wrongTopData = _databaseService.GetTopWrongNotes(3);
            if(wrongTopData.Count == 0)
            {
                wrongTopData.Add(new Models.MonsterColumnData {WrongSentence = "暫無錯題", ErrorCount = 0});
            }
            BarSeries = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = wrongTopData.Select(x => x.ErrorCount).ToArray(),
                    Name = "錯誤次數"
                }
            };
            XAxesBar = new Axis[]
            {
                new Axis
                {
                    // 因為句子太長，我們只擷取前 8 個字當圖表標籤
                    Labels = wrongTopData.Select(x => x.WrongSentence.Length > 8 ? x.WrongSentence.Substring(0, 8) + "..." : x.WrongSentence).ToArray(),
                    // 🎯 關鍵修正：套用字型樣式，讓日文漢字與假名完美現形！
                    LabelsPaint = cjkLabelPaint
                } 
            };
            // 🎯 【關鍵大招】直接在大腦裡準備好這個 Paint，我們要在 XAML 裡面直接餵給圖表控制項
            TooltipPaint = cjkTooltipPaint;
        }
        // 🎯 【關鍵追加】在大腦宣告一個公開屬性，讓前端衣服可以認領它
        public SolidColorPaint TooltipPaint { get; private set; } = null!;
        
        [RelayCommand]
        private void GoToHome() => _navigation.NavigateTo<HomeViewModel>();
    }
}
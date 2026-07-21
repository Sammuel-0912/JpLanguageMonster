# 🦖 日語口說偵錯學習與單字複習怪獸 (JpLanguageMonster)

這是一款專為日語學習者打造的 **WPF 桌面應用程式**。系統結合了製造業品管（IPQC）的「偵錯與根因分析」思維，將日常在線上日語口說課程（如 CafeTalk）中被老師糾正的錯誤句子，進行數位化建檔、閃卡高效複習、限時反射造句挑戰，並利用大數據圖表進行個人學習品管分析。

本專案採用 **.NET (WPF)** 開發，全面貫徹 **MVVM 設計模式** 與 **DI 依賴注入** 架構，具備極高的擴充性與商用軟體雛形。

---

## 🚀 專案核心演進史與功能模組

專案從零到有，歷經五個核心階段的迭代開發，技術管線全線打通：

### 🧱 階段一：現代化 MVVM 骨架與 DI 導航框架
* **大腦與衣服分離**：捨棄傳統 WinForms 的後台程式碼（Code-Behind）混亂寫法，導入微軟官方推薦的 `CommunityToolkit.Mvvm`，利用 `[ObservableProperty]` 與 `[RelayCommand]` 實現高質感的資料雙向綁定。
* **強型別控制中心**：實作全域導航服務 `NavigationService`，利用 .NET 核心的 **Dependency Injection (DI)** 依賴注入大總管（`Microsoft.Extensions.DependencyInjection`），完美控制 `HomeView`、`LessonManagerView` 等多個分頁的流暢跳轉，記憶體不殘留。

### 🛢️ 階段二：工廠品管式 SQLite 偵錯管理 (MES 資料庫思維)
* **無聲持久化儲存**：串接輕量級資料庫 `Microsoft.Data.Sqlite`，程式啟動時自動偵測並初始化資料表，無縫儲存學習筆記。
* **品管三階段欄位**：
  * `WrongSentence`（錯誤/不自然句子）：記錄案發現場。
  * `CorrectSentence`（正確道地日語）：定義黃金標準。
  * `NoteText`（語法說明/盲點備註）：記錄根因分析（例如省略生硬的「私は」、區分職場白班「日勤」與「～ておきます」的主動態度）。
* **即時回饋聯動**：結合 WPF 的 `DataGrid` 控制項與 `UpdateSourceTrigger=PropertyChanged` 技術，使用者輸入完畢按下儲存，大腦防線自動防禦空值，並即時刷新右側報表。

### 🎴 階段三：離線 Windows 原生 TTS 語音發音與 BGM 音效解鎖
* **道地口說朗讀**：引入 Windows 系統底層的語音合成引擎 `System.Speech`，包裝成 `TtsService`。不用聯網、不花 API 額度，即可自動識別作業系統內的日語語音包（如 Haruka / Ichiro），以標準語速朗讀正確句子。
* **狀態遮蔽翻牌**：在 `FlashCardView` 中，利用雙布林值（`IsFlipButtonVisible` / `IsAnswerVisible`）精準控制 UI 遮蔽元件，打造「看錯句思考 ➔ 點擊翻牌 ➔ 跳出正確答案並自動撥音」的高效閃卡系統。
* **全域非同步 BGM**：利用 `System.Windows.Media.MediaPlayer` 打造 `AudioService`，實現一開機即非同步播放高質感背景音樂，並透過 `MediaEnded` 事件監聽達成無限循環播放，讓學習環境更具沉浸感。

### ⚡ 階段四：10 秒時鐘 DispatcherTimer 限時造句挑戰
* **UI 執行緒計時器**：利用 WPF 的 `DispatcherTimer` 打造高緊張感的計時器模組，從 10 秒開始每秒 Tick 倒數，完美防止 UI 執行緒卡死。
* **隨機抽題與自動結算**：從 SQLite 中隨機抽選魔王考題，玩家必須在時間內盲打拼湊出正確日語。時間到或送出時，系統自動進行字串去空格精準比對，結算勝負並即時觸發 TTS 自動正音朗讀。

### 📈 階段五：SkiaSharp 驅動——學習品管數據儀表板 (Dashboard)
* **高級 SQL 數據提煉**：
  * 利用 `INNER JOIN`、`GROUP BY` 與 `LIMIT 3` 聚合語法，從挑戰紀錄表（`ChallengeLogs`）中提煉出「答錯率最高魔王題 Top 3」。
  * 利用 SQLite 的 `date()` 函數，完成時間序列分析，計算出「近 7 日口說造句準確度趨勢線」。
* **解決 CJK 字型缺失（Tofu）**：克服跨平台 2D 繪圖庫 `LiveCharts2` 與 `SkiaSharp` 在 Windows 上無法識別中日韓漢字的經典方塊亂碼 Bug。透過將字型樣式強行注入控制項的 `LabelsPaint` 與 `TooltipTextPaint`，成功讓日文假名、漢字與懸浮提示框（Tooltip）在圖表上流暢、精美地顯現。

### 🎴 階段六：單字與慣用語資料庫——建檔管理與批次 CSV 匯入
* **雙型別字彙庫**：擴充 SQLite，新增 `JpWords` 資料表，以 `IsIdiom` 布林欄位區分「📝 一般常用單字」與「🎴 慣用語／諺語」，並在 `JpWord` 模型上提供 `TypeLabel` 唯讀屬性，讓 `DataGrid` 免用 Converter 即可直接綁定顯示類型標籤。
* **手動建檔與防呆**：`WordManagerView` 提供漢字、假名讀音、中文意思與型別勾選的表單，儲存前防禦空值，成功後即時刷新右側 `ObservableCollection` 報表並自動清空輸入框。
* **一鍵 CSV 職人匯入**：透過 Windows 原生 `OpenFileDialog` 搭配 `StreamReader`（指定 `UTF-8` 避免中日文亂碼）批次讀入單字表，自動跳過標題列、逗號切欄、空值略過；並內建智能分類邏輯（字長 ≥ 5 或含「比喻／諺語」關鍵字自動判定為慣用語），假名漏填時以漢字頂替，匯入完成彈出品管報告 MessageBox。

### 🔊 階段七：單字閃卡複習——中文提示反查日語 + 自動正音
* **反向記憶閃卡**：`WordFlashCardView` 沿用階段三的雙布林遮蔽翻牌機制，打造「先看中文意思 ➔ 翻牌顯示漢字與假名 ➔ 自動 TTS 朗讀」的單字複習流程，並以 `NextCard` 命令循環輪播整個字彙庫。
* **踩雷修正紀錄**：修復導覽到單字閃卡頁時因 XAML 引用未定義的 `StaticResource`（`DropShadow` 效果與隱式 Button 樣式 `BasedOn`）而拋出 `XamlParseException` 導致整支程式閃退的問題，改用 inline `DropShadowEffect` 與純 `Style TargetType`。

### 🤖 階段八：Gemini AI 助教——雲端文法盲點診斷與金鑰安全治理
* **雲端 LLM 串接**：新增 `IAiAssistantService` 介面與 `GeminiAiService` 實作，透過 `HttpClient` 以 `System.Text.Json` 組裝請求，非同步呼叫 Google **Gemini 2.5 Flash** 的 `generateContent` REST API。使用者於 `LessonManagerView` 選取任一錯題，AI 即以專屬 System Prompt（提示詞工程）回傳 150 字內的繁體中文文法解析與道地例句。
* **MVVM 非同步指令**：以 `[RelayCommand]` 產生的 `AskAiAssistantCommand` 搭配 `async Task`，並將 `DataGrid` 的 `SelectedItem` 雙向綁定至 `SelectedNote`，把選中的錯題當 `CommandParameter` 精準送進 AI。
* **透明化錯誤診斷**：捨棄籠統的 `EnsureSuccessStatusCode`，改為主動讀取 Google 回傳的錯誤 JSON 與 HTTP 狀態碼直接顯示於畫面，並內建 Key 格式預檢（`AIza` 開頭），可快速定位 `API_KEY_INVALID`、`404 model not found` 等問題。
* **踩雷修正紀錄**：修復因 ViewModel 存在**兩個建構子**、DI 容器挑到未初始化 `_databaseService` / `_navigation` 的版本，導致 Lesson Manager 一操作即 `NullReferenceException` 閃退的問題——合併為單一建構子並補齊相依注入。
* **金鑰安全治理**：實作零套件的 `.env` 讀取器 `EnvLoader`，開機於 `App.OnStartup` 將 `GEMINI_API_KEY` 灌入處理程序環境變數，程式碼不再硬編碼金鑰。同步以 `.gitignore` 排除 `.env`、保留 `.env.example` 範本，並確認 git 歷史零殘留，達成憑證與原始碼分離。

---

## 🛠️ 專案技術棧 (Tech Stack)

* **開發環境**：Windows 11 (WSL2 / Ubuntu 輔助), VS Code
* **框架與語言**：.NET 8.0 / 9.0 (WPF), C#, XAML
* **核心套件**：
  * `CommunityToolkit.Mvvm` (MVVM 模式核心)
  * `Microsoft.Extensions.DependencyInjection` (依賴注入服務)
  * `Microsoft.Data.Sqlite` (SQLite 資料庫驅動)
  * `System.Speech` (Windows 原生語音合成 TTS)
  * `LiveChartsCore.SkiaSharpView.WPF` (Skia 渲染高質感動態圖表)
  * `System.Net.Http` + `System.Text.Json` (串接 Gemini AI REST API)
* **雲端 AI**：Google Gemini 2.5 Flash (`generativelanguage` API，透過 `.env` 環境變數管理金鑰)

---

## 🔑 環境設定 (啟用 Gemini AI 助教)

AI 盲點診斷功能需要一把 Google Gemini API 金鑰，並透過 `.env` 檔案讀取（不會寫進原始碼）：

1. 前往 [Google AI Studio](https://aistudio.google.com/app/apikey) 建立「`AIza`」開頭的 API 金鑰。
2. 將專案根目錄的 `.env.example` 複製一份為 `.env`。
3. 編輯 `.env`，把金鑰填入：
   ```dotenv
   GEMINI_API_KEY=AIza你的金鑰
   ```
4. 直接執行程式即可。`EnvLoader` 會在開機時自動載入，`.env` 已被 `.gitignore` 排除，不會外洩。

> 💡 若未設定金鑰，其餘功能（筆記、閃卡、挑戰、儀表板）皆可正常使用，僅 AI 診斷會顯示提示訊息。

---

## 🗂️ 專案目錄結構

```text
JpLanguageMonster/
│
├── Models/                     # 資料模型層 (Data Models)
│   ├── JpNote.cs               # 錯題筆記主模型
│   ├── ChallengeLog.cs         # 答題歷史紀錄模型
│   ├── JpWord.cs               # 單字/慣用語模型 (含 TypeLabel 顯示屬性)
│   └── MonsterColumnData.cs    # 圖表專用臨時聚合結構
│
├── ViewModels/                 # 大腦控制器層 (ViewModels)
│   ├── MainViewModel.cs        # 視窗外殼大腦 (導航掛載點)
│   ├── HomeViewModel.cs        # 首頁控制大腦
│   ├── LessonManagerViewModel.cs# 筆記管理大腦
│   ├── FlashCardViewModel.cs   # 閃卡複習大腦
│   ├── SpeedChallengeViewModel.cs# 限時造句大腦
│   ├── DashboardViewModel.cs   # 統計畫布大腦 (圖表驅動)
│   ├── WordManagerViewModel.cs # 單字管理大腦 (建檔 + CSV 匯入)
│   └── WordFlashCardViewModel.cs# 單字閃卡複習大腦
│
├── Views/                      # 衣服介面層 (XAML Views)
│   ├── MainWindow.xaml (.cs)   # 應用程式主外殼
│   ├── HomeView.xaml (.cs)     # 首頁 UI
│   ├── LessonManagerView.xaml  # 筆記管理報表 UI
│   ├── FlashCardView.xaml      # 閃卡遮蔽 UI
│   ├── SpeedChallengeView.xaml # 倒數計時挑戰 UI
│   ├── DashboardView.xaml      # 數據儀表板 UI
│   ├── WordManagerView.xaml    # 單字管理表單 + 匯入 UI
│   └── WordFlashCardView.xaml  # 單字閃卡複習 UI
│
├── Services/                   # 核心全域服務層 (Services)
│   ├── INavigationService.cs   # 導航介面
│   ├── NavigationService.cs    # 導航實作
│   ├── IDatabaseService.cs     # SQLite 介面
│   ├── DatabaseService.cs      # SQLite 複雜 SQL 實作
│   ├── ITtsService.cs          # 日語語音介面
│   ├── TtsService.cs           # 原生 TTS 實作
│   ├── IAudioService.cs        # BGM 音效介面
│   ├── AudioService.cs         # MediaPlayer 循環播放實作
│   ├── IAiAssistantService.cs  # AI 助教介面
│   ├── GeminiAiService.cs      # Gemini 2.5 Flash REST 實作
│   └── EnvLoader.cs            # .env 環境變數讀取器 (金鑰安全)
│
├── Assets/                     # 靜態資源資料夾
│   └── bgm.mp3                 # 背景音樂檔案
│
├── .env                        # 🔒 本機私密金鑰 (已 gitignore，不進版控)
├── .env.example                # 環境變數範本 (進版控供他人參考)
├── .gitignore                  # 版控排除清單 (含 bin/obj/.env 等)
└── JpLanguageMonster.csproj    # 專案設定檔 (內含 None Update 資源打包設定)
```
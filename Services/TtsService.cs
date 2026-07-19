using System.Linq;
using System.Speech.Synthesis;

namespace JpLanguageMonster.Services
{
    public class TtsService : ITtsService
    {
        public void SpeakJapanese(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            return;

            // 建立 Windows 原生語音合成器
            using (var synthesizer = new SpeechSynthesizer())
            {
                // 🎯 關鍵：尋找作業系統裡面的日語語音包 (通常名稱包含 Haruka 或 Ichiro)
                var japaneseVoice = synthesizer.GetInstalledVoices()
                    .FirstOrDefault(v => v.VoiceInfo.Culture.Name.StartsWith("ja"));
                if(japaneseVoice != null)
                {
                    synthesizer.SelectVoice(japaneseVoice.VoiceInfo.Name);
                }
                // 設定說話速度 (0 為正常，-2 稍微慢一點點適合練習聽力)
                synthesizer.Rate = -1;

                // 開始發音！
                synthesizer.Speak(text);
            }
        }
    }
}
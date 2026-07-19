using System;
using System.IO;
using System.Windows.Media;

namespace JpLanguageMonster.Services
{
  public class AudioService : IAudioService
  {
    private readonly MediaPlayer _mediaPlayer;

    public AudioService()
    {
      _mediaPlayer = new MediaPlayer();

      // 🎯 關鍵：當音樂播放結束時，自動觸發重新播放（實現循環 BGM）
      _mediaPlayer.MediaEnded += (sender,e) =>
      {
        _mediaPlayer.Position = TimeSpan.Zero;
        _mediaPlayer.Play();
      };
    }
    public void PlayBgm()
    {
      // 取得程式執行目錄下的 Assets/bgm.mp3 絕對路徑
      string bgmPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "bgm.mp3");

      if(File.Exists(bgmPath))
      {
        _mediaPlayer.Open(new Uri(bgmPath));
        _mediaPlayer.Volume = 0.2; // 預設 20% 音量，當背景音樂剛剛好，不會太吵
        _mediaPlayer.Play();
      }
    }
    public void StopBgm()
    {
      _mediaPlayer.Stop();
    }
    public void SetVolume(double volume)
    {
      // 確保音量在 0 到 1 之間
      _mediaPlayer.Volume = Math.Clamp(volume,0.0,1.0);
    }
  }
}
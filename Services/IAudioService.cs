namespace JpLanguageMonster.Services
{
    public interface IAudioService
    {
        void PlayBgm();
        void StopBgm();
        void SetVolume(double volume); // 音量 0.0 到 1.0
    }
}
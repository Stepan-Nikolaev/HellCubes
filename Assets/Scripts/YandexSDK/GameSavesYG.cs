// Этот файл расширяет класс SavesYG из PluginYG2.
// Сюда добавляем все поля, которые должны сохраняться в облаке Яндекса.
// PluginYG2 сам сериализует/десериализует эти поля.

#if UNITY_WEBGL
namespace YG
{
    public partial class SavesYG
    {
        // JSON прогресса игрока (пройденные уровни, открытые уровни)
        public string ProgressDataJson = "";
    }
}
#endif

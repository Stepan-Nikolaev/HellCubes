// Добавь этот компонент на любой GameObject в сцене MainMenu.
// Он скрывает UI до тех пор, пока Яндекс SDK не загрузит облачные сохранения,
// а затем инициализирует MainMenuManager с актуальными данными.

using UnityEngine;
using UserProgress;

#if UNITY_WEBGL && !UNITY_EDITOR
using YG;
#endif

[DefaultExecutionOrder(-100)]
public class YandexSDKInitializer : MonoBehaviour
{
    [SerializeField] private GameObject uiRoot;         // Корневой объект UI главного меню
    [SerializeField] private MainMenuManager menuManager;

    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Скрываем UI пока SDK не загрузится
        if (uiRoot != null)
            uiRoot.SetActive(false);

        // Подписываемся на событие готовности SDK и загрузки облачных данных
        YG2.onGetSDKData += OnSDKReady;
#else
        // В редакторе и на других платформах — сразу показываем UI
        ShowUI();
#endif
    }

    private void OnDestroy()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YG2.onGetSDKData -= OnSDKReady;
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private void OnSDKReady()
    {
        ShowUI();
    }
#endif

    private void ShowUI()
    {
        if (uiRoot != null)
            uiRoot.SetActive(true);

        if (menuManager != null)
            menuManager.InitializeMenu();
    }
}

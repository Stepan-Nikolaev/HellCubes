using Config;
using Session;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UserProgress;

public class ButtonChoiceLevelView : MonoBehaviour
{
    [SerializeField] private Image borderLevelButton;
    [SerializeField] private Image lockedLevelIcon;
    [SerializeField] private Image passedLevelIcon;
    [SerializeField] private Text numberLevelButtonText;
    [SerializeField] private Color colorLockedButton;
    [SerializeField] private Color colorUnlockedButton;
    
    private Color _colorPassedButton;
    private GameObject _menuChoiceOnboarding;
    
    private LevelConfig _levelConfig;
    private int _numberLevel;

    public void SetLevelCharacteristics(int numberLevel, LevelConfig currentConfig)
    {
        _numberLevel = numberLevel;
        _levelConfig = currentConfig;

        SetCurrentNumberNumberTextButton(_numberLevel);
    }

    public void UnlockLevel()
    {
        lockedLevelIcon.gameObject.SetActive(false);
        var button = borderLevelButton.gameObject.GetComponent<Button>();
        button.interactable = true;

        borderLevelButton.color = colorUnlockedButton;
        
        numberLevelButtonText.gameObject.SetActive(true);
    }

    public void PassedLevel()
    {
        numberLevelButtonText.gameObject.SetActive(false);
        borderLevelButton.color = _colorPassedButton;
        passedLevelIcon.gameObject.SetActive(true);
    }

    private void SetCurrentNumberNumberTextButton(int number)
    {
        numberLevelButtonText.text = number.ToString();
    }

    public void ChooseLevel()
    {
        var poolLevels = GetComponentInParent<PoolLevels>();
        poolLevels.gameObject.SetActive(false);

        poolLevels.ChooseLevel(_levelConfig);
        
        // var userProgress = ProgressStore.GetProgressData();
        // if (userProgress.IsFirstLaunch)
        // {
        //     _menuChoiceOnboarding.SetActive(true);
        // }
        // else
        // {
        //     LaunchLevel(false);
        // }
        // SceneManager.LoadScene("CurrentLevel");
        // LevelSession.Instance.SetLevel(_levelConfig);
        // LevelSession.Instance.SetMod(SessionMod.Walkthrough);
        // LevelSession.Instance.SetNeedOnboarding(true);//todo Добавить здесь какое нибудь решение, которое будет спрашивать пользователя о том
        //хочет ли он обучение, и если да, пускать флоу по нужной ветке
    }

    // public void LaunchLevel(bool needOnboarding)
    // {
    //     UnityEngine.SceneManagement.SceneManager.LoadScene("CurrentLevel");
    //     LevelSession.Instance.SetLevel(_levelConfig);
    //     LevelSession.Instance.SetMod(SessionMod.Walkthrough);
    //     LevelSession.Instance.SetNeedOnboarding(needOnboarding);//todo Добавить здесь какое нибудь решение, которое будет спрашивать пользователя о том
    //     //хочет ли он обучение, и если да, пускать флоу по нужной ветке
    // }
}

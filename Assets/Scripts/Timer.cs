using Config;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private Text _timerText;
    private float _finishValue;
    private float _startValue;
    private int _direction;

    private float _currentTime;
    
    private bool IsOnboardingMode { get; set; }

    public event UnityAction PassedLevel;

    public void SetSessionConfig(LevelConfig levelConfig)
    {
        _finishValue = levelConfig.finishValue;
        _startValue = levelConfig.startValue;
        _direction = levelConfig.direction;
    }
    
    public void SetOnboardingMod(bool isOnboardingMode) => IsOnboardingMode = isOnboardingMode;

    private void Start()
    {
        _currentTime = _startValue;
    }

    private void Update()
    {
        if (!IsOnboardingMode)
        {
            if (_currentTime <= _finishValue)
            {
                PassedLevel?.Invoke();
            }

            _currentTime += Time.deltaTime * _direction;

            if (_direction < 0)
                _timerText.text = Mathf.Floor(Mathf.Clamp(_currentTime, _finishValue, _startValue)).ToString();
            else if (_direction > 0)
                _timerText.text = Mathf.Floor(_currentTime).ToString();
        }
    }
}

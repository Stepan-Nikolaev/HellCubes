using System;
using System.Linq;
using Analytics;
using AttackingFigures;
using UnityEngine;

namespace Onboarding
{
    public class OnboardingManager : MonoBehaviour
    {
        private int _state;
        private Action _onboardingFinished;

        [SerializeField] private Spawner spawner;
        [SerializeField] private UserInput userInput;
        [SerializeField] private Step[] steps;

        public void Awake()
        {
            _state = 0;
        }

        public void StartOnboarding(Action onboardingFinished)
        {
            _onboardingFinished = onboardingFinished;
            MoveNext();
            // var currentStep = steps.First();
            // spawner.RunAttackingFigure(currentStep.ColorId, currentStep.ShapeId);
        }

        public void MoveNext()
        {
            var currentStep = steps.FirstOrDefault(x => x.StepNumber == _state && !x.StepCompleted);
            if (currentStep != null)
            {
                spawner.RunAttackingFigure(currentStep.ColorId, currentStep.ShapeId);
            }
            else
            {
                spawner.SetOnboardingMode(false);
                _onboardingFinished.Invoke();
            }
        }

        private void OnTriggerEnter(Collider collision)
        {
            if (collision.TryGetComponent(out AttackingFigure attackingFigure))
            {
                var currentStep = steps[_state];

                if (!currentStep.StepCompleted)
                {
                    if (currentStep.IsColorStep)
                    {
                        userInput.SetColorButtonInputEnable(currentStep.ColorId);
                    }

                    if (currentStep.IsShapeStep)
                    {
                        userInput.SetShapeButtonInputEnable(currentStep.ShapeId);
                    }

                    currentStep.Pointer.SetActive(true);

                    Time.timeScale = 0;

                    currentStep.Button.onClick.AddListener(OnTargetButtonClicked);
                }
            }
        }

        private void OnTargetButtonClicked()
        {
            var currentStep = steps[_state];

            currentStep.Pointer.SetActive(false);

            currentStep.Button.onClick.RemoveListener(OnTargetButtonClicked);
            currentStep.StepCompleted = true;

            _state++;

            Time.timeScale = 1;

            if (!steps.Any(x => x.StepNumber == _state && !x.StepCompleted))
            {
                AnalyticsService.OnboardingComplete();
                _onboardingFinished.Invoke();
            }
            else
            {
                MoveNext();
            }
        }
    }
}
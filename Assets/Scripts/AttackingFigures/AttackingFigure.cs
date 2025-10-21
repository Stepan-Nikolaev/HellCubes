using Onboarding;
using UnityEngine;

namespace AttackingFigures
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    public class AttackingFigure : MonoBehaviour
    {
        private FigureChanger _currentChanger;

        private void Start()
        {
            _currentChanger = GetComponent<FigureChanger>();
        }

        private void OnTriggerEnter(Collider collision)
        {
            if (collision.TryGetComponent(out MainFigure mainFigure))
            {
                var mainFigureChanger = mainFigure.GetComponent<FigureChanger>();

                if (_currentChanger.GetColorId() != mainFigureChanger.GetColorId())
                {
                    mainFigure.Die();
                    gameObject.GetComponent<AttackingFigureMover>().ShutdownTarget();
                    Die();
                }
                else if(_currentChanger.GetShapeId() != mainFigureChanger.GetShapeId())
                {
                    mainFigure.Die();
                    gameObject.GetComponent<AttackingFigureMover>().ShutdownTarget();
                    Die();
                }
            }
            else if(collision.TryGetComponent(out OnboardingManager onboardingManager)
                    || collision.TryGetComponent(out AttackingFigure attackingFigure))
            {
            }
            else
            {
                Die();
            }
        }
        public void Die()
        {
            gameObject.SetActive(false);
        }
    }
}

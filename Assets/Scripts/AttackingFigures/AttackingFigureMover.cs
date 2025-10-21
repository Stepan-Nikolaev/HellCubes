using UnityEngine;

namespace AttackingFigures
{
    [RequireComponent(typeof(AttackingFigure))]
    public class AttackingFigureMover : MonoBehaviour
    {
        private float _speed;
        private Transform _currentPosition;
        private Transform _targetPosition;
        private AttackingFigure _attackingFigure;

        private void Start()
        {
            _currentPosition = GetComponent<Transform>();
            _attackingFigure = GetComponent<AttackingFigure>();
        }

        public void SetTarget(Transform targetPosition)
        {
            _targetPosition = targetPosition;
        }

        public void SetSpeed(float speed)
        {
            _speed = speed;
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(_currentPosition.position, _targetPosition.position, _speed * Time.deltaTime);

            if (transform.position == _targetPosition.position)
            {
                _attackingFigure.Die();
                ShutdownTarget();
            }
        }

        public void ShutdownTarget()
        {
            _targetPosition.gameObject.SetActive(false);
        }
    }
}

using UnityEngine;

public class BehaviorFigure : MonoBehaviour
{
    [SerializeField] private float _speedRotation;
    private void Update()
    {
        transform.Rotate(new Vector3(30, 60, 0) * _speedRotation * Time.deltaTime);
    }
}

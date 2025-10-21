using UnityEngine;
using UnityEngine.Events;

public class MainFigure : MonoBehaviour
{
    public event UnityAction LoseLevel;
    public void Die()
    {
        Destroy(gameObject);
        LoseLevel?.Invoke();
    }
}

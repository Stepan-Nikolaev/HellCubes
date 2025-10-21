using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolTargetPoint : MonoBehaviour
{
    private GameObject _containerTargetPoint;
    private List<GameObject> _pool = new List<GameObject>();

    public void Initialize(GameObject targetPointPrefab, int capacity)
    {
        _containerTargetPoint = gameObject;
        
        for(int i = 0; i < capacity; i++)
        {
            GameObject newTargetPoint = Instantiate(targetPointPrefab, _containerTargetPoint.transform);
            newTargetPoint.SetActive(false);

            _pool.Add(newTargetPoint);
        }
    }

    public bool TryGetTargetPoint(out GameObject targetPoint)
    {
        targetPoint = _pool.FirstOrDefault(p => p.activeSelf == false);

        return targetPoint != null;
    }
}

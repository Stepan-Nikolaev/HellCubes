using System.Collections.Generic;
using UnityEngine;

public class PoolSpawnPoint : MonoBehaviour
{
    private GameObject _containerSpawnPoint;
    private List<GameObject> _pool = new List<GameObject>();

    private void Awake()
    {
        _containerSpawnPoint = gameObject;
    }

    public void InitializedAndSet(GameObject spawnPointPrefab, int capacity, int distanceTarget)
    {
        for (int i = 0; i < capacity; i++)
        {
            GameObject newSpawnPoint = Instantiate(spawnPointPrefab, _containerSpawnPoint.transform);

            _pool.Add(newSpawnPoint);
        }

        for (int i = 0; i < capacity; i++)
        {
            _pool[i].transform.position = new Vector3(distanceTarget * Mathf.Cos(360 / capacity * i),
                distanceTarget * Mathf.Sin(360 / capacity * i), _pool[i].transform.position.z);
        }
    }

    public GameObject GetSpawnPoint(int spawnPointNumber)
    {
        return _pool[spawnPointNumber];
    }
}

using System.Collections.Generic;
using System.Linq;
using Libraries;
using UnityEngine;

public class PoolAttackingFigure : MonoBehaviour
{
    private GameObject _containerAttackingFigures;
    private List<GameObject> _pool = new List<GameObject>();

    private void Awake()
    {
        _containerAttackingFigures = gameObject;
    }

    public void Initialize(GameObject attackingFigurePrefab,int capacity, PoolShape poolShape, PoolColor poolColor)
    {
       for(int i = 0; i < capacity; i++)
       {
           GameObject spawnedAttackingFigure = Instantiate(attackingFigurePrefab, _containerAttackingFigures.transform);
           spawnedAttackingFigure.SetActive(false);

           _pool.Add(spawnedAttackingFigure);
       }
    }

    public bool TryGetAttackingFigure(out GameObject attackingFigure)
    {
        attackingFigure = _pool.FirstOrDefault(p => p.activeSelf == false);

        return attackingFigure != null;
    }
}

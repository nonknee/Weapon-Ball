using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance;

    [Header("Pool Settings")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private int initialPoolSize = 50;
    [SerializeField] private bool canGrow = true;

    //Object Pool
    private Queue<GameObject> _availableArrows = new Queue<GameObject>();

    void Awake()
    {
        //Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateArrow();
        }
    }

    private GameObject CreateArrow()
    {
        GameObject obj = Instantiate(arrowPrefab);
        obj.SetActive(false);
        _availableArrows.Enqueue(obj);
        return obj;
    }

    public GameObject GetArrow()
    {
        if (_availableArrows.Count > 0)
        {
            GameObject obj = _availableArrows.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        
        else if (canGrow)
        {
            GameObject obj = Instantiate(arrowPrefab);
            obj.SetActive(true);
            return obj;
        }

        return null;
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        _availableArrows.Enqueue(obj);
    }
}
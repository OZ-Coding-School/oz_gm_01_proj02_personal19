using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectPool<T> where T : Component, IPoolable
{
    private GameObject prefab;
    private Transform poolParent;
    private Queue<T> availableObjects = new Queue<T>();
    private List<T> allObjects = new List<T>();
    private int initialSize;
    private bool canGrow;

    /// <summary>
    /// 오브젝트 풀 생성
    /// </summary>
    /// <param name="prefab">풀링할 프리팹</param>
    /// <param name="initialSize">초기 풀 크기</param>
    /// <param name="parent">부모 Transform</param>
    /// <param name="canGrow">풀 확장 가능 여부</param>
    public ObjectPool(GameObject prefab, int initialSize, Transform parent = null, bool canGrow = true)
    {
        this.prefab = prefab;
        this.initialSize = initialSize;
        this.canGrow = canGrow;

        // 풀 부모 생성
        if(parent == null)
        {
            GameObject poolObject = new GameObject($"Pool_{prefab.name}");
            poolParent = poolObject.transform;
        }
        else
        {
            poolParent = parent;
        }

        // 초기 오브젝트 생성
        for( int i = 0; i < initialSize; i++)
        {
            CreateNewObject();
        }
    }
    /// <summary>
    /// 새 오브젝트 생성
    /// </summary>
    private T CreateNewObject()
    {
        GameObject obj = Object.Instantiate(prefab, poolParent);
        obj.SetActive(false);

        T componet = obj.GetComponent<T>();
        if(componet == null)
        {
            Debug.LogError($"Prefab {prefab.name} does not have comonent");
            Object.Destroy(obj);
            return null;
        }

        allObjects.Add(componet);
        availableObjects.Enqueue(componet);

        return componet;
    }
    /// <summary>
    /// 풀에서 오브젝트 가져오기
    /// </summary>
    public T Get()
    {
        T obj = null;

        if(availableObjects.Count > 0)
        {
            obj = availableObjects.Dequeue();
        }

        else if(canGrow)
        {
            obj = CreateNewObject();
        }
        else
        {
            Debug.LogWarning($"Pool for {prefab.name} is exhausted and cannot grow!");
            return null;
        }
        return obj;
    }

    /// <summary>
    /// 특정 위치에 오브젝트 스폰
    /// </summary>
    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = Get();
        if(obj != null)
        {
            obj.gameObject.transform.position = position;
            obj.gameObject.transform.rotation = rotation;
        }
        return obj;
    }

    /// <summary>
    /// 오브젝트 풀로 반환
    /// </summary>
    public void Return(T obj)
    {
        if (obj == null || !obj.gameObject)
            return;

        obj.OnDespawn();
        obj.gameObject.SetActive(false);
        obj.gameObject.transform.SetParent(poolParent, false);

        if(!availableObjects.Contains(obj))
        {
            availableObjects.Enqueue(obj);
        }
    }

    /// <summary>
    /// 모든 활성 오브젝트 반환
    /// </summary>
    public void ReturnAll()
    {
        foreach(T obj in allObjects)
        {
            if(obj != null && obj.IsActive)
            {
                Return(obj);
            }
        }
    }

    /// <summary>
    /// 풀 크기 조정
    /// </summary>
    public void Resize(int newSize)
    {
        if(newSize < allObjects.Count)
        {
            Debug.LogWarning($"Cannot shrink pool below current size ({allObjects.Count})");
            return;
        }
        int toCreate = newSize - allObjects.Count;
    }

    /// <summary>
    /// 풀 정보
    /// </summary>
    public int TotalCount => allObjects.Count;
    public int AvailableCount => availableObjects.Count;
    public int ActiveCount => TotalCount - AvailableCount;
}

using UnityEngine;

public interface IPoolable
{
    /// <summary>
    /// 풀에서 꺼낼 때 호출
    /// </summary>
    void OnSpawn();

    /// <summary>
    /// 풀로 반환할 때 호출
    /// </summary>
    void OnDespawn();

    /// <summary>
    /// 오브젝트가 활성화 되어있는지 확인
    /// </summary>
    bool IsActive {  get; }

    /// <summary>
    /// GameObject 참조
    /// </summary>
    GameObject gameObject { get; }
}

using UnityEngine;

[System.Serializable]
public class SpawnPoint
{
    public string pointName = "Spawn Point";
    public Transform transform;
    public SpawnPointType type = SpawnPointType.Default;
    public bool isActive = true;

    [Header("Visual")]
    public GameObject visualEffect;
    public Color gizmosColor = Color.green;
    public float gizmoSize = 1f;
}
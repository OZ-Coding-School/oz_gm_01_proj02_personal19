using System.Runtime.CompilerServices;
using UnityEngine;

public class PreviewTower : MonoBehaviour
{
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Transform rangeRoot;

    public Transform RangeRoot => rangeRoot;

    public void SetMaterial(Material mat)
    {
        foreach(var r in renderers)
            r.material = mat;
    }
}
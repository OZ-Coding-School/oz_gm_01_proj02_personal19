using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class BossController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossStats bossStats;
    [SerializeField] private Transform targetDestination;
    [SerializeField] private AStarPathfinding pathfinding;

    [Header("Components")]
    private EnemyHealth healthComponent;
    private Animator animator;
    private Renderer meshRenderer;


}
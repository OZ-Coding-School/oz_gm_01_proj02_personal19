using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 타워 방향 (4방향)
/// </summary>
public enum TowerDirection
{
    North = 0,
    East = 90,
    South = 180,
    West = 270,
}
/// <summary>
/// 타워 기본 정보
/// </summary>
[CreateAssetMenu(fileName = "TowerData", menuName = "Game/Tower/Tower Data")]
public class TowerData : ScriptableObject
{
    [Header("Tower Info")]
    public string towerName;
    public GameObject prefab;

    [Header("Attack Range(in tiles)")]
    [Tooltip("공격 범위 너비 (타일 수)")]
    public int rangeWidth = 3;

    [Tooltip("공격 범위 높이 (타일 수)")]
    public int rangeHeight = 3;

    [Header("Combat Stats")]
    [Tooltip("최대 저지 가능한 적 수")]
    public int maxTargets = 3;

    [Tooltip("공격 속도(초당 공격 횟수)")]
    public float attackSpeed = 1f;

    [Tooltip("공격 데미지")]
    public int damamge = 10;

    [Header("Coast")]
    public int buildCost = 100;
    public int sellValue = 50;
}

/// <summary>
/// 타워 회전 유틸리티
/// </summary>
public static class TowerRotationUtility
{
    /// <summary>
    /// 방향을 Y축 회전값으로 변환
    /// </summary>
    public static float DirectionToRoation(TowerDirection direction)
    {
        return (float)direction;
    }

    /// <summary>
    /// 방향을 Quaternion으로 변환
    /// </summary>
    public static Quaternion DirectionToQuaternion(TowerDirection direction)
    {
        return Quaternion.Euler(0, (float)direction, 0);
    }

    /// <summary>
    /// 다음 방향으로 회전 (시계방향)
    /// </summary>
    public static TowerDirection RotateClockwise(TowerDirection current)
    {
        return (TowerDirection)(((int)current + 90) % 360);
    }

    /// <summary>
    /// 이전 방향으로 회전 (반시계 방향)
    /// </summary>
    public static TowerDirection RotateCounterClockwise(TowerDirection current)
    {
        int value = (int)current - 90;
        if (value < 0) value = 270;
        return (TowerDirection)value;
    }

    /// <summary>
    /// 방향에 따른 공격 범위 타일 가져오기
    /// </summary>
    public static Vector2Int[] GetRangeTiles(Vector2Int centerTile, int rangeWidth, int rangeHeight, TowerDirection direction)
    {
        System.Collections.Generic.List<Vector2Int> tiles = new();

        //방향에 따라 범위 계산
        switch (direction)
        {
            case TowerDirection.North: //위쪽
                for(int y = 0; y < rangeHeight; y++)
                {
                    for(int x = -(rangeWidth / 2); x<=(rangeWidth / 2); x++)
                    {
                        tiles.Add(new Vector2Int(centerTile.x + x, centerTile.y + y + 1));
                    }
                }
                break;

            case TowerDirection.South: //아래쪽
                for(int y = 0; y<rangeHeight; y++)
                {
                    for(int x = -(rangeWidth /2); x <= (rangeWidth/2); x++)
                    {
                        tiles.Add(new Vector2Int(centerTile.x + x, centerTile.y - y - 1));
                    }
                }
                break ;

            case TowerDirection.East: //오른쪽
                for(int x = 0; x< rangeWidth; x++)
                {
                    for (int y = -(rangeHeight / 2); y <= (rangeHeight / 2); y++)
                    {
                        tiles.Add(new Vector2Int(centerTile.x + x + 1, centerTile.y + y));
                    }
                }
                break;

            case TowerDirection.West: //왼쪽
                for (int x = 0; x < rangeWidth; x++)
                {
                    for (int y = -(rangeHeight / 2); y <= (rangeHeight / 2); y++)
                    {
                        tiles.Add(new Vector2Int(centerTile.x + x + 1, centerTile.y + y));
                    }
                }
                break;
        }

        return tiles.ToArray();
    }
}

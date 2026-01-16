using UnityEngine;

[System.Serializable]
public class TowerUIData
{
    [Header("Display Info")]
    public string displayName;
    public Sprite icon;
    [TextArea(2, 4)]
    public string description;

    [Header("Tower Reference")]
    public TowerData towerData;

    [Header("UI Colors")]
    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;
    public Color disabledColor = Color.gray;

    [Header("Unlock")]
    public bool isUnlocked = true;
    public int unLockLevel = 1;

    /// <summary>
    /// 타워 구매 가능 여부
    /// </summary>
    public bool CanAfford(int currentPoint)
    {
        return isUnlocked && currentPoint >= towerData.buildCost;
    }
}

[CreateAssetMenu(fileName = "TowerSelectionConfig", menuName = "Game/Tower/Tower Selection Config")]
public class TowerSelectionConfig : ScriptableObject
{
    [Header("Available Towers")]
    public TowerUIData[] availableTowers;

    [Header("UI Settings")]
    public float iconSize = 80f;
    public float iconSpacing = 10f;
    public bool eneableHotkeys = true;

    [Header("Scroll Settings")]
    public float scrollSpeed = 1f;
    public bool enableMouseWhellScroll = true;

    /// <summary>
    /// 타워 데이터 찾기
    /// </summary>
    public TowerUIData GetTowerUIData(string towerName)
    {
        foreach(TowerUIData data in availableTowers)
        {
            if (data.towerData.towerName == towerName)
            {
                return data;
            }
        }
        return null;
    }

    /// <summary>
    ///  인덱스로 타워 가져오기
    /// </summary>
    public TowerUIData GetTowerUIData(int index)
    {
        if(index >= 0 && index < availableTowers.Length)
        {
            return availableTowers[index];
        }
        return null;
    }
}

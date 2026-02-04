using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TowerSelctionPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TowerSelectionConfig config;
    [SerializeField] private TowerDragDropSystem dragDropSystem;

    [Header("UI Components")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform contentPanel;
    [SerializeField] private GameObject towerIconPrefab;

    [Header("Layout")]
    [SerializeField] private HorizontalLayoutGroup layoutGroup;
    [SerializeField] private float iconSize = 80f;
    [SerializeField] private float spacing = 10f;

    [Header("Scroll Settings")]
    [SerializeField] private float scrollSensitivity = 1f;
    [SerializeField] private bool enableMouseWheelScroll = true;

    private List<TowerIconButton> towerIcons = new List<TowerIconButton>();

    void Start()
    {
        InitializePanel();
        SubscribeToEvents();
    }
    void Update()
    {
        if(enableMouseWheelScroll)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                ScrollHorizontal(scroll * scrollSensitivity);
            }
        }
    }
    void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    /// <summary>
    /// 패널 초기화
    /// </summary>
    private void InitializePanel()
    {
        if (config == null)
        {
            Debug.LogError("TowerSelectionConfig not assigned!");
            return;
        }

        if (dragDropSystem == null)
        {
            dragDropSystem = FindObjectOfType<TowerDragDropSystem>();
        }

        // 레이아웃 설정
        SetupLayout();

        // 타워 아이콘 생성
        CreateTowerIcons();
    }

    /// <summary>
    /// 레이아웃 설정
    /// </summary>
    private void SetupLayout()
    {
        if (layoutGroup == null)
        {
            layoutGroup = contentPanel.GetComponent<HorizontalLayoutGroup>();

            if (layoutGroup == null)
            {
                layoutGroup = contentPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            }
        }

        layoutGroup.spacing = spacing;
        layoutGroup.childAlignment = TextAnchor.MiddleLeft;
        layoutGroup.childControlWidth = false;
        layoutGroup.childControlHeight = false;
        layoutGroup.childForceExpandWidth = false;
        layoutGroup.childForceExpandHeight = false;

        // ContentSizeFitter 추가
        ContentSizeFitter fitter = contentPanel.GetComponent<ContentSizeFitter>();
        if (fitter == null)
        {
            fitter = contentPanel.gameObject.AddComponent<ContentSizeFitter>();
        }

        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
    }

    /// <summary>
    /// 타워 아이콘 생성
    /// </summary>
    private void CreateTowerIcons()
    {
        if (config.availableTowers == null || config.availableTowers.Length == 0)
        {
            Debug.LogWarning("No towers available in config!");
            return;
        }

        foreach (TowerUIData towerData in config.availableTowers)
        {
            CreateTowerIcon(towerData);
        }

        Debug.Log($"Created {towerIcons.Count} tower icons");
    }

    /// <summary>
    /// 개별 타워 아이콘 생성
    /// </summary>
    private void CreateTowerIcon(TowerUIData towerData)
    {
        GameObject iconObj;

        if (towerIconPrefab != null)
        {
            // Prefab 사용
            iconObj = Instantiate(towerIconPrefab, contentPanel);
        }
        else
        {
            // 프로그래매틱 생성
            iconObj = CreateDefaultTowerIcon();
        }

        // RectTransform 설정
        RectTransform rect = iconObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(iconSize, iconSize);

        // TowerIconButton 컴포넌트
        TowerIconButton iconButton = iconObj.GetComponent<TowerIconButton>();
        if (iconButton == null)
        {
            iconButton = iconObj.AddComponent<TowerIconButton>();
        }

        iconButton.Initialize(towerData, dragDropSystem);

        towerIcons.Add(iconButton);
    }

    /// <summary>
    /// 기본 타워 아이콘 생성 (Prefab이 없을 때)
    /// </summary>
    private GameObject CreateDefaultTowerIcon()
    {
        GameObject iconObj = new GameObject("TowerIcon");
        iconObj.transform.SetParent(contentPanel, false);

        // RectTransform
        RectTransform rect = iconObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(iconSize, iconSize);

        // 배경 이미지
        Image bgImage = iconObj.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        // 아이콘 이미지
        GameObject iconChild = new GameObject("Icon");
        iconChild.transform.SetParent(iconObj.transform, false);
        RectTransform iconRect = iconChild.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.1f, 0.3f);
        iconRect.anchorMax = new Vector2(0.9f, 0.9f);
        iconRect.offsetMin = Vector2.zero;
        iconRect.offsetMax = Vector2.zero;
        Image iconImage = iconChild.AddComponent<Image>();

        // 이름 텍스트
        GameObject nameObj = new GameObject("Name");
        nameObj.transform.SetParent(iconObj.transform, false);
        RectTransform nameRect = nameObj.AddComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 0.15f);
        nameRect.anchorMax = new Vector2(1, 0.3f);
        nameRect.offsetMin = Vector2.zero;
        nameRect.offsetMax = Vector2.zero;
        Text nameText = nameObj.AddComponent<Text>();
        nameText.alignment = TextAnchor.MiddleCenter;
        nameText.fontSize = 12;
        nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 비용 텍스트
        GameObject costObj = new GameObject("Cost");
        costObj.transform.SetParent(iconObj.transform, false);
        RectTransform costRect = costObj.AddComponent<RectTransform>();
        costRect.anchorMin = new Vector2(0, 0);
        costRect.anchorMax = new Vector2(1, 0.15f);
        costRect.offsetMin = Vector2.zero;
        costRect.offsetMax = Vector2.zero;
        Text costText = costObj.AddComponent<Text>();
        costText.alignment = TextAnchor.MiddleCenter;
        costText.fontSize = 14;
        costText.fontStyle = FontStyle.Bold;
        costText.color = Color.yellow;
        costText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return iconObj;
    }

    /// <summary>
    /// 수평 스크롤
    /// </summary>
    private void ScrollHorizontal(float delta)
    {
        if (scrollRect == null) return;

        float newPos = Mathf.Clamp01(scrollRect.horizontalNormalizedPosition + delta);
        scrollRect.horizontalNormalizedPosition = newPos;
    }

    /// <summary>
    /// 모든 아이콘 업데이트
    /// </summary>
    public void UpdateAllIcons()
    {
        foreach (TowerIconButton icon in towerIcons)
        {
            icon.UpdateAffordability();
        }
    }

    /// <summary>
    /// 특정 타워 잠금/해제
    /// </summary>
    public void SetTowerUnlocked(string towerName, bool unlocked)
    {
        TowerUIData data = config.GetTowerUIData(towerName);
        if (data != null)
        {
            data.isUnlocked = unlocked;
            UpdateAllIcons();
        }
    }

    /// <summary>
    /// 특정 인덱스의 타워 아이콘 가져오기
    /// </summary>
    public TowerIconButton GetTowerIcon(int index)
    {
        if (index >= 0 && index < towerIcons.Count)
        {
            return towerIcons[index];
        }
        return null;
    }

    /// <summary>
    /// 이벤트 구독
    /// </summary>
    private void SubscribeToEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPointChanged.AddListener(OnPointChanged);
        }
    }

    /// <summary>
    /// 이벤트 구독 해제
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPointChanged.RemoveListener(OnPointChanged);
        }
    }

    /// <summary>
    /// 포인트 변경 이벤트
    /// </summary>
    private void OnPointChanged(int newPoint)
    {
        UpdateAllIcons();
    }

    // Getter
    public int TowerCount => towerIcons.Count;
    public List<TowerIconButton> TowerIcons => new List<TowerIconButton>(towerIcons);
}

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TowerIconButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Referneces")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Image lockOverlay;
    [SerializeField] private GameObject tooltipPanel;

    [Header("Drag Preview")]
    [SerializeField] private Canvas dragCanvas;
    private GameObject dragPreview;
    private RectTransform dragPreviewRect;

    private TowerUIData towerUIData;
    private TowerDragDropSystem dragDropSystem;
    private PlacementController placementController;
    private bool isDragging = false;
    private bool canAfford = true;

    private void Awake()
    {
        if (placementController == null)
        {
            placementController = GetComponent<PlacementController>();
        }
    }
    /// <summary>
    /// 초기화
    /// </summary>
    public void Initialize(TowerUIData data, TowerDragDropSystem system)
    {
        towerUIData = data;
        dragDropSystem= system;

        UpdateDisplay();

        //드래그 캔버스 찾기
        if(dragCanvas == null)
        {
            dragCanvas = GetComponentInParent<Canvas>();
        }
    }

    /// <summary>
    /// UI 업데이트
    /// </summary>
    public void UpdateDisplay()
    {
        if (towerUIData == null) return;

        //아이콘
        if(iconImage != null)
        {
            iconImage.sprite = towerUIData.icon;
        }

        //이름
        if(nameText != null)
        {
            nameText.text = towerUIData.displayName;
        }

        //비용
        if(costText != null)
        {
            costText.text = $"Cost: {towerUIData.towerData.buildCost}";
        }

        //잠금 상태
        if(lockOverlay != null)
        {
            lockOverlay.gameObject.SetActive(!towerUIData.isUnlocked);
        }

        //구매 가능 여부에 따라 색상 변경
        UpdateAffordability();
    }

    /// <summary>
    /// 구매 가능 여부 업데이트
    /// </summary>
    public void UpdateAffordability()
    {
        if(towerUIData == null || GameManager.Instance == null) return;

        canAfford = towerUIData.CanAfford(GameManager.Instance.CurrentPoint);

        //색상 변경
        if(iconImage != null)
        {
            if(!towerUIData.isUnlocked)
            {
                iconImage.color = towerUIData.disabledColor;
            }
            else if(!canAfford)
            {
                 iconImage.color = towerUIData.disabledColor ;
            }
            else
            {
                iconImage.color = towerUIData.normalColor;
            }
        }

        //비용 텍스트 색상
        if(costText != null)
        {
            costText.color = canAfford ? Color.white : Color.red;
        }
    }


    /// <summary>
    /// 드래그 시작
    /// </summary>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!canAfford || towerUIData == null) return;

        if (placementController == null)
        {
            Debug.LogError("[TowerIconButton] PlacementController is NULL");
            return;
        }

        placementController.BeginPlacement(towerUIData);
    }
    /// <summary>
    /// 드래그 중
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        //if (!isDragging || dragPreview == null) return;

        //Vector2 localPoint;
        //RectTransformUtility.ScreenPointToLocalPointInRectangle(
        //    dragCanvas.transform as RectTransform,
        //    eventData.position,
        //    dragCanvas.worldCamera,
        //    out localPoint
        //    );

        //if(dragDropSystem != null)
        //{
        //    dragDropSystem.OnDragUpdate(eventData.position);
        //}
    }

    /// <summary>
    /// 드래그 종료
    /// </summary>
    public void OnEndDrag(PointerEventData eventData)
    {
        //if(!isDragging) return;

        //isDragging = false;

        ////드래그 미리보기 제거
        //if(dragPreview != null)
        //{
        //    Destroy(dragPreview);
        //    dragPreview = null;
        //}

        ////시스템에 알림
        //if(dragDropSystem != null)
        //{
        //    dragDropSystem.OnDrageEnd(eventData.position);
        //}
    }

    /// <summary>
    /// 마우스 오버
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(towerUIData == null) return;

        if(!isDragging && iconImage != null && canAfford)
        {
            iconImage.color = towerUIData.highlightColor;
        }

        //툴팁 표시
        ShowTooltip();
    }

    /// <summary>
    /// 마우스 아웃
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (iconImage == null || towerUIData == null)
            return;

        if (!isDragging && iconImage != null && canAfford)
        {
            iconImage.color = towerUIData.normalColor;
        }

        //툴팁 숨김
        HideTooltip();
    }

    /// <summary>
    /// 드래그 미리보기 생성
    /// </summary>
    private void CreateDragPreview()
    {
        // 미리보기 오브젝트 생성
        dragPreview = new GameObject("DragPreview");
        dragPreview.transform.SetParent(dragCanvas.transform, false);

        dragPreviewRect = dragPreview.AddComponent<RectTransform>();
        dragPreviewRect.sizeDelta = new Vector2(60, 60);

        // 이미지 추가
        Image previewImage = dragPreview.AddComponent<Image>();
        previewImage.sprite = towerUIData.icon;
        previewImage.color = new Color(1, 1, 1, 0.7f);
        previewImage.raycastTarget = false;

        //최상위 레이어로
        dragPreview.transform.SetAsLastSibling();
    }

    /// <summary>
    /// 툴팁 생성
    /// </summary>
    private void ShowTooltip()
    {
        if(tooltipPanel == null || towerUIData == null) return;

        tooltipPanel.SetActive(true);

        TextMeshProUGUI tooltipText = tooltipPanel.GetComponentInChildren<TextMeshProUGUI>();

        if (tooltipText != null)
        {
            tooltipText.text = 
                $"{towerUIData.displayName}\n +" +
                $"Cost: {towerUIData.towerData.buildCost}\n" +
                $"{towerUIData.description}";

        }
    }

    /// <summary>
    /// 툴팁 숨김
    /// </summary>
    private void HideTooltip()
    {
        if(tooltipPanel != null )
        {
            tooltipPanel.SetActive(false);
        }
    }

    public TowerUIData TowerUIData => towerUIData;
}

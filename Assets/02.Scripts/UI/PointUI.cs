using TMPro;
using UnityEngine;

public class PointUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pointText;

    private void Start()
    {
        GameManager.Instance.OnPointChanged.AddListener(UpdatePointDisplay);

        UpdatePointDisplay(GameManager.Instance.CurrentPoint);
    }
    private void UpdatePointDisplay(int point)
    {
        pointText.text = $"Point: {pointText}";
    }
}

using TMPro;
using UnityEngine;

public class LivesUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private int maxLives = 10;

    private void Start()
    {
        GameManager.Instance.OnLivesChanged.AddListener(UpdateLivesDisplay);
        UpdateLivesDisplay(GameManager.Instance.CurrentLives);
    }
    private void UpdateLivesDisplay(int lives)
    {
        livesText.text = $"Lives: {lives}/{maxLives}";
    }
}
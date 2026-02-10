using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject spawnPanel;
    [SerializeField] private GameObject confirmationPanel;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject gameFinishedPanel;

    [SerializeField] private Button spawnButton;
    [SerializeField] private Button removeButton;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button fireButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private TMP_Text scoreText;


    [SerializeField] private TMP_Text debugText;
    public void Log(string message)
    {
        if (debugText != null)
            debugText.text = message;
    }


    private void Awake()
    {
        if (gameManager == null)
            return;
        
        spawnButton.onClick.AddListener(gameManager.TrySpawnObject);
        removeButton.onClick.AddListener(gameManager.RemoveSpawnedObject);
        confirmButton.onClick.AddListener(gameManager.ConfirmPlacement);
        fireButton.onClick.AddListener(gameManager.ShootProjectile);
        restartButton.onClick.AddListener(gameManager.RestartGame);
    }

    private void Start()
    {
        ShowSpawnUI();
    }

    public void ShowSpawnUI()
    {
        spawnPanel.SetActive(true);
        confirmationPanel.SetActive(false);
    }

    public void ShowConfirmationUI()
    {
        spawnPanel.SetActive(false);
        confirmationPanel.SetActive(true);
    }

    public void ShowGameUI()
    {
        HideAllUI();
        gameUI.SetActive(true);
    }

    public void ShowGameFinishedUI(int finalScore)
    {
        HideAllUI();
        if (gameFinishedPanel != null)
            gameFinishedPanel.SetActive(true);
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }

    public void HideAllUI()
    {
        spawnPanel.SetActive(false);
        confirmationPanel.SetActive(false);
        gameFinishedPanel.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject spawnPanel;
    [SerializeField] private GameObject confirmationPanel;
    [SerializeField] private GameObject gameUI;

    [SerializeField] private Button spawnButton;
    [SerializeField] private Button removeButton;
    [SerializeField] private Button confirmButton;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Debug")]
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

    public void HideAllUI()
    {
        spawnPanel.SetActive(false);
        confirmationPanel.SetActive(false);
    }
}

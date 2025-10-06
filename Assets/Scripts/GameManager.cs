using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI summaryText;
    
    private int shotsFired = 0;
    private int targetsHit = 0;
    
    public static GameManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void RegisterShot()
    {
        shotsFired++;
        UpdateUI();
    }
    
    public void RegisterHit()
    {
        targetsHit++;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Shots: {shotsFired} | Hits: {targetsHit}";
        }
        
        if (summaryText != null && shotsFired > 0)
        {
            float accuracy = (float)targetsHit / shotsFired * 100f;
            summaryText.text = $"Accuracy: {accuracy:F1}%";
        }
    }
}
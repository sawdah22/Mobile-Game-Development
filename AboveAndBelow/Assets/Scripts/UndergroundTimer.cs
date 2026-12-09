using UnityEngine;
using TMPro;

public class UndergroundTimer : MonoBehaviour
{
    public float timeLimit = 10f;
    public TMP_Text timerText;
    public GameObject gameOverPanel;

    public GameObject leftButton;
    public GameObject rightButton;
    public GameObject jumpButton;
    public GameObject flipButton;
    public GameObject pauseButton;

    private float timeRemaining;
    private bool isUnderground = false;
    private Color normalColour;

    void Start()
    {
        timeRemaining = timeLimit;
        normalColour = timerText.color;
        gameOverPanel.SetActive(false);

        UpdateTimerText();
    }

    void Update()
    {
        if (isUnderground && timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            timeRemaining = Mathf.Max(timeRemaining, 0f); 

            UpdateTimerText();

            if (timeRemaining <= 0f)
            {
                GameOver();
            }
        }
    }

    void LateUpdate()
    {
        timerText.enabled = Time.timeScale > 0f && pauseButton.activeInHierarchy && !gameOverPanel.activeInHierarchy; 
    }

    public void SetUnderground(bool underground)
    {
        isUnderground = underground;
    }
    
    void UpdateTimerText()
    {
        timerText.text = timeRemaining.ToString("F1") + "s";

        if (timeRemaining <= 3f)
        {
            timerText.color = Color.red;
        }
        else
        {
            timerText.color = normalColour;
        }
    }

    void GameOver()
    {
        isUnderground = false;
        
        Time.timeScale = 0f;

        leftButton.SetActive(false);
        rightButton.SetActive(false);
        jumpButton.SetActive(false);
        flipButton.SetActive(false);
        pauseButton.SetActive(false);
        timerText.gameObject.SetActive(false);

        MobileControls.horizontalInput = 0f;
        MobileControls.jumpPressed = false;
        MobileControls.flipPressed = false;

        gameOverPanel.SetActive(true);
    }
}

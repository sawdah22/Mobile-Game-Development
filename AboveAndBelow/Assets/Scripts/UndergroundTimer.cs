using UnityEngine;
using TMPro;

public class UndergroundTimer : MonoBehaviour
{
    public float timeLimit = 10f;
    public TMP_Text timerText;

    private float timeRemaining;
    private bool isUnderground = false;
    private Color normalColour;

    void Start()
    {
        timeRemaining = timeLimit;
        normalColour = timerText.color;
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
                Debug.Log("Game Over!");
            }
        }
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
}

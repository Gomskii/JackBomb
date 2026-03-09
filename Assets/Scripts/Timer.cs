using UnityEngine;
using TMPro;

public class SimpleTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText; 

    private float currentTime = 0f;
    private bool timerRunning = true;

    void Update()
    {
        if (!timerRunning) return;
        currentTime += Time.deltaTime;

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);

        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }


}

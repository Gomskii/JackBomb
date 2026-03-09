using UnityEngine;

public class LivesUI : MonoBehaviour
{
 
    public GameObject life1;
    public GameObject life2;
    public GameObject life3;

    private int currentLives = 3;

    void Start()
    {
        UpdateLivesUI();
    }

    // Call this when player loses a life
    public void RemoveLife()
    {
        currentLives--;
        if (currentLives < 0) currentLives = 0;

        UpdateLivesUI();
    }

    void UpdateLivesUI()
    {
        life1.SetActive(currentLives >= 1);
        life2.SetActive(currentLives >= 2);
        life3.SetActive(currentLives >= 3);
    }
}

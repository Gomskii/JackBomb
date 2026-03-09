using UnityEngine;
using System.Collections.Generic;

public class BombManager : MonoBehaviour
{
    public static BombManager Instance;

   //bombtrack
    public List<Bomb> allBombs = new List<Bomb>();
    public int score = 0;

    //score system logic
    public int normalBombPoints = 10;
    public int litBombPoints = 20;

    //ui logic
    public ScoreUI scoreUI;
    public GameObject winCanvasOrPanel;
    //win only happens once
    private bool hasWon = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        if (scoreUI == null)
            scoreUI = FindFirstObjectByType<ScoreUI>();
        //hides the win screen
        if (winCanvasOrPanel != null)
            winCanvasOrPanel.SetActive(false);
        //refresh, puck rndom, update score
        RefreshBombList();
        PickNewLitBomb();
        UpdateScoreUI();
    }
    //rebuilds the bomb list from the scene
    void RefreshBombList() 
    {
        allBombs.Clear();
        allBombs.AddRange(FindObjectsByType<Bomb>(FindObjectsSortMode.None));
    }

    public void OnBombCollected(Bomb collectedBomb)
    {
        if (hasWon) return;

        bool wasLit = collectedBomb.isLit;

        if (allBombs.Contains(collectedBomb))
            allBombs.Remove(collectedBomb);

        score += wasLit ? litBombPoints : normalBombPoints;

        UpdateScoreUI();

        if (wasLit)
            PickNewLitBomb();

        Debug.Log("Score: " + score + " | Remaining bombs: " + allBombs.Count);

        if (allBombs.Count == 0)
            WinGame();
    }
    //handles next lit bomb
    void PickNewLitBomb()
    {
        if (allBombs.Count <= 0) return;

        foreach (Bomb b in allBombs)
            b.SetLit(false);

        int randomIndex = Random.Range(0, allBombs.Count);
        allBombs[randomIndex].SetLit(true);
    }

    void UpdateScoreUI()
    {
        if (scoreUI != null)
            scoreUI.UpdateScore(score);
    }

    void WinGame()
    {
        if (hasWon) return;
        hasWon = true;

        Debug.Log("YOU WIN!");

        if (winCanvasOrPanel != null)
            winCanvasOrPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}

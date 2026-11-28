using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Director : MonoBehaviour
{
    public TextMeshProUGUI scoreText, timerText, levelText, endText;
    [Min(1)] public float gameTime = 60f;
    public Factory factory;
    public bool IsPlaying { get; private set; }
    public int Level { get; private set; }
    private float elapsed;
    private int score;


    void Start()
    {
        Time.timeScale = 1;
        IsPlaying = true;
        SetLevel(1);
        endText.transform.parent.gameObject.SetActive(false);
        scoreText.text = "Score  0";
        RefreshClock();
    }

    void Update()
    {
        if (!IsPlaying) return;
        elapsed = Mathf.Min(elapsed + Time.deltaTime, gameTime);
        SetLevel(Mathf.Min(3, 1 + Mathf.FloorToInt(elapsed / (gameTime / 3f))));
        RefreshClock();
        if (elapsed < gameTime) return;

        IsPlaying = false;
        factory.enabled = false;
        endText.text = "GAME OVER\nFinal score  " + score;
        endText.transform.parent.gameObject.SetActive(true);
        Time.timeScale = 0;
    }

    void SetLevel(int level)
    {
        if (Level == level) return;
        Level = level;
        levelText.text = "Level " + level + " / 3";
    }

    void RefreshClock()
    {
        int seconds = Mathf.CeilToInt(gameTime - elapsed);
        timerText.text = "Time  " + seconds;
    }

    public void CatchItem(bool isApple)
    {
        if (!IsPlaying) return;
        if (isApple) score += 10;
        else score -= 20;
        scoreText.text = "Score  " + score;
    }
}

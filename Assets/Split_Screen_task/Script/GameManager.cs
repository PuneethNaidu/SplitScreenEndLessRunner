using System.Collections;
using System.Collections.Generic;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static event Action OnGameStarted;
    public static bool GameHasStarted;
    public GameObject gameOverPanel;
    [Header("UI")]
    public TMP_Text speedText;
    public TMP_Text scoreText; // ?? TextMeshPro
    private float score;
    public bool isGameOver;

    void Awake()
    {
        Instance = this;
        gameOverPanel.SetActive(false);
        score = 0;
    }
    public void StartGame()
    {
        isGameOver = false;
        GameHasStarted = true;
        Time.timeScale = 1f;
        OnGameStarted?.Invoke();
    }
    public void AddScore(float value)
    {
        if (isGameOver) return;
        score += value;
        UpdateUI();
    }
    void Update()
    {
        if (isGameOver) return;
        UpdateUI();
    }
    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }
    void UpdateUI()
    {
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }
    public void UpdateSpeed(float speed)
    {
        if (speedText == null) return;

        speedText.text = "Speed: " + Mathf.RoundToInt(speed);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}

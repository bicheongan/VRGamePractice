using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private GameObject _losePanel;
    public bool _start;
    public float _enemyCount;
    public float _wave;

    private void Awake()
    {
        Singleton();
    }

    public void GameStart()
    {
        _start = true;
    }
    public void GameWin()
    {
        _start = false;
        _winPanel.SetActive(true);
    }
    public void GameOver()
    {
        _start = false;
        Time.timeScale = 0;
        _losePanel.SetActive(true);
    }
    private void Singleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}

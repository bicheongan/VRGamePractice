using TMPro;
using UnityEngine;

public class EnemyCount : MonoBehaviour
{
    [SerializeField] private TMP_Text _count;
    [SerializeField] private TMP_Text _timer;
    [SerializeField] private float _time;
    private bool _timerRunning;

    private void Update()
    {
        Timeer();
        Counting(GameManager.Instance._enemyCount);
        TimerCount((int)_time);
    }
    private void Counting(float enemy)
    {
        _count.text = $"Enemy Count: {enemy}";
    }
    private void TimerCount(float time)
    {
        _timer.text = $"Time: {time}";
    }
    private void Timeer()
    {
        if (GameManager.Instance._start == false) return;
        if (0 < _time)
        {
            _time -= Time.deltaTime;
            _timerRunning = true;
        }
        if (0 > _time) 
        {
            if (_timerRunning == false) return;
            GameManager.Instance.GameOver();
            _timerRunning = false;


        }
    }
}

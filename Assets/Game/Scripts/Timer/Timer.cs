using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _maxTimer = 60f;
    [SerializeField] private TextMeshProUGUI _timerText;

    private float _currentTimer;
    private bool _isTimerFinished;

    public event Action OnTimerFinsihed;

    private void Awake()
    {
        _currentTimer = _maxTimer;
        Time.timeScale = 1;
        _isTimerFinished = false;
    }

    private void Update()
    {
        if (_isTimerFinished) return; 

        _currentTimer -= Time.deltaTime;       
        _currentTimer = Mathf.Clamp(_currentTimer, 0f, int.MaxValue) ;
        UpdateTimerUI();

        if (_currentTimer <= 0)
        {
            Debug.Log("Timer FInsis");
            _isTimerFinished = true;
            OnTimerFinsihed?.Invoke();
            Time.timeScale = 0;
        }
    }

    private void UpdateTimerUI()
    {
        _timerText.text = "Timer : " + _currentTimer.ToString();
    }
}

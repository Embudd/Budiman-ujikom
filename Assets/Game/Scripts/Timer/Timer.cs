using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _maxTimer = 60f;
    [SerializeField] private TextMeshProUGUI _timerText;

    private float _currentTimer;

    private void Awake()
    {
        _currentTimer = _maxTimer;
    }

    private void Update()
    {
        _currentTimer -= Time.deltaTime;
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        _timerText.text = "Timer : " + _currentTimer;
    }
}

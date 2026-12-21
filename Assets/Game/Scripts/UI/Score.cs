using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score Instance {get; private set;}
    
    [SerializeField] private int _score;
    [SerializeField] private TextMeshProUGUI _scoreText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [ContextMenu("Add")]
    public void AddScore()
    {
        _score++;
        _score = Mathf.Clamp(_score, 0, int.MaxValue);
        UpdateScoreUI();
    }

    [ContextMenu("Reduce")]
    public void ReduceScore()
    {
        _score -= 3;
        _score = Mathf.Clamp(_score, 0, int.MaxValue);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        _scoreText.text = "Score : " + _score;
    }
}

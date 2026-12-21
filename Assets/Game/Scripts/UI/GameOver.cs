using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] private Timer _timer;
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private Button _retryButton;
    [SerializeField] private Button _mainMenuButton;

    private void Awake()
    {
        _retryButton.onClick.AddListener(SceneLoader.Instance.LoadGameplayScene);
        _mainMenuButton.onClick.AddListener(SceneLoader.Instance.LoadMainMenuScene);
    }

    private void Start()
    {
        _timer.OnTimerFinsihed += ShowGameOverPanel;
        _gameOverPanel.SetActive(false);        
    }

    private void OnDestroy()
    {
        _retryButton.onClick.RemoveListener(SceneLoader.Instance.LoadGameplayScene);
        _mainMenuButton.onClick.RemoveListener(SceneLoader.Instance.LoadMainMenuScene);
        _timer.OnTimerFinsihed -= ShowGameOverPanel;
    }

    private void ShowGameOverPanel()
    {        
        _gameOverPanel.SetActive(true);
    }
}

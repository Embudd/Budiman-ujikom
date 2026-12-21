using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _exitButton;

    private void Start()
    {
        _playButton.onClick.AddListener(SceneLoader.Instance.LoadGameplayScene);
        _exitButton.onClick.AddListener(Exit);
    }

    private void OnDestroy()
    {
        _playButton.onClick.RemoveListener(SceneLoader.Instance.LoadGameplayScene);
        _exitButton.onClick.RemoveListener(Exit);
    }

    private void Exit()
    {
        Application.Quit();
    }
}

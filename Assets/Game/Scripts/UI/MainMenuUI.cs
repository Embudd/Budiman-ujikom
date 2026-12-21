using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _clickButtonClip;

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

    public void OnButtonClickAudio()
    {
        _audioSource.PlayOneShot(_clickButtonClip);
    }

    private void Exit()
    {
        Application.Quit();
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance {get; private set;}

    [SerializeField] private string _gameplaySceneName = "Gameplay";
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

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

        DontDestroyOnLoad(this);
    }
    
    public void LoadGameplayScene()
    {
        SceneManager.LoadScene(_gameplaySceneName);
    }

    public void LoadMainMenuScene()
    {
        SceneManager.LoadScene(_mainMenuSceneName);
    }
}
